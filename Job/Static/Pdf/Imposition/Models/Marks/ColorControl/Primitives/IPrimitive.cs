using PDFlib_dotnet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type", IgnoreUnrecognizedTypeDiscriminators = true)]
    [JsonDerivedType(typeof(Triangle), "triangle")]
    [JsonDerivedType(typeof(Rectangle), "rectangle")]
    [JsonDerivedType(typeof(Line), "line")]
    [JsonDerivedType(typeof(Circle), "circle")]
    [JsonDerivedType(typeof(Figure), "figure")]
    [JsonDerivedType(typeof(Group), "group")]
    public interface IPrimitive
    {
        string Id { get; set; }
        double Draw(PDFlib p,ColorPalette palette, double x, double y, double w, double h);
    }
}
