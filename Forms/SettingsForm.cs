using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class SettingsForm : Form
    {
        private readonly TextBox libraryName = new TextBox();
        private readonly NumericUpDown loanDays = new NumericUpDown();
        private readonly NumericUpDown dailyRate = new NumericUpDown();
        private readonly Button save = new Button();
        private readonly Panel settingsBox = new Panel();
        private readonly SettingsService settingsService = new SettingsService(new SettingsRepository());

        public SettingsForm()
        {
            Text = "Settings"; StartPosition = FormStartPosition.CenterScreen; Size = new Size(420, 280);
            FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimizeBox = true;
            settingsBox.Location = new Point(15, 15);
            settingsBox.Size = new Size(375, 205);
            settingsBox.BackColor = Color.White;
            settingsBox.BorderStyle = BorderStyle.FixedSingle;

            Label nameLabel = new Label { Text = "Library name", Location = new Point(15, 15), AutoSize = true };
            libraryName.Location = new Point(15, 38); libraryName.Width = 340; libraryName.BorderStyle = BorderStyle.FixedSingle;
            Label daysLabel = new Label { Text = "Default loan period (days)", Location = new Point(15, 72), AutoSize = true };
            loanDays.Location = new Point(15, 95); loanDays.Minimum = 1; loanDays.Maximum = 365; loanDays.Width = 120;
            Label rateLabel = new Label { Text = "Daily overdue rate", Location = new Point(15, 130), AutoSize = true };
            dailyRate.Location = new Point(15, 153); dailyRate.Minimum = 0; dailyRate.Maximum = 100000; dailyRate.DecimalPlaces = 2; dailyRate.Increment = 0.50M; dailyRate.Width = 120;
            settingsBox.Controls.AddRange(new Control[] { nameLabel, libraryName, daysLabel, loanDays, rateLabel, dailyRate });
            Controls.Add(settingsBox);

            save.Text = "Save Settings"; save.Location = new Point(25, 232); save.Size = new Size(140, 34); save.TextAlign = ContentAlignment.MiddleCenter; save.AutoEllipsis = false; save.Padding = Padding.Empty;
            save.Click += Save_Click;
            Controls.Add(save);
            Load += SettingsForm_Load;
            UiTheme.Apply(this);
            settingsBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            libraryName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            save.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            MinimumSize = new Size(420, 280);
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            try
            {
                AuthorizationGuard.Require("SETTINGS_MANAGE");
                SystemSettingValue(SettingsService.LibraryNameKey, value => libraryName.Text = value);
                SystemSettingValue(SettingsService.DefaultLoanPeriodKey, value => loanDays.Value = decimal.Parse(value));
                SystemSettingValue(SettingsService.DailyOverduePenaltyRateKey, value => dailyRate.Value = decimal.Parse(value, CultureInfo.InvariantCulture));
            }
            catch (Exception exception)
            {
                save.Enabled = false;
                DisplayError("Load Settings", exception);
            }
        }

        private void SystemSettingValue(string key, Action<string> assign)
        {
            LibraryManagementSystem.Models.SystemSetting setting = settingsService.GetByKey(key);
            if (setting == null) throw new InvalidOperationException("The required setting '" + key + "' does not exist in the database.");
            assign(setting.SettingValue);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                AuthorizationGuard.Require("SETTINGS_MANAGE");
                if (string.IsNullOrWhiteSpace(libraryName.Text))
                {
                    MessageBox.Show("Library name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    libraryName.Focus();
                    return;
                }
                settingsService.UpdateSettings(libraryName.Text, loanDays.Value.ToString(CultureInfo.InvariantCulture), dailyRate.Value.ToString("0.00", CultureInfo.InvariantCulture));
                MessageBox.Show("Settings saved successfully.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) { DisplayError("Save Settings", exception); }
        }

        private void DisplayError(string operation, Exception exception)
        {
            MessageBox.Show(operation + " failed.\n\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
