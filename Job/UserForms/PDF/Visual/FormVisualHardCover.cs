using Interfaces;
using Interfaces.Licensing;
using Interfaces.Plugins;
using JobSpace.Licensing;
using JobSpace.Models.ScreenPrimitives;
using JobSpace.Static.AI;
using JobSpace.Static.Pdf.Common;
using JobSpace.Static.Pdf.Visual.HardCover;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JobSpace.UserForms.PDF.Visual
{
    public partial class FormVisualHardCover : Form
    {
        IFileSystemInfoExt? _fileInfo;
        bool _previewEnabled = false;
        PdfJobContext _context;
        public HardCoverParams CoverParams { get; set; }
        List<IScreenPrimitive> _primitives = new List<IScreenPrimitive>();
        public FormVisualHardCover(PdfJobContext context, IFileSystemInfoExt? f)
        {
            InitializeComponent();
            _context = context;

            _fileInfo = f;

            _previewEnabled = f != null;
            if (_previewEnabled)
                uc_PreviewBrowserFile1.SetFunc_GetScreenPrimitives(GetPrimitives);

            DisableUIIfNoFile();
        }

        private void DisableUIIfNoFile()
        {
            if (_previewEnabled) return;

            cb_create_schema.Checked = true;

            cb_create_file_plus_chema.Checked = false;
            cb_create_file_plus_chema.Enabled = false;

            btn_load_schema.Enabled = false;


        }

        private List<IScreenPrimitive> GetPrimitives(int pageNo)
        {
            _primitives.Clear();

            DrawSchema(pageNo);

            return _primitives;
        }

        void Redraw()
        {
            if (_previewEnabled) uc_PreviewBrowserFile1.Redraw();
        }

        private void CalcSchemaAuto()
        {
            var pdfPageInfo = GetPageInfo(1);
            if (pdfPageInfo?.Trimbox == null)
                return;

            SetNumericValue(nud_width, ((decimal)pdfPageInfo.Trimbox.wMM() - (nud_zagyn.Value + nud_rastav.Value) * 2 - nud_root.Value) / 2);
            SetNumericValue(nud_height, (decimal)pdfPageInfo.Trimbox.hMM() - (nud_zagyn.Value * 2));
        }
        private void nud_width_ValueChanged(object sender, EventArgs e)
        {
            ShowTotalCoverSize();
        }

        private void ShowTotalCoverSize()
        {
            nud_total_width.Value = nud_root.Value + (nud_width.Value + nud_rastav.Value + nud_zagyn.Value) * 2;
            nud_total_height.Value = nud_height.Value + (nud_zagyn.Value * 2);
            Redraw();

        }

        private void DrawSchema(int pageNo)
        {
            // Загини
            float zagyn = (float)nud_zagyn.Value;
            float width = (float)nud_width.Value;
            float height = (float)nud_height.Value;
            float rastav = (float)nud_rastav.Value;
            float root = (float)nud_root.Value;
            float totalW = (float)nud_total_width.Value;
            float totalH = (float)nud_total_height.Value;

            var pdfPageInfo = GetPageInfo(pageNo);
            if (pdfPageInfo?.Trimbox == null)
                return;

            float x = ((float)pdfPageInfo.Trimbox.wMM() - totalW) / 2;
            float y = ((float)pdfPageInfo.Trimbox.hMM() - totalH) / 2;



            using (Pen pen = new Pen(Color.Red, 0.5f))
            {
                // загальний розмір
                _primitives.Add(new ScreenRectangle(pen, x, y, totalW, totalH));
                // лівий загин
                _primitives.Add(new ScreenLine(pen, x + zagyn, y, x + zagyn, y + totalH));
                // правий загин
                _primitives.Add(new ScreenLine(pen, x + totalW - zagyn, y, x + totalW - zagyn, y + totalH));
                // верхній загин
                _primitives.Add(new ScreenLine(pen, x, y + zagyn, x + totalW, y + zagyn));
                // нижній загин
                _primitives.Add(new ScreenLine(pen, x, y + totalH - zagyn, x + totalW, y + totalH - zagyn));
                // ліва сторінка
                _primitives.Add(new ScreenLine(pen, x + zagyn + width, y + zagyn, x + zagyn + width, y + totalH - zagyn));
                // растав
                _primitives.Add(new ScreenLine(pen, x + zagyn + width + rastav, y + zagyn, x + zagyn + width + rastav, y + totalH - zagyn));
                // корінець
                _primitives.Add(new ScreenLine(pen, x + zagyn + width + rastav + root, y + zagyn, x + zagyn + width + rastav + root, y + totalH - zagyn));
                // права сторінка
                _primitives.Add(new ScreenLine(pen, x + zagyn + width + rastav + root + rastav, y + zagyn, x + zagyn + width + rastav + root + rastav, y + totalH - zagyn));
            }
        }

        private PdfPageInfo GetPageInfo(int pageNo)
        {
            var pageInfo = uc_PreviewBrowserFile1.GetPageInfo(pageNo);
            if (pageInfo?.Trimbox != null)
                return pageInfo;

            if (_fileInfo?.FileInfo == null)
                return null;

            return PdfHelper.GetPageInfo(_fileInfo.FileInfo.FullName, pageNo - 1);
        }

        private void SetNumericValue(NumericUpDown nud, decimal value)
        {
            if (value < nud.Minimum)
                value = nud.Minimum;
            else if (value > nud.Maximum)
                value = nud.Maximum;

            nud.Value = value;
        }

        private void FormVisualHardCover_Shown(object sender, EventArgs e)
        {
            if (_previewEnabled)
            {
                uc_PreviewBrowserFile1.Show(_fileInfo!);
                CalcSchemaAuto();
            }
            ShowTotalCoverSize();
        }
        HardCoverParams CreateParameters()
        {
            return new HardCoverParams
            {
                CreateBack = cb_create_back.Checked,
                BackAnglesCut = cb_angles_cut.Checked,
                CreateFilePlusSchema = cb_create_file_plus_chema.Checked,
                CreateSchema = cb_create_schema.Checked,
                SaveSchema = cb_save_schema.Checked,
                Height = (double)nud_height.Value,
                Width = (double)nud_width.Value,
                Zagyn = (double)nud_zagyn.Value,
                Rastav = (double)nud_rastav.Value,
                Root = (double)nud_root.Value,
            };
        }

        private async void btn_load_schema_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "файл схеми|*.hcschema|Зображення (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
                ofd.DefaultExt = ".hcschema";
                ofd.AddExtension = true;
                ofd.InitialDirectory = Path.GetDirectoryName(_fileInfo.FileInfo.FullName);
                ofd.FileName = Path.Combine(Path.GetDirectoryName(_fileInfo.FullName), Path.GetFileNameWithoutExtension(_fileInfo.FileInfo.Name) + ".hcschema");
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var ext = Path.GetExtension(ofd.FileName).ToLower();
                        if (ext == ".png" || ext == ".jpg" || ext == ".jpeg")
                        {
                            var old_text = btn_load_schema.Text;

                            btn_load_schema.Text = "Розпізнавання схеми...";

                            var schema = await AI_HardCoverRecognizer.RecognizeAsync(ofd.FileName, _context.UserProfile.Settings.GetAISettings());
                            schema?.Normalize();

                            btn_load_schema.Text = old_text;

                            if (schema == null || !schema.IsValid())
                            {
                                var str = schema == null ? "Схема не розпізнана." : "Схема некоректна.";

                                if (schema != null)
                                {
                                    str += $"\n\nРозпізнана схема:\n" +
                                        $"BoardWidth: {schema.BoardWidth}\n" +
                                        $"BoardHeight: {schema.BoardHeight}\n" +
                                        $"Hinge: {schema.Hinge}\n" +
                                        $"Spine: {schema.Spine}\n" +
                                        $"Wrap: {schema.Wrap}\n" +
                                        $"TotalWidth: {schema.TotalWidth}\n" +
                                        $"TotalHeight: {schema.TotalHeight}";
                                }

                                MessageBox.Show(str, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                MessageBox.Show("Схема розпізнана успішно.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            

                            nud_height.Value = (decimal)schema.BoardHeight;
                            nud_width.Value = (decimal)schema.BoardWidth;
                            nud_zagyn.Value = (decimal)schema.Wrap;
                            nud_rastav.Value = (decimal)schema.Hinge;
                            nud_root.Value = (decimal)schema.Spine;
                            ShowTotalCoverSize();
                        }
                        else
                        {
                            // відкриваємо .json файл
                            var strJson = File.ReadAllText(ofd.FileName);
                            HardCoverParams hcp = System.Text.Json.JsonSerializer.Deserialize<HardCoverParams>(strJson);
                            nud_height.Value = (decimal)hcp.Height;
                            nud_width.Value = (decimal)hcp.Width;
                            nud_zagyn.Value = (decimal)hcp.Zagyn;
                            nud_rastav.Value = (decimal)hcp.Rastav;
                            nud_root.Value = (decimal)hcp.Root;
                            ShowTotalCoverSize();
                        }
                       
                        
                    }
                    catch (Exception error)
                    {
                        MessageBox.Show("Error load schema: " + error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void nud_Enter(object sender, EventArgs e)
        {
            // віділиняємо все в NumericUpDown при фокусі
            NumericUpDown nud = sender as NumericUpDown;
            nud.Select(0, nud.Text.Length);
        }

        [RequiresFeature(LicenseFeature.ExportPdf)]
        private void btn_ok_Click(object sender, EventArgs e)
        {
            if (!LicenseUiGate.RequireFor(this, GetType(), nameof(btn_ok_Click)))
            {
                return;
            }

            CoverParams = CreateParameters();

            DialogResult = DialogResult.OK;
            Close();
        }

        [RequiresFeature(LicenseFeature.ThreeDPreview)]
        private void btn_3d_Click(object sender, EventArgs e)
        {
            if (!LicenseUiGate.RequireFor(this, GetType(), nameof(btn_3d_Click)))
            {
                return;
            }


            try
            {
                Cursor = Cursors.WaitCursor;
                ShowTotalCoverSize();

                HardCover3DHtmlExporter.ExportAndOpen(
                    _fileInfo.FileInfo.FullName,
                    CreateParameters());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "3D", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void nud_block_w_ValueChanged(object sender, EventArgs e)
        {
            if (nud_block_w.Value > 2)
                nud_width.Value = nud_block_w.Value - 2;
        }

        private void nud_block_h_ValueChanged(object sender, EventArgs e)
        {
            nud_height.Value = nud_block_h.Value + 6;
        }
    }
}
