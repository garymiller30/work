using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobSpace.Static.Pdf.Manipulation.Repeat
{
    public class PdfRepeatParamsBase
    {
        public int Count { get; set; } = 2;
        public PdfRepeatPagesMode Mode { get; set; } = PdfRepeatPagesMode.RepeatByCount;

    }

    public enum PdfRepeatPagesMode
    {
        RepeatByCount = 0,
        RepeatFromFileName = 1
    }
}
