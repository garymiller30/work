using BrightIdeasSoftware;
using ExtensionMethods;
using Interfaces;
using Interfaces.MQ;
using Interfaces.Profile;
using JobSpace.Ext;
using JobSpace.Menus;
using JobSpace.Models;
using JobSpace.Profiles;
using JobSpace.Static;
using JobSpace.UserForms;
using Logger;
using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static JobSpace.Static.NaturalSorting;

namespace JobSpace.UC
{
    public sealed partial class UcJobList : UserControl, IUcJobList
    {
        private readonly IUserProfile _profile;
        private readonly RichTextBox _richTextBox = new RichTextBox();
        private ToolStripMenuItem _addSubJobMenuItem;
        private ToolStripMenuItem _linkToParentMenuItem;
        private ToolStripMenuItem _unlinkFromParentMenuItem;

        public EventHandler<int> OnChangeCountJobs { get; set; } = delegate { };

        public UcJobList()
        {
            InitializeComponent();
            var rbd = new RowBorderDecoration
            {
                BorderPen = new Pen(System.Drawing.Color.FromArgb(255, System.Drawing.Color.DarkBlue), 1),
                BoundsPadding = new Size(0, -1),
                CornerRounding = 3.0F,
            };

            objectListView_NewWorks.SelectedRowDecoration = rbd;
        }
        public UcJobList(IUserProfile userProfile) : this()
        {
            _profile = userProfile;
            objectListView_NewWorks.Font = _profile.Settings.GetJobListSettings().UserFont;
            InitOlvColumns();
            RestoreOLVState();
            InitObjectListviewImageList();

            objectListView_NewWorks.CanExpandGetter = x => x is IJob job && _profile.Jobs.HasChildJobs(job);
            objectListView_NewWorks.ChildrenGetter = x => x is IJob job ? _profile.Jobs.GetChildJobs(job) : Enumerable.Empty<IJob>();

            olvColumn_Status.ImageGetter += ImageGetter;

            InitSubJobMenuItems();

            if (_profile.MenuManagers == null || _profile.MenuManagers.IsInitialized == false)
            {
                _profile.Events.Jobs.OnToolsMenuInitialized += (s, e) =>
                {
                    InitMenus();
                };
            }
            else
            {
                InitMenus();
            }
        }

        private void InitMenus()
        {
            InitMainToolStrip();
            AddingExtendedSettings();
        }

        private void ObjectListView_NewWorks_DoubleClick(object sender, EventArgs e)
        {
            EditJob2();
        }

        private void ObjectListView_NewWorks_Click(object sender, EventArgs e)
        {
            _profile.Jobs.SetCurrentJob(objectListView_NewWorks.SelectedObject as IJob);
        }

        private void EditJob2()
        {
            if (objectListView_NewWorks.SelectedObject is IJob j)
            {
                _profile.Jobs.LockJob(j);

                _profile.Plugins.BeforeJobChange(j);

                var jobParameters = new JobParameters(j);
                using (var faw = new FormAddWork2(_profile, jobParameters, false))
                {
                    var oldPath = _profile.Jobs.GetFullPathToWorkFolder(j);

                    if (faw.ShowDialog() == DialogResult.OK)
                    {
                        _profile.Plugins.AfterJobChange(jobParameters);
                        if (_profile.Jobs.RenameJobDirectory(oldPath, jobParameters))
                        {
                            jobParameters.ApplyToJob();
                            _profile.Jobs.UpdateJob(j);
                            objectListView_NewWorks.RefreshObject(j);

                            var newPath = _profile.Jobs.GetFullPathToWorkFolder(j);
                            _profile.FileBrowser.Browsers[0].SetRootFolder(newPath);
                            _profile.Plugins.MqController.PublishChanges(MessageEnum.JobChanged, j.Id);
                        }
                    }
                    _profile.Jobs.UnlockJob(j);

                }
            }
        }

        private void objectListView_NewWorks_ModelCanDrop(object sender, ModelDropEventArgs e)
        {
            e.Effect = ModifierKeys == Keys.Control ? DragDropEffects.Move : DragDropEffects.Copy;
        }


        private void ObjectListView_NewWorks_CanDrop(object sender, OlvDropEventArgs e)
        {
            e.Effect = ModifierKeys == Keys.Control ? DragDropEffects.Move : DragDropEffects.Copy;
        }

        private void ObjectListView_NewWorks_CellEditFinishing(object sender, CellEditEventArgs e)
        {
            if (e.Column == olvColumn_OrderNumber)
            {
                var str = e.NewValue.ToString();
                if (!string.IsNullOrEmpty(str))
                {
                    var job = e.RowObject as IJob;
                    _profile.Jobs.ChangeJobNumber(job, str);
                }
                e.Cancel = true;
            }
        }

        private void RestoreOLVState()
        {
            if (_profile.Settings.OLVState != null)
            {
                try
                {
                    var state = Convert.FromBase64String(_profile.Settings.OLVState);
                    objectListView_NewWorks.RestoreState(state);
                }
                catch (Exception ex)
                {
                    Log.Error(_profile, "RestoreOLVState", ex.Message);
                }
            }

            if (!objectListView_NewWorks.CanShowGroups)
            {
                objectListView_NewWorks.ShowGroups = false;
            }
        }

        private void ToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            var menuSendTo = (MenuSendTo)((ToolStripItem)sender).Tag;

            if (objectListView_NewWorks.SelectedObjects.Count == 0 || string.IsNullOrEmpty(menuSendTo.CommandLine))
            {
                Process.Start(menuSendTo.Path);
            }

            var jobs = objectListView_NewWorks.SelectedObjects.Cast<IJob>().ToArray();

            foreach (var job in jobs)
            {
                if (menuSendTo.CommandLine.Contains("{1}")) //folder
                {
                    ProcessFolder(job, menuSendTo);
                }
            }
            return;
        }

        private void ProcessFolder(IJob job, MenuSendTo menuSendTo)
        {
            if (_profile.ScriptEngine.IsScriptFile(menuSendTo.Path))
            {
                var scriptParam = _profile.ScriptEngine.JobList.PrepareScriptToStart(job, menuSendTo);
                _profile.ScriptEngine.JobList.RunScript(scriptParam);
            }
            else
            {
                var pii = new ProcessStartInfo
                {
                    WorkingDirectory = Path.GetDirectoryName(menuSendTo.Path),
                    FileName = menuSendTo.Path,
                    Arguments = _profile.ScriptEngine.JobList.PrepareCommandlineArguments(job, menuSendTo),
                };

                var p = Process.Start(pii);
                if (menuSendTo.EventOnFinish)
                {
                    p?.WaitForExit();
                }
            }
        }

        private void InitMainToolStrip()
        {
            toolStripWorks.Items.Clear();
            toolStripMainScriptPanel.Items.Clear();

            var menus = _profile.MenuManagers.Utils.GetToolStripButtons(0, ToolsStripMenuItem_Click, true);

            foreach (var menu in menus)
            {
                if (menu is ToolStripButton || menu is ToolStripSplitButton)
                {
                    if (menu.Tag is MenuSendTo menuSendTo)
                    {
                        if (menuSendTo.UsedInMainWindow && menuSendTo.Enable)
                        {
                            if (_profile.ScriptEngine.IsScriptFile(menuSendTo.Path))
                            {
                                toolStripMainScriptPanel.Items.Add(menu);
                            }
                            else
                            {
                                toolStripWorks.Items.Add(menu);
                            }
                        }
                    }
                }
            }

            toolStripWorks.Visible = toolStripWorks.Items.Count > 0;
            toolStripMainScriptPanel.Visible = toolStripMainScriptPanel.Items.Count > 0;
        }


        private void InitOlvColumns()
        {
            // без цього не малює прогрес бар
            objectListView_NewWorks.OwnerDraw = true;

            olvColumn_Date.AspectGetter = x => x is IJob job && !_profile.Jobs.IsChildJob(job) ? (object)job.Date.ToLocalTime() : null;
            olvColumn_Customer.AspectGetter = x => x is IJob job && !_profile.Jobs.IsChildJob(job) ? job.Customer : null;
            olvColumnCategories.AspectGetter += r => _profile.Categories.GetCategoryById(((IJob)r).CategoryId)?.Name;
            olvColumnNote.AspectGetter += AspectGetterNote;


            olvColumn_Status.AspectGetter = r => _profile.StatusManager.GetJobStatusDescriptionByCode(((IJob)r).StatusCode);
            olvColumn_Status.GroupKeyGetter = delegate (object r) { return ((IJob)r).StatusCode; };
            olvColumn_Status.GroupKeyToTitleConverter = delegate (object r) { return _profile.StatusManager.GetJobStatusDescriptionByCode((int)r).ToString(); };

            olvColumn_Date.GroupKeyGetter += r => ((IJob)r).Date.ToString("yyyy-MM-dd");
            olvColumn_Date.GroupKeyToTitleConverter += key => key.ToString();

            olvColumn_Customer.GroupKeyGetter = r => ((Job)r).Customer;
            olvColumn_Customer.GroupKeyToTitleConverter = r => r.ToString();

            olvColumnCategories.GroupKeyGetter = r => _profile.Categories.GetCategoryById(((IJob)r).CategoryId)?.Name ?? "";
            olvColumnCategories.GroupKeyToTitleConverter = r => r.ToString();

            objectListView_NewWorks.SecondarySortColumn = olvColumn_Date;
            objectListView_NewWorks.BeforeSorting += (s, e) =>
            {
                objectListView_NewWorks.SecondarySortColumn = olvColumn_Date;
                objectListView_NewWorks.SecondarySortOrder = SortOrder.Descending;
            };

            objectListView_NewWorks.RebuildColumns();
        }
        private object AspectGetterNote(object job)
        {
            var note = ((IJob)job).Note;

            if (!string.IsNullOrEmpty(note) && note.TrimStart().StartsWith(@"{\rtf1", StringComparison.Ordinal))
            {
                _richTextBox.Rtf = note;
                return _richTextBox.Text;
            }
            return note;
        }


        private void InitObjectListviewImageList()
        {
            objectListView_NewWorks.SmallImageList = _profile.StatusManager.GetImageList();
        }
        private object ImageGetter(object job)
        {
            int i = _profile.StatusManager.GetIndexImageByStatusCode(((IJob)job).StatusCode);
            return i;
        }

        void _onChangeCountJobs()
        {
            OnChangeCountJobs(this, objectListView_NewWorks.Items.Count);
        }


        #region JobEvents
        public void CreateEvents()
        {
            _profile.Events.Jobs.OnJobAdd += JobEventsOnJobAdd;
            _profile.Events.Jobs.OnJobsAdd += JobEventsOnJobsAdd;
            _profile.Events.Jobs.OnJobBeginEdit += JobEventsOnJobBeginEdit;
            _profile.Events.Jobs.OnJobChange += JobEventsOnJobChange;
            _profile.Events.Jobs.OnJobFinishEdit += JobEventsOnJobFinishEdit;
            _profile.Events.Jobs.OnJobDelete += JobEventsOnJobDelete;

            _profile.Events.Jobs.Init(_profile);
        }
        private void JobEventsOnJobAdd(object sender, IJob job)
        {
            this.InvokeIfNeeded(() =>
            {
                if (_profile.Jobs.IsChildJob(job))
                {
                    var parent = _profile.Jobs.GetParentJob(job);
                    if (parent != null)
                    {
                        objectListView_NewWorks.RefreshObject(parent);
                        objectListView_NewWorks.Expand(parent);
                    }
                }
                else
                {
                    objectListView_NewWorks.AddObject(job);
                }
                _onChangeCountJobs();
            });
        }
        private void JobEventsOnJobsAdd(object sender, ICollection jobs)
        {
            this.InvokeIfNeeded(() =>
            {
                var rootJobs = jobs.Cast<IJob>().Where(j => !_profile.Jobs.IsChildJob(j)).ToList();
                objectListView_NewWorks.SetObjects(rootJobs);
                _onChangeCountJobs();
            });
        }
        private void JobEventsOnJobBeginEdit(object sender, IJob job)
        {
            this.InvokeIfNeeded(() => objectListView_NewWorks.DisableObject(job));
        }
        private void JobEventsOnJobChange(object sender, IJob job)
        {
            this.InvokeIfNeeded(() =>
            {
                var j = _profile.Jobs.GetJobs().FirstOrDefault(x => x.Id.Equals(job.Id))
                    ?? objectListView_NewWorks.Objects?.Cast<IJob>().FirstOrDefault(x => x.Id.Equals(job.Id));
                if (j != null)
                {
                    //якщо змінився шлях і робота зараз вибрана
                    var isChangeFolder = _profile.Jobs.GetFullPathToWorkFolder(j)
                        .Equals(_profile.Jobs.GetFullPathToWorkFolder(job)) &&
                                         Equals(objectListView_NewWorks.SelectedObject, j);
                    j.Update(job);
                    objectListView_NewWorks.RefreshObject(j);

                    if (isChangeFolder)
                    {
                        _profile.Jobs.SetCurrentJob(j);
                    }

                    if (!_profile.Jobs.IsChildJob(j))
                    {
                        ApplyViewFilter(j);
                    }
                }
                else
                {
                    if (_profile.StatusManager.IsVisible(job.StatusCode))
                    {
                        if (_profile.Jobs.IsChildJob(job))
                        {
                            var parent = _profile.Jobs.GetParentJob(job);
                            if (parent != null)
                            {
                                objectListView_NewWorks.RefreshObject(parent);
                                objectListView_NewWorks.Expand(parent);
                            }
                        }
                        else
                        {
                            objectListView_NewWorks.AddObject(job);
                        }
                    }
                }

                _onChangeCountJobs();
            });
        }
        private void JobEventsOnJobDelete(object sender, IJob job)
        {
            this.InvokeIfNeeded(() =>
            {
                if (_profile.Jobs.IsChildJob(job))
                {
                    var parent = _profile.Jobs.GetParentJob(job);
                    if (parent != null)
                    {
                        objectListView_NewWorks.RefreshObject(parent);
                    }
                }
                else
                {
                    objectListView_NewWorks.RemoveObject(job);
                }
                _onChangeCountJobs();
            });
        }

        private void JobEventsOnJobFinishEdit(object sender, IJob job)
        {
            this.InvokeIfNeeded(() =>
            {
                objectListView_NewWorks.EnableObject(job);
            });
        }

        #endregion

        public string GetSelectedJobPath()
        {
            if (objectListView_NewWorks.SelectedObject is IJob j)
            {
                return _profile.Jobs.GetFullPathToWorkFolder(j);
            }
            return null;
        }

        public void ChangeSelectedJobsStatus(IJobStatus status)
        {
            if (objectListView_NewWorks.SelectedObjects.Count > 0)
            {
                foreach (IJob job in objectListView_NewWorks.SelectedObjects)
                {
                    _profile.Plugins.BeforeJobChange(job);

                    job.StatusCode = status.Code;
                    _profile.Jobs.UpdateJob(job);

                    _profile.Plugins.AfterJobChange(job);
                    _profile.CustomersNotifyManager.Notify(job);
                    _profile.StatusManager.OnChangeStatusesParams.Run(job);

                    _profile.Plugins.MqController.PublishChanges(Interfaces.MQ.MessageEnum.JobChanged, job.Id);
                }
                objectListView_NewWorks.RefreshObjects(objectListView_NewWorks.SelectedObjects);
            }
        }

        public void CreateJobFromFile(string file)
        {
            if (objectListView_NewWorks.SelectedObject is IJob j)
            {
                Factory.CreateJobFromFile(_profile, j, file);
            }
        }

        public IJob ChangeSelectedJobDescription(string description)
        {
            if (objectListView_NewWorks.SelectedObject is IJob job)
            {
                if (_profile.Jobs.ChangeJobDescription(job, description))
                {
                    return job;
                }
            }
            return null;
        }
        public void Close() => SaveOLVState();
        public void Search(string text)
        {
            objectListView_NewWorks.ClearObjects();
            _profile.Jobs.ApplyViewListFilterText(text);
        }

        public void RepeatSelectedJob() => RepeatJob();

        #region [ApplyViewFilter]
        //public void ApplyViewFilter()
        //{
        //    objectListView_NewWorks.ClearObjects();
        //    Profile.Jobs?.ApplyStatusViewFilter();
        //    _onChangeCountJobs();
        //}

        public void ApplyViewFilter(DateTime date)
        {
            //objectListView_NewWorks.ClearObjects();
            _profile.Jobs.ApplyViewListFilterDate(date);
        }

        public void ApplyViewFilter(IJob job)
        {
            // Підзамовлення не фільтруються по статусу — вони завжди видимі
            // разом зі своїм батьківським замовленням
            if (_profile.Jobs.IsChildJob(job))
                return;

            var visibleStatuses = _profile.StatusManager.GetEnabledViewStatuses();
            if (!visibleStatuses.Contains(job.StatusCode))
            {
                objectListView_NewWorks.RemoveObject(job);
            }
        }
        #endregion

        public void ApplyJobListFilter(string filterText)
        {
            if (string.IsNullOrEmpty(filterText))
                objectListView_NewWorks.ModelFilter = null;
            else
            {
                objectListView_NewWorks.ModelFilter = TextMatchFilter.Regex(objectListView_NewWorks, filterText);
            }
        }

        private void InitSubJobMenuItems()
        {
            _addSubJobMenuItem = new ToolStripMenuItem("Додати підзамовлення");
            _addSubJobMenuItem.Click += (s, e) =>
            {
                if (objectListView_NewWorks.SelectedObject is IJob job)
                {
                    _profile.Jobs.CreateSubJob(job);
                }
            };

            _linkToParentMenuItem = new ToolStripMenuItem("Об'єднати під першим вибраним");
            _linkToParentMenuItem.Click += (s, e) =>
            {
                var selected = objectListView_NewWorks.SelectedObjects.Cast<IJob>().ToList();
                if (selected.Count > 1)
                {
                    var parent = selected[0];
                    _profile.Jobs.LinkJobsToParent(parent, selected.Skip(1));
                    objectListView_NewWorks.Expand(parent);
                }
            };

            _unlinkFromParentMenuItem = new ToolStripMenuItem("Відкріпити від базового замовлення");
            _unlinkFromParentMenuItem.Click += (s, e) =>
            {
                if (objectListView_NewWorks.SelectedObject is IJob job)
                {
                    _profile.Jobs.UnlinkFromParent(job);
                }
            };

            int insertIdx = contextMenuStrip_NewJob.Items.IndexOf(обєднатиВОднеЗамовленняToolStripMenuItem);
            if (insertIdx < 0) insertIdx = contextMenuStrip_NewJob.Items.Count;

            contextMenuStrip_NewJob.Items.Insert(insertIdx + 1, _addSubJobMenuItem);
            contextMenuStrip_NewJob.Items.Insert(insertIdx + 2, _linkToParentMenuItem);
            contextMenuStrip_NewJob.Items.Insert(insertIdx + 3, _unlinkFromParentMenuItem);
        }

        private void ContextMenuStrip_NewJob_Opening(object sender, CancelEventArgs e)
        {
            if (objectListView_NewWorks.SelectedObjects.Count > 1)
            {
                toolStripSeparator3.Visible = false;
                обєднатиВОднеЗамовленняToolStripMenuItem.Visible = true;
                _addSubJobMenuItem.Visible = false;
                _linkToParentMenuItem.Visible = true;
                _unlinkFromParentMenuItem.Visible = false;

                создатьSignaJobToolStripMenuItem.Visible = false;
                повторитьЗаказToolStripMenuItem.Visible = false;
                копироватьВБуферНомерЗаказаToolStripMenuItem.Visible = false;
                копироватьВБуферОписаниеЗаказаToolStripMenuItem.Visible = false;
                фільтрПоЗамовникуToolStripMenuItem.Visible = false;
            }
            else if (objectListView_NewWorks.SelectedObject != null)
            {
                var job = objectListView_NewWorks.SelectedObject as IJob;
                toolStripSeparator3.Visible = true;
                обєднатиВОднеЗамовленняToolStripMenuItem.Visible = false;
                _addSubJobMenuItem.Visible = true;
                _linkToParentMenuItem.Visible = false;
                _unlinkFromParentMenuItem.Visible = job != null && _profile.Jobs.IsChildJob(job);

                создатьSignaJobToolStripMenuItem.Visible = true;
                повторитьЗаказToolStripMenuItem.Visible = true;
                копироватьВБуферНомерЗаказаToolStripMenuItem.Visible = true;
                копироватьВБуферОписаниеЗаказаToolStripMenuItem.Visible = true;
                фільтрПоЗамовникуToolStripMenuItem.Visible = true;

                var signaFiles = job.GetSignaFileNames(_profile);
                if (signaFiles.Length == 0)
                {
                    создатьSignaJobToolStripMenuItem.Text = "створити файл Prinect Signa";
                    создатьSignaJobToolStripMenuItem.Tag = null;
                }
                else
                {
                    создатьSignaJobToolStripMenuItem.Text = signaFiles[0];
                    создатьSignaJobToolStripMenuItem.Tag = signaFiles[0];
                }

            }
            else
            {
                e.Cancel = true;
            }

        }

        private void AddingExtendedSettings()
        {
            var s = _profile.Settings as ProfileSettings;
            if (s.ExtendedSettings.CanDeleteJobs)
            {
                var toolstripItem = new ToolStripMenuItem("(A) Видалити роботу");
                toolstripItem.Click += ToolstripItem_Click;
                contextMenuStrip_NewJob.Items.Add(toolstripItem);
            }
        }

        private void ToolstripItem_Click(object sender, EventArgs e)
        {
            if (objectListView_NewWorks.SelectedObjects.Count > 0)
            {
                var yesButton = System.Windows.Forms.TaskDialogButton.Yes;
                var cancelButton = System.Windows.Forms.TaskDialogButton.Cancel;
                var page = new System.Windows.Forms.TaskDialogPage
                {
                    Caption = "Видалення робіт",
                    Text = "Видалити вибрані роботи?\nВидаляється тільки запис з бази данних, файли залишаються",
                    Icon = System.Windows.Forms.TaskDialogIcon.Warning,
                    Buttons = { yesButton, cancelButton },
                    DefaultButton = cancelButton,
                    AllowCancel = true
                };

                if (System.Windows.Forms.TaskDialog.ShowDialog(this, page, System.Windows.Forms.TaskDialogStartupLocation.CenterOwner) == yesButton)
                {
                    var jobs = objectListView_NewWorks.SelectedObjects.Cast<IJob>().ToArray();
                    var affectedParents = jobs
                        .Select(j => _profile.Jobs.GetParentJob(j))
                        .Where(p => p != null && !jobs.Contains(p))
                        .Distinct()
                        .ToList();
                    var rootJobs = jobs.Where(j => !_profile.Jobs.IsChildJob(j)).ToArray();

                    foreach (var job in jobs)
                    {
                        _profile.Jobs.DeleteJob(job);
                    }
                    if (rootJobs.Length > 0)
                    {
                        objectListView_NewWorks.RemoveObjects(rootJobs);
                    }
                    foreach (var parent in affectedParents)
                    {
                        objectListView_NewWorks.RefreshObject(parent);
                    }
                }
            }
        }

        private void SaveOLVState()
        {
            var state = objectListView_NewWorks.SaveState();
            _profile.Settings.OLVState = Convert.ToBase64String(state);
            ProfilesController.Save(_profile);
        }

        private void СоздатьSignaJobToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (objectListView_NewWorks.SelectedObject is IJob j)
            {
                _profile.Jobs.CreateOrOpenSignaJob(_profile.Settings.GetJobSettings().SignaJobsPath, j);
            }
        }

        private void ПовторитьЗаказToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RepeatJob();
        }

        private void RepeatJob()
        {
            if (objectListView_NewWorks.SelectedObject != null)
            {
                _profile.Jobs.Dublicate((IJob)objectListView_NewWorks.SelectedObject);
            }
        }


        private void КопироватьВБуферНомерЗаказаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objectListView_NewWorks.SelectedObject is IJob o)
            {
                try
                {
                    Clipboard.SetText(o.Number);
                }
                catch (Exception ee)
                {
                    Log.Error(_profile, "Clipboard", ee.Message);
                }
            }
        }

        private void КопіюватиВБуферОписЗамовленняToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objectListView_NewWorks.SelectedObject is IJob o)
            {
                try
                {
                    if (Control.ModifierKeys == Keys.Shift)
                    {
                        Clipboard.SetText(o.Description);
                    }
                    else
                    {
                        Clipboard.SetText(o.Description.Transliteration());
                    }

                }
                catch (Exception ee)
                {
                    Log.Error(_profile, "Clipboard", ee.Message);
                }

            }
        }

        private void ObjectListView_NewWorks_Dropped(object sender, OlvDropEventArgs e)
        {
            if (!(e.DropTargetItem.RowObject is IJob job)) return;

            if (e.DataObject is OLVDataObject olvobj)
            {
                var downloadParam = _profile.Ftp.FtpExplorer.GetDownloadFileParam(olvobj.ModelObjects);
                if (downloadParam != null)
                {
                    //todo: подумати над реалізацією закачки файлів з ftp через drag`n`drop
                    //StartDownloadFilesFromFtp(job, downloadParam);
                }
            }
            else if (((IDataObject)e.DataObject).GetDataPresent(DataFormats.FileDrop))
            {
                FileManager.CopyFiles((string[])((IDataObject)e.DataObject).GetData(DataFormats.FileDrop),
                    _profile.Jobs.GetFullPathToWorkFolder(job));
            }
            else if (((IDataObject)e.DataObject).GetDataPresent(DataFormats.StringFormat))
            {
                var link = ((IDataObject)e.DataObject).GetData(typeof(string));

                if (link != null)
                {
                    if (link.ToString().StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        DownloadFromHttpLinkAsync(job, link.ToString());
                    }
                }
            }
        }

        public void UnlockJob(IJob job) => objectListView_NewWorks.EnableObject(job);
        public void LockJob(IJob job) => objectListView_NewWorks.DisableObject(job);

        private async void DownloadFromHttpLinkAsync(IJob job, string link)
        {
            LockJob(job);
            try
            {
                await Task.Run(() => _profile.Jobs.DownloadFromHttp(link, job)).ConfigureAwait(false);
            }
            catch (Exception)
            {
            }
            finally
            {
                UnlockJob(job);
            }
        }

        private void ОбєднатиВОднеЗамовленняToolStripMenuItem_Click(object sender, EventArgs e) =>
            _profile.Jobs.CombineOrdersInOne(objectListView_NewWorks.SelectedObjects);


        private void objectListView_NewWorks_FormatRow(object sender, FormatRowEventArgs e)
        {
            e.Item.ForeColor = ThemeController.Fore;
            e.Item.BackColor = ThemeController.Back;
            //TODO: подумати над тим, щоб зробити плагін для форматування рядків у списку робіт з урахуванням групування робіт. Поки що плагін не підтримує групування, тому викликаємо його тільки для рядків без підзамовлень.
            _profile.Plugins?.JobListFormatRow(e.Item);

            if (e.Model is IJob job && _profile.Jobs.HasChildJobs(job))
            {
                e.Item.ForeColor = ThemeController.OrderListGroupJob;
            }
        }


        private void копіюватиЗамавникаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objectListView_NewWorks.SelectedObject is IJob o)
            {
                try
                {
                    if (Control.ModifierKeys == Keys.Shift)
                    {
                        Clipboard.SetText(o.Customer);
                    }
                    else
                    {
                        Clipboard.SetText(o.Customer.Transliteration());
                    }
                }
                catch (Exception ee)
                {
                    Log.Error(_profile, "Clipboard", ee.Message);
                }
            }
        }

        private void копіюватиКатегоріюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objectListView_NewWorks.SelectedObject is IJob o)
            {
                var category = _profile.Categories.GetCategoryNameById(o.CategoryId);
                try
                {
                    if (Control.ModifierKeys == Keys.Shift)
                    {
                        Clipboard.SetText(category);
                    }
                    else
                    {
                        Clipboard.SetText(category.Transliteration());
                    }
                }
                catch (Exception ee)
                {
                    Log.Error(_profile, "Clipboard", ee.Message);
                }
            }
        }

        public void SelectJob(IJob job)
        {
            if (objectListView_NewWorks.SelectedObject is IJob selJob)
            {
                if (selJob.Id.Equals(job.Id))
                {
                    return;
                }
            }
            objectListView_NewWorks.DeselectAll();
            objectListView_NewWorks.SelectObject(job);
            _profile.Jobs.SetCurrentJob(job);
        }

        public void ApplyViewListFilterCustomer(string text)
        {
            _profile.Jobs.ApplyViewListFilterCustomer(text);
        }

        public void ApplyViewListFilterStatuses(int[] statuses)
        {
            _profile.Jobs.ApplyViewListFilterStatuses(statuses);
        }

        public void ApplyViewListFilterDate(DateTime date)
        {
            _profile.Jobs.ApplyViewListFilterDate(date);
        }

        public void ApplyViewListFilterText(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                objectListView_NewWorks.ModelFilter = null;
            }
            else
            {
                objectListView_NewWorks.ModelFilter = TextMatchFilter.Regex(objectListView_NewWorks, text);
            }
            
        }


        private void фільтрПоЗамовникуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (objectListView_NewWorks.SelectedObject is IJob o)
            {
                _profile.SearchManager.Search(o.Customer, "");
            }
        }

        public void ApplyJobListFontSettings()
        {
            objectListView_NewWorks.Font = _profile.Settings.GetJobListSettings().UserFont;
        }

        public void RefreshStatusPresentation()
        {
            InitObjectListviewImageList();
            objectListView_NewWorks.RefreshObjects(objectListView_NewWorks.Objects?.Cast<object>().ToArray() ?? Array.Empty<object>());
        }

        public IEnumerable GetJobList()
        {
            return objectListView_NewWorks.FilteredObjects;
        }

        private void копіюватиЗамовленняПідНовимНомеромToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(objectListView_NewWorks.SelectedObject is IJob job)
            {
                _profile.Jobs.DublicateWithNewNumber(job);
            }
        }
    }
}
