using JobSpace.Models;
using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JobSpace.UserForms.PDF.ImposItems
{
    public partial class MarkColorControl : UserControl
    {
        TextMark _mark;
        MarkColor _color;

        public MarkColorControl()
        {
            InitializeComponent();
        }

        public void SetMark(TextMark mark)
        {
            _mark = mark;
            SetColor(_mark.Color);
        }

        public void SetColor(MarkColor color)
        {
            _color = color;
            if (_color == null) return;

            cb_isOverprint.Checked = _color.IsOverprint;
            cb_isSpot.Checked = _color.IsSpot;

            nud_c.Value = Math.Clamp((decimal)_color.C, nud_c.Minimum, nud_c.Maximum);
            nud_m.Value = Math.Clamp((decimal)_color.M, nud_m.Minimum, nud_m.Maximum);
            nud_y.Value = Math.Clamp((decimal)_color.Y, nud_y.Minimum, nud_y.Maximum);
            nud_k.Value = Math.Clamp((decimal)_color.K, nud_k.Minimum, nud_k.Maximum);

            tb_name.Text = _color.Name ?? string.Empty;

            tb_name.DataBindings.Clear();
            btn_selectPantone.DataBindings.Clear();
            tb_name.DataBindings.Add("Enabled", cb_isSpot, "Checked");
            btn_selectPantone.DataBindings.Add("Enabled", cb_isSpot, "Checked");
        }

        public void UpdateMark()
        {
            UpdateColor();
        }

        public void UpdateColor()
        {
            if (_color == null) return;

            _color.IsOverprint = cb_isOverprint.Checked;
            _color.IsSpot = cb_isSpot.Checked;
            _color.Name = tb_name.Text;
            _color.C = (double)nud_c.Value;
            _color.M = (double)nud_m.Value;
            _color.Y = (double)nud_y.Value;
            _color.K = (double)nud_k.Value;
        }

        private void btn_selectPantone_Click(object sender, EventArgs e)
        {
            using (var form = new FormSelectSpotColor())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    SetSpotColor(form.SelectedSpotColor);
                }
            }
        }

        private void SetSpotColor(PdfColorResult spot)
        {
            tb_name.Text = spot.Name;

            nud_c.Value = spot.C;
            nud_m.Value = spot.M;
            nud_y.Value = spot.Y;
            nud_k.Value = spot.K;
        }

        private void SetSpotColor(MarkColor spot)
        {
            tb_name.Text = spot.Name;
            nud_c.Value = (decimal)spot.C;
            nud_m.Value = (decimal)spot.M;
            nud_y.Value = (decimal)spot.Y;
            nud_k.Value = (decimal)spot.K;
        }

        private void nud_c_Click(object sender, EventArgs e)
        {
            ((NumericUpDown)sender).Select(0,( (NumericUpDown)sender).Text.Length);
        }

        private void btn_selectConst_Click(object sender, EventArgs e)
        {
            cms_selectConst.Show(btn_selectConst, new Point(0, btn_selectConst.Height));
        }

        private void allToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetSpotColor(MarkColor.Registration);
        }

        private void proofColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetSpotColor(MarkColor.ProofColor);
        }
    }

}
