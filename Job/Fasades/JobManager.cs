// This is an independent project of an individual developer. Dear PVS-Studio, please check it.
// PVS-Studio Static Code Analyzer for C, C++, C#, and Java: http://www.viva64.com 

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ExtensionMethods;
using FtpClient;
using Interfaces;
using Interfaces.MQ;
using Interfaces.Plugins;
using Interfaces.Profile;
using JobSpace.Controllers;
using JobSpace.Ext;
using JobSpace.Models;
using JobSpace.Static;
using JobSpace.UC;
using JobSpace.UserForms;
using Logger;


namespace JobSpace.Fasades
{
    public sealed class JobManager : IJobManager
    {
        public IJobSettings Settings { get; set; }
        public IUcJobList JobListControl { get; set; }
        public IJob CurrentJob { get; set; }

        private readonly IUserProfile _profile;

        const string CollectionString = "Jobs";
        const string JobLinksCollectionString = "JobLinks";

        private List<JobLink> _jobLinks = new List<JobLink>();
        private Dictionary<string, string> _parentByChildId = new Dictionary<string, string>(StringComparer.Ordinal);

        public EventHandler<IJob> OnJobAdd { get; set; } = delegate { };
        public EventHandler<IJob> OnSetCurrentJob { get; set; } = delegate { };
        public EventHandler<ICollection> OnJobsAdd { get; set; } = delegate { };

        public EventHandler<IJob> OnJobChange { get; set; } = delegate { };
        public EventHandler<IJob> OnJobBeginEdit { get; set; } = delegate { };
        public EventHandler<IJob> OnJobFinishEdit { get; set; } = delegate { };
        public EventHandler<IJob> OnDeleteJob { get; set; } = delegate { };

        public void SetCurrentJob(IJob job)
        {
            CurrentJob = job;
            OnSetCurrentJob(this, job);
        }

        public void CreateJob()
        {
            var job = Factory.CreateJob(_profile);
            // виставимо замовником того, що у фільтрі
            job.Customer = _profile.Base.GetFilterViewCustomer();
            var jobParameters = new JobParameters(job);


            using (var faw = new FormAddWork2(_profile, jobParameters, true))
            {
                faw.StartPosition = FormStartPosition.CenterParent;

                if (faw.ShowDialog() == DialogResult.OK)
                {
                    _profile.Plugins.AfterJobChange(jobParameters);
                    // unbind job
                    jobParameters.ApplyToJob();
                    _profile.Jobs.AddJob(job);
                }
                else
                {
                    // почистити плагіни
                    _profile.Plugins.RemoveProcessesByJobId(job.Id);
                }
            }
        }

        public void CreateJob(IPluginNewOrder pluginNewOrder)
        {
            pluginNewOrder.ShowDialogNewOrder(_profile, null);
        }

        public void RepeatSelectedJob()
        {
            _profile.Jobs.JobListControl.RepeatSelectedJob();
        }

        private List<IJob> _jobList { get; set; } = new List<IJob>();

        public JobManager(IUserProfile profile, IJobSettings settings)
        {
            Settings = settings;
            _profile = profile;

            JobListControl = new UcJobList(_profile) { Dock = DockStyle.Fill };
        }

        public string GetFullPathToWorkFolder(IJob job)
        {
            if (job.DontCreateFolder) return string.Empty;

            var customer = _profile.Customers.FindCustomer(job.Customer);
            if (customer == null)
            {
                Log.Error(_profile, "JobManager", $"Customer {job.Customer} not finded");
                return string.Empty;
            }

            if (job.UseCustomFolder)
            {
                return GetFolder(job);
            }

            var jobPath = _profile.Customers.GetCustomerWorkFolder(customer);//  Path.Combine(Profile.Jobs.Settings.WorkPath, customer.Name.Transliteration());

            if (Settings.StoreByYear)
            {
                jobPath = Path.Combine(jobPath, job.Date.Year.ToString());// CreateYearPath(jobPath, job.Date.Year);
            }

            jobPath = Path.Combine(jobPath, GetFolder(job));
            return jobPath;
        }

        private string GetFolder(IJob job)
        {
            if (job.UseCustomFolder && !string.IsNullOrEmpty(job.Folder))
            {
                return job.Folder;
            }
            return GetFolderName(job);
        }

        private string GetFolderName(IJob job)
        {
            var number = string.IsNullOrEmpty(job.Number) ? "XXXX" : job.Number;
            var category = _profile.Categories.GetCategoryNameById(job.CategoryId);
            if (string.IsNullOrEmpty(category))
            {
                return $"#{number}_{job.Customer.Transliteration()}_{job.Description.Transliteration()}";
            }

            return $"#{number}_{job.Customer.Transliteration()}_{category.Transliteration()}_{job.Description.Transliteration()}";
        }

        public void SubscribeEvents()
        {
            FollowToRabbit();
        }


        public void Connect(bool reconnect)
        {
            if (!reconnect)
                FollowToRabbit();
        }

        private void FollowToRabbit()
        {
            if (_profile.Plugins == null) return;
            _profile.Plugins.MqController.OnJobAdd += MQ_OnJobAdd;
            _profile.Plugins.MqController.OnJobBeginEdit += MQ_OnJobBeginEdit;
            _profile.Plugins.MqController.OnJobFinishEdit += MQ_OnJobFinishEdit;
            _profile.Plugins.MqController.OnJobChanged += MQ_OnJobChanged;
        }

        public void CreateOrOpenSignaJob(string signaJobsPath, IJob j)
        {
            if (!j.IsSignaJobExist(_profile) || Control.ModifierKeys == Keys.Shift)
                CreateSignaJobRev2(_profile, j);
            else
                OpenSignaJob(_profile, j);
        }

        void MQ_OnJobChanged(object sender, object id)
        {
            var ff = _jobList.FirstOrDefault(x => x.Id.ToString().Equals(id));

            if (ff != null)
            {
                var o = _profile.Base.GetById<Job>(CollectionString, id);
                ff.Update(o);
                OnJobChange(this, ff);
            }
        }

        void MQ_OnJobFinishEdit(object sender, object id)
        {
            var o = _profile.Base.GetById<Job>(CollectionString, id);
            if (o != null)
            {
                var ff = _jobList.FirstOrDefault(x => x.Id.Equals(o.Id));
                if (ff != null)
                    OnJobFinishEdit(this, ff);
            }
        }

        void MQ_OnJobBeginEdit(object sender, object id)
        {
            var o = _profile.Base.GetById<Job>(CollectionString, id);
            if (o != null)
            {
                var ff = _jobList.FirstOrDefault(x => x.Id.Equals(o.Id));
                if (ff != null)
                    OnJobBeginEdit(this, ff);
            }

        }

        void MQ_OnJobAdd(object sender, object id)
        {
            var o = _profile.Base.GetById<Job>(CollectionString, id);
            if (o != null)
            {
                _jobList.Add(o);
                OnJobAdd(this, o);
            }

        }

        public bool AddJob(IJob job)
        {
            var fulPath = GetFullPathToWorkFolder(job);
            var j = _jobList.Where(x => GetFullPathToWorkFolder(x).Equals(fulPath));

            if (j.Any())
            {
                var yesButton = System.Windows.Forms.TaskDialogButton.Yes;
                var noButton = System.Windows.Forms.TaskDialogButton.No;
                var page = new System.Windows.Forms.TaskDialogPage
                {
                    Caption = @"Увага!",
                    Icon = System.Windows.Forms.TaskDialogIcon.Warning,
                    Heading = $"У {job.Customer} робота з номером {job.Number} вже існує. Все одно створити?",
                    Buttons = { yesButton, noButton },
                    DefaultButton = noButton
                };

                if (System.Windows.Forms.TaskDialog.ShowDialog(page, System.Windows.Forms.TaskDialogStartupLocation.CenterScreen) == noButton)
                {
                    return false;
                }
            }

            CreateJobFolder(job);

            _jobList.Add((Job)job);

            MongoAddJob((Job)job);

            //Save();
            OnJobAdd(this, (Job)job); //event

            return true;
        }

        void CreateJobFolder(IJob job)
        {
            if (!job.DontCreateFolder)
            {

                var description = job.Description;
                var cnt = 1;
                string path = GetFullPathToWorkFolder(job);

                while (Directory.Exists(path))
                {
                    job.Description = $"{description}_{cnt}";
                    path = GetFullPathToWorkFolder(job);
                    cnt++;
                }
                try
                {
                    Directory.CreateDirectory(path);
                    Clipboard.SetText(path);
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message, "Виникла помилка при створенні папки");
                }
            }
        }

        void MongoAddJob(IJob job)
        {
            if (_profile.Base.Add(CollectionString, (Job)job.GetJob()))
            {
                _profile.Plugins.MqController.PublishChanges(MessageEnum.JobAdd, job.Id);
            }
        }

        void MongoDeleteJob(IJob job)
        {
            if (_profile.Base.Remove(CollectionString, (Job)job.GetJob()))
            {
                _profile.Plugins.MqController.PublishChanges(MessageEnum.JobDelete, job.Id);
            }
        }

        public void UpdateJob(IJob job, bool getEvent = false)
        {
            try
            {
                Job _job = (Job)job.GetJob();
                _profile.Base.Update(CollectionString, _job);
                if (getEvent)
                {
                    _profile.Plugins.MqController.PublishChanges(MessageEnum.JobChanged, job.Id);
                    OnJobChange(this, _job);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "JobManager:UpdateJob", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log.Error(_profile, "JobManager:UpdateJob", e.Message);
            }

        }

        public IEnumerable<IJob> GetJobs()
        {
            return _jobList.ToArray();
        }

        /// <summary>
        /// получить день недели
        /// </summary>
        /// <param name="baseDate"></param>
        /// <param name="dayOfWeek"></param>
        /// <returns></returns>
        public static DateTime GetWeekDate(DateTime baseDate, DayOfWeek dayOfWeek)
        {
            //var date = DateTime.Now;
            var day = (int)baseDate.DayOfWeek == 0 ? 7 : (int)baseDate.DayOfWeek;
            var dayOfW =
                dayOfWeek == 0 ? 7 : (int)dayOfWeek;

            return baseDate.AddDays(dayOfW - day);

        }

        /// <summary>
        /// дублювати завдання
        /// </summary>
        /// <param name="job"></param>
        public void Dublicate(IJob job)
        {
            if (job != null)
            {
                using (var form = new FormEditText())
                {
                    form.Text = "новий номер замовлення";
                    form.EditText = $"{DateTime.Now.Year}-{DateTime.Now.Month}-{DateTime.Now.Day}";

                    if (form.ShowDialog() == DialogResult.OK)
                    {

                        var nj = job.Duplicate();

                        nj.PreviousOrder = nj.Number;
                        nj.Number = form.EditText;

                        if (nj.PreviousOrder.Equals(nj.Number))
                        {
                            nj.Description += "_(COPY)";
                        }

                        nj.Date = DateTime.Now;
                        // set default status
                        nj.StatusCode = _profile.StatusManager.GetDefaultStatus();

                        nj.UseCustomFolder = true;
                        nj.Folder = _profile.Jobs.GetFullPathToWorkFolder(job);

                        _profile.Plugins.AfterJobChange(nj);

                        MongoAddJob(nj);

                        DuplicateSignaJob(job, nj);

                        OnJobAdd(this, nj);
                    }
                }
            }
        }

        public void CreateSignaJobRev2(IUserProfile profile, IJob job)
        {
            var destFile = Extensions.GetSignaFilePath(job, profile);

            if (File.Exists(destFile))
            {
                if (MessageBox.Show("Файл з таким ім'ям існує. Замінити?", "Питання", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                else
                {
                    File.Delete(destFile);
                }
            }

            Directory.CreateDirectory(Path.GetDirectoryName(destFile));

            File.Copy(@"SignaShablon\shablon2.sdf", destFile, true);

            var format = GetFormatFile(job);
            var customer = job.Customer.Transliteration();
            var description = job.Description.Transliteration();
            var category = _profile.Categories.GetCategoryNameById(job.CategoryId)?.Transliteration();

            var signaDesc = string.IsNullOrEmpty(category) ? description : $"{category}_{description}";

            new SignaController(destFile).SetJobNumber(job.Number)
                .SetCustomer(customer)
                .SetJobDescription(signaDesc)
                .SetPageWidth(format.Item1)
                .SetPageHeight(format.Item2)
                .Save();

            var startInfo = new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{destFile}\"",
                UseShellExecute = true
            };

            Process.Start(startInfo);
        }

        private Tuple<decimal, decimal> GetFormatFile(IJob j)
        {
            var path = _profile.Jobs.GetFullPathToWorkFolder(j);

            if (Directory.Exists(path))
            {
                var files = Directory.GetFiles(path, "*.pdf");
                if (files.Any())
                {
                    var f = new FileSystemInfoExt(files[0]);
                    f.GetExtendedFileInfoFormat();

                    if (f.Format.Width != 0 && f.Format.Height != 0)
                    {
                        return new Tuple<decimal, decimal>(f.Format.Width, f.Format.Height);
                    }
                }
            }

            return new Tuple<decimal, decimal>(210, 297);
        }

        public void OpenSignaJob(IUserProfile profile, IJob job)
        {
            var destFile = Extensions.GetSignaFilePath(job, profile);
            if (File.Exists(destFile))
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = destFile,
                    UseShellExecute = true // Це важливо, якщо хочеш відкривати файл через асоційовану програму
                };

                try
                {
                    Process.Start(psi);
                }
                catch (Exception ex)
                {
                    Logger.Log.Error(profile, "JobManager", $"Помилка відкриття файлу: {ex.Message}\n{ex.StackTrace}");
                }
            }
        }

        public string GetSignaJobFilePath(IJob job)
        {
            return Extensions.GetSignaFilePath(job, _profile);
        }

        public string GetSignaJobFilePath(IJob job, string oldNumber)
        {
            return Extensions.GetSignaFilePath(job, _profile, oldNumber);
        }

        public void DuplicateSignaJob(IJob sourceJob, IJob targetJob)
        {
            if (sourceJob.IsSignaJobExist(_profile))// IsSignaJobExist(signaJobsPath, sourceJob))
            {
                if (targetJob is IJob j && sourceJob is IJob source)
                {
                    var sourceFile = Extensions.GetSignaFilePath(sourceJob, _profile);
                    var destFile = Extensions.GetSignaFilePath(targetJob, _profile);

                    if (Directory.Exists(Path.GetDirectoryName(destFile)) == false)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(destFile));
                    }

                    File.Copy(sourceFile, destFile, true);

                    new SignaController(destFile).ChangeSignaOrderNumber(destFile, j.Number);
                }
            }
        }

        public void DownloadFromHttp(string link, IJob job)
        {
            HttpDownloader.Download(link, _profile.Jobs.GetFullPathToWorkFolder(job));
        }

        public bool ChangeJobDescription(IJob job, string newDesc)
        {
            var oldPath = _profile.Jobs.GetFullPathToWorkFolder(job);

            var save = job.Description;

            job.Description = newDesc;
            
            if (RenameJobDirectory(oldPath, job))
            {
                _profile.Jobs.UpdateJob(job, true);

                return true;
            }
            job.Description = save;
            return false;
        }

        public bool RenameJobDirectory(SignaChangeOrderNumberParams param)
        {
            JobParameters oldJob = new JobParameters(param.Job);
            JobParameters newJob = new JobParameters(param.Job);
            newJob.Number = param.NewNumber;

            var oldPath = GetFullPathToWorkFolder(oldJob);
            var newPath = GetFullPathToWorkFolder(newJob);

            if (string.Compare(oldPath, newPath, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
            {
                var parent = Path.GetDirectoryName(newPath);
                if (!Directory.Exists(parent)) Directory.CreateDirectory(parent);

                Retry:
                try
                {
                    Directory.Move(oldPath, newPath);

                }
                catch
                {
                    var message = FileUtil.GetNamesWhoBlock(oldPath);
                    if (MessageBox.Show($"Тека {oldPath} заблокована такими програмами: {message}", "Теку заблоковано", MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) == DialogResult.Retry)
                    {
                        goto Retry;
                    }
                    return false;
                }
            }

            return true;

        }

        public bool RenameJobDirectory(string oldDir, IJob job)
        {

            if (job.UseCustomFolder) return true;
            if (job.DontCreateFolder) return true;

            var newDir = _profile.Jobs.GetFullPathToWorkFolder(job);

            if (!oldDir.Equals(newDir))
            {
                var parent = Path.GetDirectoryName(newDir);
                if (!Directory.Exists(parent)) Directory.CreateDirectory(parent);

                Retry:
                try
                {
                    Directory.Move(oldDir, newDir);

                }
                catch
                {
                    var message = FileUtil.GetNamesWhoBlock(oldDir);
                    var res = MessageBox.Show($"Тека {oldDir} заблокована такими програмами: {message}", "Теку заблоковано", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Warning);
                    if (res == DialogResult.Retry)
                    {
                        goto Retry;
                    }
                    else if (res == DialogResult.Ignore)
                    {
                        return true;
                    }
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// змінити номер замовлення
        /// </summary>
        /// <param name="job"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public bool ChangeJobNumber(IJob job, string number)
        {
            JobParameters newJob = new JobParameters(job);
            newJob.Number = number;

            _profile.Plugins.AfterJobChange(newJob);



            SignaChangeOrderNumberParams signaChangeOrderNumberParams = new SignaChangeOrderNumberParams
            {
                OldNumber = job.Number,
                NewNumber = newJob.Number,
                Job = job,
                Profile = _profile,
            };

            if (RenameJobDirectory(signaChangeOrderNumberParams))
            {
                RenameSignaJob(signaChangeOrderNumberParams);

                job.Number = newJob.Number;
                _profile.Jobs.UpdateJob(job, getEvent: true);

                return true;
            }

            return false;
        }

        private void RenameSignaJob(SignaChangeOrderNumberParams param)
        {
            JobParameters oldJob = new JobParameters(param.Job);
            JobParameters newJob = new JobParameters(param.Job);
            newJob.Number = param.NewNumber;

            string oldPath;
            string newPath = GetSignaJobFilePath(newJob);

            if (param.Profile.Settings.GetJobSettings().UseJobFolder)
            {
                oldPath = GetSignaJobFilePath(newJob, param.OldNumber);
            }
            else
            {
                oldPath = GetSignaJobFilePath(oldJob);
            }

            if (!File.Exists(oldPath)) return;
            if (oldPath.Equals(newPath)) return;

            if (File.Exists(newPath)) { File.Delete(newPath); }

            File.Move(oldPath, newPath);
            new SignaController(newPath).ChangeSignaOrderNumber(newPath, param.NewNumber);
        }

        public void ChangeStatusCode(string orderNumber, int statusCode)
        {
            var j = _profile.Base.GetByOrderNumber(orderNumber);
            if (j != null)
            {
                j.StatusCode = statusCode;
                _profile.Jobs.UpdateJob(j, true);
            }
        }

        public void LockJob(IJob job)
        {
            _profile.Jobs.JobListControl.LockJob(job);
            _profile.Plugins.MqController.PublishChanges(MessageEnum.JobBeginEdit, job.Id);
        }

        public void UnlockJob(IJob job)
        {
            _profile.Jobs.JobListControl.UnlockJob(job);
            _profile.Plugins.MqController.PublishChanges(MessageEnum.JobFinishEdit, job.Id);
        }
        /// <summary>
        /// об'єднати вибрані замовлення в одне
        /// </summary>
        /// <param name="selectedObjects"></param>
        public void CombineOrdersInOne(IList selectedObjects)
        {
            if (selectedObjects.Count > 1)
            {
                using (var form = new FormCombineOrders())
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        var customer = ((Job)selectedObjects[0]).Customer;

                        var job = Factory.CreateJob(_profile);
                        job.Number = form.OrderNumber;
                        job.Customer = customer;

                        _profile.Plugins.AfterJobChange(job);
                        _profile.Jobs.AddJob(job);

                        var dir = _profile.Jobs.GetFullPathToWorkFolder(job);

                        foreach (Job o in selectedObjects)
                        {
                            var targetDir = Path.Combine(dir, $"{o.Number}_{o.Description}");
                            //create folder
                            //Directory.CreateDirectory(targetDir);

                            //move files
                            var sourceDir = _profile.Jobs.GetFullPathToWorkFolder(o);

                            Microsoft.VisualBasic.FileSystem.Rename(sourceDir, targetDir);

                            MongoDeleteJob(o);
                            _jobList.Remove(o);
                            OnDeleteJob(this, o);

                        }
                    }
                }
            }
        }

        public void DeleteJob(IJob job)
        {
            if (job == null) return;
            RemoveLinksForJob(job);
            _jobList.Remove(job);
            MongoDeleteJob(job);
        }

        public void ApplyViewListFilterCustomer(string text)
        {
            var orders = _profile.Base.ApplyViewFilterCustomer(text);
            _jobList = orders.ToList();
            LoadJobLinks();
            OnJobsAdd(this, orders);
        }

        public void ApplyViewListFilterStatuses(int[] statuses)
        {
            // Завантажуємо з бази замовлення, що підпадають під фільтр
            var filteredOrders = _profile.Base.ApplyViewFilterStatuses(statuses).ToList();

            // Додатково підтягуємо підзамовлення, що не потрапили у фільтр,
            // але їхнє батьківське замовлення є у відфільтрованому списку.
            // Підзамовлення фільтрується лише по-батьківські (логіка на рівні UI).
            LoadJobLinks(); // оновлюємо зв'язки для поточного стану

            var filteredIds = new HashSet<string>(filteredOrders.Select(j => j.Id.ToString()), StringComparer.Ordinal);

            // Знаходимо Id підзамовлень, чиї батьки є у відфільтрованому списку,
            // але самі підзамовлення не потрапили у фільтр через інший статус
            var missingChildIds = _jobLinks
                .Where(l => filteredIds.Contains(l.ParentId?.ToString()) &&
                            !filteredIds.Contains(l.ChildId?.ToString()))
                .Select(l => l.ChildId?.ToString())
                .Where(id => id != null)
                .ToList();

            if (missingChildIds.Count > 0)
            {
                var allJobs = _profile.Base.GetCollection<Job>(CollectionString);
                var extraChildren = allJobs
                    .Where(j => missingChildIds.Contains(j.Id?.ToString()))
                    .Cast<IJob>()
                    .ToList();
                filteredOrders.AddRange(extraChildren);
            }

            _jobList = filteredOrders;
            OnJobsAdd(this, _jobList);
        }

        public void ApplyViewListFilterDate(DateTime date)
        {
            var orders = _profile.Base.ApplyViewFilterDate(date);
            _jobList = orders.ToList();
            LoadJobLinks();
            OnJobsAdd(this, orders);
        }

        public void ApplyViewListFilterText(string text)
        {
            var orders = _profile.Base.ApplyViewFilterText(text);
            _jobList = orders.ToList();
            LoadJobLinks();
            OnJobsAdd(this, orders);
        }


        void CopyDirectory(string sourceDir, string targetDir)
        {
            var dir = new DirectoryInfo(sourceDir);

            // створюємо target, якщо не існує
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            // копіюємо файли
            foreach (var file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(targetDir, file.Name);
                file.CopyTo(targetFilePath, true); // overwrite = true
            }

            // копіюємо підпапки
            foreach (var subDir in dir.GetDirectories())
            {
                // пропускаємо непотрібні папки
                if (subDir.Name.Equals("temp", StringComparison.OrdinalIgnoreCase) ||
                    subDir.Name.Equals(".signa", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string newTargetDir = Path.Combine(targetDir, subDir.Name);

                // рекурсія
                CopyDirectory(subDir.FullName, newTargetDir);
            }
        }

        public void DublicateWithNewNumber(IJob job)
        {
            if (job == null) return;

            using (var form = new FormEditText())
            {
                form.Text = "новий номер замовлення";
                form.EditText = $"{DateTime.Now.Year}-{DateTime.Now.Month}-{DateTime.Now.Day}";

                if (form.ShowDialog() == DialogResult.OK)
                {
                    var nj = job.Duplicate();
                    nj.StatusCode = _profile.StatusManager.GetDefaultStatus();
                    nj.Date = DateTime.Now;
                    nj.PreviousOrder = nj.Number;
                    nj.Number = form.EditText;
                    nj.UseCustomFolder = false;
                    nj.Folder = string.Empty;
                    nj.DontCreateFolder = false;

                    if (nj.PreviousOrder.Equals(nj.Number))
                    {
                        nj.Description += "_(COPY)";
                    }

                    _profile.Plugins.AfterJobChange(nj);

                    if (AddJob(nj))
                    {

                        // копіюємо все що є в папці старого замовлення в папку нового замовлення

                        var sourceDir = _profile.Jobs.GetFullPathToWorkFolder(job);
                        var targetDir = _profile.Jobs.GetFullPathToWorkFolder(nj);

                        if (Directory.Exists(sourceDir) && Directory.Exists(targetDir))
                        {
                            // копіюємо всі файли і папки з sourceDir в targetDir, крім папки 'temp' і '.signa'
                            CopyDirectory(sourceDir, targetDir);
                        }
                        DuplicateSignaJob(job, nj);
                    }
                }
            }
        }

        public void CreateManyJobsWithDialog()
        {
            using (var form = new FormAddWorkMany(_profile))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var jobs = form.CreatedJobs;
                    foreach (var job in jobs)
                    {
                        _profile.Plugins.AfterJobChange(job);
                        _profile.Jobs.AddJob(job);
                    }
                }
            }
        }

        private void LoadJobLinks()
        {
            _jobLinks = _profile.Base.GetCollection<JobLink>(JobLinksCollectionString) ?? new List<JobLink>();
            _parentByChildId = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var link in _jobLinks)
            {
                var childKey = link.ChildId?.ToString();
                var parentKey = link.ParentId?.ToString();
                if (!string.IsNullOrEmpty(childKey) && !string.IsNullOrEmpty(parentKey))
                {
                    _parentByChildId[childKey] = parentKey;
                }
            }
        }

        private void RemoveLinksForJob(IJob job)
        {
            if (job?.Id == null) return;
            var jobKey = job.Id.ToString();
            var toRemove = _jobLinks
                .Where(l => l.ChildId?.ToString() == jobKey || l.ParentId?.ToString() == jobKey)
                .ToList();

            foreach (var link in toRemove)
            {
                _profile.Base.Remove(JobLinksCollectionString, link);
                _jobLinks.Remove(link);
                var childKey = link.ChildId?.ToString();
                if (!string.IsNullOrEmpty(childKey))
                {
                    _parentByChildId.Remove(childKey);
                }
            }
        }

        public bool HasChildJobs(IJob job)
        {
            if (job?.Id == null) return false;
            var parentKey = job.Id.ToString();
            return _jobList.Any(x =>
                x.Id != null &&
                _parentByChildId.TryGetValue(x.Id.ToString(), out var p) &&
                p == parentKey);
        }

        public IEnumerable<IJob> GetChildJobs(IJob parent)
        {
            if (parent?.Id == null) return Enumerable.Empty<IJob>();
            var parentKey = parent.Id.ToString();
            return _jobList
                .Where(x => x.Id != null && _parentByChildId.TryGetValue(x.Id.ToString(), out var p) && p == parentKey)
                .ToArray();
        }

        public IJob GetParentJob(IJob child)
        {
            if (child?.Id == null) return null;
            if (_parentByChildId.TryGetValue(child.Id.ToString(), out var parentKey))
            {
                return _jobList.FirstOrDefault(x => x.Id != null && x.Id.ToString() == parentKey);
            }
            return null;
        }

        public bool IsChildJob(IJob job)
        {
            return GetParentJob(job) != null;
        }

        public void LinkJobsToParent(IJob parent, IEnumerable<IJob> children)
        {
            if (parent?.Id == null || children == null) return;

            // If parent itself is a child, attach to its root parent to avoid deep/cyclic trees
            var rootParent = GetParentJob(parent) ?? parent;
            var parentKey = rootParent.Id.ToString();

            foreach (var child in children)
            {
                if (child?.Id == null) continue;
                var childKey = child.Id.ToString();
                if (childKey == parentKey) continue;

                // Remove any existing parent link for this child
                var existing = _jobLinks.Where(l => l.ChildId?.ToString() == childKey).ToList();
                foreach (var oldLink in existing)
                {
                    _profile.Base.Remove(JobLinksCollectionString, oldLink);
                    _jobLinks.Remove(oldLink);
                }

                // If child had its own children, re-parent them to rootParent
                var grandchildren = _jobLinks.Where(l => l.ParentId?.ToString() == childKey).ToList();
                foreach (var gc in grandchildren)
                {
                    _profile.Base.Remove(JobLinksCollectionString, gc);
                    _jobLinks.Remove(gc);

                    var newGcLink = new JobLink { ParentId = rootParent.Id, ChildId = gc.ChildId };
                    if (_profile.Base.Add(JobLinksCollectionString, newGcLink))
                    {
                        _jobLinks.Add(newGcLink);
                        var gcKey = gc.ChildId?.ToString();
                        if (!string.IsNullOrEmpty(gcKey))
                            _parentByChildId[gcKey] = parentKey;
                    }
                }

                var link = new JobLink { ParentId = rootParent.Id, ChildId = child.Id };
                if (_profile.Base.Add(JobLinksCollectionString, link))
                {
                    _jobLinks.Add(link);
                    _parentByChildId[childKey] = parentKey;
                }
            }

            OnJobsAdd(this, _jobList);
        }

        public void UnlinkFromParent(IJob child)
        {
            if (child?.Id == null) return;
            var childKey = child.Id.ToString();
            var toRemove = _jobLinks.Where(l => l.ChildId?.ToString() == childKey).ToList();
            if (toRemove.Count == 0) return;

            foreach (var link in toRemove)
            {
                _profile.Base.Remove(JobLinksCollectionString, link);
                _jobLinks.Remove(link);
            }
            _parentByChildId.Remove(childKey);

            OnJobsAdd(this, _jobList);
        }

        public void CreateSubJob(IJob parent)
        {
            if (parent == null) return;
            var rootParent = GetParentJob(parent) ?? parent;

            var job = Factory.CreateJob(_profile);
            job.Number = rootParent.Number;
            job.Customer = rootParent.Customer;
            job.CategoryId = rootParent.CategoryId;

            var jobParameters = new JobParameters(job);
            using (var faw = new FormAddWork2(_profile, jobParameters, true))
            {
                faw.StartPosition = FormStartPosition.CenterParent;
                if (faw.ShowDialog() == DialogResult.OK)
                {
                    _profile.Plugins.AfterJobChange(jobParameters);
                    jobParameters.ApplyToJob();
                    if (_profile.Jobs.AddJob(job))
                    {
                        LinkJobsToParent(rootParent, new[] { job });
                    }
                }
                else
                {
                    _profile.Plugins.RemoveProcessesByJobId(job.Id);
                }
            }
        }
    }
}
