using ExtensionMethods;
using JobSpace.Profiles;
using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace JobSpace.Static.Pdf.Imposition.Services
{
    public class ImposSaveLoadService
    {

        public MarksService Marks { get; set; }
        public string RootPath { get;private set; }
        public string SheetPath { get; private set; }
        public string MarksPath { get; private set; }
        public string SheetTemplatesPath { get; private set; }
        public string PrintSheetsPath { get; private set; }
        public string AutoImposPath { get; private set; }
        public string TemplatePlatesPath { get; private set; }
        Profile _profile;

        public ImposSaveLoadService( Profile profile)
        {
            _profile = profile;
            
            RootPath = Path.Combine(System.AppContext.BaseDirectory,profile.ProfilePath, "Impos");
            SheetPath = Path.Combine(RootPath, "Sheets");
            MarksPath = Path.Combine(RootPath, "Marks");
            SheetTemplatesPath = Path.Combine(RootPath, "SheetTemplates");
            PrintSheetsPath = Path.Combine(RootPath, "PrintSheets");
            AutoImposPath = Path.Combine(RootPath, "AutoImpos");
            TemplatePlatesPath = Path.Combine(RootPath, "TemplatePlates");

            if (!Directory.Exists(RootPath)) Directory.CreateDirectory(RootPath);
            if (!Directory.Exists(SheetPath)) Directory.CreateDirectory(SheetPath);
            if (!Directory.Exists(MarksPath)) Directory.CreateDirectory(MarksPath);
            if (!Directory.Exists(SheetTemplatesPath)) Directory.CreateDirectory(SheetTemplatesPath);
            if (!Directory.Exists(PrintSheetsPath)) Directory.CreateDirectory(PrintSheetsPath);
            if (!Directory.Exists(AutoImposPath)) Directory.CreateDirectory(AutoImposPath);
            if (!Directory.Exists(TemplatePlatesPath)) Directory.CreateDirectory(TemplatePlatesPath);

            Marks = new MarksService(profile);
        }

        public string GetMarksPath()
        {
            return MarksPath;
        }

        public void SaveSheet(TemplateSheet sheet)
        {
            string sheetStr = JsonSerializer.Serialize(sheet, ColorControlBar.SerializerOptions);
            string fileName = sheet.Description.Transliteration();
            string filePath = Path.Combine(SheetPath, fileName + ".json");
            File.WriteAllText(filePath, sheetStr);
        }

        public List<TemplateSheet> LoadSheets()
        {
            var files = Directory.GetFiles(SheetPath, "*.json");

            if (files.Length == 0) return new List<TemplateSheet>();

            var sheets = new List<TemplateSheet>();

            foreach (var file in files)
            {
                var sheetstr = File.ReadAllText(file);
                var sheet = JsonSerializer.Deserialize<TemplateSheet>(sheetstr, ColorControlBar.SerializerOptions);
                sheets.Add(sheet);
            }
            return sheets;
        }

        public bool DeleteSheet(TemplateSheet sheet)
        {
            string fileName = sheet.Description.Transliteration();
            string filePath = Path.Combine(SheetPath, fileName + ".json");
            try
            {
                File.Delete(filePath);
                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        public void SaveResourceMarks(List<MarksContainer> marks)
        {
            string filePath = Path.Combine(MarksPath, "resource_marks.json");
            string marksStr = JsonSerializer.Serialize(marks, ColorControlBar.SerializerOptions);
            File.WriteAllText(filePath, marksStr);
        }

        public  List<MarksContainer> LoadResourceMarks()
        {
            string filePath = Path.Combine(MarksPath, "resource_marks.json");
            if (!File.Exists(filePath)) return new List<MarksContainer>();

            string marksStr = File.ReadAllText(filePath);

            var marks = JsonSerializer.Deserialize<List<MarksContainer>>(marksStr, ColorControlBar.SerializerOptions);

            if (marks == null) return new List<MarksContainer>();

            // перевірити шляхи до ресурсів і виправити їх, якщо вони не існують
            CheckAndFixResourcePaths(marks);

            return marks;
        }

        void CheckAndFixResourcePaths(List<MarksContainer> marksContainer)
        {
            foreach (var container in marksContainer)
            {

                foreach (var mark in container.Pdf)
                {
                    if (!string.IsNullOrEmpty(mark.File.FileName) && !File.Exists(mark.File.FileName))
                    {
                        // Спробувати знайти ресурс у відомих директоріях
                        string newPath = FindResourceInKnownDirectories(mark.File.FileName);
                        if (!string.IsNullOrEmpty(newPath))
                        {
                            mark.File.FileName = newPath;
                        }
                        else
                        {
                            // Якщо ресурс не знайдено, можна видалити його або позначити як відсутній
                            mark.File.FileName = null; // або видалити марку з контейнера
                        }
                    }
                }

                // Рекурсивно перевіряти дочірні контейнери
                if (container.Containers != null && container.Containers.Count > 0)
                {
                    CheckAndFixResourcePaths(container.Containers);
                }
            }
        }

        private string? FindResourceInKnownDirectories(string fileName)
        {
            var markName = Path.GetFileName(fileName);

            if (string.IsNullOrEmpty(markName)) return null;

            // будемо шукати markName в папці MarksPath
            var marksDir = MarksPath;
            var file = Directory.GetFiles(marksDir, markName, SearchOption.AllDirectories).FirstOrDefault();

            return file; // повертаємо перший знайдений файл або null, якщо не знайдено
        }

        public void SaveSheetTemplate(TemplateSheet sheet)
        {
            using (var form = new SaveFileDialog())
            {
                string fileName = $"{sheet.Description.Transliteration()}_{sheet.MasterPage.W.ToString("N1")}x{sheet.MasterPage.H.ToString("N1")}.json";

                form.InitialDirectory = SheetTemplatesPath;
                form.FileName = fileName;
                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    string str = JsonSerializer.Serialize(sheet, ColorControlBar.SerializerOptions);
                    File.WriteAllText(form.FileName, str);
                }
            }
        }

        public void SaveSheetTemplates(List<TemplateSheet> sheets)
        {
            using (var form = new SaveFileDialog())
            {
                if (sheets.Count == 1)
                {
                    string fileName = $"{sheets[0].Description.Transliteration()}_{sheets[0].MasterPage.W.ToString("N1")}x{sheets[0].MasterPage.H.ToString("N1")}.json";
                    form.FileName = fileName;
                }
                else
                {
                    form.FileName = "sheets.json";
                }


                form.InitialDirectory = SheetTemplatesPath;
                form.Filter = "Json files (*.json)|*.json";
                form.AddExtension = true;
                form.DefaultExt = "json";
                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    string str = JsonSerializer.Serialize(sheets, ColorControlBar.SerializerOptions);
                    File.WriteAllText(form.FileName, str);
                }
            }
        }


        public List<TemplateSheet> LoadSheetTemplates()
        {

            List<TemplateSheet> sheets = new List<TemplateSheet>();

            using (var form = new OpenFileDialog())
            {
                form.InitialDirectory = SheetTemplatesPath;
                form.RestoreDirectory = true;
                form.CheckFileExists = true;
                form.Filter = "Json files (*.json)|*.json";
                form.Multiselect = true;
                form.FileName = SheetTemplatesPath + "\\";

                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    foreach (var fileName in form.FileNames)
                    {
                        string str = File.ReadAllText(fileName);
                        List<TemplateSheet> sheet = JsonSerializer.Deserialize<List<TemplateSheet>>(str, ColorControlBar.SerializerOptions);
                        sheets.AddRange(sheet);
                    }
                }
            }

            return sheets;
        }

        public void SavePrintSheets(List<PrintSheet> sheets)
        {
            using (var form = new SaveFileDialog())
            {
                form.InitialDirectory = PrintSheetsPath;
                form.Filter = "Json files (*.json)|*.json";
                form.AddExtension = true;
                form.DefaultExt = "json";


                form.FileName = Path.Combine(PrintSheetsPath,$"{sheets.Count}_{sheets[0].W}x{sheets[0].H}_{sheets[0].SheetPlaceType}.json");
                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    string str = JsonSerializer.Serialize(sheets);
                    File.WriteAllText(form.FileName, str);
                }
            }
        }

        public  void SavePrintSheets(List<PrintSheet> sheets, string fileName)
        {
            string str = JsonSerializer.Serialize(sheets, ColorControlBar.SerializerOptions);
            File.WriteAllText(fileName, str);
        }


        public  List<PrintSheet> LoadPrintSheets()
        {
            using (var form = new OpenFileDialog())
            {
                form.InitialDirectory = PrintSheetsPath;
                form.CheckFileExists = true;
                if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    return LoadPrintSheets(form.FileName,false);
                }
            }
            return new List<PrintSheet>();
        }

        public  List<PrintSheet> LoadPrintSheets(string fileName, bool checkFileExists = true)
        {
            if (checkFileExists && !File.Exists(fileName))
                return new List<PrintSheet>();

            try
            {
                var json = File.ReadAllText(fileName);
                return JsonSerializer.Deserialize<List<PrintSheet>>(json, ColorControlBar.SerializerOptions) ?? new List<PrintSheet>();
            }
            catch
            {
                return new List<PrintSheet>();
            }
        }

        public  List<TemplatePlate> LoadTemplatePates()
        {
            var fileName = Path.Combine(TemplatePlatesPath, "template_plates.json");
            if (!File.Exists(fileName)) return new List<TemplatePlate>();

            string str = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<List<TemplatePlate>>(str);
        }

        public  void SaveTemplatePlates(List<TemplatePlate> plates)
        {
            var fileName = Path.Combine(TemplatePlatesPath, "template_plates.json");
            string str = JsonSerializer.Serialize(plates);
            File.WriteAllText(fileName, str);
        }

        public  List<string> LoadCustomsPath()
        {
            var path = Path.Combine(RootPath, "customsOutputFolders.json");
            if (!File.Exists(path)) return new List<string>();

            string src = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<string>>(src);
        }

        public  void SaveCustomsPath(List<string> paths)
        {
            var path = Path.Combine(RootPath, "customsOutputFolders.json");
            string str = JsonSerializer.Serialize(paths);
            File.WriteAllText(path, str);
        }

        public  List<TemplateSheet> LoadQuickAccessTemplateSheets()
        {
            var path = Path.Combine(RootPath,"quickAccessSheets.json");
            if (!File.Exists(path)) return new List<TemplateSheet>();

            string src = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<TemplateSheet>>(src, ColorControlBar.SerializerOptions);
        }

        public  void SaveQuickAccessTemplateSheets(List<TemplateSheet> quickAccess)
        {
            var path = Path.Combine(RootPath, "quickAccessSheets.json");
            string str = JsonSerializer.Serialize(quickAccess, ColorControlBar.SerializerOptions);
            File.WriteAllText(path, str);
        }

        public  void SaveExportParameters(ExportParameters exportParameters)
        {
            var path = Path.Combine(RootPath, "exportParameters.json");
            string str = JsonSerializer.Serialize(exportParameters);
            File.WriteAllText(path, str);
        }

        public  ExportParameters LoadExportParameters()
        {
            var path = Path.Combine(RootPath, "exportParameters.json");
            if (!File.Exists(path)) return new ExportParameters();
            string src = File.ReadAllText(path);
            return JsonSerializer.Deserialize<ExportParameters>(src);
        }
    }
}
