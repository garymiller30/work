using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using ColorBarModel = JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControlBar;

namespace JobSpace.UC.PDF.Marks.ColorControlBar
{
    public static class ColorControlPreviewRenderer
    {
        public static Color ToGdiColor(MarkColor? markColor, double tint = 100)
        {
            if (markColor == null)
                return Color.LightGray;

            double t = Math.Clamp(tint / 100.0, 0.0, 1.0);
            double c = Math.Clamp(markColor.C / 100.0, 0.0, 1.0) * t;
            double m = Math.Clamp(markColor.M / 100.0, 0.0, 1.0) * t;
            double y = Math.Clamp(markColor.Y / 100.0, 0.0, 1.0) * t;
            double k = Math.Clamp(markColor.K / 100.0, 0.0, 1.0) * t;

            int r = (int)Math.Round(255.0 * (1.0 - c) * (1.0 - k));
            int g = (int)Math.Round(255.0 * (1.0 - m) * (1.0 - k));
            int b = (int)Math.Round(255.0 * (1.0 - y) * (1.0 - k));

            return Color.FromArgb(
                Math.Clamp(r, 0, 255),
                Math.Clamp(g, 0, 255),
                Math.Clamp(b, 0, 255));
        }

        public static float DrawElement(
            Graphics g,
            ColorPalette palette,
            IPrimitive element,
            float originX,
            float originY,
            float scale)
        {
            float cellW = (float)(palette.DefaultWidth * scale);
            float cellH = (float)(palette.DefaultHeight * scale);
            double defH = palette.DefaultHeight;

            switch (element)
            {
                case Group group:
                {
                    float curX = originX;
                    foreach (var item in group.Items)
                    {
                        curX = DrawElement(g, palette, item, curX, originY, scale);
                    }
                    return curX;
                }
                case Figure figure:
                {
                    foreach (var prim in figure.Primitives)
                    {
                        DrawPrimitiveInCell(g, palette, prim, originX, originY, defH, scale);
                    }
                    return originX + cellW;
                }
                case Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives.Rectangle rect:
                {
                    var fill = palette.GetBaseColorById(rect.FillId);
                    using (var brush = new SolidBrush(ToGdiColor(fill, rect.Tint)))
                    {
                        g.FillRectangle(brush, originX, originY, cellW, cellH);
                    }
                    if (!string.IsNullOrEmpty(rect.StrokeId))
                    {
                        var stroke = palette.GetBaseColorById(rect.StrokeId);
                        using (var pen = new Pen(ToGdiColor(stroke, rect.Tint), 1f))
                        {
                            g.DrawRectangle(pen, originX, originY, cellW, cellH);
                        }
                    }
                    return originX + cellW;
                }
                default:
                {
                    DrawPrimitiveInCell(g, palette, element, originX, originY, defH, scale);
                    return originX + cellW;
                }
            }
        }

        public static void DrawPrimitiveInCell(
            Graphics g,
            ColorPalette palette,
            IPrimitive primitive,
            float originX,
            float originY,
            double cellHeightMm,
            float scale)
        {
            float ToPxX(double mmX) => originX + (float)(mmX * scale);
            float ToPxY(double mmY) => originY + (float)((cellHeightMm - mmY) * scale);

            if (primitive is PrimitiveAbstract pa)
            {
                switch (primitive)
                {
                    case Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives.Rectangle r:
                    {
                        float rw = (float)((r.W > 0 ? r.W : palette.DefaultWidth) * scale);
                        float rh = (float)((r.H > 0 ? r.H : palette.DefaultHeight) * scale);
                        float rx = ToPxX(r.Coord?.X ?? 0);
                        float ry = ToPxY((r.Coord?.Y ?? 0) + (r.H > 0 ? r.H : palette.DefaultHeight));

                        if (!string.IsNullOrEmpty(r.FillId))
                        {
                            using var brush = new SolidBrush(ToGdiColor(palette.GetBaseColorById(r.FillId), r.Tint));
                            g.FillRectangle(brush, rx, ry, rw, rh);
                        }
                        if (!string.IsNullOrEmpty(r.StrokeId))
                        {
                            using var pen = new Pen(ToGdiColor(palette.GetBaseColorById(r.StrokeId), r.Tint), 1f);
                            g.DrawRectangle(pen, rx, ry, rw, rh);
                        }
                        break;
                    }
                    case Triangle t:
                    {
                        if (t.Point1 == null || t.Point2 == null || t.Point3 == null) break;
                        var pts = new[]
                        {
                            new PointF(ToPxX(t.Point1.X), ToPxY(t.Point1.Y)),
                            new PointF(ToPxX(t.Point2.X), ToPxY(t.Point2.Y)),
                            new PointF(ToPxX(t.Point3.X), ToPxY(t.Point3.Y))
                        };
                        if (!string.IsNullOrEmpty(t.FillId))
                        {
                            using var brush = new SolidBrush(ToGdiColor(palette.GetBaseColorById(t.FillId), t.Tint));
                            g.FillPolygon(brush, pts);
                        }
                        if (!string.IsNullOrEmpty(t.StrokeId))
                        {
                            using var pen = new Pen(ToGdiColor(palette.GetBaseColorById(t.StrokeId), t.Tint), 1f);
                            g.DrawPolygon(pen, pts);
                        }
                        break;
                    }
                    case Line l:
                    {
                        if (l.From == null || l.To == null) break;
                        var strokeColor = palette.GetBaseColorById(l.StrokeId) ?? palette.GetBaseColorById(l.FillId);
                        float penW = Math.Max(1f, (float)(l.StrokeLen * scale * 0.35));
                        using var pen = new Pen(ToGdiColor(strokeColor, l.Tint), penW);
                        g.DrawLine(pen, ToPxX(l.From.X), ToPxY(l.From.Y), ToPxX(l.To.X), ToPxY(l.To.Y));
                        break;
                    }
                    case Circle c:
                    {
                        if (c.Center == null) break;
                        float cx = ToPxX(c.Center.X);
                        float cy = ToPxY(c.Center.Y);
                        float rad = (float)(c.Radius * scale);
                        if (!string.IsNullOrEmpty(c.FillId))
                        {
                            using var brush = new SolidBrush(ToGdiColor(palette.GetBaseColorById(c.FillId), c.Tint));
                            g.FillEllipse(brush, cx - rad, cy - rad, rad * 2, rad * 2);
                        }
                        if (!string.IsNullOrEmpty(c.StrokeId))
                        {
                            float penW = Math.Max(1f, (float)(c.StrokeLen * scale * 0.35));
                            using var pen = new Pen(ToGdiColor(palette.GetBaseColorById(c.StrokeId), c.Tint), penW);
                            g.DrawEllipse(pen, cx - rad, cy - rad, rad * 2, rad * 2);
                        }
                        break;
                    }
                }
            }
        }

        public static float GetElementWidthMm(ColorPalette palette, IPrimitive element)
        {
            if (element is Group g)
            {
                float w = 0;
                foreach (var item in g.Items)
                    w += GetElementWidthMm(palette, item);
                return w;
            }
            return (float)palette.DefaultWidth;
        }

        public static void DrawMarkOnSheet(
            Graphics g,
            ColorBarModel mark,
            PointD pos,
            double angle,
            int sheetHeightMm,
            float zoomFactor,
            ProductPart? productPart,
            bool isFront)
        {
            if (pos == null || mark.RowElementsId.Count == 0) return;

            var renderBar = mark;
            var usedColors = productPart?.UsedColors?.Colors
                ?.Where(c => (isFront ? c.IsFront : c.IsBack) && c.MarkColor != null)
                .Select(c => c.MarkColor)
                .ToList();

            if (usedColors != null && usedColors.Count > 0)
            {
                renderBar = mark.ApplySheetColors(usedColors);
            }

            double w = mark.GetW(null);
            double h = mark.GetH(null);
            if (w <= 0 || h <= 0) return;

            var state = g.Save();
            (float transX, float transY, float gdiAngle) = angle switch
            {
                0 => ((float)(pos.X * zoomFactor), (float)((sheetHeightMm - pos.Y - h) * zoomFactor), 0f),
                90 => ((float)(pos.X * zoomFactor), (float)((sheetHeightMm - pos.Y) * zoomFactor), 270f),
                180 => ((float)((pos.X + w) * zoomFactor), (float)((sheetHeightMm - pos.Y) * zoomFactor), 180f),
                270 => ((float)((pos.X + h) * zoomFactor), (float)((sheetHeightMm - (pos.Y + w)) * zoomFactor), 90f),
                _ => ((float)(pos.X * zoomFactor), (float)((sheetHeightMm - pos.Y - h) * zoomFactor), 0f)
            };

            g.TranslateTransform(transX, transY);
            g.RotateTransform(gdiAngle);

            if (mark.WidthMode != ColorControlWidthMode.Static)
            {
                g.SetClip(new RectangleF(0, 0, (float)(w * zoomFactor), (float)(h * zoomFactor)));
            }

            float curX = 0;
            float maxPxW = (float)(w * zoomFactor);
            int safety = 0;
            do
            {
                float startCycleX = curX;
                foreach (var id in renderBar.RowElementsId)
                {
                    var el = renderBar.Palette.GetElementById(id);
                    if (el != null)
                    {
                        curX = DrawElement(g, renderBar.Palette, el, curX, 0, zoomFactor);
                    }
                }
                if (curX <= startCycleX) break;
                safety++;
            }
            while (mark.WidthMode != ColorControlWidthMode.Static && curX < maxPxW && safety < 500);

            g.Restore(state);
        }
    }
}
