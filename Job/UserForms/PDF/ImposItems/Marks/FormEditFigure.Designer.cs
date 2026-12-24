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
            this.splitMain = new SplitContainer();
            this.pnlCanvasHost = new Panel();
            this.pnlCanvas = new DoubleBufferedPanel();
            this.pnlTopName = new Panel();
            this.lblName = new Label();
            this.tbName = new TextBox();
            this.btnPresets = new Button();
            this.cmsPresets = new ContextMenuStrip();
            this.miPresetReg = new ToolStripMenuItem("Хрест суміщення (Registration)");
            this.miPresetRosette = new ToolStripMenuItem("Розетка (16 секторів)");
            this.miPresetGray = new ToolStripMenuItem("Сірий баланс (2 трикутники)");
            this.pnlRightTop = new Panel();
            this.lbPrimitives = new ListBox();
            this.pnlPrimButtons = new FlowLayoutPanel();
            this.btnAddLine = new Button();
            this.btnAddCircle = new Button();
            this.btnAddRect = new Button();
            this.btnAddTriangle = new Button();
            this.btnRemovePrim = new Button();
            this.btnPrimUp = new Button();
            this.btnPrimDown = new Button();
            this.gbProps = new GroupBox();
            this.tlpProps = new TableLayoutPanel();
            this.lblFill = new Label();
            this.cbFill = new ComboBox();
            this.lblStroke = new Label();
            this.cbStroke = new ComboBox();
            this.lblTint = new Label();
            this.nudTint = new NumericUpDown();
            this.lblStrokeW = new Label();
            this.nudStrokeW = new NumericUpDown();
            this.lblX1 = new Label();
            this.nudX1 = new NumericUpDown();
            this.lblY1 = new Label();
            this.nudY1 = new NumericUpDown();
            this.lblX2 = new Label();
            this.nudX2 = new NumericUpDown();
            this.lblY2 = new Label();
            this.nudY2 = new NumericUpDown();
            this.lblX3 = new Label();
            this.nudX3 = new NumericUpDown();
            this.lblY3 = new Label();
            this.nudY3 = new NumericUpDown();
            this.pnlBottom = new Panel();
            this.btnLoadTemplate = new Button();
            this.btnSaveTemplate = new Button();
            this.btnOk = new Button();
            this.btnCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.pnlCanvasHost.SuspendLayout();
            this.pnlTopName.SuspendLayout();
            this.pnlRightTop.SuspendLayout();
            this.pnlPrimButtons.SuspendLayout();
            this.gbProps.SuspendLayout();
            this.tlpProps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTint)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStrokeW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudX1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudY1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudX2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudY2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudX3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudY3)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // cmsPresets
            this.cmsPresets.Items.AddRange(new ToolStripItem[] { this.miPresetReg, this.miPresetRosette, this.miPresetGray });

            // pnlTopName
            this.pnlTopName.Dock = DockStyle.Top;
            this.pnlTopName.Height = 36;
            this.pnlTopName.Padding = new Padding(8, 6, 8, 4);
            this.lblName.Text = "Назва:";
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(8, 10);
            this.tbName.Location = new Point(60, 7);
            this.tbName.Width = 200;
            this.btnPresets.Text = "Шаблонні фігури ▾";
            this.btnPresets.Location = new Point(270, 6);
            this.btnPresets.Size = new Size(140, 24);
            this.pnlTopName.Controls.AddRange(new Control[] { this.lblName, this.tbName, this.btnPresets });

            // pnlCanvasHost & pnlCanvas
            this.pnlCanvasHost.Dock = DockStyle.Fill;
            this.pnlCanvasHost.Padding = new Padding(12);
            this.pnlCanvas.Dock = DockStyle.Fill;
            this.pnlCanvas.BackColor = Color.WhiteSmoke;
            this.pnlCanvas.BorderStyle = BorderStyle.FixedSingle;
            this.pnlCanvasHost.Controls.Add(this.pnlCanvas);

            // splitMain
            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.SplitterDistance = 360;
            this.splitMain.Panel1.Controls.Add(this.pnlCanvasHost);
            this.splitMain.Panel1.Controls.Add(this.pnlTopName);

            // Right side: Primitives list + buttons
            this.pnlPrimButtons.Dock = DockStyle.Top;
            this.pnlPrimButtons.Height = 62;
            this.pnlPrimButtons.Padding = new Padding(4);
            this.btnAddLine.Text = "+ Лінія";
            this.btnAddLine.Size = new Size(70, 24);
            this.btnAddCircle.Text = "+ Коло";
            this.btnAddCircle.Size = new Size(70, 24);
            this.btnAddRect.Text = "+ Прямок.";
            this.btnAddRect.Size = new Size(76, 24);
            this.btnAddTriangle.Text = "+ Трикут.";
            this.btnAddTriangle.Size = new Size(76, 24);
            this.btnRemovePrim.Text = "Видалити";
            this.btnRemovePrim.Size = new Size(76, 24);
            this.btnPrimUp.Text = "▲";
            this.btnPrimUp.Size = new Size(34, 24);
            this.btnPrimDown.Text = "▼";
            this.btnPrimDown.Size = new Size(34, 24);
            this.pnlPrimButtons.Controls.AddRange(new Control[]
            {
                this.btnAddLine, this.btnAddCircle, this.btnAddRect, this.btnAddTriangle,
                this.btnRemovePrim, this.btnPrimUp, this.btnPrimDown
            });

            this.lbPrimitives.Dock = DockStyle.Fill;
            this.pnlRightTop.Dock = DockStyle.Top;
            this.pnlRightTop.Height = 180;
            this.pnlRightTop.Controls.Add(this.lbPrimitives);
            this.pnlRightTop.Controls.Add(this.pnlPrimButtons);

            // gbProps
            this.gbProps.Dock = DockStyle.Fill;
            this.gbProps.Text = "Властивості примітиву (мм)";
            this.tlpProps.Dock = DockStyle.Fill;
            this.tlpProps.ColumnCount = 4;
            this.tlpProps.Padding = new Padding(6);
            this.tlpProps.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpProps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.tlpProps.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            this.tlpProps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            this.lblFill.Text = "Заливка:"; this.lblFill.Anchor = AnchorStyles.Left; this.lblFill.AutoSize = true;
            this.cbFill.Dock = DockStyle.Fill; this.cbFill.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lblStroke.Text = "Контур:"; this.lblStroke.Anchor = AnchorStyles.Left; this.lblStroke.AutoSize = true;
            this.cbStroke.Dock = DockStyle.Fill; this.cbStroke.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblTint.Text = "Tint %:"; this.lblTint.Anchor = AnchorStyles.Left; this.lblTint.AutoSize = true;
            this.nudTint.Dock = DockStyle.Fill; this.nudTint.Maximum = 100; this.nudTint.DecimalPlaces = 0; this.nudTint.Value = 100;
            this.lblStrokeW.Text = "Товщ.:"; this.lblStrokeW.Anchor = AnchorStyles.Left; this.lblStrokeW.AutoSize = true;
            this.nudStrokeW.Dock = DockStyle.Fill; this.nudStrokeW.DecimalPlaces = 2; this.nudStrokeW.Increment = 0.1M; this.nudStrokeW.Maximum = 10;

            ConfigureCoordNud(this.nudX1); ConfigureCoordNud(this.nudY1);
            ConfigureCoordNud(this.nudX2); ConfigureCoordNud(this.nudY2);
            ConfigureCoordNud(this.nudX3); ConfigureCoordNud(this.nudY3);

            this.lblX1.Text = "X1:"; this.lblX1.Anchor = AnchorStyles.Left; this.lblX1.AutoSize = true;
            this.lblY1.Text = "Y1:"; this.lblY1.Anchor = AnchorStyles.Left; this.lblY1.AutoSize = true;
            this.lblX2.Text = "X2:"; this.lblX2.Anchor = AnchorStyles.Left; this.lblX2.AutoSize = true;
            this.lblY2.Text = "Y2:"; this.lblY2.Anchor = AnchorStyles.Left; this.lblY2.AutoSize = true;
            this.lblX3.Text = "X3:"; this.lblX3.Anchor = AnchorStyles.Left; this.lblX3.AutoSize = true;
            this.lblY3.Text = "Y3:"; this.lblY3.Anchor = AnchorStyles.Left; this.lblY3.AutoSize = true;

            this.tlpProps.Controls.Add(this.lblFill, 0, 0); this.tlpProps.Controls.Add(this.cbFill, 1, 0);
            this.tlpProps.Controls.Add(this.lblStroke, 2, 0); this.tlpProps.Controls.Add(this.cbStroke, 3, 0);
            this.tlpProps.Controls.Add(this.lblTint, 0, 1); this.tlpProps.Controls.Add(this.nudTint, 1, 1);
            this.tlpProps.Controls.Add(this.lblStrokeW, 2, 1); this.tlpProps.Controls.Add(this.nudStrokeW, 3, 1);
            this.tlpProps.Controls.Add(this.lblX1, 0, 2); this.tlpProps.Controls.Add(this.nudX1, 1, 2);
            this.tlpProps.Controls.Add(this.lblY1, 2, 2); this.tlpProps.Controls.Add(this.nudY1, 3, 2);
            this.tlpProps.Controls.Add(this.lblX2, 0, 3); this.tlpProps.Controls.Add(this.nudX2, 1, 3);
            this.tlpProps.Controls.Add(this.lblY2, 2, 3); this.tlpProps.Controls.Add(this.nudY2, 3, 3);
            this.tlpProps.Controls.Add(this.lblX3, 0, 4); this.tlpProps.Controls.Add(this.nudX3, 1, 4);
            this.tlpProps.Controls.Add(this.lblY3, 2, 4); this.tlpProps.Controls.Add(this.nudY3, 3, 4);

            this.gbProps.Controls.Add(this.tlpProps);

            this.splitMain.Panel2.Controls.Add(this.gbProps);
            this.splitMain.Panel2.Controls.Add(this.pnlRightTop);

            // pnlBottom
            this.pnlBottom.Dock = DockStyle.Bottom;
            this.pnlBottom.Size = new Size(750, 42);
            this.pnlBottom.Padding = new Padding(8);
            this.btnLoadTemplate.Text = "Завантажити шаблон...";
            this.btnLoadTemplate.Location = new Point(8, 8);
            this.btnLoadTemplate.Size = new Size(145, 26);
            this.btnSaveTemplate.Text = "Зберегти як шаблон...";
            this.btnSaveTemplate.Location = new Point(160, 8);
            this.btnSaveTemplate.Size = new Size(145, 26);

            this.btnOk.Text = "Зберегти";
            this.btnOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnOk.Location = new Point(560, 8);
            this.btnOk.Size = new Size(85, 26);
            this.btnOk.DialogResult = DialogResult.OK;

            this.btnCancel.Text = "Скасувати";
            this.btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCancel.Location = new Point(652, 8);
            this.btnCancel.Size = new Size(85, 26);
            this.btnCancel.DialogResult = DialogResult.Cancel;

            this.pnlBottom.Controls.AddRange(new Control[]
            {
                this.btnLoadTemplate, this.btnSaveTemplate, this.btnOk, this.btnCancel
            });

            // FormEditFigure
            this.ClientSize = new Size(750, 480);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlBottom);
            this.Name = "FormEditFigure";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Редактор фігури";
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;

            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.pnlCanvasHost.ResumeLayout(false);
            this.pnlTopName.ResumeLayout(false);
            this.pnlTopName.PerformLayout();
            this.pnlRightTop.ResumeLayout(false);
            this.pnlPrimButtons.ResumeLayout(false);
            this.gbProps.ResumeLayout(false);
            this.tlpProps.ResumeLayout(false);
            this.tlpProps.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTint)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStrokeW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudX1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudY1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudX2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudY2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudX3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudY3)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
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
        private NumericUpDown nudY3;
        private Panel pnlBottom;
        private Button btnLoadTemplate;
        private Button btnSaveTemplate;
        private Button btnOk;
        private Button btnCancel;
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
