using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using PDFlib_dotnet;
using System.Linq;

namespace JobSpace.Static.Pdf.Imposition.Drawers.PDF.Marks.ColorControl
{
    public static class DrawColorControlMarks
    {
        public static void Front(PDFlib p, ProductPart impos, MarksContainer marksContainer, bool foreground)
        {
            var sheetColors = impos?.UsedColors?.Colors
                ?.Where(c => c.IsFront && c.MarkColor != null)
                .Select(c => c.MarkColor)
                .ToList();

            foreach (var mark in marksContainer.ColorBars.Where(x => x.Parameters.IsFront && x.Enable && x.IsForeground == foreground))
            {
                var renderBar = (sheetColors != null && sheetColors.Count > 0)
                    ? mark.ApplySheetColors(sheetColors)
                    : mark;

                renderBar.Draw(p, mark.Front, mark.GetW(null), mark.Angle);
            }

            marksContainer.Containers.ForEach(x => Front(p, impos, x, foreground));
        }

        public static void Back(PDFlib p, ProductPart impos, TemplateSheet sheet, MarksContainer marksContainer, bool foreground)
        {
            var sheetColors = impos?.UsedColors?.Colors
                ?.Where(c => c.IsBack && c.MarkColor != null)
                .Select(c => c.MarkColor)
                .ToList();

            foreach (var mark in marksContainer.ColorBars.Where(x => x.Parameters.IsBack && x.Enable && x.IsForeground == foreground))
            {
                var renderBar = (sheetColors != null && sheetColors.Count > 0)
                    ? mark.ApplySheetColors(sheetColors)
                    : mark;

                renderBar.Draw(p, mark.Back, mark.GetW(null), mark.GetBackAngle(sheet.SheetPlaceType));
            }

            marksContainer.Containers.ForEach(x => Back(p, impos, sheet, x, foreground));
        }
    }
}
