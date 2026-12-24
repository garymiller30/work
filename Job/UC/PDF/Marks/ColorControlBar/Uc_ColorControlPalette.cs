using JobSpace.Static.Pdf.Imposition.Models;
using JobSpace.Static.Pdf.Imposition.Models.Marks;
using JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives;
using JobSpace.UserForms.PDF.ImposItems.Marks;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ColorBarModel = JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControlBar;
using PdfRect = JobSpace.Static.Pdf.Imposition.Models.Marks.ColorControl.Primitives.Rectangle;

namespace JobSpace.UC.PDF.Marks.ColorControlBar
{
    public partial class Uc_ColorControlPalette : UserControl
    {
        private ColorPalette? _palette;
        private string? _marksPath;

        public event EventHandler<IPrimitive>? ElementAddToBarRequested;
        public event EventHandler? PaletteChanged;

        private sealed class ColorChoice
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public override string ToString() => Name;
        }

        public Uc_ColorControlPalette()
        {
            InitializeComponent();
            WireEvents();
        }

        public void SetPalette(ColorPalette palette, string? marksPath = null)
        {
            _palette = palette;
            _marksPath = marksPath;
            RefreshColorChoices();
            RefreshElementsList();
        }

        public void RefreshPalette()
        {
            RefreshColorChoices();
            RefreshElementsList();
        }

        private void WireEvents()
        {
            lbElements.DrawItem += LbElements_DrawItem;
            lbElements.DoubleClick += (s, e) => AddSelectedToBar();

            tsbAddRect.Click += (s, e) => AddQuickRectangle();
            btnQuickRectAdd.Click += (s, e) => AddQuickRectangle();
            tsbAddFigure.Click += (s, e) => CreateNewFigure();
            tsbLoadFigure.Click += (s, e) => LoadFigureFromTemplate();
            tsbCreateGroup.Click += (s, e) => CreateGroupFromSelection();
            tsbEdit.Click += (s, e) => EditSelectedElement();
            tsbDelete.Click += (s, e) => DeleteSelectedElements();
            tsbAddToBar.Click += (s, e) => AddSelectedToBar();
        }

        private void RefreshColorChoices()
        {
            var prevId = (cbQuickColor.SelectedItem as ColorChoice)?.Id;
            cbQuickColor.Items.Clear();
            if (_palette == null) return;

            foreach (var c in _palette.BaseColors)
            {
                string label = c.IsDynamicSlot ? $"[Slot {c.SlotIndex + 1}] {c.Name}" : c.Name;
                cbQuickColor.Items.Add(new ColorChoice { Id = c.Id, Name = label });
            }

            if (cbQuickColor.Items.Count > 0)
            {
                int idx = -1;
                if (!string.IsNullOrEmpty(prevId))
                {
                    for (int i = 0; i < cbQuickColor.Items.Count; i++)
                    {
                        if (((ColorChoice)cbQuickColor.Items[i]).Id == prevId) { idx = i; break; }
                    }
                }
                cbQuickColor.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        private void RefreshElementsList()
        {
            lbElements.Items.Clear();
            if (_palette == null) return;

            foreach (var el in _palette.Elements)
            {
                lbElements.Items.Add(el);
            }
        }

        private void AddQuickRectangle()
        {
            if (_palette == null) return;
            if (cbQuickColor.SelectedItem is not ColorChoice choice) return;

            double tint = (double)nudQuickTint.Value;
            _palette.CreateRectangle(choice.Id, tint);
            RefreshElementsList();
            PaletteChanged?.Invoke(this, EventArgs.Empty);
        }

        private void CreateNewFigure()
        {
            if (_palette == null) return;
            using var form = new FormEditFigure(_palette, null, _marksPath);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _palette.Elements.Add(form.Figure);
                RefreshElementsList();
                PaletteChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void LoadFigureFromTemplate()
        {
            if (_palette == null) return;
            string? folder = string.IsNullOrEmpty(_marksPath) ? null : Path.Combine(_marksPath, "ColorControlFigures");
            if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            using var ofd = new OpenFileDialog
            {
                InitialDirectory = folder ?? Environment.CurrentDirectory,
                Filter = "Figure Template (*.json)|*.json"
            };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                var fig = ColorBarModel.LoadFigureTemplate(ofd.FileName);
                if (fig != null)
                {
                    fig.Id = Guid.NewGuid().ToString();
                    _palette.RemapMissingColors(fig);
                    _palette.Elements.Add(fig);
                    RefreshElementsList();
                    PaletteChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void CreateGroupFromSelection()
        {
            if (_palette == null) return;
            var selected = lbElements.SelectedItems.Cast<IPrimitive>().ToList();
            if (selected.Count == 0)
            {
                MessageBox.Show("Виділіть у списку хоча б один елемент (Ctrl+клік для кількох), щоб об'єднати у групу.",
                    "Створення групи", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var group = _palette.GroupAdd();
            group.Name = $"Group ({selected.Count})";
            foreach (var item in selected)
            {
                if (item is Group g)
                {
                    foreach (var sub in g.Items) group.Items.Add(sub);
                }
                else
                {
                    group.Items.Add(item);
                }
            }

            RefreshElementsList();
            PaletteChanged?.Invoke(this, EventArgs.Empty);
        }

        private void EditSelectedElement()
        {
            if (_palette == null || lbElements.SelectedItem is not IPrimitive selected) return;

            if (selected is Figure fig)
            {
                using var form = new FormEditFigure(_palette, fig, _marksPath);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    fig.Name = form.Figure.Name;
                    fig.Primitives = form.Figure.Primitives;
                    _palette.SyncFigureInGroups(fig);
                    RefreshElementsList();
                    PaletteChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            else if (selected is Group grp)
            {
                string? newName = PromptText("Назва групи", "Введіть назву групи:", grp.Name);
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    grp.Name = newName.Trim();
                    RefreshElementsList();
                    PaletteChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void DeleteSelectedElements()
        {
            if (_palette == null) return;
            var selected = lbElements.SelectedItems.Cast<IPrimitive>().ToList();
            if (selected.Count == 0) return;

            foreach (var item in selected)
            {
                _palette.Elements.Remove(item);
            }
            RefreshElementsList();
            PaletteChanged?.Invoke(this, EventArgs.Empty);
        }

        private void AddSelectedToBar()
        {
            if (lbElements.SelectedItem is IPrimitive selected)
            {
                ElementAddToBarRequested?.Invoke(this, selected);
            }
        }

        private void LbElements_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || _palette == null) return;
            if (lbElements.Items[e.Index] is not IPrimitive item) return;

            e.DrawBackground();
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float previewMaxW = 110f;
            float cellH = e.Bounds.Height - 8f;
            float scale = (float)(cellH / Math.Max(1, _palette.DefaultHeight));
            float totalW = ColorControlPreviewRenderer.GetElementWidthMm(_palette, item) * scale;
            if (totalW > previewMaxW)
            {
                scale *= previewMaxW / totalW;
            }

            float drawY = e.Bounds.Top + (e.Bounds.Height - (float)(_palette.DefaultHeight * scale)) / 2f;
            float endX = ColorControlPreviewRenderer.DrawElement(g, _palette, item, e.Bounds.Left + 6f, drawY, scale);

            using (var border = new Pen(Color.Gray, 1f))
            {
                g.DrawRectangle(border, e.Bounds.Left + 6f, drawY,
                    Math.Max(4f, endX - (e.Bounds.Left + 6f)),
                    Math.Max(4f, (float)(_palette.DefaultHeight * scale)));
            }

            string label = DescribeElement(item);
            float textX = e.Bounds.Left + previewMaxW + 14f;
            using var textBrush = new SolidBrush(e.ForeColor);
            var textRect = new RectangleF(textX, e.Bounds.Top + 4f, e.Bounds.Right - textX - 4f, e.Bounds.Height - 8f);
            using var sf = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            g.DrawString(label, e.Font ?? Font, textBrush, textRect, sf);

            e.DrawFocusRectangle();
        }

        private string DescribeElement(IPrimitive item)
        {
            if (_palette == null) return item.GetType().Name;
            return item switch
            {
                PdfRect r => $"[Плашка] {_palette.GetBaseColorById(r.FillId)?.Name ?? "?"} {r.Tint:0}%",
                Figure f => $"[Фігура] {(string.IsNullOrWhiteSpace(f.Name) ? "Figure" : f.Name)} ({f.Primitives.Count} ел.)",
                Group g => $"[Група] {(string.IsNullOrWhiteSpace(g.Name) ? "Group" : g.Name)} ({g.Items.Count} ел.)",
                _ => item.GetType().Name
            };
        }

        private static string? PromptText(string title, string prompt, string defaultValue)
        {
            using var form = new Form
            {
                Width = 340,
                Height = 140,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var lbl = new Label { Left = 12, Top = 12, Text = prompt, AutoSize = true };
            var tb = new TextBox { Left = 12, Top = 34, Width = 300, Text = defaultValue };
            var ok = new Button { Text = "OK", Left = 156, Width = 75, Top = 66, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Скасувати", Left = 237, Width = 75, Top = 66, DialogResult = DialogResult.Cancel };
            form.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;
            return form.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }
    }
}
