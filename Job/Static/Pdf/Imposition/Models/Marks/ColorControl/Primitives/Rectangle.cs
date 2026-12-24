using JobSpace.Static.Pdf.Common;
using PDFlib_dotnet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives
{
    public class Rectangle : PrimitiveAbstract, IPrimitive
    {
        public PointD Coord { get; set; }
        public double W { get; set; }
        public double H { get; set; }

        public double Draw(PDFlib p,ColorPalette palette, double x, double y, double w, double h)
        {
            double rx = x + (Coord?.X ?? 0);
            double ry = y + (Coord?.Y ?? 0);
            double rw = W > 0 ? W : w;
            double rh = H > 0 ? H : h;

            PdfHelper.SetFillStroke(p, palette,this);
            p.rect(rx * PdfHelper.mn, ry * PdfHelper.mn, rw * PdfHelper.mn, rh * PdfHelper.mn);
            PdfHelper.CloseFillStroke(p, palette, this);

            return x+w;
        }
    }
}
