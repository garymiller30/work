using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives;
using JobSpace.UC.PDF.Marks.ColorControlBar;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ColorBarModel = JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControlBar;
using PdfRect = JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives.Rectangle;

namespace JobSpace.UserForms.PDF.ImposItems.Marks
{
    public partial class FormEditFigure : Form
    {
        private readonly ColorPalette _palette;
        private readonly string? _figuresFolder;
        private bool _updatingUi;

        public Figure Figure { get; private set; }

        private sealed class ColorOption
        {
            public string Id { get; set; } = string.Empty;
            public string Display { get; set; } = "(Немає)";
            public override string ToString() => Display;
        }

        public FormEditFigure(ColorPalette palette, Figure? figure = null, string? marksPath = null)
        {
            _palette = palette;
            _figuresFolder = string.IsNullOrEmpty(marksPath)
                ? null
                : Path.Combine(marksPath, "ColorControlFigures");

            if (figure != null)
            {
                var json = System.Text.Json.JsonSerializer.Serialize(figure, ColorBarModel.SerializerOptions);
                Figure = System.Text.Json.JsonSerializer.Deserialize<Figure>(json, ColorBarModel.SerializerOptions) ?? new Figure();
            }
            else
            {
                Figure = new Figure { Name = "New Figure" };
            }

            InitializeComponent();
            WireEvents();
            PopulateColorCombos();
            tbName.Text = Figure.Name;
            RefreshPrimitivesList();
        }

        private void WireEvents()
        {
            pnlCanvas.Paint += PnlCanvas_Paint;
            tbName.TextChanged += (s, e) => Figure.Name = tbName.Text;

            lbPrimitives.SelectedIndexChanged += (s, e) => LoadSelectedPrimitiveProps();

            btnAddLine.Click += (s, e) => AddPrimitive(new Line
            {
                From = new PointD(0, _palette.DefaultHeight / 2),
                To = new PointD(_palette.DefaultWidth, _palette.DefaultHeight / 2),
                StrokeId = DefaultColorId()
            });
            btnAddCircle.Click += (s, e) => AddPrimitive(new Circle
            {
                Center = new PointD(_palette.DefaultWidth / 2, _palette.DefaultHeight / 2),
                Radius = Math.Min(_palette.DefaultWidth, _palette.DefaultHeight) * 0.35,
                StrokeId = DefaultColorId()
            });
            btnAddRect.Click += (s, e) => AddPrimitive(new PdfRect
            {
                Coord = new PointD(0, 0),
                W = _palette.DefaultWidth,
                H = _palette.DefaultHeight,
                FillId = DefaultColorId()
            });
            btnAddTriangle.Click += (s, e) => AddPrimitive(new Triangle(
                0, 0,
                _palette.DefaultWidth, 0,
                0, _palette.DefaultHeight)
            {
                FillId = DefaultColorId()
            });

            btnRemovePrim.Click += BtnRemovePrim_Click;
            btnPrimUp.Click += (s, e) => MovePrimitive(-1);
            btnPrimDown.Click += (s, e) => MovePrimitive(1);

            btnPresets.Click += (s, e) => cmsPresets.Show(btnPresets, new Point(0, btnPresets.Height));
            miPresetReg.Click += (s, e) => ApplyPresetRegistration();
            miPresetRosette.Click += (s, e) => ApplyPresetRosette();
            miPresetGray.Click += (s, e) => ApplyPresetGrayBalance();

            cbFill.SelectedIndexChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            cbStroke.SelectedIndexChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            nudTint.ValueChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            nudStrokeW.ValueChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            nudX1.ValueChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            nudY1.ValueChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            nudX2.ValueChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            nudY2.ValueChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            nudX3.ValueChanged += (s, e) => ApplyPropsToSelectedPrimitive();
            nudY3.ValueChanged += (s, e) => ApplyPropsToSelectedPrimitive();

            btnSaveTemplate.Click += BtnSaveTemplate_Click;
            btnLoadTemplate.Click += BtnLoadTemplate_Click;
        }

        private string DefaultColorId()
        {
            return _palette.BaseColors.FirstOrDefault()?.Id ?? string.Empty;
        }

        private void PopulateColorCombos()
        {
            var options = new List<ColorOption> { new ColorOption { Id = string.Empty, Display = "(Немає)" } };
            foreach (var c in _palette.BaseColors)
            {
                var label = c.IsDynamicSlot ? $"[Slot {c.SlotIndex + 1}] {c.Name}" : c.Name;
                options.Add(new ColorOption { Id = c.Id, Display = label });
            }

            cbFill.DataSource = options.ToList();
            cbStroke.DataSource = options.ToList();
        }

        private void RefreshPrimitivesList(int selectIndex = -1)
        {
            _updatingUi = true;
            lbPrimitives.Items.Clear();
            for (int i = 0; i < Figure.Primitives.Count; i++)
            {
                var p = Figure.Primitives[i];
                lbPrimitives.Items.Add($"{i + 1}. {DescribePrimitive(p)}");
            }

            if (Figure.Primitives.Count > 0)
            {
                int idx = selectIndex >= 0 && selectIndex < Figure.Primitives.Count ? selectIndex : 0;
                lbPrimitives.SelectedIndex = idx;
            }
            _updatingUi = false;
            LoadSelectedPrimitiveProps();
            pnlCanvas.Invalidate();
        }

        private string DescribePrimitive(IPrimitive p)
        {
            return p switch
            {
                Line l => $"Line ({l.From?.X:0.##},{l.From?.Y:0.##})→({l.To?.X:0.##},{l.To?.Y:0.##})",
                Circle c => $"Circle ({c.Center?.X:0.##},{c.Center?.Y:0.##}) r={c.Radius:0.##}",
                PdfRect r => $"Rect ({r.Coord?.X:0.##},{r.Coord?.Y:0.##}) {r.W:0.##}×{r.H:0.##}",
                Triangle t => $"Triangle ({t.Point1?.X:0.##},{t.Point1?.Y:0.##})...",
                _ => p.GetType().Name
            };
        }

        private void AddPrimitive(IPrimitive prim)
        {
            Figure.Primitives.Add(prim);
            RefreshPrimitivesList(Figure.Primitives.Count - 1);
        }

        private void BtnRemovePrim_Click(object? sender, EventArgs e)
        {
            int idx = lbPrimitives.SelectedIndex;
            if (idx < 0 || idx >= Figure.Primitives.Count) return;
            Figure.Primitives.RemoveAt(idx);
            RefreshPrimitivesList(Math.Min(idx, Figure.Primitives.Count - 1));
        }

        private void MovePrimitive(int delta)
        {
            int idx = lbPrimitives.SelectedIndex;
            int target = idx + delta;
            if (idx < 0 || target < 0 || target >= Figure.Primitives.Count) return;
            var item = Figure.Primitives[idx];
            Figure.Primitives.RemoveAt(idx);
            Figure.Primitives.Insert(target, item);
            RefreshPrimitivesList(target);
        }

        private void LoadSelectedPrimitiveProps()
        {
            _updatingUi = true;
            try
            {
                int idx = lbPrimitives.SelectedIndex;
                bool hasSelection = idx >= 0 && idx < Figure.Primitives.Count;
                gbProps.Enabled = hasSelection;
                if (!hasSelection) return;

                var prim = Figure.Primitives[idx];
                if (prim is PrimitiveAbstract pa)
                {
                    SelectComboById(cbFill, pa.FillId);
                    SelectComboById(cbStroke, pa.StrokeId);
                    nudTint.Value = Math.Clamp((decimal)pa.Tint, 0, 100);
                }

                SetRowVisible(lblX3, nudX3, lblY3, nudY3, false);
                lblStrokeW.Visible = nudStrokeW.Visible = false;

                switch (prim)
                {
                    case Line l:
                        lblStrokeW.Visible = nudStrokeW.Visible = true;
                        nudStrokeW.Value = Math.Clamp((decimal)l.StrokeLen, 0, 10);
                        lblX1.Text = "From X:"; lblY1.Text = "From Y:";
                        lblX2.Text = "To X:"; lblY2.Text = "To Y:";
                        nudX1.Value = (decimal)(l.From?.X ?? 0);
                        nudY1.Value = (decimal)(l.From?.Y ?? 0);
                        nudX2.Value = (decimal)(l.To?.X ?? 0);
                        nudY2.Value = (decimal)(l.To?.Y ?? 0);
                        SetRowVisible(lblX2, nudX2, lblY2, nudY2, true);
                        break;

                    case Circle c:
                        lblStrokeW.Visible = nudStrokeW.Visible = true;
                        nudStrokeW.Value = Math.Clamp((decimal)c.StrokeLen, 0, 10);
                        lblX1.Text = "Center X:"; lblY1.Text = "Center Y:";
                        lblX2.Text = "Radius:"; lblY2.Text = "";
                        nudX1.Value = (decimal)(c.Center?.X ?? 0);
                        nudY1.Value = (decimal)(c.Center?.Y ?? 0);
                        nudX2.Value = (decimal)c.Radius;
                        lblX2.Visible = nudX2.Visible = true;
                        lblY2.Visible = nudY2.Visible = false;
                        break;

                    case PdfRect r:
                        lblX1.Text = "X:"; lblY1.Text = "Y:";
                        lblX2.Text = "W:"; lblY2.Text = "H:";
                        nudX1.Value = (decimal)(r.Coord?.X ?? 0);
                        nudY1.Value = (decimal)(r.Coord?.Y ?? 0);
                        nudX2.Value = (decimal)r.W;
                        nudY2.Value = (decimal)r.H;
                        SetRowVisible(lblX2, nudX2, lblY2, nudY2, true);
                        break;

                    case Triangle t:
                        lblX1.Text = "P1 X:"; lblY1.Text = "P1 Y:";
                        lblX2.Text = "P2 X:"; lblY2.Text = "P2 Y:";
                        lblX3.Text = "P3 X:"; lblY3.Text = "P3 Y:";
                        nudX1.Value = (decimal)(t.Point1?.X ?? 0);
                        nudY1.Value = (decimal)(t.Point1?.Y ?? 0);
                        nudX2.Value = (decimal)(t.Point2?.X ?? 0);
                        nudY2.Value = (decimal)(t.Point2?.Y ?? 0);
                        nudX3.Value = (decimal)(t.Point3?.X ?? 0);
                        nudY3.Value = (decimal)(t.Point3?.Y ?? 0);
                        SetRowVisible(lblX2, nudX2, lblY2, nudY2, true);
                        SetRowVisible(lblX3, nudX3, lblY3, nudY3, true);
                        break;
                }
            }
            finally
            {
                _updatingUi = false;
            }
        }

        private static void SetRowVisible(Control c1, Control c2, Control c3, Control c4, bool visible)
        {
            c1.Visible = c2.Visible = c3.Visible = c4.Visible = visible;
        }

        private static void SelectComboById(ComboBox cb, string? id)
        {
            for (int i = 0; i < cb.Items.Count; i++)
            {
                if (cb.Items[i] is ColorOption opt && opt.Id == (id ?? string.Empty))
                {
                    cb.SelectedIndex = i;
                    return;
                }
            }
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
        }

        private void ApplyPropsToSelectedPrimitive()
        {
            if (_updatingUi) return;
            int idx = lbPrimitives.SelectedIndex;
            if (idx < 0 || idx >= Figure.Primitives.Count) return;

            var prim = Figure.Primitives[idx];
            if (prim is PrimitiveAbstract pa)
            {
                var fillId = (cbFill.SelectedItem as ColorOption)?.Id;
                var strokeId = (cbStroke.SelectedItem as ColorOption)?.Id;
                pa.FillId = string.IsNullOrEmpty(fillId) ? null : fillId;
                pa.StrokeId = string.IsNullOrEmpty(strokeId) ? null : strokeId;
                pa.Tint = (double)nudTint.Value;
            }

            switch (prim)
            {
                case Line l:
                    l.StrokeLen = (double)nudStrokeW.Value;
                    l.From = new PointD((double)nudX1.Value, (double)nudY1.Value);
                    l.To = new PointD((double)nudX2.Value, (double)nudY2.Value);
                    break;
                case Circle c:
                    c.StrokeLen = (double)nudStrokeW.Value;
                    c.Center = new PointD((double)nudX1.Value, (double)nudY1.Value);
                    c.Radius = (double)nudX2.Value;
                    break;
                case PdfRect r:
                    r.Coord = new PointD((double)nudX1.Value, (double)nudY1.Value);
                    r.W = (double)nudX2.Value;
                    r.H = (double)nudY2.Value;
                    break;
                case Triangle t:
                    t.Point1 = new PointD((double)nudX1.Value, (double)nudY1.Value);
                    t.Point2 = new PointD((double)nudX2.Value, (double)nudY2.Value);
                    t.Point3 = new PointD((double)nudX3.Value, (double)nudY3.Value);
                    break;
            }

            _updatingUi = true;
            lbPrimitives.Items[idx] = $"{idx + 1}. {DescribePrimitive(prim)}";
            _updatingUi = false;
            pnlCanvas.Invalidate();
        }

        private void PnlCanvas_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            double cellW = Math.Max(1, _palette.DefaultWidth);
            double cellH = Math.Max(1, _palette.DefaultHeight);

            float pad = 24f;
            float availW = Math.Max(20f, pnlCanvas.Width - pad * 2);
            float availH = Math.Max(20f, pnlCanvas.Height - pad * 2);
            float scale = (float)Math.Min(availW / cellW, availH / cellH);

            float drawW = (float)(cellW * scale);
            float drawH = (float)(cellH * scale);
            float ox = (pnlCanvas.Width - drawW) / 2f;
            float oy = (pnlCanvas.Height - drawH) / 2f;

            // Біле поле клітинки
            g.FillRectangle(Brushes.White, ox, oy, drawW, drawH);

            // Сітка 0.5 мм
            using (var gridPen = new Pen(Color.FromArgb(235, 235, 235), 1f))
            {
                for (double x = 0.5; x < cellW; x += 0.5)
                {
                    float px = ox + (float)(x * scale);
                    g.DrawLine(gridPen, px, oy, px, oy + drawH);
                }
                for (double y = 0.5; y < cellH; y += 0.5)
                {
                    float py = oy + (float)(y * scale);
                    g.DrawLine(gridPen, ox, py, ox + drawW, py);
                }
            }

            ColorControlPreviewRenderer.DrawElement(g, _palette, Figure, ox, oy, scale);

            using (var borderPen = new Pen(Color.Gray, 1f))
            {
                g.DrawRectangle(borderPen, ox, oy, drawW, drawH);
            }
        }

        private void ApplyPresetRegistration()
        {
            var regColor = _palette.BaseColors.FirstOrDefault(c => !c.IsDynamicSlot && c.Name == "All")?.Id
                           ?? DefaultColorId();
            double w = _palette.DefaultWidth;
            double h = _palette.DefaultHeight;

            Figure.Name = "Registration";
            tbName.Text = Figure.Name;
            Figure.Primitives = new List<IPrimitive>
            {
                new Line { From = new PointD(0, h / 2), To = new PointD(w, h / 2), StrokeId = regColor },
                new Line { From = new PointD(w / 2, 0), To = new PointD(w / 2, h), StrokeId = regColor },
                new Circle { Center = new PointD(w / 2, h / 2), Radius = Math.Min(w, h) * 0.33, StrokeId = regColor }
            };
            RefreshPrimitivesList();
        }

        private void ApplyPresetRosette()
        {
            var fillId = DefaultColorId();
            double w = _palette.DefaultWidth;
            double h = _palette.DefaultHeight;
            double cx = w / 2.0;
            double cy = h / 2.0;

            Figure.Name = "Rosette";
            tbName.Text = Figure.Name;
            Figure.Primitives.Clear();

            int sectors = 16;
            for (int i = 0; i < sectors; i++)
            {
                double a1 = (2 * Math.PI * i) / sectors;
                double a2 = a1 + (Math.PI / sectors);
                var p1 = RayToBox(cx, cy, a1, w, h);
                var p2 = RayToBox(cx, cy, a2, w, h);
                Figure.Primitives.Add(new Triangle(new PointD(cx, cy), p1, p2) { FillId = fillId });
            }
            RefreshPrimitivesList();
        }

        private static PointD RayToBox(double cx, double cy, double angle, double w, double h)
        {
            double dx = Math.Cos(angle);
            double dy = Math.Sin(angle);
            double tx = Math.Abs(dx) > 1e-9 ? (dx > 0 ? (w - cx) / dx : -cx / dx) : double.MaxValue;
            double ty = Math.Abs(dy) > 1e-9 ? (dy > 0 ? (h - cy) / dy : -cy / dy) : double.MaxValue;
            double t = Math.Min(tx, ty);
            return new PointD(Math.Round(cx + dx * t, 2), Math.Round(cy + dy * t, 2));
        }

        private void ApplyPresetGrayBalance()
        {
            var c1 = DefaultColorId();
            var c2 = _palette.BaseColors.Skip(1).FirstOrDefault()?.Id ?? c1;
            double w = _palette.DefaultWidth;
            double h = _palette.DefaultHeight;

            Figure.Name = "Gray Balance";
            tbName.Text = Figure.Name;
            Figure.Primitives = new List<IPrimitive>
            {
                new Triangle(0, 0, w, 0, 0, h) { FillId = c1 },
                new Triangle(0, h, w, 0, w, h) { FillId = c2, Tint = 50 }
            };
            RefreshPrimitivesList();
        }

        private void BtnSaveTemplate_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_figuresFolder) && !Directory.Exists(_figuresFolder))
                Directory.CreateDirectory(_figuresFolder);

            using var sfd = new SaveFileDialog
            {
                InitialDirectory = _figuresFolder ?? Environment.CurrentDirectory,
                Filter = "Figure Template (*.json)|*.json",
                FileName = string.IsNullOrWhiteSpace(Figure.Name) ? "figure.json" : $"{Figure.Name}.json"
            };
            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                ColorBarModel.SaveFigureTemplate(Figure, sfd.FileName);
            }
        }

        private void BtnLoadTemplate_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_figuresFolder) && !Directory.Exists(_figuresFolder))
                Directory.CreateDirectory(_figuresFolder);

            using var ofd = new OpenFileDialog
            {
                InitialDirectory = _figuresFolder ?? Environment.CurrentDirectory,
                Filter = "Figure Template (*.json)|*.json"
            };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                var loaded = ColorBarModel.LoadFigureTemplate(ofd.FileName);
                if (loaded != null)
                {
                    Figure = loaded;
                    Figure.Id = Guid.NewGuid().ToString();
                    _palette.RemapMissingColors(Figure);
                    tbName.Text = Figure.Name;
                    RefreshPrimitivesList();
                }
            }
        }
    }
}
