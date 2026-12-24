using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.Static.Pdf.Imposition.Services.Impos.Processes;
using System.Linq;

namespace JobSpace.Static.Pdf.Imposition.Services
{
    public static class ColorControlBarsService
    {
        public static void RecalcMarkCoordFront(TemplateSheet sheet)
        {
            RectangleD sheetRect = new RectangleD(x1: 0, y1: 0, x2: sheet.W, y2: sheet.H);
            RectangleD subjectRect = ProcessSubject.GetSubjectRect(sheet, sheet.TemplatePageContainer);
            RecalcMarkCoordFront(sheet.Marks, sheetRect, subjectRect);

            foreach (var page in sheet.TemplatePageContainer.TemplatePages)
            {
                RecalcPageMarksFront(page);
            }
        }

        public static void RecalcPageMarksFront(TemplatePage page)
        {
            if (page.Marks == null) return;
            (double px, double py, double pw, double ph) = Drawers.Services.Screen.ScreenDrawCommons.GetPageDraw(page, page.Front);
            RectangleD pageRect = new RectangleD(px, py, px + pw, py + ph);
            RecalcMarkCoordFront(page.Marks, pageRect, pageRect);
        }

        private static void RecalcMarkCoordFront(MarksContainer marksContainer, RectangleD sheetRect, RectangleD subjectRect)
        {
            foreach (var mark in marksContainer.ColorBars.Where(x => x.Parameters.IsFront && x.Enable))
            {
                UpdateEffectiveWidth(mark, sheetRect, subjectRect, mark.Angle);
                var targetRect = mark.Parent == MarkParentEnum.Sheet ? sheetRect : subjectRect;
                PositioningService.AnchorToAbsoluteCoordFront(targetRect, mark);
            }

            marksContainer.Containers.ForEach(y => RecalcMarkCoordFront(y, sheetRect, subjectRect));
        }

        public static void RecalcMarkCoordBack(TemplateSheet sheet)
        {
            RectangleD sheetRect = new RectangleD(x1: 0, y1: 0, x2: sheet.W, y2: sheet.H);
            RectangleD subjectRect = sheet.TemplatePageContainer.GetSubjectRectBack(sheet);
            RecalcMarkCoordBack(sheet, sheet.Marks, sheetRect, subjectRect);

            foreach (var page in sheet.TemplatePageContainer.TemplatePages)
            {
                RecalcPageMarksBack(sheet, page);
            }
        }

        public static void RecalcPageMarksBack(TemplateSheet sheet, TemplatePage page)
        {
            if (page.Marks == null) return;
            (double px, double py, double pw, double ph) = Drawers.Services.Screen.ScreenDrawCommons.GetPageDrawBack(sheet, page, page.Back);
            RectangleD pageRect = new RectangleD(px, py, px + pw, py + ph);
            RecalcMarkCoordBack(sheet, page.Marks, pageRect, pageRect);
        }

        private static void RecalcMarkCoordBack(TemplateSheet sheet, MarksContainer marksContainer, RectangleD sheetRect, RectangleD subjectRect)
        {
            foreach (var mark in marksContainer.ColorBars.Where(x => x.Parameters.IsBack && x.Enable))
            {
                double backAngle = mark.GetBackAngle(sheet.SheetPlaceType);
                UpdateEffectiveWidth(mark, sheetRect, subjectRect, backAngle);
                var targetRect = mark.Parent == MarkParentEnum.Sheet ? sheetRect : subjectRect;
                PositioningService.AnchorToAbsoluteCoordBack(targetRect, mark, sheet.SheetPlaceType);
            }

            marksContainer.Containers.ForEach(y => RecalcMarkCoordBack(sheet, y, sheetRect, subjectRect));
        }

        private static void UpdateEffectiveWidth(ColorControlBar mark, RectangleD sheetRect, RectangleD subjectRect, double angle)
        {
            bool vertical = angle == 90 || angle == 270;
            mark.EffectiveWidth = mark.WidthMode switch
            {
                ColorControlWidthMode.DynamicSheet => vertical ? sheetRect.H : sheetRect.W,
                ColorControlWidthMode.DynamicSubject => vertical ? subjectRect.H : subjectRect.W,
                _ => mark.Width
            };
        }
    }
}
