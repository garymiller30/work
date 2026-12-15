using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.UC.PDF.Marks.ColorControlBar;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ColorBarModel = JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControlBar;

namespace JobSpace.UserForms.PDF.ImposItems.Marks
{
    public partial class FormColorControlBar : Form
    {
        private readonly string? _barsFolder;
        private readonly string? _marksPath;
        private readonly List<(float StartX, float EndX)> _stripHitBoxes = new();
        private int _selectedRowIndex = -1;
        private bool _updatingUi;

        public ColorBarModel Bar { get; private set; }

        public FormColorControlBar(ColorBarModel? bar = null, string? marksPath = null)
        {
            _marksPath = marksPath;
            _barsFolder = string.IsNullOrEmpty(marksPath)
                ? null
                : Path.Combine(marksPath, "ColorControlBars");

            Bar = bar != null ? bar.Clone() : ColorBarModel.CreateDefaultTemplate();

            InitializeComponent();
            InitCombos();
            WireEvents();
            BindBarToUi();
        }

        private void InitCombos()
        {
            cbWidthMode.Items.AddRange(new object[]
            {
                "Static (фіксована ширина)",
                "Dynamic: по друкарському листу",
                "Dynamic: по сюжету"
            });

            cbSimPreset.Items.AddRange(new object[]
            {
                "Оригінал (Слоти без підстановки)",
                "Тільки M + Y (2 фарби)",
                "Тільки Black (1 фарба)",
                "CMYK + Pantone 485 (5 фарб)",
                "CMYK + 2 Spot (6 фарб)"
            });
            cbSimPreset.SelectedIndex = 0;

            cbAngle.Items.AddRange(new object[] { "0", "90", "180", "270" });
            cbAngle.SelectedIndex = 0;
        }

        private void WireEvents()
        {
            tbBarName.TextChanged += (s, e) => { if (!_updatingUi) Bar.Name = tbBarName.Text; };
            nudDefW.ValueChanged += (s, e) =>
            {
                if (_updatingUi) return;
                Bar.Palette.DefaultWidth = (double)nudDefW.Value;
                ucPalette.RefreshPalette();
                RefreshPreview();
            };
            nudDefH.ValueChanged += (s, e) =>
            {
                if (_updatingUi) return;
                Bar.Palette.DefaultHeight = (double)nudDefH.Value;
                ucPalette.RefreshPalette();
                RefreshPreview();
            };
            cbWidthMode.SelectedIndexChanged += (s, e) =>
            {
                if (_updatingUi) return;
                Bar.WidthMode = (ColorControlWidthMode)Math.Max(0, cbWidthMode.SelectedIndex);
                RefreshPreview();
            };
            cbSimPreset.SelectedIndexChanged += (s, e) => RefreshPreview();

            // Strip controls
            pnlStrip.Paint += PnlStrip_Paint;
            pnlStrip.MouseClick += PnlStrip_MouseClick;
            btnStripLeft.Click += (s, e) => MoveStripElement(-1);
            btnStripRight.Click += (s, e) => MoveStripElement(1);
            btnStripDup.Click += BtnStripDup_Click;
            btnStripDel.Click += BtnStripDel_Click;
            btnStripClear.Click += (s, e) => { Bar.RowElementsId.Clear(); _selectedRowIndex = -1; RefreshPreview(); };

            // Colors list
            lbColors.DrawItem += LbColors_DrawItem;
            lbColors.SelectedIndexChanged += (s, e) => LoadSelectedColorToEditor();
            cbIsDynamicSlot.CheckedChanged += (s, e) => nudSlotIdx.Enabled = cbIsDynamicSlot.Checked;
            btnApplyColor.Click += BtnApplyColor_Click;
            btnAddSlot.Click += (s, e) => AddBaseColor(isDynamic: true);
            btnAddFixed.Click += (s, e) => AddBaseColor(isDynamic: false);
            btnDelColor.Click += BtnDelColor_Click;
            btnColorUp.Click += (s, e) => MoveColor(-1);
            btnColorDown.Click += (s, e) => MoveColor(1);

            // Palette
            ucPalette.ElementAddToBarRequested += (s, prim) =>
            {
                Bar.RowElementsId.Add(prim.Id);
                _selectedRowIndex = Bar.RowElementsId.Count - 1;
                RefreshPreview();
            };
            ucPalette.PaletteChanged += (s, e) =>
            {
                // Видалити зі стрічки ID елементів, яких більше немає в палітрі
                Bar.RowElementsId.RemoveAll(id => Bar.Palette.GetElementById(id) == null);
                RefreshPreview();
            };

            // JSON Save/Load
            btnSaveJson.Click += BtnSaveJson_Click;
            btnLoadJson.Click += BtnLoadJson_Click;

            // Positioning & Anchors
            apcMark.AnchorPointChanged += (s, p) => { if (!_updatingUi) Bar.Parameters.MarkAnchorPoint = p; };
            apcParent.AnchorPointChanged += (s, p) => { if (!_updatingUi) Bar.Parameters.ParentAnchorPoint = p; };
            rbParentSheet.CheckedChanged += (s, e) => { if (!_updatingUi && rbParentSheet.Checked) Bar.Parent = MarkParentEnum.Sheet; };
            rbParentSubject.CheckedChanged += (s, e) => { if (!_updatingUi && rbParentSubject.Checked) Bar.Parent = MarkParentEnum.Subject; };
            nudXofs.ValueChanged += (s, e) => { if (!_updatingUi) Bar.Parameters.Xofs = (double)nudXofs.Value; };
            nudYofs.ValueChanged += (s, e) => { if (!_updatingUi) Bar.Parameters.Yofs = (double)nudYofs.Value; };
            cbAngle.SelectedIndexChanged += (s, e) =>
            {
                if (!_updatingUi && double.TryParse(cbAngle.SelectedItem?.ToString(), out double angle))
                    Bar.Angle = angle;
            };
            cbFront.CheckedChanged += (s, e) => { if (!_updatingUi) Bar.Parameters.IsFront = cbFront.Checked; };
            cbBack.CheckedChanged += (s, e) => { if (!_updatingUi) Bar.Parameters.IsBack = cbBack.Checked; };
            cbBackMirror.CheckedChanged += (s, e) => { if (!_updatingUi) Bar.Parameters.IsBackMirrored = cbBackMirror.Checked; };
            cbForeground.CheckedChanged += (s, e) => { if (!_updatingUi) Bar.IsForeground = cbForeground.Checked; };
        }

        private void BindBarToUi()
        {
            _updatingUi = true;
            try
            {
                tbBarName.Text = Bar.Name;
                nudDefW.Value = Math.Clamp((decimal)Bar.Palette.DefaultWidth, nudDefW.Minimum, nudDefW.Maximum);
                nudDefH.Value = Math.Clamp((decimal)Bar.Palette.DefaultHeight, nudDefH.Minimum, nudDefH.Maximum);
                cbWidthMode.SelectedIndex = Math.Clamp((int)Bar.WidthMode, 0, cbWidthMode.Items.Count - 1);

                apcMark.SetAnchor(Bar.Parameters.MarkAnchorPoint);
                apcParent.SetAnchor(Bar.Parameters.ParentAnchorPoint);
                rbParentSheet.Checked = Bar.Parent == MarkParentEnum.Sheet;
                rbParentSubject.Checked = Bar.Parent == MarkParentEnum.Subject;
                nudXofs.Value = Math.Clamp((decimal)Bar.Parameters.Xofs, nudXofs.Minimum, nudXofs.Maximum);
                nudYofs.Value = Math.Clamp((decimal)Bar.Parameters.Yofs, nudYofs.Minimum, nudYofs.Maximum);
                int angleIdx = cbAngle.Items.IndexOf(Bar.Angle.ToString("0"));
                cbAngle.SelectedIndex = angleIdx >= 0 ? angleIdx : 0;
                cbFront.Checked = Bar.Parameters.IsFront;
                cbBack.Checked = Bar.Parameters.IsBack;
                cbBackMirror.Checked = Bar.Parameters.IsBackMirrored;
                cbForeground.Checked = Bar.IsForeground;
            }
            finally
            {
                _updatingUi = false;
            }

            ucPalette.SetPalette(Bar.Palette, _marksPath);
            RefreshColorsList(0);
            RefreshPreview();
        }

        private void RefreshColorsList(int selectIndex = -1)
        {
            lbColors.Items.Clear();
            foreach (var c in Bar.Palette.BaseColors)
            {
                lbColors.Items.Add(c);
            }
            if (lbColors.Items.Count > 0)
            {
                lbColors.SelectedIndex = Math.Clamp(selectIndex, 0, lbColors.Items.Count - 1);
            }
            else
            {
                pnlColorEditor.Enabled = false;
            }
        }

        private void LoadSelectedColorToEditor()
        {
            if (lbColors.SelectedItem is not MarkColor color)
            {
                pnlColorEditor.Enabled = false;
                return;
            }

            pnlColorEditor.Enabled = true;
            cbIsDynamicSlot.Checked = color.IsDynamicSlot;
            nudSlotIdx.Enabled = color.IsDynamicSlot;
            nudSlotIdx.Value = Math.Clamp(color.SlotIndex, (int)nudSlotIdx.Minimum, (int)nudSlotIdx.Maximum);
            markColorControl.SetColor(color);
        }

        private void BtnApplyColor_Click(object? sender, EventArgs e)
        {
            if (lbColors.SelectedItem is not MarkColor color) return;

            markColorControl.UpdateColor();
            color.IsDynamicSlot = cbIsDynamicSlot.Checked;
            color.SlotIndex = (int)nudSlotIdx.Value;

            if (string.IsNullOrWhiteSpace(color.Name))
            {
                color.Name = color.IsDynamicSlot ? $"Slot {color.SlotIndex + 1}" : $"C{color.C:0}M{color.M:0}Y{color.Y:0}K{color.K:0}";
            }

            int idx = lbColors.SelectedIndex;
            RefreshColorsList(idx);
            ucPalette.RefreshPalette();
            RefreshPreview();
        }

        private void AddBaseColor(bool isDynamic)
        {
            int nextSlot = Bar.Palette.BaseColors.Where(c => c.IsDynamicSlot).Select(c => c.SlotIndex + 1).DefaultIfEmpty(0).Max();
            var newColor = isDynamic
                ? new MarkColor { IsDynamicSlot = true, SlotIndex = nextSlot, Name = $"Slot {nextSlot + 1}", C = 0, M = 0, Y = 0, K = 50 }
                : new MarkColor { IsDynamicSlot = false, Name = "Fixed Color", C = 0, M = 0, Y = 0, K = 100 };

            Bar.Palette.AddBaseColor(newColor);
            RefreshColorsList(Bar.Palette.BaseColors.Count - 1);
            ucPalette.RefreshPalette();
        }

        private void BtnDelColor_Click(object? sender, EventArgs e)
        {
            if (lbColors.SelectedItem is not MarkColor color) return;
            int idx = lbColors.SelectedIndex;
            Bar.Palette.BaseColors.Remove(color);
            RefreshColorsList(idx - 1);
            ucPalette.RefreshPalette();
            RefreshPreview();
        }

        private void MoveColor(int delta)
        {
            int idx = lbColors.SelectedIndex;
            int target = idx + delta;
            if (idx < 0 || target < 0 || target >= Bar.Palette.BaseColors.Count) return;

            var item = Bar.Palette.BaseColors[idx];
            Bar.Palette.BaseColors.RemoveAt(idx);
            Bar.Palette.BaseColors.Insert(target, item);
            RefreshColorsList(target);
            ucPalette.RefreshPalette();
        }

        private void LbColors_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || lbColors.Items[e.Index] is not MarkColor c) return;

            e.DrawBackground();
            var swatchRect = new Rectangle(e.Bounds.Left + 4, e.Bounds.Top + 4, 18, e.Bounds.Height - 8);
            using (var brush = new SolidBrush(ColorControlPreviewRenderer.ToGdiColor(c)))
                e.Graphics.FillRectangle(brush, swatchRect);
            e.Graphics.DrawRectangle(Pens.Gray, swatchRect);

            string badge = c.IsDynamicSlot ? $"[Слот {c.SlotIndex + 1}]" : "[Фікс]";
            string text = $"{badge} {c.Name} (C{c.C:0} M{c.M:0} Y{c.Y:0} K{c.K:0})";
            using var textBrush = new SolidBrush(e.ForeColor);
            e.Graphics.DrawString(text, e.Font ?? Font, textBrush, e.Bounds.Left + 28, e.Bounds.Top + 4);
            e.DrawFocusRectangle();
        }

        private ColorBarModel GetPreviewBar()
        {
            return cbSimPreset.SelectedIndex switch
            {
                1 => Bar.ApplySheetColors(new[] { MarkColor.Magenta, MarkColor.Yellow }),
                2 => Bar.ApplySheetColors(new[] { MarkColor.Black }),
                3 => Bar.ApplySheetColors(new[]
                {
                    MarkColor.Cyan, MarkColor.Magenta, MarkColor.Yellow, MarkColor.Black,
                    new MarkColor { IsSpot = true, Name = "PANTONE 485 C", C = 0, M = 95, Y = 100, K = 0 }
                }),
                4 => Bar.ApplySheetColors(new[]
                {
                    MarkColor.Cyan, MarkColor.Magenta, MarkColor.Yellow, MarkColor.Black,
                    new MarkColor { IsSpot = true, Name = "Spot 1", C = 80, M = 0, Y = 20, K = 0 },
                    new MarkColor { IsSpot = true, Name = "Spot 2", C = 10, M = 80, Y = 0, K = 0 }
                }),
                _ => Bar
            };
        }

        private void RefreshPreview()
        {
            var preview = GetPreviewBar();
            float scale = 4.5f;
            float totalW = (float)(preview.Width * scale) + 40f;
            pnlStrip.AutoScrollMinSize = new Size((int)Math.Ceiling(totalW), 0);

            string modeText = Bar.WidthMode == ColorControlWidthMode.Static ? "Static" : Bar.WidthMode.ToString();
            lblBarInfo.Text = $"Елементів: {Bar.RowElementsId.Count} | Ширина шаблону: {Bar.Width:0.##} мм | Режим: {modeText}";
            pnlStrip.Invalidate();
        }

        private void PnlStrip_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(pnlStrip.AutoScrollPosition.X, pnlStrip.AutoScrollPosition.Y);

            var preview = GetPreviewBar();
            _stripHitBoxes.Clear();

            float scale = 4.5f;
            float x = 12f;
            float y = 14f;
            float hPx = (float)(preview.Palette.DefaultHeight * scale);

            for (int i = 0; i < preview.RowElementsId.Count; i++)
            {
                var el = preview.Palette.GetElementById(preview.RowElementsId[i]);
                if (el == null)
                {
                    _stripHitBoxes.Add((x, x));
                    continue;
                }

                float startX = x;
                x = ColorControlPreviewRenderer.DrawElement(g, preview.Palette, el, x, y, scale);
                _stripHitBoxes.Add((startX, x));

                if (i == _selectedRowIndex)
                {
                    using var selPen = new Pen(Color.DodgerBlue, 2.5f);
                    g.DrawRectangle(selPen, startX, y, Math.Max(2f, x - startX), hPx);
                }
                else
                {
                    using var borderPen = new Pen(Color.FromArgb(160, Color.Gray), 1f);
                    g.DrawRectangle(borderPen, startX, y, Math.Max(2f, x - startX), hPx);
                }
            }

            // Якщо режим динамічний — показуємо легкий натяк на повторення патерну
            if (Bar.WidthMode != ColorControlWidthMode.Static && preview.RowElementsId.Count > 0)
            {
                float repeatStart = x + 4f;
                float rx = repeatStart;
                foreach (var id in preview.RowElementsId)
                {
                    var el = preview.Palette.GetElementById(id);
                    if (el != null)
                        rx = ColorControlPreviewRenderer.DrawElement(g, preview.Palette, el, rx, y, scale);
                }
                using var fadeBrush = new SolidBrush(Color.FromArgb(150, Color.WhiteSmoke));
                g.FillRectangle(fadeBrush, repeatStart, y - 1, Math.Max(10f, rx - repeatStart + 2), hPx + 2);
                using var dashPen = new Pen(Color.Gray, 1f) { DashStyle = DashStyle.Dash };
                g.DrawRectangle(dashPen, repeatStart, y, Math.Max(10f, rx - repeatStart), hPx);
            }
        }

        private void PnlStrip_MouseClick(object? sender, MouseEventArgs e)
        {
            float clickX = e.X - pnlStrip.AutoScrollPosition.X;
            for (int i = 0; i < _stripHitBoxes.Count; i++)
            {
                if (clickX >= _stripHitBoxes[i].StartX && clickX <= _stripHitBoxes[i].EndX)
                {
                    _selectedRowIndex = i;
                    pnlStrip.Invalidate();
                    return;
                }
            }
        }

        private void MoveStripElement(int delta)
        {
            int target = _selectedRowIndex + delta;
            if (_selectedRowIndex < 0 || target < 0 || target >= Bar.RowElementsId.Count) return;

            var id = Bar.RowElementsId[_selectedRowIndex];
            Bar.RowElementsId.RemoveAt(_selectedRowIndex);
            Bar.RowElementsId.Insert(target, id);
            _selectedRowIndex = target;
            RefreshPreview();
        }

        private void BtnStripDup_Click(object? sender, EventArgs e)
        {
            if (_selectedRowIndex < 0 || _selectedRowIndex >= Bar.RowElementsId.Count) return;
            Bar.RowElementsId.Insert(_selectedRowIndex + 1, Bar.RowElementsId[_selectedRowIndex]);
            _selectedRowIndex++;
            RefreshPreview();
        }

        private void BtnStripDel_Click(object? sender, EventArgs e)
        {
            if (_selectedRowIndex < 0 || _selectedRowIndex >= Bar.RowElementsId.Count) return;
            Bar.RowElementsId.RemoveAt(_selectedRowIndex);
            if (_selectedRowIndex >= Bar.RowElementsId.Count)
                _selectedRowIndex = Bar.RowElementsId.Count - 1;
            RefreshPreview();
        }

        private void BtnSaveJson_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_barsFolder) && !Directory.Exists(_barsFolder))
                Directory.CreateDirectory(_barsFolder);

            using var sfd = new SaveFileDialog
            {
                InitialDirectory = _barsFolder ?? Environment.CurrentDirectory,
                Filter = "Color Control Bar (*.json)|*.json",
                FileName = string.IsNullOrWhiteSpace(Bar.Name) ? "colorbar.json" : $"{Bar.Name}.json"
            };
            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                Bar.SaveToJson(sfd.FileName);
            }
        }

        private void BtnLoadJson_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_barsFolder) && !Directory.Exists(_barsFolder))
                Directory.CreateDirectory(_barsFolder);

            using var ofd = new OpenFileDialog
            {
                InitialDirectory = _barsFolder ?? Environment.CurrentDirectory,
                Filter = "Color Control Bar (*.json)|*.json"
            };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                Bar = ColorBarModel.LoadBarFromJson(ofd.FileName);
                _selectedRowIndex = -1;
                BindBarToUi();
            }
        }
    }
}
