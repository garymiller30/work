using Interfaces.FileBrowser;
using JobSpace.Models;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace JobSpace.UserForms.PDF
{
    public sealed class FormPdfToolPalette : KryptonForm
    {
        private readonly List<ToolEntry> _allEntries;
        private readonly HashSet<string> _pinnedToolNames;
        private readonly Func<ToolInfo, Image> _getToolIcon;
        private readonly Func<ToolInfo, bool> _isToolAllowed;
        private readonly Action<ToolInfo> _onTogglePin;

        private readonly KryptonTextBox _searchBox = new KryptonTextBox();
        private readonly ListBox _resultsList = new ListBox();
        private readonly KryptonLabel _hintLabel = new KryptonLabel();

        public ToolInfo SelectedTool { get; private set; }

        public FormPdfToolPalette(
            IEnumerable<ToolInfo> tools,
            PdfToolUsageStats stats,
            IEnumerable<string> pinnedToolNames,
            Func<ToolInfo, Image> getToolIcon,
            Func<ToolInfo, bool> isToolAllowed = null,
            Action<ToolInfo> onTogglePin = null)
        {
            _getToolIcon = getToolIcon;
            _isToolAllowed = isToolAllowed;
            _onTogglePin = onTogglePin;
            _pinnedToolNames = new HashSet<string>(
                pinnedToolNames ?? Enumerable.Empty<string>(),
                StringComparer.OrdinalIgnoreCase);

            var statsDict = stats?.Tools ?? new Dictionary<string, PdfToolUsageItem>(StringComparer.OrdinalIgnoreCase);

            _allEntries = (tools ?? Enumerable.Empty<ToolInfo>())
                .Where(t => t != null && t.Meta != null)
                .Select(t =>
                {
                    var key = t.ToolType.FullName ?? t.ToolType.Name;
                    statsDict.TryGetValue(key, out var usage);
                    var allowed = _isToolAllowed == null || _isToolAllowed(t);

                    return new ToolEntry
                    {
                        Tool = t,
                        ToolKey = key,
                        Name = t.Meta.Name ?? t.ToolType.Name,
                        Description = t.Meta.Description ?? string.Empty,
                        Keywords = t.Meta.Keywords ?? string.Empty,
                        MenuPathDisplay = FormatMenuPath(t.Meta.MenuPath),
                        TypeName = t.ToolType.Name,
                        Order = t.Meta.Order,
                        LaunchCount = usage?.LaunchCount ?? 0,
                        LastStartedUtc = usage?.LastStartedUtc ?? DateTime.MinValue,
                        IsAllowed = allowed
                    };
                })
                .ToList();

            InitializeComponent();
            UpdateResults(string.Empty);
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Швидкий пошук PDF-утиліт";
            ClientSize = new Size(680, 440);
            MinimumSize = new Size(520, 320);
            StartPosition = FormStartPosition.CenterParent;
            ShowIcon = false;
            KeyPreview = true;
            FormBorderStyle = FormBorderStyle.Sizable;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(10, 10, 10, 6)
            };

            _searchBox.Dock = DockStyle.Fill;
            _searchBox.Font = new Font("Segoe UI", 12f, FontStyle.Regular);
            _searchBox.CueHint.CueHintText = "Введіть назву, дію або розділ меню...";
            _searchBox.TextChanged += (s, e) => UpdateResults(_searchBox.Text);
            _searchBox.KeyDown += SearchBox_KeyDown;
            topPanel.Controls.Add(_searchBox);

            _resultsList.Dock = DockStyle.Fill;
            _resultsList.BorderStyle = BorderStyle.None;
            _resultsList.DrawMode = DrawMode.OwnerDrawFixed;
            _resultsList.ItemHeight = 50;
            _resultsList.IntegralHeight = false;
            _resultsList.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            _resultsList.DrawItem += ResultsList_DrawItem;
            _resultsList.DoubleClick += (s, e) => ConfirmSelection();
            _resultsList.KeyDown += ResultsList_KeyDown;

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                Padding = new Padding(10, 4, 10, 4)
            };

            _hintLabel.Dock = DockStyle.Fill;
            _hintLabel.StateCommon.ShortText.Color1 = SystemColors.GrayText;
            _hintLabel.StateCommon.ShortText.Font = new Font("Segoe UI", 8.5f);
            _hintLabel.Values.Text = "↑↓ вибір   ·   Enter запуск   ·   Ctrl+B закріпити на панелі   ·   Esc закрити";
            bottomPanel.Controls.Add(_hintLabel);

            Controls.Add(_resultsList);
            Controls.Add(topPanel);
            Controls.Add(bottomPanel);

            Shown += (s, e) =>
            {
                _searchBox.Focus();
                _searchBox.SelectAll();
            };

            ResumeLayout(false);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            }

            if (keyData == (Keys.Control | Keys.B))
            {
                TogglePinSelected();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                MoveSelection(1);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                MoveSelection(-1);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.PageDown)
            {
                MoveSelection(6);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.PageUp)
            {
                MoveSelection(-6);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                ConfirmSelection();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void ResultsList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ConfirmSelection();
                e.Handled = true;
            }
            else if (!e.Control && !e.Alt && e.KeyCode >= Keys.A && e.KeyCode <= Keys.Z)
            {
                _searchBox.Focus();
            }
        }

        private void MoveSelection(int delta)
        {
            if (_resultsList.Items.Count == 0)
                return;

            var next = _resultsList.SelectedIndex + delta;
            if (next < 0)
                next = 0;
            else if (next >= _resultsList.Items.Count)
                next = _resultsList.Items.Count - 1;

            _resultsList.SelectedIndex = next;
        }

        private void TogglePinSelected()
        {
            if (_onTogglePin == null)
                return;

            if (_resultsList.SelectedItem is not ToolEntry entry)
                return;

            var toolName = entry.TypeName;
            if (_pinnedToolNames.Contains(toolName))
                _pinnedToolNames.Remove(toolName);
            else
                _pinnedToolNames.Add(toolName);

            _onTogglePin(entry.Tool);
            _resultsList.Invalidate();
        }

        private void ConfirmSelection()
        {
            if (_resultsList.SelectedItem is not ToolEntry entry)
                return;

            SelectedTool = entry.Tool;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void UpdateResults(string rawQuery)
        {
            var query = (rawQuery ?? string.Empty).Trim();
            List<ToolEntry> matches;

            if (string.IsNullOrEmpty(query))
            {
                matches = _allEntries
                    .OrderByDescending(e => ComputeFrecencyScore(e))
                    .ThenBy(e => e.Order)
                    .ThenBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase)
                    .ToList();
            }
            else
            {
                var tokens = query.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                var scored = new List<KeyValuePair<double, ToolEntry>>();

                foreach (var entry in _allEntries)
                {
                    var matchScore = ScoreEntry(entry, tokens);
                    if (matchScore <= 0)
                        continue;

                    var totalScore = matchScore + Math.Min(ComputeFrecencyScore(entry) * 0.5, 25.0);
                    scored.Add(new KeyValuePair<double, ToolEntry>(totalScore, entry));
                }

                matches = scored
                    .OrderByDescending(x => x.Key)
                    .ThenBy(x => x.Value.Order)
                    .ThenBy(x => x.Value.Name, StringComparer.CurrentCultureIgnoreCase)
                    .Select(x => x.Value)
                    .ToList();
            }

            _resultsList.BeginUpdate();
            _resultsList.Items.Clear();
            foreach (var item in matches)
            {
                _resultsList.Items.Add(item);
            }

            if (_resultsList.Items.Count > 0)
                _resultsList.SelectedIndex = 0;

            _resultsList.EndUpdate();

            _hintLabel.Values.Text = matches.Count == 0
                ? "Нічого не знайдено. Спробуйте іншу назву або англійський термін."
                : $"Знайдено: {matches.Count}   ·   ↑↓ вибір   ·   Enter запуск   ·   Ctrl+B закріпити   ·   Esc закрити";
        }

        private void ResultsList_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _resultsList.Items.Count)
                return;

            var entry = (ToolEntry)_resultsList.Items[e.Index];
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var backColor = isSelected ? System.Drawing.Color.FromArgb(229, 241, 251) : SystemColors.Window;
            var primaryColor = entry.IsAllowed
                ? (isSelected ? System.Drawing.Color.FromArgb(16, 42, 67) : SystemColors.WindowText)
                : SystemColors.GrayText;
            var secondaryColor = isSelected ? System.Drawing.Color.FromArgb(72, 101, 129) : SystemColors.GrayText;

            using (var bgBrush = new SolidBrush(backColor))
            {
                g.FillRectangle(bgBrush, e.Bounds);
            }

            if (isSelected)
            {
                using (var accentBrush = new SolidBrush(System.Drawing.Color.FromArgb(0, 120, 212)))
                {
                    g.FillRectangle(accentBrush, e.Bounds.Left, e.Bounds.Top, 3, e.Bounds.Height);
                }
            }

            // Icon
            var iconRect = new Rectangle(e.Bounds.Left + 12, e.Bounds.Top + (e.Bounds.Height - 24) / 2, 24, 24);
            var icon = _getToolIcon?.Invoke(entry.Tool);
            if (icon != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(icon, iconRect);
            }

            var textLeft = iconRect.Right + 10;
            var rightPadding = 12;
            var maxTextWidth = Math.Max(40, e.Bounds.Right - textLeft - rightPadding);

            // Right-side metadata: pinned / lock / menu path
            var isPinned = _pinnedToolNames.Contains(entry.TypeName);
            var badgeParts = new List<string>();
            if (isPinned) badgeParts.Add("★");
            if (!entry.IsAllowed) badgeParts.Add("🔒");
            if (!string.IsNullOrEmpty(entry.MenuPathDisplay)) badgeParts.Add(entry.MenuPathDisplay);
            var rightText = string.Join("  ", badgeParts);

            using (var titleFont = new Font(e.Font, FontStyle.Bold))
            using (var descFont = new Font(e.Font.FontFamily, 8.5f, FontStyle.Regular))
            using (var metaFont = new Font(e.Font.FontFamily, 8.25f, FontStyle.Regular))
            {
                var rightWidth = 0;
                if (!string.IsNullOrEmpty(rightText))
                {
                    var measured = TextRenderer.MeasureText(rightText, metaFont);
                    rightWidth = Math.Min(measured.Width + 6, maxTextWidth / 2);
                    var rightRect = new Rectangle(e.Bounds.Right - rightPadding - rightWidth, e.Bounds.Top + 7, rightWidth, 18);
                    TextRenderer.DrawText(
                        g,
                        rightText,
                        metaFont,
                        rightRect,
                        isPinned ? System.Drawing.Color.FromArgb(180, 120, 0) : secondaryColor,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }

                var titleRect = new Rectangle(textLeft, e.Bounds.Top + 6, maxTextWidth - rightWidth - (rightWidth > 0 ? 8 : 0), 20);
                TextRenderer.DrawText(
                    g,
                    entry.Name,
                    titleFont,
                    titleRect,
                    primaryColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                if (!string.IsNullOrEmpty(entry.Description))
                {
                    var descRect = new Rectangle(textLeft, e.Bounds.Top + 26, maxTextWidth, 18);
                    TextRenderer.DrawText(
                        g,
                        entry.Description,
                        descFont,
                        descRect,
                        secondaryColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
            }

            // Bottom separator
            using (var pen = new Pen(System.Drawing.Color.FromArgb(236, 239, 244)))
            {
                g.DrawLine(pen, e.Bounds.Left + 46, e.Bounds.Bottom - 1, e.Bounds.Right - 8, e.Bounds.Bottom - 1);
            }
        }

        private static double ComputeFrecencyScore(ToolEntry entry)
        {
            if (entry.LaunchCount <= 0)
                return 0;

            var daysSince = entry.LastStartedUtc == DateTime.MinValue
                ? 365
                : Math.Max(0, (DateTime.UtcNow - entry.LastStartedUtc).TotalDays);

            double recencyMultiplier;
            if (daysSince <= 1) recencyMultiplier = 2.0;
            else if (daysSince <= 7) recencyMultiplier = 1.5;
            else if (daysSince <= 30) recencyMultiplier = 1.2;
            else recencyMultiplier = 0.8;

            return Math.Min(entry.LaunchCount, 50) * recencyMultiplier;
        }

        private static double ScoreEntry(ToolEntry entry, string[] tokens)
        {
            double total = 0;

            foreach (var rawToken in tokens)
            {
                var token = rawToken.ToLowerInvariant();
                var altToken = ConvertKeyboardLayout(token);

                var score = ScoreToken(entry, token);
                if (!string.Equals(altToken, token, StringComparison.Ordinal))
                {
                    var altScore = ScoreToken(entry, altToken);
                    if (altScore > score)
                        score = altScore;
                }

                if (score <= 0)
                    return 0;

                total += score;
            }

            return total;
        }

        private static double ScoreToken(ToolEntry entry, string token)
        {
            var name = entry.Name.ToLowerInvariant();
            var keywords = entry.Keywords.ToLowerInvariant();
            var typeName = entry.TypeName.ToLowerInvariant();
            var menuPath = entry.MenuPathDisplay.ToLowerInvariant();
            var desc = entry.Description.ToLowerInvariant();

            if (name == token) return 150;
            if (name.StartsWith(token, StringComparison.Ordinal)) return 110;
            if (ContainsWordStart(name, token)) return 95;
            if (name.Contains(token)) return 80;

            if (!string.IsNullOrEmpty(keywords) && keywords.Contains(token)) return 65;
            if (typeName.Contains(token)) return 55;
            if (menuPath.Contains(token)) return 45;
            if (desc.Contains(token)) return 35;

            if (token.Length >= 2)
            {
                if (IsSubsequence(name, token)) return 25;
                if (IsSubsequence(typeName, token)) return 20;
            }

            return 0;
        }

        private static bool ContainsWordStart(string text, string token)
        {
            var idx = text.IndexOf(token, StringComparison.Ordinal);
            while (idx >= 0)
            {
                if (idx == 0 || !char.IsLetterOrDigit(text[idx - 1]))
                    return true;
                idx = text.IndexOf(token, idx + 1, StringComparison.Ordinal);
            }
            return false;
        }

        private static bool IsSubsequence(string text, string pattern)
        {
            var p = 0;
            for (var i = 0; i < text.Length && p < pattern.Length; i++)
            {
                if (text[i] == pattern[p])
                    p++;
            }
            return p == pattern.Length;
        }

        private static string FormatMenuPath(string menuPath)
        {
            if (string.IsNullOrWhiteSpace(menuPath))
                return string.Empty;

            var parts = menuPath
                .Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p));

            return string.Join(" → ", parts);
        }

        private const string EnLayout = "qwertyuiop[]asdfghjkl;'zxcvbnm,.";
        private const string UaLayout = "йцукенгшщзхїфівапролджєячсмитьбю";

        private static string ConvertKeyboardLayout(string input)
        {
            var chars = input.ToCharArray();
            var changed = false;

            for (var i = 0; i < chars.Length; i++)
            {
                var c = chars[i];
                var enIdx = EnLayout.IndexOf(c);
                if (enIdx >= 0)
                {
                    chars[i] = UaLayout[enIdx];
                    changed = true;
                    continue;
                }

                var uaIdx = UaLayout.IndexOf(c);
                if (uaIdx >= 0)
                {
                    chars[i] = EnLayout[uaIdx];
                    changed = true;
                }
            }

            return changed ? new string(chars) : input;
        }

        private sealed class ToolEntry
        {
            public ToolInfo Tool { get; set; }
            public string ToolKey { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string Keywords { get; set; }
            public string MenuPathDisplay { get; set; }
            public string TypeName { get; set; }
            public int Order { get; set; }
            public int LaunchCount { get; set; }
            public DateTime LastStartedUtc { get; set; }
            public bool IsAllowed { get; set; }
        }
    }
}
