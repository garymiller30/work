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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormColorControlBar));
            pnlTop = new Panel();
            lblBarName = new Label();
            tbBarName = new TextBox();
            lblDefW = new Label();
            nudDefW = new NumericUpDown();
            lblDefH = new Label();
            nudDefH = new NumericUpDown();
            lblWidthMode = new Label();
            cbWidthMode = new ComboBox();
            btnLoadJson = new Button();
            btnSaveJson = new Button();
            lblSim = new Label();
            cbSimPreset = new ComboBox();
            gbPreview = new GroupBox();
            pnlStrip = new DoubleBufferedPanel();
            pnlStripToolbar = new FlowLayoutPanel();
            btnStripLeft = new Button();
            btnStripRight = new Button();
            btnStripDup = new Button();
            btnStripDel = new Button();
            btnStripClear = new Button();
            lblBarInfo = new Label();
            splitBottom = new SplitContainer();
            gbColors = new GroupBox();
            lbColors = new ListBox();
            pnlColorEditor = new Panel();
            markColorControl = new MarkColorControl();
            pnlSlotProps = new Panel();
            cbIsDynamicSlot = new CheckBox();
            lblSlotIdx = new Label();
            nudSlotIdx = new NumericUpDown();
            btnApplyColor = new Button();
            pnlColorBtns = new FlowLayoutPanel();
            btnAddSlot = new Button();
            btnAddFixed = new Button();
            btnDelColor = new Button();
            btnColorUp = new Button();
            btnColorDown = new Button();
            gbPalette = new GroupBox();
            ucPalette = new Uc_ColorControlPalette();
            pnlBottom = new Panel();
            btnOk = new Button();
            btnCancel = new Button();
            tabMain = new TabControl();
            tabDesigner = new TabPage();
            tabPositioning = new TabPage();
            gbMarkAnchor = new GroupBox();
            apcMark = new AnchorPointControl();
            gbParentAnchor = new GroupBox();
            apcParent = new AnchorPointControl();
            gbParentType = new GroupBox();
            rbParentSheet = new RadioButton();
            rbParentSubject = new RadioButton();
            gbSides = new GroupBox();
            cbFront = new CheckBox();
            cbBack = new CheckBox();
            cbBackMirror = new CheckBox();
            cbForeground = new CheckBox();
            gbOffsetAngle = new GroupBox();
            lblXofs = new Label();
            nudXofs = new NumericUpDown();
            lblYofs = new Label();
            nudYofs = new NumericUpDown();
            lblAngle = new Label();
            cbAngle = new ComboBox();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDefW).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDefH).BeginInit();
            gbPreview.SuspendLayout();
            pnlStripToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitBottom).BeginInit();
            splitBottom.Panel1.SuspendLayout();
            splitBottom.Panel2.SuspendLayout();
            splitBottom.SuspendLayout();
            gbColors.SuspendLayout();
            pnlColorEditor.SuspendLayout();
            pnlSlotProps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSlotIdx).BeginInit();
            pnlColorBtns.SuspendLayout();
            gbPalette.SuspendLayout();
            pnlBottom.SuspendLayout();
            tabMain.SuspendLayout();
            tabDesigner.SuspendLayout();
            tabPositioning.SuspendLayout();
            gbMarkAnchor.SuspendLayout();
            gbParentAnchor.SuspendLayout();
            gbParentType.SuspendLayout();
            gbSides.SuspendLayout();
            gbOffsetAngle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudXofs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYofs).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblBarName);
            pnlTop.Controls.Add(tbBarName);
            pnlTop.Controls.Add(lblDefW);
            pnlTop.Controls.Add(nudDefW);
            pnlTop.Controls.Add(lblDefH);
            pnlTop.Controls.Add(nudDefH);
            pnlTop.Controls.Add(lblWidthMode);
            pnlTop.Controls.Add(cbWidthMode);
            pnlTop.Controls.Add(btnLoadJson);
            pnlTop.Controls.Add(btnSaveJson);
            pnlTop.Controls.Add(lblSim);
            pnlTop.Controls.Add(cbSimPreset);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(4, 3, 4, 3);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(9, 7, 9, 5);
            pnlTop.Size = new Size(1068, 78);
            pnlTop.TabIndex = 1;
            // 
            // lblBarName
            // 
            lblBarName.AutoSize = true;
            lblBarName.Location = new Point(9, 12);
            lblBarName.Margin = new Padding(4, 0, 4, 0);
            lblBarName.Name = "lblBarName";
            lblBarName.Size = new Size(42, 15);
            lblBarName.TabIndex = 0;
            lblBarName.Text = "Назва:";
            // 
            // tbBarName
            // 
            tbBarName.Location = new Point(65, 8);
            tbBarName.Margin = new Padding(4, 3, 4, 3);
            tbBarName.Name = "tbBarName";
            tbBarName.Size = new Size(198, 23);
            tbBarName.TabIndex = 1;
            // 
            // lblDefW
            // 
            lblDefW.AutoSize = true;
            lblDefW.Location = new Point(275, 12);
            lblDefW.Margin = new Padding(4, 0, 4, 0);
            lblDefW.Name = "lblDefW";
            lblDefW.Size = new Size(50, 15);
            lblDefW.TabIndex = 2;
            lblDefW.Text = "Ш (мм):";
            // 
            // nudDefW
            // 
            nudDefW.DecimalPlaces = 2;
            nudDefW.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudDefW.Location = new Point(334, 8);
            nudDefW.Margin = new Padding(4, 3, 4, 3);
            nudDefW.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudDefW.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDefW.Name = "nudDefW";
            nudDefW.Size = new Size(68, 23);
            nudDefW.TabIndex = 3;
            nudDefW.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblDefH
            // 
            lblDefH.AutoSize = true;
            lblDefH.Location = new Point(411, 12);
            lblDefH.Margin = new Padding(4, 0, 4, 0);
            lblDefH.Name = "lblDefH";
            lblDefH.Size = new Size(46, 15);
            lblDefH.TabIndex = 4;
            lblDefH.Text = "В (мм):";
            // 
            // nudDefH
            // 
            nudDefH.DecimalPlaces = 2;
            nudDefH.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudDefH.Location = new Point(467, 8);
            nudDefH.Margin = new Padding(4, 3, 4, 3);
            nudDefH.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudDefH.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDefH.Name = "nudDefH";
            nudDefH.Size = new Size(68, 23);
            nudDefH.TabIndex = 5;
            nudDefH.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblWidthMode
            // 
            lblWidthMode.AutoSize = true;
            lblWidthMode.Location = new Point(546, 12);
            lblWidthMode.Margin = new Padding(4, 0, 4, 0);
            lblWidthMode.Name = "lblWidthMode";
            lblWidthMode.Size = new Size(48, 15);
            lblWidthMode.TabIndex = 6;
            lblWidthMode.Text = "Режим:";
            // 
            // cbWidthMode
            // 
            cbWidthMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cbWidthMode.Location = new Point(604, 8);
            cbWidthMode.Margin = new Padding(4, 3, 4, 3);
            cbWidthMode.Name = "cbWidthMode";
            cbWidthMode.Size = new Size(192, 23);
            cbWidthMode.TabIndex = 7;
            // 
            // btnLoadJson
            // 
            btnLoadJson.Location = new Point(811, 7);
            btnLoadJson.Margin = new Padding(4, 3, 4, 3);
            btnLoadJson.Name = "btnLoadJson";
            btnLoadJson.Size = new Size(117, 28);
            btnLoadJson.TabIndex = 8;
            btnLoadJson.Text = "Завантажити...";
            // 
            // btnSaveJson
            // 
            btnSaveJson.Location = new Point(936, 7);
            btnSaveJson.Margin = new Padding(4, 3, 4, 3);
            btnSaveJson.Name = "btnSaveJson";
            btnSaveJson.Size = new Size(105, 28);
            btnSaveJson.TabIndex = 9;
            btnSaveJson.Text = "Зберегти...";
            // 
            // lblSim
            // 
            lblSim.AutoSize = true;
            lblSim.Location = new Point(9, 46);
            lblSim.Margin = new Padding(4, 0, 4, 0);
            lblSim.Name = "lblSim";
            lblSim.Size = new Size(148, 15);
            lblSim.TabIndex = 10;
            lblSim.Text = "Симуляція фарб на листі:";
            // 
            // cbSimPreset
            // 
            cbSimPreset.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSimPreset.Location = new Point(192, 43);
            cbSimPreset.Margin = new Padding(4, 3, 4, 3);
            cbSimPreset.Name = "cbSimPreset";
            cbSimPreset.Size = new Size(268, 23);
            cbSimPreset.TabIndex = 11;
            // 
            // gbPreview
            // 
            gbPreview.Controls.Add(pnlStrip);
            gbPreview.Controls.Add(pnlStripToolbar);
            gbPreview.Dock = DockStyle.Top;
            gbPreview.Location = new Point(0, 0);
            gbPreview.Margin = new Padding(4, 3, 4, 3);
            gbPreview.Name = "gbPreview";
            gbPreview.Padding = new Padding(7, 7, 7, 7);
            gbPreview.Size = new Size(1060, 150);
            gbPreview.TabIndex = 1;
            gbPreview.TabStop = false;
            gbPreview.Text = "Попередній перегляд шкали";
            // 
            // pnlStrip
            // 
            pnlStrip.AutoScroll = true;
            pnlStrip.BackColor = Color.WhiteSmoke;
            pnlStrip.BorderStyle = BorderStyle.FixedSingle;
            pnlStrip.Dock = DockStyle.Fill;
            pnlStrip.Location = new Point(7, 58);
            pnlStrip.Margin = new Padding(4, 3, 4, 3);
            pnlStrip.Name = "pnlStrip";
            pnlStrip.Size = new Size(1046, 85);
            pnlStrip.TabIndex = 0;
            // 
            // pnlStripToolbar
            // 
            pnlStripToolbar.Controls.Add(btnStripLeft);
            pnlStripToolbar.Controls.Add(btnStripRight);
            pnlStripToolbar.Controls.Add(btnStripDup);
            pnlStripToolbar.Controls.Add(btnStripDel);
            pnlStripToolbar.Controls.Add(btnStripClear);
            pnlStripToolbar.Controls.Add(lblBarInfo);
            pnlStripToolbar.Dock = DockStyle.Top;
            pnlStripToolbar.Location = new Point(7, 23);
            pnlStripToolbar.Margin = new Padding(4, 3, 4, 3);
            pnlStripToolbar.Name = "pnlStripToolbar";
            pnlStripToolbar.Size = new Size(1046, 35);
            pnlStripToolbar.TabIndex = 1;
            // 
            // btnStripLeft
            // 
            btnStripLeft.Location = new Point(4, 3);
            btnStripLeft.Margin = new Padding(4, 3, 4, 3);
            btnStripLeft.Name = "btnStripLeft";
            btnStripLeft.Size = new Size(82, 28);
            btnStripLeft.TabIndex = 0;
            btnStripLeft.Text = "← Вліво";
            // 
            // btnStripRight
            // 
            btnStripRight.Location = new Point(94, 3);
            btnStripRight.Margin = new Padding(4, 3, 4, 3);
            btnStripRight.Name = "btnStripRight";
            btnStripRight.Size = new Size(89, 28);
            btnStripRight.TabIndex = 1;
            btnStripRight.Text = "→ Вправо";
            // 
            // btnStripDup
            // 
            btnStripDup.Location = new Point(191, 3);
            btnStripDup.Margin = new Padding(4, 3, 4, 3);
            btnStripDup.Name = "btnStripDup";
            btnStripDup.Size = new Size(96, 28);
            btnStripDup.TabIndex = 2;
            btnStripDup.Text = "Дублювати";
            // 
            // btnStripDel
            // 
            btnStripDel.Location = new Point(295, 3);
            btnStripDel.Margin = new Padding(4, 3, 4, 3);
            btnStripDel.Name = "btnStripDel";
            btnStripDel.Size = new Size(89, 28);
            btnStripDel.TabIndex = 3;
            btnStripDel.Text = "Видалити";
            // 
            // btnStripClear
            // 
            btnStripClear.Location = new Point(392, 3);
            btnStripClear.Margin = new Padding(4, 3, 4, 3);
            btnStripClear.Name = "btnStripClear";
            btnStripClear.Size = new Size(89, 28);
            btnStripClear.TabIndex = 4;
            btnStripClear.Text = "Очистити";
            // 
            // lblBarInfo
            // 
            lblBarInfo.AutoSize = true;
            lblBarInfo.Location = new Point(499, 7);
            lblBarInfo.Margin = new Padding(14, 7, 5, 0);
            lblBarInfo.Name = "lblBarInfo";
            lblBarInfo.Size = new Size(85, 15);
            lblBarInfo.TabIndex = 5;
            lblBarInfo.Text = "Ширина: 0 мм";
            // 
            // splitBottom
            // 
            splitBottom.Dock = DockStyle.Fill;
            splitBottom.Location = new Point(0, 150);
            splitBottom.Margin = new Padding(4, 3, 4, 3);
            splitBottom.Name = "splitBottom";
            // 
            // splitBottom.Panel1
            // 
            splitBottom.Panel1.Controls.Add(gbColors);
            // 
            // splitBottom.Panel2
            // 
            splitBottom.Panel2.Controls.Add(gbPalette);
            splitBottom.Size = new Size(1060, 446);
            splitBottom.SplitterDistance = 487;
            splitBottom.SplitterWidth = 5;
            splitBottom.TabIndex = 0;
            // 
            // gbColors
            // 
            gbColors.Controls.Add(lbColors);
            gbColors.Controls.Add(pnlColorEditor);
            gbColors.Controls.Add(pnlColorBtns);
            gbColors.Dock = DockStyle.Fill;
            gbColors.Location = new Point(0, 0);
            gbColors.Margin = new Padding(4, 3, 4, 3);
            gbColors.Name = "gbColors";
            gbColors.Padding = new Padding(7, 7, 7, 7);
            gbColors.Size = new Size(487, 446);
            gbColors.TabIndex = 0;
            gbColors.TabStop = false;
            gbColors.Text = "Умовні слоти та базові кольори";
            // 
            // lbColors
            // 
            lbColors.Dock = DockStyle.Fill;
            lbColors.DrawMode = DrawMode.OwnerDrawFixed;
            lbColors.IntegralHeight = false;
            lbColors.ItemHeight = 24;
            lbColors.Location = new Point(7, 58);
            lbColors.Margin = new Padding(4, 3, 4, 3);
            lbColors.Name = "lbColors";
            lbColors.Size = new Size(473, 156);
            lbColors.TabIndex = 0;
            // 
            // pnlColorEditor
            // 
            pnlColorEditor.Controls.Add(markColorControl);
            pnlColorEditor.Controls.Add(pnlSlotProps);
            pnlColorEditor.Dock = DockStyle.Bottom;
            pnlColorEditor.Location = new Point(7, 214);
            pnlColorEditor.Margin = new Padding(4, 3, 4, 3);
            pnlColorEditor.Name = "pnlColorEditor";
            pnlColorEditor.Size = new Size(473, 225);
            pnlColorEditor.TabIndex = 1;
            // 
            // markColorControl
            // 
            markColorControl.Dock = DockStyle.Fill;
            markColorControl.Location = new Point(0, 37);
            markColorControl.Margin = new Padding(4, 3, 4, 3);
            markColorControl.Name = "markColorControl";
            markColorControl.Size = new Size(473, 188);
            markColorControl.TabIndex = 0;
            // 
            // pnlSlotProps
            // 
            pnlSlotProps.Controls.Add(cbIsDynamicSlot);
            pnlSlotProps.Controls.Add(lblSlotIdx);
            pnlSlotProps.Controls.Add(nudSlotIdx);
            pnlSlotProps.Controls.Add(btnApplyColor);
            pnlSlotProps.Dock = DockStyle.Top;
            pnlSlotProps.Location = new Point(0, 0);
            pnlSlotProps.Margin = new Padding(4, 3, 4, 3);
            pnlSlotProps.Name = "pnlSlotProps";
            pnlSlotProps.Size = new Size(473, 37);
            pnlSlotProps.TabIndex = 1;
            // 
            // cbIsDynamicSlot
            // 
            cbIsDynamicSlot.AutoSize = true;
            cbIsDynamicSlot.Location = new Point(5, 8);
            cbIsDynamicSlot.Margin = new Padding(4, 3, 4, 3);
            cbIsDynamicSlot.Name = "cbIsDynamicSlot";
            cbIsDynamicSlot.Size = new Size(122, 19);
            cbIsDynamicSlot.TabIndex = 0;
            cbIsDynamicSlot.Text = "Динамічний слот";
            // 
            // lblSlotIdx
            // 
            lblSlotIdx.AutoSize = true;
            lblSlotIdx.Location = new Point(163, 9);
            lblSlotIdx.Margin = new Padding(4, 0, 4, 0);
            lblSlotIdx.Name = "lblSlotIdx";
            lblSlotIdx.Size = new Size(23, 15);
            lblSlotIdx.TabIndex = 1;
            lblSlotIdx.Text = "№:";
            // 
            // nudSlotIdx
            // 
            nudSlotIdx.Location = new Point(192, 6);
            nudSlotIdx.Margin = new Padding(4, 3, 4, 3);
            nudSlotIdx.Maximum = new decimal(new int[] { 32, 0, 0, 0 });
            nudSlotIdx.Name = "nudSlotIdx";
            nudSlotIdx.Size = new Size(56, 23);
            nudSlotIdx.TabIndex = 2;
            // 
            // btnApplyColor
            // 
            btnApplyColor.Location = new Point(262, 5);
            btnApplyColor.Margin = new Padding(4, 3, 4, 3);
            btnApplyColor.Name = "btnApplyColor";
            btnApplyColor.Size = new Size(111, 28);
            btnApplyColor.TabIndex = 3;
            btnApplyColor.Text = "Застосувати";
            // 
            // pnlColorBtns
            // 
            pnlColorBtns.Controls.Add(btnAddSlot);
            pnlColorBtns.Controls.Add(btnAddFixed);
            pnlColorBtns.Controls.Add(btnDelColor);
            pnlColorBtns.Controls.Add(btnColorUp);
            pnlColorBtns.Controls.Add(btnColorDown);
            pnlColorBtns.Dock = DockStyle.Top;
            pnlColorBtns.Location = new Point(7, 23);
            pnlColorBtns.Margin = new Padding(4, 3, 4, 3);
            pnlColorBtns.Name = "pnlColorBtns";
            pnlColorBtns.Size = new Size(473, 35);
            pnlColorBtns.TabIndex = 2;
            // 
            // btnAddSlot
            // 
            btnAddSlot.Location = new Point(4, 3);
            btnAddSlot.Margin = new Padding(4, 3, 4, 3);
            btnAddSlot.Name = "btnAddSlot";
            btnAddSlot.Size = new Size(75, 28);
            btnAddSlot.TabIndex = 0;
            btnAddSlot.Text = "+ Слот";
            // 
            // btnAddFixed
            // 
            btnAddFixed.Location = new Point(87, 3);
            btnAddFixed.Margin = new Padding(4, 3, 4, 3);
            btnAddFixed.Name = "btnAddFixed";
            btnAddFixed.Size = new Size(75, 28);
            btnAddFixed.TabIndex = 1;
            btnAddFixed.Text = "+ Фікс";
            // 
            // btnDelColor
            // 
            btnDelColor.Location = new Point(170, 3);
            btnDelColor.Margin = new Padding(4, 3, 4, 3);
            btnDelColor.Name = "btnDelColor";
            btnDelColor.Size = new Size(86, 28);
            btnDelColor.TabIndex = 2;
            btnDelColor.Text = "Видалити";
            // 
            // btnColorUp
            // 
            btnColorUp.Location = new Point(264, 3);
            btnColorUp.Margin = new Padding(4, 3, 4, 3);
            btnColorUp.Name = "btnColorUp";
            btnColorUp.Size = new Size(37, 28);
            btnColorUp.TabIndex = 3;
            btnColorUp.Text = "▲";
            // 
            // btnColorDown
            // 
            btnColorDown.Location = new Point(309, 3);
            btnColorDown.Margin = new Padding(4, 3, 4, 3);
            btnColorDown.Name = "btnColorDown";
            btnColorDown.Size = new Size(37, 28);
            btnColorDown.TabIndex = 4;
            btnColorDown.Text = "▼";
            // 
            // gbPalette
            // 
            gbPalette.Controls.Add(ucPalette);
            gbPalette.Dock = DockStyle.Fill;
            gbPalette.Location = new Point(0, 0);
            gbPalette.Margin = new Padding(4, 3, 4, 3);
            gbPalette.Name = "gbPalette";
            gbPalette.Padding = new Padding(7, 7, 7, 7);
            gbPalette.Size = new Size(568, 446);
            gbPalette.TabIndex = 0;
            gbPalette.TabStop = false;
            gbPalette.Text = "Палітра елементів і груп (подвійний клік — додати в шкалу)";
            // 
            // ucPalette
            // 
            ucPalette.Dock = DockStyle.Fill;
            ucPalette.Location = new Point(7, 23);
            ucPalette.Margin = new Padding(4, 3, 4, 3);
            ucPalette.Name = "ucPalette";
            ucPalette.Size = new Size(554, 416);
            ucPalette.TabIndex = 0;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnOk);
            pnlBottom.Controls.Add(btnCancel);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 702);
            pnlBottom.Margin = new Padding(4, 3, 4, 3);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(9, 9, 9, 9);
            pnlBottom.Size = new Size(1068, 48);
            pnlBottom.TabIndex = 2;
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(845, 9);
            btnOk.Margin = new Padding(4, 3, 4, 3);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(99, 30);
            btnOk.TabIndex = 0;
            btnOk.Text = "OK";
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(952, 9);
            btnCancel.Margin = new Padding(4, 3, 4, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(99, 30);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Скасувати";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabDesigner);
            tabMain.Controls.Add(tabPositioning);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 78);
            tabMain.Margin = new Padding(4, 3, 4, 3);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1068, 624);
            tabMain.TabIndex = 0;
            // 
            // tabDesigner
            // 
            tabDesigner.Controls.Add(splitBottom);
            tabDesigner.Controls.Add(gbPreview);
            tabDesigner.Location = new Point(4, 24);
            tabDesigner.Margin = new Padding(4, 3, 4, 3);
            tabDesigner.Name = "tabDesigner";
            tabDesigner.Size = new Size(1060, 596);
            tabDesigner.TabIndex = 0;
            tabDesigner.Text = "Конструктор шкали";
            // 
            // tabPositioning
            // 
            tabPositioning.Controls.Add(gbMarkAnchor);
            tabPositioning.Controls.Add(gbParentAnchor);
            tabPositioning.Controls.Add(gbParentType);
            tabPositioning.Controls.Add(gbSides);
            tabPositioning.Controls.Add(gbOffsetAngle);
            tabPositioning.Location = new Point(4, 24);
            tabPositioning.Margin = new Padding(4, 3, 4, 3);
            tabPositioning.Name = "tabPositioning";
            tabPositioning.Padding = new Padding(14, 14, 14, 14);
            tabPositioning.Size = new Size(225, 87);
            tabPositioning.TabIndex = 1;
            tabPositioning.Text = "Позиціонування та прив'язка";
            // 
            // gbMarkAnchor
            // 
            gbMarkAnchor.Controls.Add(apcMark);
            gbMarkAnchor.Location = new Point(19, 18);
            gbMarkAnchor.Margin = new Padding(4, 3, 4, 3);
            gbMarkAnchor.Name = "gbMarkAnchor";
            gbMarkAnchor.Padding = new Padding(4, 3, 4, 3);
            gbMarkAnchor.Size = new Size(222, 202);
            gbMarkAnchor.TabIndex = 0;
            gbMarkAnchor.TabStop = false;
            gbMarkAnchor.Text = "Точка прив'язки мітки";
            // 
            // apcMark
            // 
            apcMark.Location = new Point(23, 28);
            apcMark.Margin = new Padding(5, 3, 5, 3);
            apcMark.Name = "apcMark";
            apcMark.Size = new Size(163, 156);
            apcMark.TabIndex = 0;
            // 
            // gbParentAnchor
            // 
            gbParentAnchor.Controls.Add(apcParent);
            gbParentAnchor.Location = new Point(257, 18);
            gbParentAnchor.Margin = new Padding(4, 3, 4, 3);
            gbParentAnchor.Name = "gbParentAnchor";
            gbParentAnchor.Padding = new Padding(4, 3, 4, 3);
            gbParentAnchor.Size = new Size(222, 202);
            gbParentAnchor.TabIndex = 1;
            gbParentAnchor.TabStop = false;
            gbParentAnchor.Text = "Точка прив'язки батька";
            // 
            // apcParent
            // 
            apcParent.Location = new Point(23, 28);
            apcParent.Margin = new Padding(5, 3, 5, 3);
            apcParent.Name = "apcParent";
            apcParent.Size = new Size(163, 156);
            apcParent.TabIndex = 0;
            // 
            // gbParentType
            // 
            gbParentType.Controls.Add(rbParentSheet);
            gbParentType.Controls.Add(rbParentSubject);
            gbParentType.Location = new Point(495, 18);
            gbParentType.Margin = new Padding(4, 3, 4, 3);
            gbParentType.Name = "gbParentType";
            gbParentType.Padding = new Padding(4, 3, 4, 3);
            gbParentType.Size = new Size(210, 95);
            gbParentType.TabIndex = 2;
            gbParentType.TabStop = false;
            gbParentType.Text = "Прив'язка до";
            // 
            // rbParentSheet
            // 
            rbParentSheet.AutoSize = true;
            rbParentSheet.Location = new Point(14, 25);
            rbParentSheet.Margin = new Padding(4, 3, 4, 3);
            rbParentSheet.Name = "rbParentSheet";
            rbParentSheet.Size = new Size(165, 19);
            rbParentSheet.TabIndex = 0;
            rbParentSheet.Text = "Друкарський лист (Sheet)";
            // 
            // rbParentSubject
            // 
            rbParentSubject.AutoSize = true;
            rbParentSubject.Location = new Point(14, 55);
            rbParentSubject.Margin = new Padding(4, 3, 4, 3);
            rbParentSubject.Name = "rbParentSubject";
            rbParentSubject.Size = new Size(113, 19);
            rbParentSubject.TabIndex = 1;
            rbParentSubject.Text = "Сюжет (Subject)";
            // 
            // gbSides
            // 
            gbSides.Controls.Add(cbFront);
            gbSides.Controls.Add(cbBack);
            gbSides.Controls.Add(cbBackMirror);
            gbSides.Controls.Add(cbForeground);
            gbSides.Location = new Point(495, 122);
            gbSides.Margin = new Padding(4, 3, 4, 3);
            gbSides.Name = "gbSides";
            gbSides.Padding = new Padding(4, 3, 4, 3);
            gbSides.Size = new Size(210, 150);
            gbSides.TabIndex = 3;
            gbSides.TabStop = false;
            gbSides.Text = "Сторони та шар";
            // 
            // cbFront
            // 
            cbFront.AutoSize = true;
            cbFront.Location = new Point(14, 25);
            cbFront.Margin = new Padding(4, 3, 4, 3);
            cbFront.Name = "cbFront";
            cbFront.Size = new Size(93, 19);
            cbFront.TabIndex = 0;
            cbFront.Text = "Лице (Front)";
            // 
            // cbBack
            // 
            cbBack.AutoSize = true;
            cbBack.Location = new Point(14, 53);
            cbBack.Margin = new Padding(4, 3, 4, 3);
            cbBack.Name = "cbBack";
            cbBack.Size = new Size(101, 19);
            cbBack.TabIndex = 1;
            cbBack.Text = "Зворот (Back)";
            // 
            // cbBackMirror
            // 
            cbBackMirror.AutoSize = true;
            cbBackMirror.Location = new Point(14, 81);
            cbBackMirror.Margin = new Padding(4, 3, 4, 3);
            cbBackMirror.Name = "cbBackMirror";
            cbBackMirror.Size = new Size(150, 19);
            cbBackMirror.TabIndex = 2;
            cbBackMirror.Text = "Дзеркально на звороті";
            // 
            // cbForeground
            // 
            cbForeground.AutoSize = true;
            cbForeground.Location = new Point(14, 108);
            cbForeground.Margin = new Padding(4, 3, 4, 3);
            cbForeground.Name = "cbForeground";
            cbForeground.Size = new Size(202, 19);
            cbForeground.TabIndex = 3;
            cbForeground.Text = "Поверх зображень (Foreground)";
            // 
            // gbOffsetAngle
            // 
            gbOffsetAngle.Controls.Add(lblXofs);
            gbOffsetAngle.Controls.Add(nudXofs);
            gbOffsetAngle.Controls.Add(lblYofs);
            gbOffsetAngle.Controls.Add(nudYofs);
            gbOffsetAngle.Controls.Add(lblAngle);
            gbOffsetAngle.Controls.Add(cbAngle);
            gbOffsetAngle.Location = new Point(19, 231);
            gbOffsetAngle.Margin = new Padding(4, 3, 4, 3);
            gbOffsetAngle.Name = "gbOffsetAngle";
            gbOffsetAngle.Padding = new Padding(4, 3, 4, 3);
            gbOffsetAngle.Size = new Size(460, 102);
            gbOffsetAngle.TabIndex = 4;
            gbOffsetAngle.TabStop = false;
            gbOffsetAngle.Text = "Зміщення (мм) та кут";
            // 
            // lblXofs
            // 
            lblXofs.AutoSize = true;
            lblXofs.Location = new Point(16, 32);
            lblXofs.Margin = new Padding(4, 0, 4, 0);
            lblXofs.Name = "lblXofs";
            lblXofs.Size = new Size(17, 15);
            lblXofs.TabIndex = 0;
            lblXofs.Text = "X:";
            // 
            // nudXofs
            // 
            nudXofs.DecimalPlaces = 2;
            nudXofs.Location = new Point(42, 29);
            nudXofs.Margin = new Padding(4, 3, 4, 3);
            nudXofs.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudXofs.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            nudXofs.Name = "nudXofs";
            nudXofs.Size = new Size(88, 23);
            nudXofs.TabIndex = 1;
            // 
            // lblYofs
            // 
            lblYofs.AutoSize = true;
            lblYofs.Location = new Point(147, 32);
            lblYofs.Margin = new Padding(4, 0, 4, 0);
            lblYofs.Name = "lblYofs";
            lblYofs.Size = new Size(17, 15);
            lblYofs.TabIndex = 2;
            lblYofs.Text = "Y:";
            // 
            // nudYofs
            // 
            nudYofs.DecimalPlaces = 2;
            nudYofs.Location = new Point(173, 29);
            nudYofs.Margin = new Padding(4, 3, 4, 3);
            nudYofs.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudYofs.Minimum = new decimal(new int[] { 1000, 0, 0, int.MinValue });
            nudYofs.Name = "nudYofs";
            nudYofs.Size = new Size(88, 23);
            nudYofs.TabIndex = 3;
            // 
            // lblAngle
            // 
            lblAngle.AutoSize = true;
            lblAngle.Location = new Point(278, 32);
            lblAngle.Margin = new Padding(4, 0, 4, 0);
            lblAngle.Name = "lblAngle";
            lblAngle.Size = new Size(28, 15);
            lblAngle.TabIndex = 4;
            lblAngle.Text = "Кут:";
            // 
            // cbAngle
            // 
            cbAngle.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAngle.Location = new Point(320, 29);
            cbAngle.Margin = new Padding(4, 3, 4, 3);
            cbAngle.Name = "cbAngle";
            cbAngle.Size = new Size(104, 23);
            cbAngle.TabIndex = 5;
            // 
            // FormColorControlBar
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(1068, 750);
            Controls.Add(tabMain);
            Controls.Add(pnlTop);
            Controls.Add(pnlBottom);
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(954, 640);
            Name = "FormColorControlBar";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Конструктор шкали контролю кольору";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDefW).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDefH).EndInit();
            gbPreview.ResumeLayout(false);
            pnlStripToolbar.ResumeLayout(false);
            pnlStripToolbar.PerformLayout();
            splitBottom.Panel1.ResumeLayout(false);
            splitBottom.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitBottom).EndInit();
            splitBottom.ResumeLayout(false);
            gbColors.ResumeLayout(false);
            pnlColorEditor.ResumeLayout(false);
            pnlSlotProps.ResumeLayout(false);
            pnlSlotProps.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSlotIdx).EndInit();
            pnlColorBtns.ResumeLayout(false);
            gbPalette.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabDesigner.ResumeLayout(false);
            tabPositioning.ResumeLayout(false);
            gbMarkAnchor.ResumeLayout(false);
            gbParentAnchor.ResumeLayout(false);
            gbParentType.ResumeLayout(false);
            gbParentType.PerformLayout();
            gbSides.ResumeLayout(false);
            gbSides.PerformLayout();
            gbOffsetAngle.ResumeLayout(false);
            gbOffsetAngle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudXofs).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYofs).EndInit();
            ResumeLayout(false);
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
