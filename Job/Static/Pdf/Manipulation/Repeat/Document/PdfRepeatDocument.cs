using Interfaces.FileBrowser;
using Interfaces.Plugins;
using JobSpace.Dlg;
using JobSpace.Static.Pdf.Common;
using JobSpace.Static.Pdf.Manipulation.Repeat.Pages;
using PDFlib_dotnet;
using System;
using System.IO;
using System.Windows.Forms;

namespace JobSpace.Static.Pdf.Manipulation.Repeat.Document
{
    [PdfTool("Маніпуляції з файлом", "Повторити документ (123-123-123)",Description ="повторити/дублювати документ вказану кількість разів (123-123-123)",Icon = "duplicate_document",Order =5)]
    public class PdfRepeatDocument : IPdfTool
    {
        PdfRepeatPagesParams _params;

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
                Run(file.FullName);
            }
        }

        public void Run(string filePath)
        {
            using (PDFlib p = new PDFlib())
            {
                try
                {
                    int indoc = p.open_pdi_document(filePath, "");

                    if (indoc == -1)
                        throw new Exception("Error: " + p.get_errmsg());

                    int page_count = (int)p.pcos_get_number(indoc, "length:pages");

                    string outfile = Path.Combine(Path.GetDirectoryName(filePath), $"{Path.GetFileNameWithoutExtension(filePath)}_doc_dup.pdf");
                    if (p.begin_document(outfile, "optimize=true") == -1)
                        throw new Exception("Error: " + p.get_errmsg());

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


                    for (int i = 0; i < count; i++)
                    {
                        for (int j = 0; j < page_count; j++)
                        {
                            p.begin_page_ext(0, 0, "");

                            int pagehdl = p.open_pdi_page(indoc, j + 1, "cloneboxes");
                            if (pagehdl == -1)
                                throw new Exception("Error: " + p.get_errmsg());
                            p.fit_pdi_page(pagehdl, 0, 0, "cloneboxes");
                            p.close_pdi_page(pagehdl);

                            p.end_page_ext("");
                        }
                    }
                    p.end_document("");

                    p.close_pdi_document(indoc);
                }
                catch (PDFlibException e)
                {
                    PdfHelper.LogException(e, "PdfRepeatDocument");
                }
            }
        }
    }
}
