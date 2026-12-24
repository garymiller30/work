using Ghostscript.NET.Rasterizer;
using Interfaces;
using iText.Kernel.Pdf;
using iTextSharp.text;
using JobSpace.Static.Pdf.Add;
using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives;
using PDFiumSharp;
using PDFlib_dotnet;
using SharpCompress.Common;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using static Community.CsharpSqlite.Sqlite3;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace JobSpace.Static.Pdf.Common
{
    public static class PdfHelper
    {
        public static double mn = 2.83465;
        private static readonly object PdfiumRenderLock = new object();
        private const int MaxPreviewBitmapSide = 6000;
        private const long MaxPreviewBitmapPixels = 24000000;

        private static (double left, double bottom, double right, double top) ReadNormalizedBox(
    PDFlib p,
    int doc,
    int pageIdx,
    string boxName,
    double[]? fallbackRaw = null)
        {
            var raw = new double[4];

            bool hasBox = string.Equals(
                p.pcos_get_string(doc, $"type:pages[{pageIdx}]/{boxName}"),
                "array",
                StringComparison.OrdinalIgnoreCase);

            if (hasBox)
            {
                for (int i = 0; i < 4; i++)
                {
                    raw[i] = p.pcos_get_number(doc, $"pages[{pageIdx}]/{boxName}[{i}]");
                }
            }
            else if (fallbackRaw != null)
            {
                Array.Copy(fallbackRaw, raw, 4);
            }
            else
            {
                throw new InvalidOperationException($"{boxName} is missing and no fallback was provided.");
            }

            return NormalizeBox(raw);
        }

        private static (double left, double bottom, double right, double top) NormalizeBox(double[] raw)
        {
            return (
                left: Math.Min(raw[0], raw[2]),
                bottom: Math.Min(raw[1], raw[3]),
                right: Math.Max(raw[0], raw[2]),
                top: Math.Max(raw[1], raw[3])
            );
        }

        public static Boxes GetBoxes(PDFlib p, int doc, int pageIdx)
        {
            var boxes = new Boxes();

            var mediaRaw = new double[4];
            for (int i = 0; i < 4; i++)
            {
                mediaRaw[i] = p.pcos_get_number(doc, $"pages[{pageIdx}]/MediaBox[{i}]");
            }

            var media = NormalizeBox(mediaRaw);
            var crop = ReadNormalizedBox(p, doc, pageIdx, "CropBox", mediaRaw);
            var trim = ReadNormalizedBox(p, doc, pageIdx, "TrimBox", mediaRaw);

            boxes.Media.left = media.left;
            boxes.Media.bottom = media.bottom;
            boxes.Media.width = media.right - media.left;
            boxes.Media.height = media.top - media.bottom;
            boxes.Media.right = 0;
            boxes.Media.top = 0;

            boxes.Crop.left = crop.left - media.left;
            boxes.Crop.bottom = crop.bottom - media.bottom;
            boxes.Crop.width = crop.right - crop.left;
            boxes.Crop.height = crop.top - crop.bottom;
            boxes.Crop.right = media.right - crop.right;
            boxes.Crop.top = media.top - crop.top;

            boxes.Trim.left = trim.left - media.left;
            boxes.Trim.bottom = trim.bottom - media.bottom;
            boxes.Trim.width = trim.right - trim.left;
            boxes.Trim.height = trim.top - trim.bottom;
            boxes.Trim.right = media.right - trim.right;
            boxes.Trim.top = media.top - trim.top;

            return boxes;
        }



        public static Box GetTrimbox(PDFlib p, int doc, int page)
        {
            var mediaRaw = new double[4];
            for (int i = 0; i < 4; i++)
            {
                mediaRaw[i] = p.pcos_get_number(doc, $"pages[{page}]/MediaBox[{i}]");
            }

            var media = NormalizeBox(mediaRaw);
            var trim = ReadNormalizedBox(p, doc, page, "TrimBox", mediaRaw);

            return new Box
            {
                left = trim.left - media.left,
                bottom = trim.bottom - media.bottom,
                width = trim.right - trim.left,
                height = trim.top - trim.bottom,
                right = media.right - trim.right,
                top = media.top - trim.top
            };
        }



        public static List<PdfPageInfo> GetPagesInfo(string filePath)
        {
            var pages = new List<PdfPageInfo>();

            using var p = new PDFlib();
            try
            {
                p.begin_document("", "");
                int indoc = p.open_pdi_document(filePath, "");
                int pageCnt = (int)p.pcos_get_number(indoc, "length:pages");

                for (int i = 0; i < pageCnt; i++)
                {
                    pages.Add(ReadPageInfo(p, indoc, i));
                }

                p.close_pdi_document(indoc);
            }
            catch (PDFlibException e)
            {
                LogException(e, nameof(GetPagesInfo));
            }

            return pages;
        }

        public static PdfPageInfo GetPageInfo(string path, int pageIdx = 0)
        {
            if (pageIdx < 0)
                throw new ArgumentOutOfRangeException(nameof(pageIdx));

            using var p = new PDFlib();
            try
            {
                p.begin_document("", "");
                int indoc = p.open_pdi_document(path, "");
                int pageCnt = (int)p.pcos_get_number(indoc, "length:pages");

                if (pageIdx >= pageCnt)
                    throw new ArgumentOutOfRangeException(nameof(pageIdx), pageIdx, $"Page index must be between 0 and {pageCnt - 1}.");

                var pageInfo = ReadPageInfo(p, indoc, pageIdx);
                p.close_pdi_document(indoc);
                return pageInfo;
            }
            catch (PDFlibException e)
            {
                LogException(e, nameof(GetPageInfo));
                return new PdfPageInfo();
            }
        }

        private static PdfPageInfo ReadPageInfo(PDFlib p, int doc, int pageIndex)
        {
            var pageInfo = new PdfPageInfo();

            int page = p.open_pdi_page(doc, pageIndex + 1, "");
            try
            {
                if (TryGetPageRotation(p, doc, pageIndex, out double rotation))
                {
                    pageInfo.Rotate = rotation;
                }

                Boxes boxes = GetBoxes(p, doc, pageIndex);
                pageInfo.Mediabox = boxes.Media;
                pageInfo.Cropbox = boxes.Crop;
                pageInfo.Trimbox = boxes.Trim;
            }
            finally
            {
                p.close_pdi_page(page);
            }

            return pageInfo;
        }

        private static bool TryGetPageRotation(PDFlib p, int doc, int pageIndex, out double rotation)
        {
            rotation = 0;
            string rotatedType = p.pcos_get_string(doc, $"type:pages[{pageIndex}]/Rotate");
            if (string.Equals(rotatedType, "number", StringComparison.OrdinalIgnoreCase))
            {
                rotation = p.pcos_get_number(doc, $"pages[{pageIndex}]/Rotate");
                return true;
            }

            return false;
        }

        public static void SetFillStroke(PDFlib p, ColorPalette palette, PrimitiveAbstract primitive)
        {
            var t = (primitive.Tint / 100);

            var fill = palette.GetBaseColorById(primitive.FillId);
            var stroke = palette.GetBaseColorById(primitive.StrokeId);

            if (fill != null)
            {
                if (fill.IsSpot)
                {
                    SetColor(p, "fill", fill, 1);
                    int spot = p.makespotcolor(fill.Name);
                    p.setcolor("fill", "spot", spot, t, 0.0, 0.0);
                }
                else
                {
                    SetColor(p, "fill", fill, t);
                }
            }

            if (stroke != null)
            {
                if (stroke.IsSpot)
                {
                    SetColor(p, "stroke", stroke, 1);
                    int spot = p.makespotcolor(stroke.Name);
                    p.setcolor("stroke", "spot", spot, t, 0.0, 0.0);
                }
                else
                {
                    SetColor(p, "stroke", stroke, t);
                }
            }
        }

        public static void CloseFillStroke(PDFlib p, ColorPalette palette, PrimitiveAbstract primitive)
        {
            bool fill = !string.IsNullOrEmpty(primitive.FillId) && palette.GetBaseColorById(primitive.FillId) != null;
            bool stroke = !string.IsNullOrEmpty(primitive.StrokeId) && palette.GetBaseColorById(primitive.StrokeId) != null;

            CloseFillStrokeInternal(p, fill, stroke);
        }

        public static void CloseFillStroke(PDFlib p, PrimitiveAbstract primitive)
        {
            bool fill = !string.IsNullOrEmpty(primitive.FillId);
            bool stroke = !string.IsNullOrEmpty(primitive.StrokeId);

            CloseFillStrokeInternal(p, fill, stroke);
        }

        private static void CloseFillStrokeInternal(PDFlib p, bool fill, bool stroke)
        {
            if (fill && stroke)
            {
                p.fill_stroke();
            }
            else if (fill)
            {
                p.fill();
            }
            else if (stroke)
            {
                p.stroke();
            }
            else
            {
                p.endpath();
            }
        }

        static void SetColor(PDFlib p, string fill_stroke, MarkColor color, double tint)
        {
            p.setcolor(fill_stroke, "cmyk",
                                color.C * tint / 100,
                                color.M * tint / 100,
                                color.Y * tint / 100,
                                color.K * tint / 100);
        }




        public static void LogException(PDFlibException e, string title)
        {
            Logger.Log.Error(null, title, $"[{e.get_errnum()}] {e.get_apiname()}: {e.get_errmsg()}");
        }

        public static Bitmap RenderPdfPage(string file, int pageIndex, RenderBox renderBox, int dpi = 150)
        {
            if (renderBox == RenderBox.Mediabox)
            {
                return RenderByMediabox(file, pageIndex, dpi);
            }
            else if (renderBox == RenderBox.Trimbox)
            {
                return RenderByTrimBox(file, pageIndex, dpi);
            }
            else
            {
                throw new ArgumentException($"Unsupported render box: {renderBox}", nameof(renderBox));
            }

        }


        public static Bitmap RenderByMediabox(string file, int pageIndex, int dpi = 150)
        {
            FileInfo fsi = new FileInfo(file);
            return RenderByMediabox(fsi, pageIndex, dpi);

        }

        public static Bitmap RenderByMediabox(FileInfo fsi, int pageIndex, int dpi)
        {
            if (fsi == null)
                throw new ArgumentNullException(nameof(fsi));
            if (pageIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(pageIndex));
            if (dpi <= 0)
                throw new ArgumentOutOfRangeException(nameof(dpi));

            var box = GetPageInfo(fsi.FullName, pageIndex);
            if (box?.Mediabox == null)
                throw new InvalidOperationException($"Cannot read Mediabox for page {pageIndex + 1}.");

            string pdfiumPath = fsi.FullName;
            string? tempPdfiumPath = null;

            if (!IsPdfiumSafePath(pdfiumPath))
            {
                tempPdfiumPath = CreatePdfiumPreviewTempFile(fsi);
                pdfiumPath = tempPdfiumPath;
            }

            try
            {
                lock (PdfiumRenderLock)
                {
                    using (var document = new PDFiumSharp.PdfDocument(pdfiumPath, null))
                    using (var page = document.Pages[pageIndex])
                    {
                        double scale = dpi / 72.0;
                        scale = LimitPdfPreviewScale(page.Width, page.Height, scale);
                        int renderDpi = Math.Max(1, (int)Math.Round(scale * 72.0));

                        int pagePxW = (int)Math.Ceiling(page.Width * scale);
                        int pagePxH = (int)Math.Ceiling(page.Height * scale);
                        if (pagePxW <= 0 || pagePxH <= 0)
                            throw new InvalidOperationException($"Cannot render page {pageIndex + 1}: invalid page size.");

                        using (var pdfiumBmp = new PDFiumBitmap(pagePxW, pagePxH, true))
                        {
                            page.Render(
                                pdfiumBmp,
                                (0, 0, pagePxW, pagePxH),
                                PDFiumSharp.Enums.PageOrientations.Normal,
                                PDFiumSharp.Enums.RenderingFlags.Annotations |
                                PDFiumSharp.Enums.RenderingFlags.LcdText |
                                PDFiumSharp.Enums.RenderingFlags.Printing
                            );

                            using (var bmpStream = pdfiumBmp.AsBmpStream(renderDpi, renderDpi))
                            using (var fullBmp = new Bitmap(bmpStream))
                            {
                                Box renderBox = GetPdfiumRenderBox(box, page.Width, page.Height);

                                // Mediabox у координатах області, яку PDFium реально рендерить (bottom-left)
                                double l = (box.Mediabox.left - renderBox.left) * scale;
                                double b = (box.Mediabox.bottom - renderBox.bottom) * scale;
                                double w = box.Mediabox.width * scale;
                                double h = box.Mediabox.height * scale;

                                int rotation = ((int)box.Rotate) % 360;
                                if (rotation < 0)
                                    rotation += 360;

                                System.Drawing.Rectangle crop;

                                switch (rotation)
                                {
                                    case 0:
                                        crop = new System.Drawing.Rectangle(
                                            (int)Math.Round(l),
                                            (int)Math.Round(pagePxH - b - h),
                                            (int)Math.Round(w),
                                            (int)Math.Round(h)
                                        );
                                        break;

                                    case 90:
                                        crop = new System.Drawing.Rectangle(
                                            (int)Math.Round(b),
                                            (int)Math.Round(l),
                                            (int)Math.Round(h),
                                            (int)Math.Round(w)
                                        );
                                        break;

                                    case 180:
                                        crop = new System.Drawing.Rectangle(
                                            (int)Math.Round(pagePxW - l - w),
                                            (int)Math.Round(b),
                                            (int)Math.Round(w),
                                            (int)Math.Round(h)
                                        );
                                        break;

                                    case 270:
                                        crop = new System.Drawing.Rectangle(
                                            (int)Math.Round(pagePxW - b - h),
                                            (int)Math.Round(pagePxH - l - w),
                                            (int)Math.Round(h),
                                            (int)Math.Round(w)
                                        );
                                        break;

                                    default:
                                        crop = new System.Drawing.Rectangle(0, 0, pagePxW, pagePxH);
                                        break;
                                }

                                System.Drawing.Rectangle bounds = new System.Drawing.Rectangle(0, 0, pagePxW, pagePxH);
                                crop = System.Drawing.Rectangle.Intersect(crop, bounds);

                                if (crop.Width <= 0 || crop.Height <= 0)
                                    return new Bitmap(fullBmp);

                                return fullBmp.Clone(crop, fullBmp.PixelFormat);
                            }
                        }
                    }
                }
            }
            catch (Exception pdfiumException)
            {
                try
                {
                    return RenderByMediaBoxWithGhostscript(fsi, pageIndex, dpi, box);
                }
                catch (Exception ghostscriptException)
                {
                    throw new InvalidOperationException(
                        $"PDFium failed: {pdfiumException.Message}; Ghostscript fallback failed: {ghostscriptException.Message}",
                        ghostscriptException);
                }
            }
            finally
            {
                DeleteTempPreviewFile(tempPdfiumPath);
            }
        }

        private static Bitmap RenderByMediaBoxWithGhostscript(FileInfo fsi, int pageIndex, int dpi, PdfPageInfo box)
        {
            using (var rasterizer = new GhostscriptRasterizer())
            {
                rasterizer.Open(fsi.FullName);

                int pageNumber = pageIndex + 1;
                if (pageNumber < 1 || pageNumber > rasterizer.PageCount)
                    throw new ArgumentOutOfRangeException(nameof(pageIndex));

                using (SKBitmap skBitmap = rasterizer.GetPage(dpi, pageNumber))
                using (Bitmap fullBmp = ToBitmap(skBitmap))
                {
                    System.Drawing.Rectangle crop = GetGhostscriptMedia(box, fullBmp.Width, fullBmp.Height);
                    if (crop.Width <= 0 || crop.Height <= 0)
                        return new Bitmap(fullBmp);

                    return fullBmp.Clone(crop, fullBmp.PixelFormat);
                }
            }
        }

        private static System.Drawing.Rectangle GetGhostscriptMedia(PdfPageInfo pageInfo, int bitmapWidth, int bitmapHeight)
        {
            if (pageInfo?.Mediabox == null || bitmapWidth <= 0 || bitmapHeight <= 0)
                return new System.Drawing.Rectangle(0, 0, bitmapWidth, bitmapHeight);

            Box renderBox = pageInfo.Cropbox ?? pageInfo.Mediabox;
            if (renderBox == null || renderBox.width <= 0 || renderBox.height <= 0)
                return new System.Drawing.Rectangle(0, 0, bitmapWidth, bitmapHeight);

            double scaleX = bitmapWidth / renderBox.width;
            double scaleY = bitmapHeight / renderBox.height;

            double l = (pageInfo.Mediabox.left - renderBox.left) * scaleX;
            double b = (pageInfo.Mediabox.bottom - renderBox.bottom) * scaleY;
            double w = pageInfo.Mediabox.width * scaleX;
            double h = pageInfo.Mediabox.height * scaleY;

            int rotation = ((int)pageInfo.Rotate) % 360;
            if (rotation < 0)
                rotation += 360;

            System.Drawing.Rectangle crop;

            switch (rotation)
            {
                case 0:
                    crop = new System.Drawing.Rectangle(
                        (int)Math.Round(l),
                        (int)Math.Round(bitmapHeight - b - h),
                        (int)Math.Round(w),
                        (int)Math.Round(h)
                    );
                    break;

                case 90:
                    crop = new System.Drawing.Rectangle(
                        (int)Math.Round(b),
                        (int)Math.Round(l),
                        (int)Math.Round(h),
                        (int)Math.Round(w)
                    );
                    break;

                case 180:
                    crop = new System.Drawing.Rectangle(
                        (int)Math.Round(bitmapWidth - l - w),
                        (int)Math.Round(b),
                        (int)Math.Round(w),
                        (int)Math.Round(h)
                    );
                    break;

                case 270:
                    crop = new System.Drawing.Rectangle(
                        (int)Math.Round(bitmapWidth - b - h),
                        (int)Math.Round(bitmapHeight - l - w),
                        (int)Math.Round(h),
                        (int)Math.Round(w)
                    );
                    break;

                default:
                    crop = new System.Drawing.Rectangle(0, 0, bitmapWidth, bitmapHeight);
                    break;
            }

            System.Drawing.Rectangle bounds = new System.Drawing.Rectangle(0, 0, bitmapWidth, bitmapHeight);
            return System.Drawing.Rectangle.Intersect(crop, bounds);
        }

        public static Bitmap RenderByTrimBox(string file, int pageIndex, int dpi = 150)
        {
            FileInfo fsi = new FileInfo(file);
            return RenderByTrimBox(fsi, pageIndex, dpi);
        }
        public static Bitmap RenderByTrimBox(FileInfo fsi, int pageIndex, int dpi = 150)
        {
            if (fsi == null)
                throw new ArgumentNullException(nameof(fsi));
            if (pageIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(pageIndex));
            if (dpi <= 0)
                throw new ArgumentOutOfRangeException(nameof(dpi));

            var box = GetPageInfo(fsi.FullName, pageIndex);
            if (box?.Trimbox == null)
                throw new InvalidOperationException($"Cannot read TrimBox for page {pageIndex + 1}.");

            string pdfiumPath = fsi.FullName;
            string? tempPdfiumPath = null;

            if (!IsPdfiumSafePath(pdfiumPath))
            {
                tempPdfiumPath = CreatePdfiumPreviewTempFile(fsi);
                pdfiumPath = tempPdfiumPath;
            }

            try
            {
                lock (PdfiumRenderLock)
                {
                    using (var document = new PDFiumSharp.PdfDocument(pdfiumPath, null))
                    using (var page = document.Pages[pageIndex])
                    {
                        double scale = dpi / 72.0;
                        scale = LimitPdfPreviewScale(page.Width, page.Height, scale);
                        int renderDpi = Math.Max(1, (int)Math.Round(scale * 72.0));

                        int pagePxW = (int)Math.Ceiling(page.Width * scale);
                        int pagePxH = (int)Math.Ceiling(page.Height * scale);
                        if (pagePxW <= 0 || pagePxH <= 0)
                            throw new InvalidOperationException($"Cannot render page {pageIndex + 1}: invalid page size.");

                        using (var pdfiumBmp = new PDFiumBitmap(pagePxW, pagePxH, true))
                        {
                            page.Render(
                                pdfiumBmp,
                                (0, 0, pagePxW, pagePxH),
                                PDFiumSharp.Enums.PageOrientations.Normal,
                                PDFiumSharp.Enums.RenderingFlags.Annotations |
                                PDFiumSharp.Enums.RenderingFlags.LcdText |
                                PDFiumSharp.Enums.RenderingFlags.Printing
                            );

                            using (var bmpStream = pdfiumBmp.AsBmpStream(renderDpi, renderDpi))
                            using (var fullBmp = new Bitmap(bmpStream))
                            {
                                Box renderBox = GetPdfiumRenderBox(box, page.Width, page.Height);

                                // TrimBox у координатах області, яку PDFium реально рендерить (bottom-left)
                                double l = (box.Trimbox.left - renderBox.left) * scale;
                                double b = (box.Trimbox.bottom - renderBox.bottom) * scale;
                                double w = box.Trimbox.width * scale;
                                double h = box.Trimbox.height * scale;

                                int rotation = ((int)box.Rotate) % 360;
                                if (rotation < 0)
                                    rotation += 360;

                                System.Drawing.Rectangle crop;

                                switch (rotation)
                                {
                                    case 0:
                                        crop = new System.Drawing.Rectangle(
                                            (int)Math.Round(l),
                                            (int)Math.Round(pagePxH - b - h),
                                            (int)Math.Round(w),
                                            (int)Math.Round(h)
                                        );
                                        break;

                                    case 90:
                                        crop = new System.Drawing.Rectangle(
                                            (int)Math.Round(b),
                                            (int)Math.Round(l),
                                            (int)Math.Round(h),
                                            (int)Math.Round(w)
                                        );
                                        break;

                                    case 180:
                                        crop = new System.Drawing.Rectangle(
                                            (int)Math.Round(pagePxW - l - w),
                                            (int)Math.Round(b),
                                            (int)Math.Round(w),
                                            (int)Math.Round(h)
                                        );
                                        break;

                                    case 270:
                                        crop = new System.Drawing.Rectangle(
                                            (int)Math.Round(pagePxW - b - h),
                                            (int)Math.Round(pagePxH - l - w),
                                            (int)Math.Round(h),
                                            (int)Math.Round(w)
                                        );
                                        break;

                                    default:
                                        crop = new System.Drawing.Rectangle(0, 0, pagePxW, pagePxH);
                                        break;
                                }

                                System.Drawing.Rectangle bounds = new System.Drawing.Rectangle(0, 0, pagePxW, pagePxH);
                                crop = System.Drawing.Rectangle.Intersect(crop, bounds);

                                if (crop.Width <= 0 || crop.Height <= 0)
                                    return new Bitmap(fullBmp);

                                return fullBmp.Clone(crop, fullBmp.PixelFormat);
                            }
                        }
                    }
                }
            }
            catch (Exception pdfiumException)
            {
                try
                {
                    return RenderByTrimBoxWithGhostscript(fsi, pageIndex, dpi, box);
                }
                catch (Exception ghostscriptException)
                {
                    throw new InvalidOperationException(
                        $"PDFium failed: {pdfiumException.Message}; Ghostscript fallback failed: {ghostscriptException.Message}",
                        ghostscriptException);
                }
            }
            finally
            {
                DeleteTempPreviewFile(tempPdfiumPath);
            }
        }

        private static Bitmap RenderByTrimBoxWithGhostscript(FileInfo fsi, int pageIndex, int dpi, PdfPageInfo pageInfo)
        {
            using (var rasterizer = new GhostscriptRasterizer())
            {
                rasterizer.Open(fsi.FullName);

                int pageNumber = pageIndex + 1;
                if (pageNumber < 1 || pageNumber > rasterizer.PageCount)
                    throw new ArgumentOutOfRangeException(nameof(pageIndex));

                using (SKBitmap skBitmap = rasterizer.GetPage(dpi, pageNumber))
                using (Bitmap fullBmp = ToBitmap(skBitmap))
                {
                    System.Drawing.Rectangle crop = GetGhostscriptTrimCrop(pageInfo, fullBmp.Width, fullBmp.Height);
                    if (crop.Width <= 0 || crop.Height <= 0)
                        return new Bitmap(fullBmp);

                    return fullBmp.Clone(crop, fullBmp.PixelFormat);
                }
            }
        }

        private static Bitmap ToBitmap(SKBitmap skBitmap)
        {
            using (SKImage image = SKImage.FromBitmap(skBitmap))
            using (SKData data = image.Encode(SKEncodedImageFormat.Png, 100))
            using (var stream = new MemoryStream(data.ToArray()))
            {
                using (var bitmap = new Bitmap(stream))
                {
                    return new Bitmap(bitmap);
                }
            }
        }

        private static System.Drawing.Rectangle GetGhostscriptTrimCrop(PdfPageInfo pageInfo, int bitmapWidth, int bitmapHeight)
        {
            if (pageInfo?.Trimbox == null || bitmapWidth <= 0 || bitmapHeight <= 0)
                return new System.Drawing.Rectangle(0, 0, bitmapWidth, bitmapHeight);

            Box renderBox = pageInfo.Cropbox ?? pageInfo.Mediabox;
            if (renderBox == null || renderBox.width <= 0 || renderBox.height <= 0)
                return new System.Drawing.Rectangle(0, 0, bitmapWidth, bitmapHeight);

            double scaleX = bitmapWidth / renderBox.width;
            double scaleY = bitmapHeight / renderBox.height;

            double l = (pageInfo.Trimbox.left - renderBox.left) * scaleX;
            double b = (pageInfo.Trimbox.bottom - renderBox.bottom) * scaleY;
            double w = pageInfo.Trimbox.width * scaleX;
            double h = pageInfo.Trimbox.height * scaleY;

            int rotation = ((int)pageInfo.Rotate) % 360;
            if (rotation < 0)
                rotation += 360;

            System.Drawing.Rectangle crop;

            switch (rotation)
            {
                case 0:
                    crop = new System.Drawing.Rectangle(
                        (int)Math.Round(l),
                        (int)Math.Round(bitmapHeight - b - h),
                        (int)Math.Round(w),
                        (int)Math.Round(h)
                    );
                    break;

                case 90:
                    crop = new System.Drawing.Rectangle(
                        (int)Math.Round(b),
                        (int)Math.Round(l),
                        (int)Math.Round(h),
                        (int)Math.Round(w)
                    );
                    break;

                case 180:
                    crop = new System.Drawing.Rectangle(
                        (int)Math.Round(bitmapWidth - l - w),
                        (int)Math.Round(b),
                        (int)Math.Round(w),
                        (int)Math.Round(h)
                    );
                    break;

                case 270:
                    crop = new System.Drawing.Rectangle(
                        (int)Math.Round(bitmapWidth - b - h),
                        (int)Math.Round(bitmapHeight - l - w),
                        (int)Math.Round(h),
                        (int)Math.Round(w)
                    );
                    break;

                default:
                    crop = new System.Drawing.Rectangle(0, 0, bitmapWidth, bitmapHeight);
                    break;
            }

            System.Drawing.Rectangle bounds = new System.Drawing.Rectangle(0, 0, bitmapWidth, bitmapHeight);
            return System.Drawing.Rectangle.Intersect(crop, bounds);
        }

        private static double LimitPdfPreviewScale(double pageWidth, double pageHeight, double scale)
        {
            if (pageWidth <= 0 || pageHeight <= 0 || scale <= 0)
                return scale;

            double limitedScale = scale;

            double maxSideScale = Math.Min(MaxPreviewBitmapSide / pageWidth, MaxPreviewBitmapSide / pageHeight);
            if (maxSideScale > 0)
                limitedScale = Math.Min(limitedScale, maxSideScale);

            double maxPixelScale = Math.Sqrt(MaxPreviewBitmapPixels / (pageWidth * pageHeight));
            if (maxPixelScale > 0)
                limitedScale = Math.Min(limitedScale, maxPixelScale);

            return Math.Max(limitedScale, 1.0 / 72.0);
        }

        private static Box GetPdfiumRenderBox(PdfPageInfo pageInfo, double pdfiumPageWidth, double pdfiumPageHeight)
        {
            if (pageInfo?.Cropbox != null &&
                AreSameSize(pageInfo.Cropbox, pdfiumPageWidth, pdfiumPageHeight))
            {
                return pageInfo.Cropbox;
            }

            if (pageInfo?.Mediabox != null)
                return new Box
                {
                    left = 0,
                    bottom = 0,
                    width = pageInfo.Mediabox.width,
                    height = pageInfo.Mediabox.height
                };

            return new Box { left = 0, bottom = 0, width = pdfiumPageWidth, height = pdfiumPageHeight };
        }

        private static bool AreSameSize(Box box, double width, double height)
        {
            const double tolerance = 0.5;
            bool same = Math.Abs(box.width - width) <= tolerance &&
                        Math.Abs(box.height - height) <= tolerance;

            bool rotated = Math.Abs(box.width - height) <= tolerance &&
                           Math.Abs(box.height - width) <= tolerance;

            return same || rotated;
        }

        private static bool IsPdfiumSafePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || path.Length > 240)
                return false;

            return path.All(c => c <= 127);
        }

        private static string CreatePdfiumPreviewTempFile(FileInfo source)
        {
            string previewTempDir = Path.Combine(Path.GetTempPath(), "ActiveWorksPdfPreview");
            Directory.CreateDirectory(previewTempDir);

            string extension = string.IsNullOrWhiteSpace(source.Extension) ? ".pdf" : source.Extension;
            string tempPath = Path.Combine(previewTempDir, $"{Guid.NewGuid():N}{extension}");

            using (var input = new FileStream(source.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var output = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                input.CopyTo(output);
            }

            return tempPath;
        }

        private static void DeleteTempPreviewFile(string tempPath)
        {
            if (string.IsNullOrWhiteSpace(tempPath))
                return;

            try
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
            catch
            {
            }
        }

        public static int GetPageCount(string fullName)
        {
            // отримати кількість сторінок в pdf файлі
            using var p = new PDFlib();
            try
            {
                p.begin_document("", "");
                int indoc = p.open_pdi_document(fullName, "");
                int pageCount = (int)p.pcos_get_number(indoc, "length:pages");
                p.close_pdi_document(indoc);
                return pageCount;
            }
            catch (PDFlibException e)
            {
                LogException(e, nameof(GetPageCount));
                return 0;
            }
        }

        public static void GetPdfCreatorApp(IFileSystemInfoExt file)
        {
            #region [Use iText]
            try
            {
                using (var pdfReader = new PdfReader(file.FileInfo.FullName))
                {
                    using (var pdfDocument = new iText.Kernel.Pdf.PdfDocument(pdfReader))
                    {
                        PdfDocumentInfo documentInfo = pdfDocument.GetDocumentInfo();

                        // Get the standard metadata properties
                        //string author = documentInfo.GetAuthor();
                        //string title = documentInfo.GetTitle();
                        file.CreatorApp = documentInfo.GetCreator();
                        //string producer = documentInfo.GetProducer();
                    }
                }
            }
            catch (IOException)
            {

            }
            catch (Exception)
            {

            }
            #endregion



            #region [Use PDFLIB (evaluation mode)]

            //PDFlib p = null;
            //try
            //{
            //    p = new PDFlib();
            //    p.set_option("errorpolicy=return");
            //    int doc = p.open_pdi_document(file.FileInfo.FullName, "infomode=true");
            //    string objType = p.pcos_get_string(doc, "type:/Info/Creator");


            //    if (p.begin_document("hello.pdf", "") == -1)
            //    {
            //        Console.WriteLine("Error: {0}\n", p.get_errmsg());

            //    }
            //    if (objType == "string")
            //    {
            //        file.CreatorApp = p.pcos_get_string(doc, "/Info/Creator");
            //    }
            //    else
            //    {
            //        file.CreatorApp = string.Empty;
            //    }
            //    p.close_pdi_document(doc);
            //}
            //catch (PDFlibException ex)
            //{
            //    LogException(ex, "GetPdfCreatorApp");
            //}
            //finally
            //{
            //    p?.Dispose();
            //}
            #endregion
        }

        #region [Draw dimensions in pdf]
        public static void DrawDimensionsY(PDFlib p, int spot, double x, double y, double value)
        {
            if (value == 0) return;
            p.moveto(x * PdfHelper.mn, y * PdfHelper.mn);        // переместить курсор
            p.lineto(x * PdfHelper.mn, (y + value) * PdfHelper.mn); // нарисовать
            p.stroke();

            String txt = value.ToString();

            String cr_optlist = "fontname=Calibri fontsize=12 fillcolor={spot " + spot + " 1} encoding=unicode " +
            "leading=100% alignment=center";

            int tf = p.create_textflow(txt, cr_optlist);
            p.fit_textflow(tf, x * PdfHelper.mn, y * PdfHelper.mn, (x - 5) * PdfHelper.mn, (y + value) * PdfHelper.mn, "orientate=west");
            p.delete_textflow(tf);
        }

        public static void DrawDimensionsX(PDFlib p, int spot, double x, double y, double value)
        {
            if (value == 0) return;
            p.moveto(x * PdfHelper.mn, y * PdfHelper.mn);
            p.lineto((x + value) * PdfHelper.mn, y * PdfHelper.mn);
            p.stroke();

            String txt = value.ToString();
            String cr_optlist = "fontname=Calibri fontsize=12 fillcolor={spot " + spot + " 1} encoding=unicode " +
            "leading=100% alignment=center";
            int tf = p.create_textflow(txt, cr_optlist);
            p.fit_textflow(tf, x * PdfHelper.mn, y * PdfHelper.mn, (x + value) * PdfHelper.mn, (y + 5) * PdfHelper.mn, "");
            p.delete_textflow(tf);
        }
        #endregion
    }
}
