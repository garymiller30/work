using Interfaces.Pdf.Imposition;
using JobSpace.Static.Pdf.Imposition.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JobSpace.Static.Pdf.Imposition.Services
{
    public static class SheetColorResolver
    {
        public static List<MarkColor> Resolve(ProductPart? productPart, TemplateSheet sheet, bool isFront)
        {
            if (productPart == null) return new List<MarkColor>();

            bool combineSides = sheet.SheetPlaceType == TemplateSheetPlaceType.WorkAndTurn
                             || sheet.SheetPlaceType == TemplateSheetPlaceType.WorkAndTumble;

            // 1. Якщо ProductPart.UsedColors вже заповнено вручну/зовні
            if (productPart.UsedColors?.Colors != null && productPart.UsedColors.Colors.Count > 0)
            {
                return productPart.UsedColors.Colors
                    .Where(c => c.MarkColor != null && (combineSides || (isFront ? c.IsFront : c.IsBack)))
                    .Select(c => c.MarkColor)
                    .ToList();
            }

            // 2. Авто-збір фарб із PDF-файлів, розміщених на відповідній стороні (або обох сторонах для WorkAndTurn/Tumble)
            var colorNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var page in sheet.TemplatePageContainer.TemplatePages)
            {
                if (combineSides || isFront)
                    CollectPageColors(productPart, page.Front.PrintIdx, colorNames);

                if (combineSides || !isFront)
                    CollectPageColors(productPart, page.Back.PrintIdx, colorNames);
            }

            return ConvertNamesToMarkColors(colorNames);
        }

        private static void CollectPageColors(ProductPart productPart, int printIdx, HashSet<string> target)
        {
            if (printIdx <= 0) return;
            int runIdx = printIdx - 1;
            if (runIdx < 0 || runIdx >= productPart.RunList.RunPages.Count) return;

            var runPage = productPart.RunList.RunPages[runIdx];
            var pdfFile = productPart.GetPdfFile(runPage);
            if (pdfFile == null) return;

            foreach (var color in pdfFile.GetOrScanUsedColors())
            {
                target.Add(color);
            }
        }

        private static List<MarkColor> ConvertNamesToMarkColors(HashSet<string> colorNames)
        {
            var result = new List<MarkColor>();
            bool hasC = false, hasM = false, hasY = false, hasK = false;
            var spots = new List<string>();

            foreach (var name in colorNames)
            {
                if (name.Equals("CMYK", StringComparison.OrdinalIgnoreCase))
                {
                    hasC = hasM = hasY = hasK = true;
                }
                else if (name.Equals("Cyan", StringComparison.OrdinalIgnoreCase) || name.Equals("C", StringComparison.OrdinalIgnoreCase))
                {
                    hasC = true;
                }
                else if (name.Equals("Magenta", StringComparison.OrdinalIgnoreCase) || name.Equals("M", StringComparison.OrdinalIgnoreCase))
                {
                    hasM = true;
                }
                else if (name.Equals("Yellow", StringComparison.OrdinalIgnoreCase) || name.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    hasY = true;
                }
                else if (name.Equals("Black", StringComparison.OrdinalIgnoreCase) || name.Equals("K", StringComparison.OrdinalIgnoreCase) || name.Equals("Gray", StringComparison.OrdinalIgnoreCase))
                {
                    hasK = true;
                }
                else if (!string.IsNullOrWhiteSpace(name))
                {
                    spots.Add(name);
                }
            }

            if (hasC) result.Add(MarkColor.Cyan.Clone());
            if (hasM) result.Add(MarkColor.Magenta.Clone());
            if (hasY) result.Add(MarkColor.Yellow.Clone());
            if (hasK) result.Add(MarkColor.Black.Clone());

            foreach (var spot in spots.OrderBy(s => s, StringComparer.OrdinalIgnoreCase))
            {
                result.Add(new MarkColor
                {
                    IsSpot = true,
                    Name = spot,
                    C = 50,
                    M = 0,
                    Y = 50,
                    K = 0
                });
            }

            return result;
        }
    }
}
