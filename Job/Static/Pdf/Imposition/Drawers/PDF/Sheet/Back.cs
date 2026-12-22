using JobSpace.Static.Pdf.Common;
using JobSpace.Static.Pdf.Imposition.Drawers.PDF.Marks.ColorControl;
using JobSpace.Static.Pdf.Imposition.Drawers.PDF.Marks.Crop;
using JobSpace.Static.Pdf.Imposition.Drawers.PDF.Marks.Pdf;
using JobSpace.Static.Pdf.Imposition.Drawers.PDF.Marks.Text;
using JobSpace.Static.Pdf.Imposition.Drawers.Services.Screen;
using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Services;
using MongoDB.Bson.Serialization.Conventions;
using PDFlib_dotnet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Imposition.Drawers.PDF.Sheet
{
    public static partial class DrawSheet
    {


        public static void Back(PDFlib p, ProductPart impos, PrintSheet sheet, GlobalImposParameters imposParameters)
        {

            DrawerStatic.CurSide = DrawerSideEnum.Back;

            p.begin_page_ext(sheet.W * PdfHelper.mn, sheet.H * PdfHelper.mn, "");

            p.begin_layer(imposParameters.PdfDrawParameters.LayerPrint);

            RecalcBackMarks(sheet,imposParameters.TextVariables);
            // draw background marks
            DrawBackMarks(p, impos, sheet, foreground: false, imposParameters);

            foreach (TemplatePage templatePage in sheet.TemplatePageContainer.TemplatePages)
            {
                PageSide side = templatePage.Back;


                if (side.PrintIdx != 0)
                {

                    // отримати сторінку з ран листа
                    int runListPageIdx = side.PrintIdx - 1;
                    // перевірити,щоб індекс не виходив за межі
                    if (runListPageIdx >= 0 && runListPageIdx < impos.RunList.RunPages.Count)
                    {
                        ImposRunPage runPage = impos.RunList.RunPages[runListPageIdx];

                        if ((runPage.FileId != 0 || runPage.PageIdx != 0) && side.PrintIdx != 0)
                        {
                            PdfFile pdfFile = impos.GetPdfFile(runPage);
                            PdfFilePage pdfPage = impos.GetPdfPage(runPage);

                            int pageNo = Array.IndexOf(pdfFile.Pages, pdfPage) + 1;

                            if (string.IsNullOrEmpty(pdfFile.FileName) || !File.Exists(pdfFile.FileName))
                            {
                                // Якщо файл або сторінка не знайдені, пропускаємо цю ітерацію
                                continue;
                            }

                            using (PDFLIBDocument document = new PDFLIBDocument(p, pdfFile.FileName, ""))
                            {

                                (double c_llx, double c_lly) = GetClippingCoordinatesBack(pdfFile, pdfPage, templatePage);

                                double c_urx = c_llx + templatePage.GetPageWidthWithBleeds;
                                double c_ury = c_lly + templatePage.GetPageHeightWithBleeds;

                                var pd = ScreenDrawCommons.GetPageDrawBack(sheet, templatePage, side);

                                double llx = pd.page_x - ScreenDrawCommons.GetLeftBleedByAngleBack(sheet, templatePage, side);
                                double lly = pd.page_y - ScreenDrawCommons.GetBottomBleedByAngleBack(sheet, templatePage, side);

                                double angle = side.Angle;

                                string clipping_optlist = $"matchbox={{clipping={{{c_llx * PdfHelper.mn} {c_lly * PdfHelper.mn} {c_urx * PdfHelper.mn} {c_ury * PdfHelper.mn}}}}} orientate={Commons.Orientate[angle]}";
                                document.fit_pdi_page(pageNo, llx, lly, clipping_optlist);
                            }
                        }
                    }
                }
                
                DrawCropMarks.Back(p, templatePage);

                if (templatePage.Marks != null)
                {
                    DrawPdfMarks.Back(p, sheet, templatePage.Marks, foreground: false);
                    DrawTextMarks.Back(p, sheet, templatePage.Marks, foreground: false, imposParameters);
                    DrawColorControlMarks.Back(p, impos, sheet, templatePage.Marks, foreground: false);
                    DrawPdfMarks.Back(p, sheet, templatePage.Marks, foreground: true);
                    DrawTextMarks.Back(p, sheet, templatePage.Marks, foreground: true, imposParameters);
                    DrawColorControlMarks.Back(p, impos, sheet, templatePage.Marks, foreground: true);
                }

                Proof.DrawPageBack(p, sheet, templatePage, templatePage.Back, impos.Proof,imposParameters);
            }
            
            //draw foreground marks
            DrawBackMarks(p, impos, sheet, foreground: true,imposParameters);
            
            p.end_page_ext($"mediabox={{{GetMediabox(impos, sheet)}}}");
        }

        private static (double c_llx, double c_lly) GetClippingCoordinatesBack(PdfFile pdfFile, PdfFilePage pdfPage, TemplatePage templatePage)
        {
            if (pdfFile.IsMediaboxCentered)
            {
                return (
                    (pdfPage.Crop.W - templatePage.W) / 2 - templatePage.Bleeds.Right,
                    (pdfPage.Crop.H - templatePage.H) / 2 - templatePage.Bleeds.Bottom
                    );
            }
            else
            {
                double c_llx = pdfPage.Trim.X1 - templatePage.Bleeds.Right - pdfPage.Crop.X1;
                double c_lly = pdfPage.Trim.Y1 - templatePage.Bleeds.Bottom - pdfPage.Crop.Y1;
                return (c_llx, c_lly);
            }
        }

        private static void DrawBackMarks(PDFlib p, ProductPart impos, PrintSheet sheet, bool foreground,GlobalImposParameters imposParameters)
        {
            DrawPdfMarks.Back(p, sheet, sheet.Marks, foreground);
            DrawTextMarks.Back(p, sheet, sheet.Marks, foreground,imposParameters);
            DrawColorControlMarks.Back(p, impos, sheet, sheet.Marks, foreground);
            Proof.DrawSheet(p, sheet, impos.Proof,imposParameters);
        }

        private static void RecalcBackMarks(PrintSheet sheet, TextVariablesService textVariablesService)
        {
            PdfMarksService.RecalcMarkCoordBack(sheet);
            TextMarksService.RecalcMarkCoordBack(sheet, textVariablesService);
            ColorControlBarsService.RecalcMarkCoordBack(sheet);
        }
    }
}
