using JobSpace.Static.Pdf.Common;
using JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives;
using JobSpace.Static.Pdf.Imposition.Services;
using Org.BouncyCastle.Crypto.Modes;
using PDFlib_dotnet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Imposition.Models.Marks
{
    public enum ColorControlWidthMode
    {
        Static,
        DynamicSheet,
        DynamicSubject
    }

    public class ColorControlBar : MarkAbstract
    {

        public static JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            WriteIndented = false,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers =
        {
            ti =>
            {
                if (ti.Type == typeof(IPrimitive))
                {
                    ti.PolymorphismOptions = new JsonPolymorphismOptions
                    {
                        TypeDiscriminatorPropertyName = "$type",
                        //WriteDiscriminatorOnWrite = true,
                        IgnoreUnrecognizedTypeDiscriminators = true,
                        DerivedTypes =
                        {
                            new JsonDerivedType(typeof(Triangle), "triangle"),
                            new JsonDerivedType(typeof(Rectangle), "rectangle"),
                            new JsonDerivedType(typeof(Line), "line"),
                            new JsonDerivedType(typeof(Circle), "circle"),
                            new JsonDerivedType(typeof(Figure), "figure"),
                            new JsonDerivedType(typeof(Group), "group"),
                        }
                    };
                }
            }
        }
            }
        };

        public ColorControlWidthMode WidthMode { get; set; } = ColorControlWidthMode.Static;
        public TextMarkParameters Parameters { get; set; } = new TextMarkParameters();
        public List<string> RowElementsId { get; set; } = new List<string>();

        [JsonIgnore]
        public double EffectiveWidth { get; set; }

        public double Width { get => Palette.GetWidth(RowElementsId); }
        public double Height { get => Palette.DefaultHeight; }

        public ColorPalette Palette { get; set; }

        public ColorControlBar()
        {
            Name = "Color Control Bar";
            Palette = new ColorPalette();
        }

        public override double GetW(TextVariablesService? textVariablesService)
        {
            return EffectiveWidth > 0 ? EffectiveWidth : Width;
        }

        public override double GetH(TextVariablesService? textVariablesService)
        {
            return Height;
        }

        public double GetBackAngle(Interfaces.Pdf.Imposition.TemplateSheetPlaceType placeType)
        {
            return placeType switch
            {
                Interfaces.Pdf.Imposition.TemplateSheetPlaceType.SingleSide => Angle,
                Interfaces.Pdf.Imposition.TemplateSheetPlaceType.Sheetwise or
                Interfaces.Pdf.Imposition.TemplateSheetPlaceType.WorkAndTurn => Angle switch
                {
                    90 => 270,
                    270 => 90,
                    _ => Angle
                },
                Interfaces.Pdf.Imposition.TemplateSheetPlaceType.WorkAndTumble => Angle switch
                {
                    0 => 180,
                    180 => 0,
                    _ => Angle
                },
                _ => Angle
            };
        }
        public void Add(Group group)
        {
            RowElementsId.Add(group.Id);
        }

        public void Add(Triangle triangle)
        {
            RowElementsId.Add(triangle.Id);
        }

        public void Add(string colorId)
        {

            var rect = Palette.CreateRectangle(colorId);

            RowElementsId.Add(rect.Id);
        }

        public void Add(string colorId, double tint)
        {
            var rect = Palette.CreateRectangle(colorId, tint);
            RowElementsId.Add(rect.Id);
        }

        public void Add(IPrimitive figure)
        {
            RowElementsId.Add(figure.Id);
        }

        public void Draw(PDFlib p, PointD startCoord)
        {
            Draw(p, startCoord, null, 0);
        }

        public void Draw(PDFlib p, PointD startCoord, double? maxWidth, double angle)
        {
            double patternW = Width;
            double h = Palette.DefaultHeight;
            if (patternW <= 0 || h <= 0 || RowElementsId.Count == 0) return;

            double drawW = maxWidth.HasValue && maxWidth.Value > 0 ? maxWidth.Value : patternW;

            p.save();

            // Трансформація для повороту навколо нижнього лівого кута bounding-box (startCoord)
            switch (angle)
            {
                case 90:
                    p.translate((startCoord.X + h) * PdfHelper.mn, startCoord.Y * PdfHelper.mn);
                    p.rotate(90);
                    break;
                case 180:
                    p.translate((startCoord.X + drawW) * PdfHelper.mn, (startCoord.Y + h) * PdfHelper.mn);
                    p.rotate(180);
                    break;
                case 270:
                    p.translate(startCoord.X * PdfHelper.mn, (startCoord.Y + drawW) * PdfHelper.mn);
                    p.rotate(270);
                    break;
                default:
                    p.translate(startCoord.X * PdfHelper.mn, startCoord.Y * PdfHelper.mn);
                    break;
            }

            if (WidthMode != ColorControlWidthMode.Static && maxWidth.HasValue && maxWidth.Value > 0)
            {
                p.rect(0, 0, drawW * PdfHelper.mn, h * PdfHelper.mn);
                p.clip();
            }

            double x = 0;
            double w = Palette.DefaultWidth;
            int safety = 0;

            do
            {
                foreach (var item in RowElementsId)
                {
                    IPrimitive prim = Palette.GetElementById(item);
                    if (prim != null)
                    {
                        x = prim.Draw(p, Palette, x, 0, w, h);
                    }
                }
                safety++;
            }
            while (WidthMode != ColorControlWidthMode.Static && maxWidth.HasValue && x < drawW && safety < 500);

            p.restore();
        }


        public static ColorControlBar CreateTest()
        {
            var ccb = new ColorControlBar();

            double defW = ccb.Palette.DefaultWidth;
            double defH = ccb.Palette.DefaultHeight;

            var colorW = ccb.Palette.AddBaseColor(MarkColor.White);
            var colorC = ccb.Palette.AddBaseColor(MarkColor.Cyan);
            var colorM = ccb.Palette.AddBaseColor(MarkColor.Magenta);
            var colorY = ccb.Palette.AddBaseColor(MarkColor.Yellow);
            var colorK = ccb.Palette.AddBaseColor(MarkColor.Black);
            var colorReg = ccb.Palette.AddBaseColor(MarkColor.Registration);
            var proof = ccb.Palette.AddBaseColor(MarkColor.ProofColor);
            var colorDarkGrey = ccb.Palette.AddBaseColor(new MarkColor { C = 50, M = 40, Y = 40, K = 0 });
            var colorLightGrey = ccb.Palette.AddBaseColor(new MarkColor { C = 25, M = 19, Y = 19, K = 0 });


            var groupCMYK = ccb.Palette.GroupAdd();

            groupCMYK.Add(colorC, colorM, colorY, colorK);

            var groupC = ccb.Palette.GroupAdd();
            groupC.Add(colorC, 40);
            groupC.Add(colorC, 80);

            var groupM = ccb.Palette.GroupAdd();
            groupM.Add(colorM, 40);
            groupM.Add(colorM, 80);

            var groupY = ccb.Palette.GroupAdd();
            groupY.Add(colorY, 40);
            groupY.Add(colorY, 80);

            // намалюємо хрест
            Figure registration = ccb.Palette.CreateFigure();
            registration.Primitives = new List<IPrimitive>
                {
                    new Line()
                    {
                        From = new PointD ( x : 0, y : ccb.Palette.DefaultHeight / 2 ),
                        To = new PointD ( x : ccb.Palette.DefaultWidth, y: ccb.Palette.DefaultHeight / 2 ),
                        StrokeId = colorReg
                    },
                    new Line()
                    {
                        From = new PointD (ccb.Palette.DefaultWidth / 2,  0 ),
                        To = new PointD (ccb.Palette.DefaultWidth / 2, ccb.Palette.DefaultHeight ),
                        StrokeId = colorReg
                    },
                     new Circle
                     {
                         Center = new PointD (ccb.Palette.DefaultWidth / 2, ccb.Palette.DefaultHeight / 2 ),
                         Radius = 2,
                         StrokeId = colorReg
                     }
                };


            Figure darkGrey = ccb.Palette.CreateFigure(new Triangle()
            {
                FillId = colorDarkGrey,
                Point1 = new PointD ( 0,  0 ),
                Point2 = new PointD (ccb.Palette.DefaultWidth,  0 ),
                Point3 = new PointD (  0,  ccb.Palette.DefaultHeight - 0.5 )
            },
                    new Triangle()
                    {
                        FillId = colorK,
                        Tint = 50,
                        Point1 = new PointD (0, ccb.Palette.DefaultHeight - 0.5 ),
                        Point2 = new PointD (ccb.Palette.DefaultWidth,  0 ),
                        Point3 = new PointD (ccb.Palette.DefaultWidth, ccb.Palette.DefaultHeight - 0.5 )
                    });

            Figure lightGrey = ccb.Palette.CreateFigure(
                new Triangle()
                {
                    FillId = colorLightGrey,
                    Point1 = new PointD (0, 0),
                    Point2 = new PointD (ccb.Palette.DefaultWidth, 0 ),
                    Point3 = new PointD (ccb.Palette.DefaultWidth, ccb.Palette.DefaultHeight - 0.5 )
                },
                new Triangle()
                {
                    FillId = colorK,
                    Tint = 25,
                    Point1 = new PointD (0,  0 ),
                    Point2 = new PointD (0, ccb.Palette.DefaultHeight - 0.5 ),
                    Point3 = new PointD (ccb.Palette.DefaultWidth, ccb.Palette.DefaultHeight - 0.5 )
                }
            );
            Figure rozetkaC = ccb.Palette.CreateFigure(
                    new Triangle(0, 0, defW / 2, defW / 2, 0, 0.96) { FillId = colorC },
                    new Triangle(0, 1.65, defW / 2, defW / 2, 0, 2.2) { FillId = colorC },
                    new Triangle(0, 2.75, defW / 2, defW / 2, 0, 3.33) { FillId = colorC },
                    new Triangle(0, 3.93, defW / 2, defW / 2, 0, 4.58) { FillId = colorC },
                    new Triangle(0, 5.5, defW / 2, defW / 2, 0.96, 5.5) { FillId = colorC },
                    new Triangle(1.65, 5.5, defW / 2, defW / 2, 2.2, 5.5) { FillId = colorC },
                    new Triangle(2.75, 5.5, defW / 2, defW / 2, 3.33, 5.5) { FillId = colorC },
                    new Triangle(3.93, 5.5, defW / 2, defW / 2, 4.58, 5.5) { FillId = colorC },
                    new Triangle(5.5, 5.5, defW / 2, defW / 2, 5.5, 4.54) { FillId = colorC },
                    new Triangle(5.5, 3.84, defW / 2, defW / 2, 5.5, 3.3) { FillId = colorC },
                    new Triangle(5.5, 2.75, defW / 2, defW / 2, 5.5, 2.16) { FillId = colorC },
                    new Triangle(5.5, 1.56, defW / 2, defW / 2, 5.5, 0.91) { FillId = colorC },
                    new Triangle(5.5, 0, defW / 2, defW / 2, 4.54, 0) { FillId = colorC },
                    new Triangle(3.84, 0, defW / 2, defW / 2, 3.3, 0) { FillId = colorC },
                    new Triangle(2.75, 0, defW / 2, defW / 2, 2.16, 0) { FillId = colorC },
                    new Triangle(1.56, 0, defW / 2, defW / 2, 0.91, 0) { FillId = colorC }
            );
            Figure rozetkaM = ccb.Palette.CreateFigure(rozetkaC, colorM);
            Figure rozetkaY = ccb.Palette.CreateFigure(rozetkaC, colorY);
            Figure rozetkaK = ccb.Palette.CreateFigure(rozetkaC, colorK);

            var groupGrayControl = ccb.Palette.GroupAdd();
            groupGrayControl.Add(darkGrey, lightGrey);

            ccb.Add(registration);
            ccb.Add(colorW);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(groupC);
            ccb.Add(rozetkaC);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(groupM);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(rozetkaM);
            ccb.Add(colorW);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(groupY);
            ccb.Add(registration);
            ccb.Add(colorK, 40);
            ccb.Add(darkGrey);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(colorK, 80);
            ccb.Add(rozetkaY);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(groupC);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(rozetkaK);
            ccb.Add(groupM);
            ccb.Add(groupCMYK);
            ccb.Add(groupGrayControl);
            ccb.Add(groupCMYK);
            ccb.Add(colorW);
            ccb.Add(registration);

            ccb.Palette.ReplaceColor(colorC, MarkColor.ProofColor);

            ccb.SaveToJson("!test.json");
            var ccb_copy = ccb.LoadFromJson("!test.json");
            PointD startCoord = new PointD();

            using (PDFlib p = new PDFlib())
            {
                var doc = p.begin_document("!test.pdf", "");
                p.begin_page_ext(ccb.Width * PdfHelper.mn, ccb.Height * PdfHelper.mn, "");
                ccb.Draw(p, startCoord);
                p.end_page_ext("");
                p.end_document("");
            }


            return ccb;

        }

        public void ReplaceColor(MarkColor colorC, MarkColor proof)
        {

        }

        public ColorControlBar Clone()
        {
            var json = JsonSerializer.Serialize(this, SerializerOptions);
            return JsonSerializer.Deserialize<ColorControlBar>(json, SerializerOptions) ?? new ColorControlBar();
        }

        /// <summary>
        /// Повертає копію шкали з підставленими реальними фарбами друкарського листа у динамічні слоти.
        /// Якщо фарб менше ніж слотів — залишкові слоти стають білими.
        /// </summary>
        public ColorControlBar ApplySheetColors(IEnumerable<MarkColor> sheetColors)
        {
            var copy = Clone();
            var incoming = (sheetColors ?? Enumerable.Empty<MarkColor>()).ToList();

            var slots = copy.Palette.BaseColors
                .Where(c => c.IsDynamicSlot)
                .OrderBy(c => c.SlotIndex)
                .ToList();

            for (int i = 0; i < slots.Count; i++)
            {
                var target = i < incoming.Count ? incoming[i] : MarkColor.White;
                copy.Palette.ReplaceColor(slots[i].Id, target);
            }

            return copy;
        }

        public static ColorControlBar CreateDefaultTemplate()
        {
            var ccb = new ColorControlBar { Name = "CMYK Standard" };

            var slotC = MarkColor.Cyan.Clone(); slotC.IsDynamicSlot = true; slotC.SlotIndex = 0; slotC.Name = "Slot 1 (C)";
            var slotM = MarkColor.Magenta.Clone(); slotM.IsDynamicSlot = true; slotM.SlotIndex = 1; slotM.Name = "Slot 2 (M)";
            var slotY = MarkColor.Yellow.Clone(); slotY.IsDynamicSlot = true; slotY.SlotIndex = 2; slotY.Name = "Slot 3 (Y)";
            var slotK = MarkColor.Black.Clone(); slotK.IsDynamicSlot = true; slotK.SlotIndex = 3; slotK.Name = "Slot 4 (K)";

            var cId = ccb.Palette.AddBaseColor(slotC);
            var mId = ccb.Palette.AddBaseColor(slotM);
            var yId = ccb.Palette.AddBaseColor(slotY);
            var kId = ccb.Palette.AddBaseColor(slotK);

            ccb.Palette.AddBaseColor(MarkColor.White.Clone());
            ccb.Palette.AddBaseColor(MarkColor.Registration.Clone());

            var groupCmyk = ccb.Palette.GroupAdd();
            groupCmyk.Name = "CMYK 100%";
            groupCmyk.Add(cId, mId, yId, kId);

            ccb.Add(groupCmyk);

            return ccb;
        }

        public void SaveToJson(string fileName)
        {
            var dir = Path.GetDirectoryName(fileName);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var json = JsonSerializer.Serialize(this, SerializerOptions);
            File.WriteAllText(fileName, json);
        }

        public static ColorControlBar LoadBarFromJson(string fileName)
        {
            var json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<ColorControlBar>(json, SerializerOptions) ?? new ColorControlBar();
        }

        public ColorControlBar LoadFromJson(string fileName)
        {
            return LoadBarFromJson(fileName);
        }

        public static void SaveFigureTemplate(Figure figure, string fileName)
        {
            var dir = Path.GetDirectoryName(fileName);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var json = JsonSerializer.Serialize(figure, SerializerOptions);
            File.WriteAllText(fileName, json);
        }

        public static Figure? LoadFigureTemplate(string fileName)
        {
            if (!File.Exists(fileName)) return null;
            var json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<Figure>(json, SerializerOptions);
        }
    }
}
