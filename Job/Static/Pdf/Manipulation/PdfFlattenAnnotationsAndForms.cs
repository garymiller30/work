using Ghostscript.NET.Processor;
using Interfaces.FileBrowser;
using Interfaces.Licensing;
using Interfaces.Plugins;
using Logger;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace JobSpace.Static.Pdf.Manipulation
{
    [PdfTool("Маніпуляції з файлом", "зведення (flattening) анотацій та полів форм", Description = "Зведення (flattening) анотацій та полів форм у PDF за допомогою Ghostscript", Order = 5, IsBackgroundTask = true)]
    [RequiresFeature(LicenseFeature.ExportPdf)]
    public sealed class PdfFlattenAnnotationsAndForms : IPdfTool
    {
        public bool Configure(PdfJobContext context)
        {
            if (context.InputFiles.Any(IsPdfFile))
            {
                return true;
            }

            MessageBox.Show(
                "Виберіть хоча б один PDF файл.",
                "Зведення (flattening) анотацій та полів форм",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return false;
        }

        public void Execute(PdfJobContext context)
        {
            foreach (var file in context.InputFiles.Where(IsPdfFile))
            {
                try
                {
                    Flatten(file.FullName);
                }
                catch (Exception ex)
                {
                    Log.Error(this, nameof(PdfFlattenAnnotationsAndForms), $"Не вдалося виконати зведення для \"{file.FullName}\": {ex.Message}");
                }
            }
        }

        public string Flatten(string filePath)
        {
            string outputPath = GetOutputPath(filePath);

            using (var processor = new GhostscriptProcessor())
            {
                string[] switches =
                {
                    "-empty",
                    "-sDEVICE=pdfwrite",
                    "-dBATCH",
                    "-dNOPAUSE",
                    "-dNOPROMPT",
                    "-dSAFER",
                    "-dPDFSETTINGS=/prepress",
                    "-dColorConversionStrategy=/LeaveColorUnchanged",
                    "-dAutoRotatePages=/None",
                    $"-sOutputFile={outputPath}",
                    "-f",
                    filePath
                };

                processor.Process(switches);
            }

            return outputPath;
        }

        private static bool IsPdfFile(Interfaces.IFileSystemInfoExt file)
        {
            return file?.FileInfo != null &&
                   !file.IsDir &&
                   string.Equals(file.FileInfo.Extension, ".pdf", StringComparison.InvariantCultureIgnoreCase);
        }

        private static string GetOutputPath(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath) ?? string.Empty;
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string extension = Path.GetExtension(filePath);
            string baseName = $"{fileName}_ff";

            string outputPath = Path.Combine(directory, $"{baseName}{extension}");
            int index = 1;

            while (File.Exists(outputPath))
            {
                outputPath = Path.Combine(directory, $"{baseName}_{index}{extension}");
                index++;
            }

            return outputPath;
        }
    }
}
