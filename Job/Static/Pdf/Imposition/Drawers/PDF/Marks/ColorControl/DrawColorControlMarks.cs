using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.Static.Pdf.Imposition.Services;
using PDFlib_dotnet;
using System.Linq;

namespace JobSpace.Static.Pdf.Imposition.Drawers.PDF.Marks.ColorControl
{
    public static class DrawColorControlMarks
    {
        public static void Front(PDFlib p, ProductPart impos, TemplateSheet sheet, MarksContainer marksContainer, bool foreground)
        {
            var sheetColors = SheetColorResolver.Resolve(impos, sheet, isFront: true);

            foreach (var mark in marksContainer.ColorBars.Where(x => x.Parameters.IsFront && x.Enable && x.IsForeground == foreground))
            {
                var renderBar = sheetColors.Count > 0
                    ? mark.ApplySheetColors(sheetColors)
                    : mark;

                renderBar.Draw(p, mark.Front, mark.GetW(null), mark.Angle);
            }

            marksContainer.Containers.ForEach(x => Front(p, impos, sheet, x, foreground));
        }

        public static void Back(PDFlib p, ProductPart impos, TemplateSheet sheet, MarksContainer marksContainer, bool foreground)
        {
            var sheetColors = SheetColorResolver.Resolve(impos, sheet, isFront: false);

            foreach (var mark in marksContainer.ColorBars.Where(x => x.Parameters.IsBack && x.Enable && x.IsForeground == foreground))
            {
                var renderBar = sheetColors.Count > 0
                    ? mark.ApplySheetColors(sheetColors)
                    : mark;

                renderBar.Draw(p, mark.Back, mark.GetW(null), mark.GetBackAngle(sheet.SheetPlaceType));
            }

            marksContainer.Containers.ForEach(x => Back(p, impos, sheet, x, foreground));
        }
    }
}
