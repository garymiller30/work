using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using Interfaces;
using JobSpace.Models;
using JobSpace.Static;
using JobSpace.Static.Pdf.Common;

namespace JobSpace.UserForms
{


    public sealed partial class FormGetTrimBox : KryptonForm
    {
        private IFileSystemInfoExt InfoExt;
        public readonly TrimBoxResult Result = new TrimBoxResult();

        private List<PdfPageInfo> _pagesInfo = new();
        private int _currentPageIdx = 0;
        private int _totalPages = 1;
        private readonly Dictionary<int, Bitmap> _previewCache = new();
        private readonly HashSet<int> _loadingPages = new();
        private readonly HashSet<int> _failedPages = new();
        private readonly CancellationTokenSource _cts = new();
        private bool _isInitializing = false;

        public FormGetTrimBox()
        {
            InitializeComponent();
            DialogResult = DialogResult.Cancel;
        }

        public FormGetTrimBox(IFileSystemInfoExt fileSystemInfoExt) : this()
        {
            InfoExt = fileSystemInfoExt;
            _isInitializing = true;
            try
            {
                numericUpDownWidth.Value = InfoExt.Format.Width;
                numericUpDownHeight.Value = InfoExt.Format.Height;
            }
            finally
            {
                _isInitializing = false;
            }

            InitPlaceholderPageInfo();
            UpdatePageNav();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _ = LoadPagesInfoAsync();
            TriggerLoadPageBitmap(_currentPageIdx);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _cts.Cancel();
            _cts.Dispose();

            foreach (var bmp in _previewCache.Values)
            {
                bmp?.Dispose();
            }
            _previewCache.Clear();
        }

        private void InitPlaceholderPageInfo()
        {
            if (InfoExt?.Format.Width > 0 && InfoExt.Format.Height > 0)
            {
                var mediaBox = new Box
                {
                    width = (double)InfoExt.Format.Width * PdfHelper.mn,
                    height = (double)InfoExt.Format.Height * PdfHelper.mn
                };
                _pagesInfo = new List<PdfPageInfo>
                {
                    new PdfPageInfo { Mediabox = mediaBox, Trimbox = mediaBox }
                };
                _totalPages = 1;
            }
        }

        private async Task LoadPagesInfoAsync()
        {
            if (InfoExt?.FileInfo == null) return;

            var token = _cts.Token;
            string filePath = InfoExt.FileInfo.FullName;

            try
            {
                var pages = await Task.Run(() =>
                {
                    if (token.IsCancellationRequested) return null;
                    return PdfHelper.GetPagesInfo(filePath);
                }, token);

                if (IsDisposed || token.IsCancellationRequested) return;

                if (pages != null && pages.Count > 0)
                {
                    _pagesInfo = pages;
                    _totalPages = pages.Count;
                    UpdatePageNav();
                    UpdatePreview();
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Logger.Log.Error(null, "FormGetTrimBox.LoadPagesInfoAsync", ex.Message);
            }
        }

        private void UpdatePreview_Event(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            pictureBoxPreview?.Invalidate();
        }

        private void pictureBoxPreview_Resize(object sender, EventArgs e)
        {
            pictureBoxPreview?.Invalidate();
        }

        private void buttonPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPageIdx > 0)
            {
                _currentPageIdx--;
                UpdatePageNav();
                TriggerLoadPageBitmap(_currentPageIdx);
                UpdatePreview();
            }
        }

        private void buttonNextPage_Click(object sender, EventArgs e)
        {
            if (_currentPageIdx < _totalPages - 1)
            {
                _currentPageIdx++;
                UpdatePageNav();
                TriggerLoadPageBitmap(_currentPageIdx);
                UpdatePreview();
            }
        }

        private void UpdatePageNav()
        {
            labelPageNav.Text = $"{_currentPageIdx + 1} / {_totalPages}";
            buttonPrevPage.Enabled = _currentPageIdx > 0;
            buttonNextPage.Enabled = _currentPageIdx < _totalPages - 1;
        }

        private void TriggerLoadPageBitmap(int pageIdx)
        {
            if (InfoExt == null) return;
            if (_previewCache.ContainsKey(pageIdx) || _loadingPages.Contains(pageIdx) || _failedPages.Contains(pageIdx))
                return;

            _ = LoadPageBitmapAsync(pageIdx);
        }

        private async Task LoadPageBitmapAsync(int pageIdx)
        {
            if (InfoExt == null) return;
            var token = _cts.Token;
            if (token.IsCancellationRequested) return;

            _loadingPages.Add(pageIdx);
            UpdatePreview();

            Bitmap? loadedBmp = null;
            try
            {
                var fsi = InfoExt;
                loadedBmp = await Task.Run(() =>
                {
                    if (token.IsCancellationRequested) return null;
                    var img = FileBrowserSevices.File_GetPreview(fsi, Static.Pdf.Add.RenderBox.Mediabox, pageIdx, 100);
                    if (img is Bitmap bmp)
                        return bmp;
                    if (img != null)
                    {
                        var converted = new Bitmap(img);
                        img.Dispose();
                        return converted;
                    }
                    return null;
                }, token);

                if (IsDisposed || token.IsCancellationRequested)
                {
                    loadedBmp?.Dispose();
                    return;
                }

                _loadingPages.Remove(pageIdx);
                if (loadedBmp != null)
                {
                    _previewCache[pageIdx] = loadedBmp;
                }
                else
                {
                    _failedPages.Add(pageIdx);
                }

                if (pageIdx == _currentPageIdx)
                {
                    UpdatePreview();
                }
            }
            catch (OperationCanceledException)
            {
                loadedBmp?.Dispose();
            }
            catch (Exception ex)
            {
                loadedBmp?.Dispose();
                if (!IsDisposed && !token.IsCancellationRequested)
                {
                    _loadingPages.Remove(pageIdx);
                    _failedPages.Add(pageIdx);
                    Logger.Log.Error(null, "FormGetTrimBox.LoadPageBitmapAsync", ex.Message);
                    if (pageIdx == _currentPageIdx)
                        UpdatePreview();
                }
            }
        }

        private (double xMm, double yMm, double wMm, double hMm) CalculateTrimBoxMm(double mediaW, double mediaH)
        {
            if (byFormat.Checked)
            {
                double targetW = (double)numericUpDownWidth.Value;
                double targetH = (double)numericUpDownHeight.Value;
                double bleedX = (mediaW - targetW) / 2.0;
                double bleedY = (mediaH - targetH) / 2.0;
                return (bleedX, bleedY, targetW, targetH);
            }

            if (radioButtonByBleeds.Checked)
            {
                double bleed = (double)numericUpDownByBleeds.Value;
                return (bleed, bleed, Math.Max(0, mediaW - bleed * 2.0), Math.Max(0, mediaH - bleed * 2.0));
            }

            // radioButtonBySpread
            bool isEvenPage = ((_currentPageIdx + 1) % 2 == 0);
            double inside = (double)numericUpDownInside.Value;
            double outside = (double)numericUpDownOutside.Value;
            double top = (double)numericUpDownTop.Value;
            double bottom = (double)numericUpDownBottom.Value;

            double left = isEvenPage ? outside : inside;
            double right = isEvenPage ? inside : outside;

            return (left, bottom, Math.Max(0, mediaW - left - right), Math.Max(0, mediaH - bottom - top));
        }

        private void pictureBoxPreview_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_pagesInfo == null || _pagesInfo.Count == 0 || _currentPageIdx >= _pagesInfo.Count)
                return;

            var pageInfo = _pagesInfo[_currentPageIdx];
            var mediaBox = pageInfo.Mediabox;
            if (mediaBox == null || mediaBox.width <= 0 || mediaBox.height <= 0)
                return;

            double mediaW = mediaBox.wMM();
            double mediaH = mediaBox.hMM();
            if (mediaW <= 0 || mediaH <= 0) return;

            var (trimXmm, trimYmm, trimWmm, trimHmm) = CalculateTrimBoxMm(mediaW, mediaH);

            double minX = Math.Min(0, trimXmm);
            double minY = Math.Min(0, trimYmm);
            double maxX = Math.Max(mediaW, trimXmm + trimWmm);
            double maxY = Math.Max(mediaH, trimYmm + trimHmm);
            double totalW = maxX - minX;
            double totalH = maxY - minY;
            if (totalW <= 0 || totalH <= 0) return;

            const float pad = 16f;
            float availW = pictureBoxPreview.ClientSize.Width - pad * 2;
            float availH = pictureBoxPreview.ClientSize.Height - pad * 2;
            if (availW <= 0 || availH <= 0) return;

            double pxPerMm = Math.Min(availW / totalW, availH / totalH);
            float canvasW = (float)(totalW * pxPerMm);
            float canvasH = (float)(totalH * pxPerMm);
            float originX = (pictureBoxPreview.ClientSize.Width - canvasW) / 2f;
            float originY = (pictureBoxPreview.ClientSize.Height - canvasH) / 2f;

            RectangleF ToScreenRect(double xMm, double yMm, double wMm, double hMm)
            {
                float rx = originX + (float)((xMm - minX) * pxPerMm);
                float ry = originY + canvasH - (float)((yMm + hMm - minY) * pxPerMm);
                return new RectangleF(rx, ry, (float)(wMm * pxPerMm), (float)(hMm * pxPerMm));
            }

            RectangleF mediaRect = ToScreenRect(0, 0, mediaW, mediaH);
            RectangleF trimRect = ToScreenRect(trimXmm, trimYmm, trimWmm, trimHmm);

            using (var shadowBrush = new SolidBrush(System.Drawing.Color.FromArgb(40, 0, 0, 0)))
            {
                g.FillRectangle(shadowBrush, mediaRect.X + 3, mediaRect.Y + 3, mediaRect.Width, mediaRect.Height);
            }

            g.FillRectangle(Brushes.White, mediaRect);

            if (_previewCache.TryGetValue(_currentPageIdx, out var pageBmp) && pageBmp != null)
            {
                var prevClip = g.Clip;
                g.SetClip(mediaRect);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(pageBmp, mediaRect);
                g.Clip = prevClip;
            }
            else if (_loadingPages.Contains(_currentPageIdx))
            {
                using var loadingFont = new Font(Font.FontFamily, 9f, FontStyle.Regular);
                using var loadingBrush = new SolidBrush(System.Drawing.Color.FromArgb(130, 130, 130));
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Завантаження прев'ю...", loadingFont, loadingBrush, mediaRect, sf);
            }

            // Затемнення зони за межами TrimBox
            using (var outsideRegion = new Region(mediaRect))
            using (var bleedBrush = new SolidBrush(System.Drawing.Color.FromArgb(45, 0, 140, 255)))
            {
                outsideRegion.Exclude(trimRect);
                g.FillRegion(bleedBrush, outsideRegion);
            }

            using (var penSheet = new Pen(System.Drawing.Color.FromArgb(160, 160, 160), 1f))
            {
                g.DrawRectangle(penSheet, mediaRect.X, mediaRect.Y, mediaRect.Width, mediaRect.Height);
            }

            if (trimRect.Width > 0 && trimRect.Height > 0)
            {
                using var penTrim = new Pen(System.Drawing.Color.FromArgb(20, 160, 20), 1.5f) { DashStyle = DashStyle.Dash };
                g.DrawRectangle(penTrim, trimRect.X, trimRect.Y, trimRect.Width, trimRect.Height);
            }

            if (radioButtonBySpread.Checked)
            {
                string parity = ((_currentPageIdx + 1) % 2 == 0) ? "парна" : "непарна";
                labelPreviewDetails.Text = $"Media: {mediaW:0.#}×{mediaH:0.#} | Trim: {trimWmm:0.#}×{trimHmm:0.#} мм ({parity})";
            }
            else
            {
                labelPreviewDetails.Text = $"Media: {mediaW:0.#}×{mediaH:0.#} | Trim: {trimWmm:0.#}×{trimHmm:0.#} мм";
            }
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            if (byFormat.Checked)
            {
                Result.ResultType = TrimBoxResultEnum.byTrimbox;
                Result.TrimBox = new RectangleF(0, 0, (float)numericUpDownWidth.Value, (float)numericUpDownHeight.Value);
            }
            else if (radioButtonByBleeds.Checked)
            {
                Result.ResultType = TrimBoxResultEnum.byBleed;
                Result.Bleed = (double)numericUpDownByBleeds.Value;
            }
            else if (radioButtonBySpread.Checked)
            {
                Result.ResultType = TrimBoxResultEnum.bySpread;
                Result.Spread = new SpreadBox
                {
                    Bottom = (double)numericUpDownBottom.Value,
                    Inside = (double)numericUpDownInside.Value,
                    Top = (double)numericUpDownTop.Value,
                    Outside = (double)numericUpDownOutside.Value
                };
            }


        }

        private void numericUpDownWidth_Enter(object sender, EventArgs e)
        {
            ((NumericUpDown)sender).Select(0, ((NumericUpDown)sender).Text.Length);
        }

        private void radioButtonByBleeds_Click(object sender, EventArgs e)
        {
            if (radioButtonByBleeds.Checked)
            {
                numericUpDownByBleeds.Focus();
                numericUpDownByBleeds.Select(0, numericUpDownByBleeds.Text.Length);
            }
            UpdatePreview();
        }

        private void radioButtonByFormat_Click(object sender, EventArgs e)
        {
            if (byFormat.Checked)
            {
                numericUpDownWidth.Focus();
                numericUpDownWidth.Select(0, numericUpDownWidth.Text.Length);
            }
            UpdatePreview();
        }

        private void kryptonButtonBleed2_Click(object sender, EventArgs e)
        {
            SetBleed(2.0);
        }

        private void SetBleed(double value)
        {
            radioButtonByBleeds.Checked = true;
            numericUpDownByBleeds.Value = (decimal)value;

            Result.ResultType = TrimBoxResultEnum.byBleed;
            Result.Bleed = value;
            //DialogResult = DialogResult.OK;
            //Close();
        }

        private void kryptonButtonBleed1_Click(object sender, EventArgs e)
        {
            SetBleed(1.0);
        }

        private void kryptonButtonBleed5_Click(object sender, EventArgs e)
        {
            SetBleed(5.0);
        }

        private void kryptonButtonBleed3_Click(object sender, EventArgs e)
        {
            SetBleed(3.0);
        }

        private void kryptonButtonExChange_Click(object sender, EventArgs e)
        {
            var temp = numericUpDownWidth.Value;
            numericUpDownWidth.Value = numericUpDownHeight.Value;
            numericUpDownHeight.Value = temp;

        }

        private void ucSelectStandartPageFormat1_PaperFormatChanged(object sender, Static.Pdf.Common.PaperFormat e)
        {
            bool isOldVertical = InfoExt.Format.Height > InfoExt.Format.Width;
            bool isNewVertical = e.Height > e.Width;
            if (isOldVertical != isNewVertical)
            {
                numericUpDownWidth.Value = e.Height;
                numericUpDownHeight.Value = e.Width;
            }
            else
            {
                numericUpDownWidth.Value = e.Width;
                numericUpDownHeight.Value = e.Height;
            }
        }
    }
}
