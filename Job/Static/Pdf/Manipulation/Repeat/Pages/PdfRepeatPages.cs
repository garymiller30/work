using Interfaces.FileBrowser;
using Interfaces.Plugins;
using JobSpace.Dlg;
using JobSpace.Static.Pdf.Common;
using PDFlib_dotnet;
using System;
using System.IO;
using System.Windows.Forms;

namespace JobSpace.Static.Pdf.Manipulation.Repeat.Pages
{
    [PdfTool("Маніпуляції з файлом", "Повторити сторінки (11-22-33)", Description = "повторити/дублювати сторінки документа вказану кількість разів", Icon = "duplicate_pages", Order = 5)]
    public sealed class PdfRepeatPages : IPdfTool
    {
        PdfRepeatPagesParams? _params;

        public bool Configure(PdfJobContext context)
        {
            using (var form = new FormInputCountPages())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    _params = form.Params;
                    return true;
                }
            }
            return false;
        }

        public void Execute(PdfJobContext context)
        {
            foreach (var file in context.InputFiles)
            {
                RepeatPages(file.FullName);
            }
        }

        public void RepeatPages(string filePath)
        {
            using PDFlib p = new PDFlib();

            try
            {
                p.set_option("errorpolicy=return");

                int indoc = p.open_pdi_document(filePath, "");

                if (indoc == -1)
                    throw new Exception("Error: " + p.get_errmsg());

                int page_count = (int)p.pcos_get_number(indoc, "length:pages");

                int count = _params.Count;

                if (_params.Mode == PdfRepeatPagesMode.RepeatFromFileName)
                {
                    var fileName = Path.GetFileNameWithoutExtension(filePath);
                    var parts = fileName.Split('#');
                    if (parts.Length > 1 && int.TryParse(parts[parts.Length - 1], out int parsedCount))
                    {
                        count = parsedCount;
                    }
                    else
                    {
                        MessageBox.Show($"Не вдалося визначити кількість повторів з імені файлу: {fileName}. Використовується значення за замовчуванням: {count}");
                    }
                }

                int outdoc_count = page_count * count;

                String outfile = Path.Combine(Path.GetDirectoryName(filePath), $"{Path.GetFileNameWithoutExtension(filePath)}_page_dup.pdf");// filePath + ".tmp";
                if (p.begin_document(outfile, "optimize=true") == -1)
                    throw new Exception("Error: " + p.get_errmsg());

                for (int i = 0; i < page_count; i++)
                {
                    int pagehdl = p.open_pdi_page(indoc, i + 1, "cloneboxes");
                    for (int j = 0; j < count; j++)
                    {
                        p.begin_page_ext(0, 0, "");
                        if (pagehdl == -1) throw new Exception("Error: " + p.get_errmsg());
                        p.fit_pdi_page(pagehdl, 0, 0, "cloneboxes");
                        p.end_page_ext("");
                    }
                    p.close_pdi_page(pagehdl);
                }

                p.end_document("");
                p.close_pdi_document(indoc);
            }
            catch (PDFlibException e)
            {
                PdfHelper.LogException(e, "PdfRepeatPages");
            }

        }
    }
}
