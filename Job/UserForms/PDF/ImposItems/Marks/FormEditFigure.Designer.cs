using System;
using System.Drawing;
using System.Windows.Forms;

namespace JobSpace.UserForms.PDF.ImposItems.Marks
{
    partial class FormEditFigure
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
            components = new System.ComponentModel.Container();
            splitMain = new SplitContainer();
            pnlCanvasHost = new Panel();
            pnlCanvas = new DoubleBufferedPanel();
            pnlTopName = new Panel();
            lblName = new Label();
            tbName = new TextBox();
            btnPresets = new Button();
            gbProps = new GroupBox();
            tlpProps = new TableLayoutPanel();
            nudY3 = new NumericUpDown();
            lblFill = new Label();
            cbFill = new ComboBox();
            lblStroke = new Label();
            cbStroke = new ComboBox();
            lblTint = new Label();
            nudTint = new NumericUpDown();
            lblStrokeW = new Label();
            nudStrokeW = new NumericUpDown();
            lblX1 = new Label();
            nudX1 = new NumericUpDown();
            lblY1 = new Label();
            nudY1 = new NumericUpDown();
            lblX2 = new Label();
            nudX2 = new NumericUpDown();
            lblY2 = new Label();
            nudY2 = new NumericUpDown();
            lblX3 = new Label();
            nudX3 = new NumericUpDown();
            lblY3 = new Label();
            pnlRightTop = new Panel();
            lbPrimitives = new ListBox();
            pnlPrimButtons = new FlowLayoutPanel();
            btnAddLine = new Button();
            btnAddCircle = new Button();
            btnAddRect = new Button();
            btnAddTriangle = new Button();
            btnRemovePrim = new Button();
            btnPrimUp = new Button();
            btnPrimDown = new Button();
            cmsPresets = new ContextMenuStrip(components);
            miPresetReg = new ToolStripMenuItem();
            miPresetRosette = new ToolStripMenuItem();
            miPresetGray = new ToolStripMenuItem();
            pnlBottom = new Panel();
            btnLoadTemplate = new Button();
            btnSaveTemplate = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlCanvasHost.SuspendLayout();
            pnlTopName.SuspendLayout();
            gbProps.SuspendLayout();
            tlpProps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudY3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTint).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStrokeW).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudX1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudY1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudX2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudY2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudX3).BeginInit();
            pnlRightTop.SuspendLayout();
            pnlPrimButtons.SuspendLayout();
            cmsPresets.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 0);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(pnlCanvasHost);
            splitMain.Panel1.Controls.Add(pnlTopName);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(gbProps);
            splitMain.Panel2.Controls.Add(pnlRightTop);
            splitMain.Size = new Size(1207, 529);
            splitMain.SplitterDistance = 569;
            splitMain.TabIndex = 1;
            // 
            // pnlCanvasHost
            // 
            pnlCanvasHost.Controls.Add(pnlCanvas);
            pnlCanvasHost.Dock = DockStyle.Fill;
            pnlCanvasHost.Location = new Point(0, 36);
            pnlCanvasHost.Name = "pnlCanvasHost";
            pnlCanvasHost.Padding = new Padding(12);
            pnlCanvasHost.Size = new Size(569, 493);
            pnlCanvasHost.TabIndex = 0;
            // 
            // pnlCanvas
            // 
            pnlCanvas.BackColor = Color.WhiteSmoke;
            pnlCanvas.BorderStyle = BorderStyle.FixedSingle;
            pnlCanvas.Dock = DockStyle.Fill;
            pnlCanvas.Location = new Point(12, 12);
            pnlCanvas.Name = "pnlCanvas";
            pnlCanvas.Size = new Size(545, 469);
            pnlCanvas.TabIndex = 0;
            // 
            // pnlTopName
            // 
            pnlTopName.Controls.Add(lblName);
            pnlTopName.Controls.Add(tbName);
            pnlTopName.Controls.Add(btnPresets);
            pnlTopName.Dock = DockStyle.Top;
            pnlTopName.Location = new Point(0, 0);
            pnlTopName.Name = "pnlTopName";
            pnlTopName.Padding = new Padding(8, 6, 8, 4);
            pnlTopName.Size = new Size(569, 36);
            pnlTopName.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(8, 10);
            lblName.Name = "lblName";
            lblName.Size = new Size(42, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Назва:";
            // 
            // tbName
            // 
            tbName.Location = new Point(60, 7);
            tbName.Name = "tbName";
            tbName.Size = new Size(200, 23);
            tbName.TabIndex = 1;
            // 
            // btnPresets
            // 
            btnPresets.Location = new Point(270, 6);
            btnPresets.Name = "btnPresets";
            btnPresets.Size = new Size(140, 24);
            btnPresets.TabIndex = 2;
            btnPresets.Text = "Шаблонні фігури ▾";
            // 
            // gbProps
            // 
            gbProps.Controls.Add(tlpProps);
            gbProps.Dock = DockStyle.Fill;
            gbProps.Location = new Point(0, 180);
            gbProps.Name = "gbProps";
            gbProps.Size = new Size(634, 349);
            gbProps.TabIndex = 0;
            gbProps.TabStop = false;
            gbProps.Text = "Властивості примітиву (мм)";
            // 
            // tlpProps
            // 
            tlpProps.ColumnCount = 4;
            tlpProps.ColumnStyles.Add(new ColumnStyle());
            tlpProps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpProps.ColumnStyles.Add(new ColumnStyle());
            tlpProps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpProps.Controls.Add(nudY3, 3, 4);
            tlpProps.Controls.Add(lblFill, 0, 0);
            tlpProps.Controls.Add(cbFill, 1, 0);
            tlpProps.Controls.Add(lblStroke, 2, 0);
            tlpProps.Controls.Add(cbStroke, 3, 0);
            tlpProps.Controls.Add(lblTint, 0, 1);
            tlpProps.Controls.Add(nudTint, 1, 1);
            tlpProps.Controls.Add(lblStrokeW, 2, 1);
            tlpProps.Controls.Add(nudStrokeW, 3, 1);
            tlpProps.Controls.Add(lblX1, 0, 2);
            tlpProps.Controls.Add(nudX1, 1, 2);
            tlpProps.Controls.Add(lblY1, 2, 2);
            tlpProps.Controls.Add(nudY1, 3, 2);
            tlpProps.Controls.Add(lblX2, 0, 3);
            tlpProps.Controls.Add(nudX2, 1, 3);
            tlpProps.Controls.Add(lblY2, 2, 3);
            tlpProps.Controls.Add(nudY2, 3, 3);
            tlpProps.Controls.Add(lblX3, 0, 4);
            tlpProps.Controls.Add(nudX3, 1, 4);
            tlpProps.Controls.Add(lblY3, 2, 4);
            tlpProps.Dock = DockStyle.Fill;
            tlpProps.Location = new Point(3, 19);
            tlpProps.Name = "tlpProps";
            tlpProps.Padding = new Padding(6);
            tlpProps.RowCount = 6;
            tlpProps.RowStyles.Add(new RowStyle());
            tlpProps.RowStyles.Add(new RowStyle());
            tlpProps.RowStyles.Add(new RowStyle());
            tlpProps.RowStyles.Add(new RowStyle());
            tlpProps.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpProps.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpProps.Size = new Size(628, 327);
            tlpProps.TabIndex = 0;
            // 
            // nudY3
            // 
            nudY3.Location = new Point(375, 125);
            nudY3.Name = "nudY3";
            nudY3.Size = new Size(120, 23);
            nudY3.TabIndex = 20;
            // 
            // lblFill
            // 
            lblFill.Anchor = AnchorStyles.Left;
            lblFill.AutoSize = true;
            lblFill.Location = new Point(9, 13);
            lblFill.Name = "lblFill";
            lblFill.Size = new Size(55, 15);
            lblFill.TabIndex = 0;
            lblFill.Text = "Заливка:";
            // 
            // cbFill
            // 
            cbFill.Dock = DockStyle.Fill;
            cbFill.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFill.Location = new Point(70, 9);
            cbFill.Name = "cbFill";
            cbFill.Size = new Size(244, 23);
            cbFill.TabIndex = 1;
            // 
            // lblStroke
            // 
            lblStroke.Anchor = AnchorStyles.Left;
            lblStroke.AutoSize = true;
            lblStroke.Location = new Point(320, 13);
            lblStroke.Name = "lblStroke";
            lblStroke.Size = new Size(49, 15);
            lblStroke.TabIndex = 2;
            lblStroke.Text = "Контур:";
            // 
            // cbStroke
            // 
            cbStroke.Dock = DockStyle.Fill;
            cbStroke.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStroke.Location = new Point(375, 9);
            cbStroke.Name = "cbStroke";
            cbStroke.Size = new Size(244, 23);
            cbStroke.TabIndex = 3;
            // 
            // lblTint
            // 
            lblTint.Anchor = AnchorStyles.Left;
            lblTint.AutoSize = true;
            lblTint.Location = new Point(9, 42);
            lblTint.Name = "lblTint";
            lblTint.Size = new Size(44, 15);
            lblTint.TabIndex = 4;
            lblTint.Text = "Tint %:";
            // 
            // nudTint
            // 
            nudTint.Dock = DockStyle.Fill;
            nudTint.Location = new Point(70, 38);
            nudTint.Name = "nudTint";
            nudTint.Size = new Size(244, 23);
            nudTint.TabIndex = 5;
            nudTint.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblStrokeW
            // 
            lblStrokeW.Anchor = AnchorStyles.Left;
            lblStrokeW.AutoSize = true;
            lblStrokeW.Location = new Point(320, 42);
            lblStrokeW.Name = "lblStrokeW";
            lblStrokeW.Size = new Size(44, 15);
            lblStrokeW.TabIndex = 6;
            lblStrokeW.Text = "Товщ.:";
            // 
            // nudStrokeW
            // 
            nudStrokeW.DecimalPlaces = 2;
            nudStrokeW.Dock = DockStyle.Fill;
            nudStrokeW.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            nudStrokeW.Location = new Point(375, 38);
            nudStrokeW.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudStrokeW.Name = "nudStrokeW";
            nudStrokeW.Size = new Size(244, 23);
            nudStrokeW.TabIndex = 7;
            // 
            // lblX1
            // 
            lblX1.Anchor = AnchorStyles.Left;
            lblX1.AutoSize = true;
            lblX1.Location = new Point(9, 71);
            lblX1.Name = "lblX1";
            lblX1.Size = new Size(23, 15);
            lblX1.TabIndex = 8;
            lblX1.Text = "X1:";
            // 
            // nudX1
            // 
            nudX1.Location = new Point(70, 67);
            nudX1.Name = "nudX1";
            nudX1.Size = new Size(120, 23);
            nudX1.TabIndex = 9;
            // 
            // lblY1
            // 
            lblY1.Anchor = AnchorStyles.Left;
            lblY1.AutoSize = true;
            lblY1.Location = new Point(320, 71);
            lblY1.Name = "lblY1";
            lblY1.Size = new Size(23, 15);
            lblY1.TabIndex = 10;
            lblY1.Text = "Y1:";
            // 
            // nudY1
            // 
            nudY1.Location = new Point(375, 67);
            nudY1.Name = "nudY1";
            nudY1.Size = new Size(120, 23);
            nudY1.TabIndex = 11;
            // 
            // lblX2
            // 
            lblX2.Anchor = AnchorStyles.Left;
            lblX2.AutoSize = true;
            lblX2.Location = new Point(9, 100);
            lblX2.Name = "lblX2";
            lblX2.Size = new Size(23, 15);
            lblX2.TabIndex = 12;
            lblX2.Text = "X2:";
            // 
            // nudX2
            // 
            nudX2.Location = new Point(70, 96);
            nudX2.Name = "nudX2";
            nudX2.Size = new Size(120, 23);
            nudX2.TabIndex = 13;
            // 
            // lblY2
            // 
            lblY2.Anchor = AnchorStyles.Left;
            lblY2.AutoSize = true;
            lblY2.Location = new Point(320, 100);
            lblY2.Name = "lblY2";
            lblY2.Size = new Size(23, 15);
            lblY2.TabIndex = 14;
            lblY2.Text = "Y2:";
            // 
            // nudY2
            // 
            nudY2.Location = new Point(375, 96);
            nudY2.Name = "nudY2";
            nudY2.Size = new Size(120, 23);
            nudY2.TabIndex = 15;
            // 
            // lblX3
            // 
            lblX3.Anchor = AnchorStyles.Left;
            lblX3.AutoSize = true;
            lblX3.Location = new Point(9, 124);
            lblX3.Name = "lblX3";
            lblX3.Size = new Size(23, 15);
            lblX3.TabIndex = 16;
            lblX3.Text = "X3:";
            // 
            // nudX3
            // 
            nudX3.Location = new Point(70, 125);
            nudX3.Name = "nudX3";
            nudX3.Size = new Size(120, 23);
            nudX3.TabIndex = 17;
            // 
            // lblY3
            // 
            lblY3.Anchor = AnchorStyles.Left;
            lblY3.AutoSize = true;
            lblY3.Location = new Point(320, 124);
            lblY3.Name = "lblY3";
            lblY3.Size = new Size(23, 15);
            lblY3.TabIndex = 18;
            lblY3.Text = "Y3:";
            // 
            // pnlRightTop
            // 
            pnlRightTop.Controls.Add(lbPrimitives);
            pnlRightTop.Controls.Add(pnlPrimButtons);
            pnlRightTop.Dock = DockStyle.Top;
            pnlRightTop.Location = new Point(0, 0);
            pnlRightTop.Name = "pnlRightTop";
            pnlRightTop.Size = new Size(634, 180);
            pnlRightTop.TabIndex = 1;
            // 
            // lbPrimitives
            // 
            lbPrimitives.Dock = DockStyle.Fill;
            lbPrimitives.Location = new Point(0, 62);
            lbPrimitives.Name = "lbPrimitives";
            lbPrimitives.Size = new Size(634, 118);
            lbPrimitives.TabIndex = 0;
            // 
            // pnlPrimButtons
            // 
            pnlPrimButtons.Controls.Add(btnAddLine);
            pnlPrimButtons.Controls.Add(btnAddCircle);
            pnlPrimButtons.Controls.Add(btnAddRect);
            pnlPrimButtons.Controls.Add(btnAddTriangle);
            pnlPrimButtons.Controls.Add(btnRemovePrim);
            pnlPrimButtons.Controls.Add(btnPrimUp);
            pnlPrimButtons.Controls.Add(btnPrimDown);
            pnlPrimButtons.Dock = DockStyle.Top;
            pnlPrimButtons.Location = new Point(0, 0);
            pnlPrimButtons.Name = "pnlPrimButtons";
            pnlPrimButtons.Padding = new Padding(4);
            pnlPrimButtons.Size = new Size(634, 62);
            pnlPrimButtons.TabIndex = 1;
            // 
            // btnAddLine
            // 
            btnAddLine.Location = new Point(7, 7);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Size = new Size(70, 24);
            btnAddLine.TabIndex = 0;
            btnAddLine.Text = "+ Лінія";
            // 
            // btnAddCircle
            // 
            btnAddCircle.Location = new Point(83, 7);
            btnAddCircle.Name = "btnAddCircle";
            btnAddCircle.Size = new Size(70, 24);
            btnAddCircle.TabIndex = 1;
            btnAddCircle.Text = "+ Коло";
            // 
            // btnAddRect
            // 
            btnAddRect.Location = new Point(159, 7);
            btnAddRect.Name = "btnAddRect";
            btnAddRect.Size = new Size(76, 24);
            btnAddRect.TabIndex = 2;
            btnAddRect.Text = "+ Прямок.";
            // 
            // btnAddTriangle
            // 
            btnAddTriangle.Location = new Point(241, 7);
            btnAddTriangle.Name = "btnAddTriangle";
            btnAddTriangle.Size = new Size(76, 24);
            btnAddTriangle.TabIndex = 3;
            btnAddTriangle.Text = "+ Трикут.";
            // 
            // btnRemovePrim
            // 
            btnRemovePrim.Location = new Point(323, 7);
            btnRemovePrim.Name = "btnRemovePrim";
            btnRemovePrim.Size = new Size(76, 24);
            btnRemovePrim.TabIndex = 4;
            btnRemovePrim.Text = "Видалити";
            // 
            // btnPrimUp
            // 
            btnPrimUp.Location = new Point(405, 7);
            btnPrimUp.Name = "btnPrimUp";
            btnPrimUp.Size = new Size(34, 24);
            btnPrimUp.TabIndex = 5;
            btnPrimUp.Text = "▲";
            // 
            // btnPrimDown
            // 
            btnPrimDown.Location = new Point(445, 7);
            btnPrimDown.Name = "btnPrimDown";
            btnPrimDown.Size = new Size(34, 24);
            btnPrimDown.TabIndex = 6;
            btnPrimDown.Text = "▼";
            // 
            // cmsPresets
            // 
            cmsPresets.Items.AddRange(new ToolStripItem[] { miPresetReg, miPresetRosette, miPresetGray });
            cmsPresets.Name = "cmsPresets";
            cmsPresets.Size = new Size(244, 70);
            // 
            // miPresetReg
            // 
            miPresetReg.Name = "miPresetReg";
            miPresetReg.Size = new Size(243, 22);
            miPresetReg.Text = "Хрест суміщення (Registration)";
            // 
            // miPresetRosette
            // 
            miPresetRosette.Name = "miPresetRosette";
            miPresetRosette.Size = new Size(243, 22);
            miPresetRosette.Text = "Розетка (16 секторів)";
            // 
            // miPresetGray
            // 
            miPresetGray.Name = "miPresetGray";
            miPresetGray.Size = new Size(243, 22);
            miPresetGray.Text = "Сірий баланс (2 трикутники)";
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnLoadTemplate);
            pnlBottom.Controls.Add(btnSaveTemplate);
            pnlBottom.Controls.Add(btnOk);
            pnlBottom.Controls.Add(btnCancel);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 529);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(8);
            pnlBottom.Size = new Size(1207, 42);
            pnlBottom.TabIndex = 2;
            // 
            // btnLoadTemplate
            // 
            btnLoadTemplate.Location = new Point(8, 8);
            btnLoadTemplate.Name = "btnLoadTemplate";
            btnLoadTemplate.Size = new Size(145, 26);
            btnLoadTemplate.TabIndex = 0;
            btnLoadTemplate.Text = "Завантажити шаблон...";
            // 
            // btnSaveTemplate
            // 
            btnSaveTemplate.Location = new Point(160, 8);
            btnSaveTemplate.Name = "btnSaveTemplate";
            btnSaveTemplate.Size = new Size(145, 26);
            btnSaveTemplate.TabIndex = 1;
            btnSaveTemplate.Text = "Зберегти як шаблон...";
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(1017, 8);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(85, 26);
            btnOk.TabIndex = 2;
            btnOk.Text = "Зберегти";
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(1109, 8);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 26);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Скасувати";
            // 
            // FormEditFigure
            // 
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            ClientSize = new Size(1207, 571);
            Controls.Add(splitMain);
            Controls.Add(pnlBottom);
            Name = "FormEditFigure";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактор фігури";
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlCanvasHost.ResumeLayout(false);
            pnlTopName.ResumeLayout(false);
            pnlTopName.PerformLayout();
            gbProps.ResumeLayout(false);
            tlpProps.ResumeLayout(false);
            tlpProps.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudY3).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTint).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStrokeW).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudX1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudY1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudX2).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudY2).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudX3).EndInit();
            pnlRightTop.ResumeLayout(false);
            pnlPrimButtons.ResumeLayout(false);
            cmsPresets.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureCoordNud(NumericUpDown nud)
        {
            nud.Dock = DockStyle.Fill;
            nud.DecimalPlaces = 2;
            nud.Increment = 0.25M;
            nud.Minimum = -50;
            nud.Maximum = 50;
        }

        private SplitContainer splitMain;
        private Panel pnlCanvasHost;
        private DoubleBufferedPanel pnlCanvas;
        private Panel pnlTopName;
        private Label lblName;
        private TextBox tbName;
        private Button btnPresets;
        private ContextMenuStrip cmsPresets;
        private ToolStripMenuItem miPresetReg;
        private ToolStripMenuItem miPresetRosette;
        private ToolStripMenuItem miPresetGray;
        private Panel pnlRightTop;
        private ListBox lbPrimitives;
        private FlowLayoutPanel pnlPrimButtons;
        private Button btnAddLine;
        private Button btnAddCircle;
        private Button btnAddRect;
        private Button btnAddTriangle;
        private Button btnRemovePrim;
        private Button btnPrimUp;
        private Button btnPrimDown;
        private GroupBox gbProps;
        private TableLayoutPanel tlpProps;
        private Label lblFill;
        private ComboBox cbFill;
        private Label lblStroke;
        private ComboBox cbStroke;
        private Label lblTint;
        private NumericUpDown nudTint;
        private Label lblStrokeW;
        private NumericUpDown nudStrokeW;
        private Label lblX1;
        private NumericUpDown nudX1;
        private Label lblY1;
        private NumericUpDown nudY1;
        private Label lblX2;
        private NumericUpDown nudX2;
        private Label lblY2;
        private NumericUpDown nudY2;
        private Label lblX3;
        private NumericUpDown nudX3;
        private Label lblY3;
        private Panel pnlBottom;
        private Button btnLoadTemplate;
        private Button btnSaveTemplate;
        private Button btnOk;
        private Button btnCancel;
        private NumericUpDown nudY3;
    }

    internal class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }
}
