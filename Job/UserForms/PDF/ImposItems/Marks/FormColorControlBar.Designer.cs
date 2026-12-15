using JobSpace.UC.PDF.Marks.ColorControlBar;
using System.Drawing;
using System.Windows.Forms;

namespace JobSpace.UserForms.PDF.ImposItems.Marks
{
    partial class FormColorControlBar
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
            this.pnlTop = new Panel();
            this.lblBarName = new Label();
            this.tbBarName = new TextBox();
            this.lblDefW = new Label();
            this.nudDefW = new NumericUpDown();
            this.lblDefH = new Label();
            this.nudDefH = new NumericUpDown();
            this.lblWidthMode = new Label();
            this.cbWidthMode = new ComboBox();
            this.lblSim = new Label();
            this.cbSimPreset = new ComboBox();
            this.btnLoadJson = new Button();
            this.btnSaveJson = new Button();

            this.gbPreview = new GroupBox();
            this.pnlStripToolbar = new FlowLayoutPanel();
            this.btnStripLeft = new Button();
            this.btnStripRight = new Button();
            this.btnStripDup = new Button();
            this.btnStripDel = new Button();
            this.btnStripClear = new Button();
            this.lblBarInfo = new Label();
            this.pnlStrip = new DoubleBufferedPanel();

            this.splitBottom = new SplitContainer();
            this.gbColors = new GroupBox();
            this.pnlColorBtns = new FlowLayoutPanel();
            this.btnAddSlot = new Button();
            this.btnAddFixed = new Button();
            this.btnDelColor = new Button();
            this.btnColorUp = new Button();
            this.btnColorDown = new Button();
            this.lbColors = new ListBox();
            this.pnlColorEditor = new Panel();
            this.pnlSlotProps = new Panel();
            this.cbIsDynamicSlot = new CheckBox();
            this.lblSlotIdx = new Label();
            this.nudSlotIdx = new NumericUpDown();
            this.btnApplyColor = new Button();
            this.markColorControl = new MarkColorControl();

            this.gbPalette = new GroupBox();
            this.ucPalette = new Uc_ColorControlPalette();

            this.pnlBottom = new Panel();
            this.btnOk = new Button();
            this.btnCancel = new Button();
            this.tabMain = new TabControl();
            this.tabDesigner = new TabPage();
            this.tabPositioning = new TabPage();
            this.gbMarkAnchor = new GroupBox();
            this.apcMark = new AnchorPointControl();
            this.gbParentAnchor = new GroupBox();
            this.apcParent = new AnchorPointControl();
            this.gbParentType = new GroupBox();
            this.rbParentSheet = new RadioButton();
            this.rbParentSubject = new RadioButton();
            this.gbOffsetAngle = new GroupBox();
            this.lblXofs = new Label();
            this.nudXofs = new NumericUpDown();
            this.lblYofs = new Label();
            this.nudYofs = new NumericUpDown();
            this.lblAngle = new Label();
            this.cbAngle = new ComboBox();
            this.gbSides = new GroupBox();
            this.cbFront = new CheckBox();
            this.cbBack = new CheckBox();
            this.cbBackMirror = new CheckBox();
            this.cbForeground = new CheckBox();

            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefH)).BeginInit();
            this.gbPreview.SuspendLayout();
            this.pnlStripToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitBottom)).BeginInit();
            this.splitBottom.Panel1.SuspendLayout();
            this.splitBottom.Panel2.SuspendLayout();
            this.splitBottom.SuspendLayout();
            this.gbColors.SuspendLayout();
            this.pnlColorBtns.SuspendLayout();
            this.pnlColorEditor.SuspendLayout();
            this.pnlSlotProps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSlotIdx)).BeginInit();
            this.gbPalette.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 68;
            this.pnlTop.Padding = new Padding(8, 6, 8, 4);

            this.lblBarName.Text = "Назва:"; this.lblBarName.AutoSize = true; this.lblBarName.Location = new Point(8, 10);
            this.tbBarName.Location = new Point(56, 7); this.tbBarName.Width = 170;

            this.lblDefW.Text = "Ш (мм):"; this.lblDefW.AutoSize = true; this.lblDefW.Location = new Point(236, 10);
            this.nudDefW.Location = new Point(286, 7); this.nudDefW.Width = 58;
            this.nudDefW.DecimalPlaces = 2; this.nudDefW.Increment = 0.5M; this.nudDefW.Minimum = 1; this.nudDefW.Maximum = 50;

            this.lblDefH.Text = "В (мм):"; this.lblDefH.AutoSize = true; this.lblDefH.Location = new Point(352, 10);
            this.nudDefH.Location = new Point(400, 7); this.nudDefH.Width = 58;
            this.nudDefH.DecimalPlaces = 2; this.nudDefH.Increment = 0.5M; this.nudDefH.Minimum = 1; this.nudDefH.Maximum = 50;

            this.lblWidthMode.Text = "Режим:"; this.lblWidthMode.AutoSize = true; this.lblWidthMode.Location = new Point(468, 10);
            this.cbWidthMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbWidthMode.Location = new Point(518, 7); this.cbWidthMode.Width = 165;

            this.btnLoadJson.Text = "Завантажити..."; this.btnLoadJson.Location = new Point(695, 6); this.btnLoadJson.Size = new Size(100, 24);
            this.btnSaveJson.Text = "Зберегти..."; this.btnSaveJson.Location = new Point(802, 6); this.btnSaveJson.Size = new Size(90, 24);

            this.lblSim.Text = "Симуляція фарб на листі:"; this.lblSim.AutoSize = true; this.lblSim.Location = new Point(8, 40);
            this.cbSimPreset.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbSimPreset.Location = new Point(165, 37); this.cbSimPreset.Width = 230;

            this.pnlTop.Controls.AddRange(new Control[]
            {
                this.lblBarName, this.tbBarName, this.lblDefW, this.nudDefW,
                this.lblDefH, this.nudDefH, this.lblWidthMode, this.cbWidthMode,
                this.btnLoadJson, this.btnSaveJson, this.lblSim, this.cbSimPreset
            });

            // gbPreview
            this.gbPreview.Dock = DockStyle.Top;
            this.gbPreview.Height = 130;
            this.gbPreview.Text = "Попередній перегляд шкали";
            this.gbPreview.Padding = new Padding(6);

            this.pnlStripToolbar.Dock = DockStyle.Top;
            this.pnlStripToolbar.Height = 30;
            this.btnStripLeft.Text = "← Вліво"; this.btnStripLeft.Size = new Size(70, 24);
            this.btnStripRight.Text = "→ Вправо"; this.btnStripRight.Size = new Size(76, 24);
            this.btnStripDup.Text = "Дублювати"; this.btnStripDup.Size = new Size(82, 24);
            this.btnStripDel.Text = "Видалити"; this.btnStripDel.Size = new Size(76, 24);
            this.btnStripClear.Text = "Очистити"; this.btnStripClear.Size = new Size(76, 24);
            this.lblBarInfo.AutoSize = true;
            this.lblBarInfo.Margin = new Padding(12, 6, 4, 0);
            this.lblBarInfo.Text = "Ширина: 0 мм";
            this.pnlStripToolbar.Controls.AddRange(new Control[]
            {
                this.btnStripLeft, this.btnStripRight, this.btnStripDup,
                this.btnStripDel, this.btnStripClear, this.lblBarInfo
            });

            this.pnlStrip.Dock = DockStyle.Fill;
            this.pnlStrip.AutoScroll = true;
            this.pnlStrip.BackColor = Color.WhiteSmoke;
            this.pnlStrip.BorderStyle = BorderStyle.FixedSingle;

            this.gbPreview.Controls.Add(this.pnlStrip);
            this.gbPreview.Controls.Add(this.pnlStripToolbar);

            // splitBottom
            this.splitBottom.Dock = DockStyle.Fill;
            this.splitBottom.SplitterDistance = 390;

            // Left: gbColors
            this.gbColors.Dock = DockStyle.Fill;
            this.gbColors.Text = "Умовні слоти та базові кольори";
            this.gbColors.Padding = new Padding(6);

            this.pnlColorBtns.Dock = DockStyle.Top;
            this.pnlColorBtns.Height = 30;
            this.btnAddSlot.Text = "+ Слот"; this.btnAddSlot.Size = new Size(64, 24);
            this.btnAddFixed.Text = "+ Фікс"; this.btnAddFixed.Size = new Size(64, 24);
            this.btnDelColor.Text = "Видалити"; this.btnDelColor.Size = new Size(74, 24);
            this.btnColorUp.Text = "▲"; this.btnColorUp.Size = new Size(32, 24);
            this.btnColorDown.Text = "▼"; this.btnColorDown.Size = new Size(32, 24);
            this.pnlColorBtns.Controls.AddRange(new Control[]
            {
                this.btnAddSlot, this.btnAddFixed, this.btnDelColor, this.btnColorUp, this.btnColorDown
            });

            this.lbColors.Dock = DockStyle.Fill;
            this.lbColors.DrawMode = DrawMode.OwnerDrawFixed;
            this.lbColors.ItemHeight = 24;
            this.lbColors.IntegralHeight = false;

            this.pnlColorEditor.Dock = DockStyle.Bottom;
            this.pnlColorEditor.Height = 195;

            this.pnlSlotProps.Dock = DockStyle.Top;
            this.pnlSlotProps.Height = 32;
            this.cbIsDynamicSlot.Text = "Динамічний слот";
            this.cbIsDynamicSlot.AutoSize = true;
            this.cbIsDynamicSlot.Location = new Point(4, 7);
            this.lblSlotIdx.Text = "№:";
            this.lblSlotIdx.AutoSize = true;
            this.lblSlotIdx.Location = new Point(140, 8);
            this.nudSlotIdx.Location = new Point(165, 5);
            this.nudSlotIdx.Width = 48;
            this.nudSlotIdx.Minimum = 0;
            this.nudSlotIdx.Maximum = 32;
            this.btnApplyColor.Text = "Застосувати";
            this.btnApplyColor.Location = new Point(225, 4);
            this.btnApplyColor.Size = new Size(95, 24);
            this.pnlSlotProps.Controls.AddRange(new Control[]
            {
                this.cbIsDynamicSlot, this.lblSlotIdx, this.nudSlotIdx, this.btnApplyColor
            });

            this.markColorControl.Dock = DockStyle.Fill;
            this.pnlColorEditor.Controls.Add(this.markColorControl);
            this.pnlColorEditor.Controls.Add(this.pnlSlotProps);

            this.gbColors.Controls.Add(this.lbColors);
            this.gbColors.Controls.Add(this.pnlColorEditor);
            this.gbColors.Controls.Add(this.pnlColorBtns);

            this.splitBottom.Panel1.Controls.Add(this.gbColors);

            // Right: gbPalette
            this.gbPalette.Dock = DockStyle.Fill;
            this.gbPalette.Text = "Палітра елементів і груп (подвійний клік — додати в шкалу)";
            this.gbPalette.Padding = new Padding(6);
            this.ucPalette.Dock = DockStyle.Fill;
            this.gbPalette.Controls.Add(this.ucPalette);

            this.splitBottom.Panel2.Controls.Add(this.gbPalette);

            // pnlBottom
            this.pnlBottom.Dock = DockStyle.Bottom;
            this.pnlBottom.Size = new Size(915, 42);
            this.pnlBottom.Padding = new Padding(8);
            this.btnOk.Text = "OK";
            this.btnOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnOk.Location = new Point(724, 8);
            this.btnOk.Size = new Size(85, 26);
            this.btnOk.DialogResult = DialogResult.OK;
            this.btnCancel.Text = "Скасувати";
            this.btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCancel.Location = new Point(816, 8);
            this.btnCancel.Size = new Size(85, 26);
            this.btnCancel.DialogResult = DialogResult.Cancel;
            this.pnlBottom.Controls.AddRange(new Control[] { this.btnOk, this.btnCancel });

            // tabMain
            this.tabMain.Dock = DockStyle.Fill;
            this.tabDesigner.Text = "Конструктор шкали";
            this.tabDesigner.Controls.Add(this.splitBottom);
            this.tabDesigner.Controls.Add(this.gbPreview);

            this.tabPositioning.Text = "Позиціонування та прив'язка";
            this.tabPositioning.Padding = new Padding(12);

            this.gbMarkAnchor.Text = "Точка прив'язки мітки";
            this.gbMarkAnchor.Location = new Point(16, 16);
            this.gbMarkAnchor.Size = new Size(190, 175);
            this.apcMark.Location = new Point(20, 24);
            this.apcMark.Size = new Size(140, 135);
            this.gbMarkAnchor.Controls.Add(this.apcMark);

            this.gbParentAnchor.Text = "Точка прив'язки батька";
            this.gbParentAnchor.Location = new Point(220, 16);
            this.gbParentAnchor.Size = new Size(190, 175);
            this.apcParent.Location = new Point(20, 24);
            this.apcParent.Size = new Size(140, 135);
            this.gbParentAnchor.Controls.Add(this.apcParent);

            this.gbParentType.Text = "Прив'язка до";
            this.gbParentType.Location = new Point(424, 16);
            this.gbParentType.Size = new Size(180, 82);
            this.rbParentSheet.Text = "Друкарський лист (Sheet)";
            this.rbParentSheet.AutoSize = true;
            this.rbParentSheet.Location = new Point(12, 22);
            this.rbParentSubject.Text = "Сюжет (Subject)";
            this.rbParentSubject.AutoSize = true;
            this.rbParentSubject.Location = new Point(12, 48);
            this.gbParentType.Controls.AddRange(new Control[] { this.rbParentSheet, this.rbParentSubject });

            this.gbSides.Text = "Сторони та шар";
            this.gbSides.Location = new Point(424, 106);
            this.gbSides.Size = new Size(180, 130);
            this.cbFront.Text = "Лице (Front)";
            this.cbFront.AutoSize = true;
            this.cbFront.Location = new Point(12, 22);
            this.cbBack.Text = "Зворот (Back)";
            this.cbBack.AutoSize = true;
            this.cbBack.Location = new Point(12, 46);
            this.cbBackMirror.Text = "Дзеркально на звороті";
            this.cbBackMirror.AutoSize = true;
            this.cbBackMirror.Location = new Point(12, 70);
            this.cbForeground.Text = "Поверх зображень (Foreground)";
            this.cbForeground.AutoSize = true;
            this.cbForeground.Location = new Point(12, 94);
            this.gbSides.Controls.AddRange(new Control[] { this.cbFront, this.cbBack, this.cbBackMirror, this.cbForeground });

            this.gbOffsetAngle.Text = "Зміщення (мм) та кут";
            this.gbOffsetAngle.Location = new Point(16, 200);
            this.gbOffsetAngle.Size = new Size(394, 88);
            this.lblXofs.Text = "X:"; this.lblXofs.AutoSize = true; this.lblXofs.Location = new Point(14, 28);
            this.nudXofs.Location = new Point(36, 25); this.nudXofs.Width = 75;
            this.nudXofs.DecimalPlaces = 2; this.nudXofs.Minimum = -1000; this.nudXofs.Maximum = 1000;
            this.lblYofs.Text = "Y:"; this.lblYofs.AutoSize = true; this.lblYofs.Location = new Point(126, 28);
            this.nudYofs.Location = new Point(148, 25); this.nudYofs.Width = 75;
            this.nudYofs.DecimalPlaces = 2; this.nudYofs.Minimum = -1000; this.nudYofs.Maximum = 1000;
            this.lblAngle.Text = "Кут:"; this.lblAngle.AutoSize = true; this.lblAngle.Location = new Point(238, 28);
            this.cbAngle.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbAngle.Location = new Point(274, 25); this.cbAngle.Width = 90;
            this.gbOffsetAngle.Controls.AddRange(new Control[]
            {
                this.lblXofs, this.nudXofs, this.lblYofs, this.nudYofs, this.lblAngle, this.cbAngle
            });

            this.tabPositioning.Controls.AddRange(new Control[]
            {
                this.gbMarkAnchor, this.gbParentAnchor, this.gbParentType, this.gbSides, this.gbOffsetAngle
            });

            this.tabMain.TabPages.AddRange(new TabPage[] { this.tabDesigner, this.tabPositioning });

            // FormColorControlBar
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(915, 650);
            this.MinimumSize = new Size(820, 560);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Name = "FormColorControlBar";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Конструктор шкали контролю кольору";
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDefH)).EndInit();
            this.gbPreview.ResumeLayout(false);
            this.pnlStripToolbar.ResumeLayout(false);
            this.pnlStripToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitBottom)).EndInit();
            this.splitBottom.Panel1.ResumeLayout(false);
            this.splitBottom.Panel2.ResumeLayout(false);
            this.splitBottom.ResumeLayout(false);
            this.gbColors.ResumeLayout(false);
            this.pnlColorBtns.ResumeLayout(false);
            this.pnlColorEditor.ResumeLayout(false);
            this.pnlSlotProps.ResumeLayout(false);
            this.pnlSlotProps.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSlotIdx)).EndInit();
            this.gbPalette.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Panel pnlTop;
        private Label lblBarName;
        private TextBox tbBarName;
        private Label lblDefW;
        private NumericUpDown nudDefW;
        private Label lblDefH;
        private NumericUpDown nudDefH;
        private Label lblWidthMode;
        private ComboBox cbWidthMode;
        private Label lblSim;
        private ComboBox cbSimPreset;
        private Button btnLoadJson;
        private Button btnSaveJson;
        private GroupBox gbPreview;
        private FlowLayoutPanel pnlStripToolbar;
        private Button btnStripLeft;
        private Button btnStripRight;
        private Button btnStripDup;
        private Button btnStripDel;
        private Button btnStripClear;
        private Label lblBarInfo;
        private DoubleBufferedPanel pnlStrip;
        private SplitContainer splitBottom;
        private GroupBox gbColors;
        private FlowLayoutPanel pnlColorBtns;
        private Button btnAddSlot;
        private Button btnAddFixed;
        private Button btnDelColor;
        private Button btnColorUp;
        private Button btnColorDown;
        private ListBox lbColors;
        private Panel pnlColorEditor;
        private Panel pnlSlotProps;
        private CheckBox cbIsDynamicSlot;
        private Label lblSlotIdx;
        private NumericUpDown nudSlotIdx;
        private Button btnApplyColor;
        private MarkColorControl markColorControl;
        private GroupBox gbPalette;
        private Uc_ColorControlPalette ucPalette;
        private Panel pnlBottom;
        private Button btnOk;
        private Button btnCancel;
        private TabControl tabMain;
        private TabPage tabDesigner;
        private TabPage tabPositioning;
        private GroupBox gbMarkAnchor;
        private AnchorPointControl apcMark;
        private GroupBox gbParentAnchor;
        private AnchorPointControl apcParent;
        private GroupBox gbParentType;
        private RadioButton rbParentSheet;
        private RadioButton rbParentSubject;
        private GroupBox gbOffsetAngle;
        private Label lblXofs;
        private NumericUpDown nudXofs;
        private Label lblYofs;
        private NumericUpDown nudYofs;
        private Label lblAngle;
        private ComboBox cbAngle;
        private GroupBox gbSides;
        private CheckBox cbFront;
        private CheckBox cbBack;
        private CheckBox cbBackMirror;
        private CheckBox cbForeground;
    }
}
