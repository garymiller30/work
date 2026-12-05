using JobSpace.Static.Pdf.Manipulation.Repeat;
using JobSpace.Static.Pdf.Manipulation.Repeat.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JobSpace.Dlg
{
    public partial class FormInputCountPages : Form
    {

        public PdfRepeatPagesParams Params { get; set; } = new PdfRepeatPagesParams();

        public FormInputCountPages()
        {
            InitializeComponent();
            DialogResult = DialogResult.Cancel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Params.Count = (int)numericUpDown1.Value;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void kryptonRadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Params.Mode = PdfRepeatPagesMode.RepeatByCount;
        }

        private void kryptonRadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Params.Mode = PdfRepeatPagesMode.RepeatFromFileName;
        }
    }
}
