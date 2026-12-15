using JobSpace.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Imposition.Models
{
    public class MarkColor
    {
        public static MarkColor Registration = new MarkColor
        {
            IsSpot = true,
            Name = "All",
            C = 100,
            M = 100,
            Y = 100,
            K = 100,
        };

        public static MarkColor White = new MarkColor
        {
            IsSpot = false,
            Name = "White",
            C = 0,
            M = 0,
            Y = 0,
            K = 0,
        };

        public static MarkColor ProofColor = new MarkColor
        {
            IsSpot = true,
            Name = "ProofColor",
            IsOverprint = true,
            C = 79,
            M = 0,
            Y = 44,
            K = 21
        };

        public static MarkColor Cyan = new MarkColor
        {
            C = 100,
            M = 0,
            Y = 0,
            K = 0,
            Name = "Cyan"
        };

        public static MarkColor Magenta  = new MarkColor
        {
            C = 0,
            M = 100,
            Y = 0,
            K = 0,
            Name = "Magenta"
        };

        public static MarkColor Yellow = new MarkColor
        {
            C = 0,
            M = 0,
            Y = 100,
            K = 0,
            Name = "Yellow"
        };

        public static MarkColor Black = new MarkColor
        {
            C = 0,
            M = 0,
            Y = 0,
            K = 100,
            Name = "Black"
        };

        public string Id { get;set;} = Guid.NewGuid().ToString();

        public bool IsSpot { get; set; } = false;
        public string Name { get; set; } = "Spot";
        public ColorTypeEnum ColorType { get; set; } = ColorTypeEnum.CMYK;
        public double C { get; set; } = 0;
        public double M { get; set; } = 0;
        public double Y { get; set; } = 0;
        public double K { get; set; } = 100;

        public double l { get; set; } = 0;
        public double a { get; set; } = 0;
        public double b { get; set; } = 0;

        public double Tint { get; set; } = 100;
        public double Opasity { get; set; } = 100;
        public bool IsOverprint { get; set; } = false;

        /// <summary>
        /// Чи є цей колір абстрактним слотом, який замінюється на фарби друкарського листа
        /// </summary>
        public bool IsDynamicSlot { get; set; } = false;

        /// <summary>
        /// Порядковий номер слота при підстановці фарб (0, 1, 2...)
        /// </summary>
        public int SlotIndex { get; set; } = 0;

        public MarkColor Clone(bool preserveId = false)
        {
            return new MarkColor
            {
                Id = preserveId ? Id : Guid.NewGuid().ToString(),
                IsSpot = IsSpot,
                Name = Name,
                ColorType = ColorType,
                C = C,
                M = M,
                Y = Y,
                K = K,
                l = l,
                a = a,
                b = b,
                Tint = Tint,
                Opasity = Opasity,
                IsOverprint = IsOverprint,
                IsDynamicSlot = IsDynamicSlot,
                SlotIndex = SlotIndex
            };
        }
    }
}
