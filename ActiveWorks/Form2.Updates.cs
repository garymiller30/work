using ActiveWorks.Forms;
using ActiveWorks.Properties;
using ActiveWorks.UpdateHub;
using Logger;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using UpdateHubShared = global::UpdateHub;

namespace ActiveWorks
{
    public sealed partial class Form2
    {
        private const string EnterLicenseStatusText = "Ввести ключ ліцензії";
        private const string LicenseInactiveStatusText = "Оновлення недоступні: підписка неактивна.";
        private const string LicenseReforceCheckText = "Перевіряю оновлення...";

        private ToolStripDropDownButton _updateChannelDropDownButton;
        private ToolStripMenuItem _releaseChannelMenuItem;
        private ToolStripMenuItem _betaChannelMenuItem;

        private void InitializeUpdateChannelSelector()
        {
            _releaseChannelMenuItem = new ToolStripMenuItem("Release (стабільна)");
            _betaChannelMenuItem = new ToolStripMenuItem("Beta (тестова)");
            _releaseChannelMenuItem.Click += async (s, e) => await SwitchUpdateChannelAsync(UpdateClientService.ReleaseChannel);
            _betaChannelMenuItem.Click += async (s, e) => await SwitchUpdateChannelAsync(UpdateClientService.BetaChannel);

            _updateChannelDropDownButton = new ToolStripDropDownButton
            {
                Name = "toolStripDropDownButtonUpdateChannel",
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                ShowDropDownArrow = true,
                ToolTipText = "Вибір каналу оновлень (Release / Beta)"
            };
            _updateChannelDropDownButton.DropDownItems.Add(_releaseChannelMenuItem);
            _updateChannelDropDownButton.DropDownItems.Add(_betaChannelMenuItem);

            var buttonIndex = statusStripMain.Items.IndexOf(toolStripSplitButton_check_update);
            if (buttonIndex >= 0)
            {
                statusStripMain.Items.Insert(buttonIndex, _updateChannelDropDownButton);
            }
            else
            {
                statusStripMain.Items.Add(_updateChannelDropDownButton);
            }

            RefreshUpdateChannelSelector();
        }

        private void RefreshUpdateChannelSelector()
        {
            if (_updateChannelDropDownButton == null)
            {
                return;
            }

            var isBeta = IsBetaChannelSelected();
            _updateChannelDropDownButton.Text = isBeta ? "[BETA]" : "Release";
            _updateChannelDropDownButton.ToolTipText = isBeta
                ? "Канал оновлень: Beta (тестова версія)"
                : "Канал оновлень: Release (стабільна версія)";
            _releaseChannelMenuItem.Checked = !isBeta;
            _betaChannelMenuItem.Checked = isBeta;
        }

        private async Task SwitchUpdateChannelAsync(string channel)
        {
            var normalizedChannel = UpdateClientService.NormalizeChannel(channel);
            if (string.Equals(_updateClientService.CurrentChannel, normalizedChannel, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Settings.Default.UpdateChannel = normalizedChannel;
            Settings.Default.LastSkippedUpdateVersion = string.Empty;
            Settings.Default.Save();

            RefreshUpdateChannelSelector();
            toolStripStatusLabelUpdate.Text = normalizedChannel == UpdateClientService.BetaChannel
                ? "Канал: [BETA]. Перевіряю оновлення..."
                : "Канал: Release. Перевіряю оновлення...";
            toolStripStatusLabelUpdate.ToolTipText = string.Empty;

            await CheckForUpdatesAsync();
        }

        private bool IsBetaChannelSelected()
        {
            return string.Equals(_updateClientService?.CurrentChannel, UpdateClientService.BetaChannel, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsBetaManifest(UpdateHubShared.UpdateManifest manifest)
        {
            return string.Equals(manifest?.Channel, UpdateClientService.BetaChannel, StringComparison.OrdinalIgnoreCase)
                || IsBetaChannelSelected();
        }

        private void InitializeLicenseStatus()
        {
            if (_licenseClientService == null || !_licenseClientService.IsConfigured)
            {
                return;
            }

            var state = _licenseClientService.CurrentToken;
            if (state.IsValid)
            {
                SetLicenseActiveStatus(state);
            }
            else
            {
                toolStripStatusLabelUpdate.Text = EnterLicenseStatusText;
                toolStripStatusLabelUpdate.ToolTipText = "Натисніть, щоб активувати підписку.";
            }
        }

        private async void toolStripSplitButton_check_update_ClickAsync(object sender, EventArgs e)
        {
            toolStripStatusLabelUpdate.Text = LicenseReforceCheckText;
            toolStripStatusLabelUpdate.ToolTipText = "";
            //force check for updates
            BeginInvoke(new Action(async () => await CheckForUpdatesAsync()));
        }

        private async Task CheckForUpdatesAsync()
        {
            try
            {
                ClearPendingUpdate();
                var result = await _updateClientService.CheckForUpdatesAsync();
                if (result.IsAccessDenied)
                {
                    toolStripStatusLabelUpdate.Text = LicenseInactiveStatusText;
                    toolStripStatusLabelUpdate.ToolTipText = result.AccessDeniedReason;
                    return;
                }

                if (result.IsDisabled || !result.IsUpdateAvailable)
                {
                    toolStripStatusLabelUpdate.Text = IsBetaChannelSelected()
                        ? "Оновлення недоступні [BETA]."
                        : "Оновлення недоступні.";
                    toolStripStatusLabelUpdate.ToolTipText = "";
                    return;
                }

                if (!Enum.TryParse(result.Manifest.UpdateType, true, out UpdateHubShared.UpdateType updateType))
                {
                    updateType = UpdateHubShared.UpdateType.Recommended;
                }

                _pendingUpdateFolder = result.DownloadFolder;
                _pendingUpdateType = updateType;

                switch (updateType)
                {
                    case UpdateHubShared.UpdateType.Critical:
                        ShowCriticalUpdate(result);
                        break;
                    case UpdateHubShared.UpdateType.Recommended:
                        ShowRecommendedUpdate(result);
                        break;
                    default:
                        ShowOptionalUpdate(result);
                        break;
                }
            }
            catch (Exception ex)
            {
                Log.Error("UpdateHub", "CheckForUpdatesAsync", ex.ToString());
            }
        }

        private void ShowCriticalUpdate(UpdateCheckResult result)
        {
            var betaPrefix = IsBetaManifest(result.Manifest) ? "[BETA] " : string.Empty;
            var message =
                $"Доступне критичне {betaPrefix}оновлення {result.Manifest.Version}.{Environment.NewLine}{Environment.NewLine}" +
                $"{BuildUpdateSummary(result)}{Environment.NewLine}{Environment.NewLine}" +
                "Програму буде закрито для встановлення оновлення.";

            MessageBox.Show(this, message, $"{betaPrefix}Критичне оновлення", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            StartUpdateAndClose();
        }

        private void ShowRecommendedUpdate(UpdateCheckResult result)
        {
            if (string.Equals(Settings.Default.LastSkippedUpdateVersion, result.Manifest.Version, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var betaPrefix = IsBetaManifest(result.Manifest) ? "[BETA] " : string.Empty;
            var updateButton = new TaskDialogButton("Оновити зараз");
            var laterButton = new TaskDialogButton("Пізніше");

            var page = new TaskDialogPage
            {
                Caption = $"{betaPrefix}Оновлення доступне",
                Heading = $"Доступне рекомендоване {betaPrefix}оновлення {result.Manifest.Version}",
                Text = "Доступна нова версія програми.",
                Icon = TaskDialogIcon.Information,
                AllowCancel = true,
                DefaultButton = updateButton,
                Expander = new TaskDialogExpander(BuildUpdateSummary(result))
                {
                    ExpandedButtonText = "Приховати деталі",
                    CollapsedButtonText = "Показати деталі"
                }
            };

            page.Buttons.Add(updateButton);
            page.Buttons.Add(laterButton);

            var resultButton = TaskDialog.ShowDialog(this, page, TaskDialogStartupLocation.CenterOwner);

            if (resultButton == updateButton)
            {
                StartUpdateAndClose();
                return;
            }

            Settings.Default.LastSkippedUpdateVersion = result.Manifest.Version;
            Settings.Default.Save();
        }

        private void ShowOptionalUpdate(UpdateCheckResult result)
        {
            var betaPrefix = IsBetaManifest(result.Manifest) ? "[BETA] " : string.Empty;
            toolStripStatusLabelUpdate.Text = $"Доступне необов'язкове {betaPrefix}оновлення {result.Manifest.Version}. Натисніть для встановлення.";
            toolStripStatusLabelUpdate.ToolTipText = BuildUpdateSummary(result);
        }

        private string BuildUpdateSummary(UpdateCheckResult result)
        {
            var changelog = string.IsNullOrWhiteSpace(result.Manifest.Changelog)
                ? "Опис змін не вказаний."
                : result.Manifest.Changelog.Trim();

            return $"Файлів до завантаження: {result.ChangedFilesCount}.{Environment.NewLine}{Environment.NewLine}{changelog}";
        }

        private void ConfigureUpdateTimer()
        {
            if (!_updateClientService.IsConfigured)
            {
                return;
            }

            var minutes = Settings.Default.UpdateHubCheckIntervalMinutes;
            if (minutes <= 0)
            {
                return;
            }

            _updateCheckTimer = new System.Windows.Forms.Timer();
            _updateCheckTimer.Interval = (int)Math.Min(TimeSpan.FromMinutes(minutes).TotalMilliseconds, int.MaxValue);
            _updateCheckTimer.Tick += async (s, e) =>
            {
                _updateCheckTimer.Stop();
                try
                {
                    await CheckForUpdatesAsync();
                }
                finally
                {
                    _updateCheckTimer.Start();
                }
            };
            _updateCheckTimer.Start();
        }

        private async void ToolStripStatusLabelUpdate_Click(object sender, EventArgs e)
        {
            if (_pendingUpdateType == UpdateHubShared.UpdateType.Optional && !string.IsNullOrWhiteSpace(_pendingUpdateFolder))
            {
                var answer = MessageBox.Show(this, "Встановити необов'язкове оновлення зараз?", "Необов'язкове оновлення",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    StartUpdateAndClose();
                }

                return;
            }

            if (_licenseClientService == null || !_licenseClientService.IsConfigured)
            {
                return;
            }

            if (_licenseClientService.CurrentToken.IsValid)
            {
                await RefreshLicenseStatusAsync();
                return;
            }

            using (var form = new FormLicenseKey(_licenseClientService.StoredLicenseKey))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(form.LicenseKey))
                {
                    MessageBox.Show(this, "Введіть ключ ліцензії.", "Ключ ліцензії", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                toolStripStatusLabelUpdate.Text = "Активація ліцензії...";
                toolStripStatusLabelUpdate.ToolTipText = string.Empty;

                try
                {
                    var state = await _licenseClientService.ActivateAsync(form.LicenseKey);
                    if (!state.IsValid)
                    {
                        MessageBox.Show(this, state.Message, "Ліцензію не активовано", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        toolStripStatusLabelUpdate.Text = LicenseInactiveStatusText;
                        toolStripStatusLabelUpdate.ToolTipText = state.Message;
                        return;
                    }

                    SetLicenseActiveStatus(state);
                    var licenseStatusText = toolStripStatusLabelUpdate.Text;
                    toolStripStatusLabelUpdate.Text = licenseStatusText + " Перевіряю оновлення...";
                    await CheckForUpdatesAsync();
                    if (string.Equals(toolStripStatusLabelUpdate.Text, licenseStatusText + " Перевіряю оновлення...", StringComparison.Ordinal))
                    {
                        SetLicenseActiveStatus(state);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("Licensing", "ToolStripStatusLabelUpdate_Click", ex.ToString());
                    MessageBox.Show(this, ex.Message, "Ліцензію не активовано", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    toolStripStatusLabelUpdate.Text = LicenseInactiveStatusText;
                    toolStripStatusLabelUpdate.ToolTipText = ex.Message;
                }
            }
        }

        private async Task RefreshLicenseStatusAsync()
        {
            var previousText = toolStripStatusLabelUpdate.Text;
            var previousToolTip = toolStripStatusLabelUpdate.ToolTipText;

            toolStripStatusLabelUpdate.Text = "Оновлюю ліцензію...";

            try
            {
                var state = await _licenseClientService.RefreshAsync();
                if (state.IsValid)
                {
                    SetLicenseActiveStatus(state);
                    return;
                }

                toolStripStatusLabelUpdate.Text = LicenseInactiveStatusText;
                toolStripStatusLabelUpdate.ToolTipText = state.Message;
                MessageBox.Show(this, state.Message, "Ліцензію не оновлено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Log.Error("Licensing", "RefreshLicenseStatusAsync", ex.ToString());
                toolStripStatusLabelUpdate.Text = previousText;
                toolStripStatusLabelUpdate.ToolTipText = previousToolTip;
                MessageBox.Show(this, ex.Message, "Ліцензію не оновлено", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartUpdateAndClose()
        {
            if (string.IsNullOrWhiteSpace(_pendingUpdateFolder))
            {
                return;
            }

            try
            {
                UpdateClientService.StartUpdaterAndExit(_pendingUpdateFolder);
                Close();
            }
            catch (Exception ex)
            {
                Log.Error("UpdateHub", "StartUpdateAndClose", ex.ToString());
                MessageBox.Show(this, ex.Message, "Не вдалося запустити оновлення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPendingUpdate()
        {
            _pendingUpdateFolder = null;
            _pendingUpdateType = null;
        }

        private void SetLicenseActiveStatus(ActiveWorks.Licensing.LicenseTokenState state)
        {
            DateTime paidUntilUtc;
            if (state?.Payload == null ||
                string.IsNullOrWhiteSpace(state.Payload.PaidUntilUtc) ||
                !DateTime.TryParse(state.Payload.PaidUntilUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out paidUntilUtc))
            {
                toolStripStatusLabelUpdate.Text = "Ліцензія активна.";
                toolStripStatusLabelUpdate.ToolTipText = string.Empty;
                return;
            }

            if (paidUntilUtc.Kind != DateTimeKind.Utc)
            {
                paidUntilUtc = paidUntilUtc.ToUniversalTime();
            }

            var daysLeft = Math.Max(0, (int)Math.Ceiling((paidUntilUtc - DateTime.UtcNow).TotalDays));

            if (daysLeft == 0)
            {

                DateTime expired;
                if (DateTime.TryParse(state.Payload.ExpiresAtUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out expired))
                {
                    if (expired.Kind != DateTimeKind.Utc)
                    {
                        expired = expired.ToUniversalTime();
                    }
                }
                var daysLeftExpired = Math.Max(0, (int)Math.Ceiling((expired - DateTime.UtcNow).TotalDays));

                toolStripStatusLabelUpdate.Text = $"Термін дії ліцензії закінчився. Пільговий період {daysLeftExpired} {FormatDays(daysLeftExpired)}.";
                toolStripStatusLabelUpdate.ToolTipText = string.Empty;
            }
            else
            {
                toolStripStatusLabelUpdate.Text = $"Ліцензія активна: залишилось {daysLeft} {FormatDays(daysLeft)}.";
                toolStripStatusLabelUpdate.ToolTipText = "Підписка оплачена до " + paidUntilUtc.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
            }

           
        }

        private static string FormatDays(int days)
        {
            var lastTwoDigits = days % 100;
            if (lastTwoDigits >= 11 && lastTwoDigits <= 14)
            {
                return "днів";
            }

            switch (days % 10)
            {
                case 1:
                    return "день";
                case 2:
                case 3:
                case 4:
                    return "дні";
                default:
                    return "днів";
            }
        }
    }
}
