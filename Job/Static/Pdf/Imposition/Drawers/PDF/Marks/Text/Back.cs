using JobSpace.Static.Pdf.Common;
using JobSpace.Static.Pdf.Imposition.Drawers.PDF.Marks.Pdf;
using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.Static.Pdf.Imposition.Services;
using JobSpace.Static.Pdf.Imposition.Services.TextVariables;
using PDFlib_dotnet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Imposition.Drawers.PDF.Marks.Text
{
    public static partial class DrawTextMarks
    {
        public static void Back(PDFlib p, TemplateSheet sheet, MarksContainer marksContainer, bool foreground, GlobalImposParameters imposParameters)
        {
            foreach (var mark in marksContainer.Text.Where(x => x.Parameters.IsBack && x.Enable && x.IsForeground == foreground))
            {
                if (mark.Color.IsOverprint)
                {
                    p.save();
                    int gstate = p.create_gstate("overprintmode=1 overprintfill=true overprintstroke=true");
                    p.set_gstate(gstate);
                }

                StringToken stringToken = new StringToken(mark, imposParameters.TextVariables);
                int font = p.load_font(mark.FontName, "auto", "");
                p.setfont(font, mark.FontSize);

                double backAngle = mark.Angle;

                double text_width = GetPdfTextWidth(p, stringToken,font, mark.FontSize);

                double x = mark.Back.X * PdfHelper.mn;
                double y = mark.Back.Y * PdfHelper.mn;

                foreach (var token in stringToken.Tokens)
                {
                    MarkColor color = token.Color;

                    p.begin_layer(color.IsProofColor() ? imposParameters.PdfDrawParameters.LayerProof : 
                                                         imposParameters.PdfDrawParameters.LayerPrint);

                    string cmyk = $"cmyk {color.C / 100} {color.M / 100} {color.Y / 100} {color.K / 100}";
                    string fillColor = color.IsSpot
                        ? $"fillcolor={{spotname {{{color.Name}}} {color.Opasity / 100} {{{cmyk}}}}}"
                        : $"fillcolor={{{cmyk}}}";

                    p.fit_textline(token.Text, x, y, $"{fillColor} orientate={Commons.Orientate[backAngle]}");

                    double string_w = p.stringwidth(token.Text, font, mark.FontSize);

                    switch (backAngle)
                    {
                        case 0:
                            x += string_w;
                            break;
                        case 90:
                            y += string_w;
                            break;
                        case 180:
                            x -= string_w;
                            break;
                        case 270:
                            y -= string_w;
                            break;
                    }
                }
                if (mark.Color.IsOverprint) p.restore();
            }

            marksContainer.Containers.ForEach(x => DrawTextMarks.Back(p, sheet, x, foreground, imposParameters));

            p.begin_layer(imposParameters.PdfDrawParameters.LayerPrint);
        }

        public static double GetPdfTextWidth(PDFlib p, StringToken stringToken, int font, double fontSize)
        {
            double totalWidth = 0;
            foreach (var token in stringToken.Tokens)
            {
                totalWidth += p.stringwidth(token.Text, font, fontSize);
            }
            return totalWidth;
        }
    }
}
