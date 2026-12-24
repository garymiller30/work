using System.Drawing;
using System.Windows.Forms;

namespace JobSpace.UC.PDF.Marks.ColorControlBar
{
    partial class Uc_ColorControlPalette
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.toolStrip1 = new ToolStrip();
            this.tsbAddRect = new ToolStripButton();
            this.tsbAddFigure = new ToolStripButton();
            this.tsbLoadFigure = new ToolStripButton();
            this.tsbCreateGroup = new ToolStripButton();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.tsbEdit = new ToolStripButton();
            this.tsbDelete = new ToolStripButton();
            this.toolStripSeparator2 = new ToolStripSeparator();
            this.tsbAddToBar = new ToolStripButton();
            this.pnlQuickRect = new Panel();
            this.lblQuickColor = new Label();
            this.cbQuickColor = new ComboBox();
            this.lblQuickTint = new Label();
            this.nudQuickTint = new NumericUpDown();
            this.btnQuickRectAdd = new Button();
            this.lbElements = new ListBox();

            this.toolStrip1.SuspendLayout();
            this.pnlQuickRect.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuickTint)).BeginInit();
            this.SuspendLayout();

            // toolStrip1
            this.toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new ToolStripItem[]
            {
                this.tsbAddRect,
                this.tsbAddFigure,
                this.tsbLoadFigure,
                this.tsbCreateGroup,
                this.toolStripSeparator1,
                this.tsbEdit,
                this.tsbDelete,
                this.toolStripSeparator2,
                this.tsbAddToBar
            });
            this.toolStrip1.Location = new Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new Size(460, 25);

            this.tsbAddRect.Text = "+ Плашка";
            this.tsbAddRect.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbAddFigure.Text = "+ Фігура";
            this.tsbAddFigure.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbLoadFigure.Text = "Шаблон фігури";
            this.tsbLoadFigure.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbCreateGroup.Text = "+ Група";
            this.tsbCreateGroup.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbEdit.Text = "Редагувати";
            this.tsbEdit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbDelete.Text = "Видалити";
            this.tsbDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            this.tsbAddToBar.Text = "→ В шкалу";
            this.tsbAddToBar.Font = new Font(this.Font, FontStyle.Bold);
            this.tsbAddToBar.DisplayStyle = ToolStripItemDisplayStyle.Text;

            // pnlQuickRect
            this.pnlQuickRect.Dock = DockStyle.Top;
            this.pnlQuickRect.Height = 34;
            this.pnlQuickRect.Padding = new Padding(6, 4, 6, 4);
            this.pnlQuickRect.BackColor = SystemColors.ControlLight;

            this.lblQuickColor.Text = "Колір:";
            this.lblQuickColor.AutoSize = true;
            this.lblQuickColor.Location = new Point(6, 9);

            this.cbQuickColor.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbQuickColor.Location = new Point(48, 6);
            this.cbQuickColor.Width = 150;

            this.lblQuickTint.Text = "Tint %:";
            this.lblQuickTint.AutoSize = true;
            this.lblQuickTint.Location = new Point(206, 9);

            this.nudQuickTint.Location = new Point(252, 6);
            this.nudQuickTint.Width = 55;
            this.nudQuickTint.Minimum = 0;
            this.nudQuickTint.Maximum = 100;
            this.nudQuickTint.Value = 100;

            this.btnQuickRectAdd.Text = "Додати плашку";
            this.btnQuickRectAdd.Location = new Point(315, 5);
            this.btnQuickRectAdd.Size = new Size(110, 24);

            this.pnlQuickRect.Controls.AddRange(new Control[]
            {
                this.lblQuickColor, this.cbQuickColor, this.lblQuickTint, this.nudQuickTint, this.btnQuickRectAdd
            });

            // lbElements
            this.lbElements.Dock = DockStyle.Fill;
            this.lbElements.DrawMode = DrawMode.OwnerDrawFixed;
            this.lbElements.ItemHeight = 36;
            this.lbElements.IntegralHeight = false;
            this.lbElements.SelectionMode = SelectionMode.MultiExtended;

            // Uc_ColorControlPalette
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.Controls.Add(this.lbElements);
            this.Controls.Add(this.pnlQuickRect);
            this.Controls.Add(this.toolStrip1);
            this.Name = "Uc_ColorControlPalette";
            this.Size = new Size(460, 280);

            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.pnlQuickRect.ResumeLayout(false);
            this.pnlQuickRect.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuickTint)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private ToolStrip toolStrip1;
        private ToolStripButton tsbAddRect;
        private ToolStripButton tsbAddFigure;
        private ToolStripButton tsbLoadFigure;
        private ToolStripButton tsbCreateGroup;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton tsbEdit;
        private ToolStripButton tsbDelete;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tsbAddToBar;
        private Panel pnlQuickRect;
        private Label lblQuickColor;
        private ComboBox cbQuickColor;
        private Label lblQuickTint;
        private NumericUpDown nudQuickTint;
        private Button btnQuickRectAdd;
        private ListBox lbElements;
    }
}
