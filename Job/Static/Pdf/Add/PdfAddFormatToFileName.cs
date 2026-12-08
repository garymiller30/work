using Interfaces.FileBrowser;
using Interfaces.Plugins;
using JobSpace.Static.Pdf.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace JobSpace.Static.Pdf.Create
{
    [PdfTool("Додати","Додати формат до імені файлу",Icon = "add_page_size", Order =2,Description ="додати формат сторінки (ширину і висоту) до імені файлу")]
    public class PdfAddFormatToFileName : IPdfTool
    {
        public bool Configure(PdfJobContext context)
        {
            return true;
        }

        public void Execute(PdfJobContext context)
        {
            List<string> errors = new List<string>();

            foreach (var file in context.InputFiles)
            {
                var extension = Path.GetExtension(file.FileInfo.FullName).ToLower();

                decimal width = 0;
                decimal height = 0;

                if (file.Format.Width >0 || file.Format.Height > 0)
                {
                    width = file.Format.Width;
                    height = file.Format.Height;
                }
                else if (extension == ".pdf")
                {
                    var info = PdfHelper.GetPageInfo(file.FileInfo.FullName);
                    width = (decimal)info.Trimbox.wMM();
                    height = (decimal)info.Trimbox.hMM();
                }

                if (width <= 0 || height <= 0)
                {
                    errors.Add($"Не вдалося визначити розмір сторінки для файлу {file.Name}");
                    continue;
                }

                string newFileName = $"{Path.GetFileNameWithoutExtension(file.FileInfo.FullName)}_{width:F0}x{height:F0}{extension}";

                try
                {
                    File.Move(file.FileInfo.FullName, Path.Combine(Path.GetDirectoryName(file.FileInfo.FullName), newFileName));
                }
                catch (Exception ex)
                {
                    errors.Add($"Помилка при перейменуванні файлу {file.Name}: {ex.Message}");
                    continue;
                }
            }

            if (errors.Any())
            {
                string errorMessage = string.Join(Environment.NewLine, errors);
                MessageBox.Show($"Помилки при обробці файлів:{Environment.NewLine}{errorMessage}", "Помилки", MessageBoxButton.OK, MessageBoxImage.Error);
              
            }
        }
    }
}
