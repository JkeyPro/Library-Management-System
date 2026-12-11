using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public class SettingsForm : Form
    {
        private readonly TextBox libraryName = new TextBox();
        private readonly NumericUpDown loanDays = new NumericUpDown();

        public SettingsForm()
        {
            Text = "Settings (Temporary)"; StartPosition = FormStartPosition.CenterScreen; Size = new Size(420, 230);
            FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; MinimizeBox = true;
            Label nameLabel = new Label { Text = "Library name", Location = new Point(25, 25), AutoSize = true };
            libraryName.Location = new Point(25, 48); libraryName.Width = 340; libraryName.Text = TemporaryLibraryData.LibraryName;
            Label daysLabel = new Label { Text = "Default loan period (days)", Location = new Point(25, 82), AutoSize = true };
            loanDays.Location = new Point(25, 105); loanDays.Minimum = 1; loanDays.Maximum = 365; loanDays.Value = TemporaryLibraryData.LoanPeriodDays;
            Button save = new Button { Text = "Save Temporary Settings", Location = new Point(25, 145), Width = 180 };
            save.Click += (s, e) => { TemporaryLibraryData.LibraryName = libraryName.Text.Trim(); TemporaryLibraryData.LoanPeriodDays = (int)loanDays.Value; MessageBox.Show("Settings saved for this session only."); };
            Controls.AddRange(new Control[] { nameLabel, libraryName, daysLabel, loanDays, save });
        }
    }
}
