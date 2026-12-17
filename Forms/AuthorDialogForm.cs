using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class AuthorDialogForm : Form
    {
        private readonly AuthorService authorService = new AuthorService(new AuthorRepository());
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtLastName;
        private TextBox txtBiography;
        public int CreatedAuthorId { get; private set; }

        public AuthorDialogForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            Text = "Add New Author";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 390);
            MinimumSize = new Size(440, 390);
            BackColor = UiTheme.WarmOffWhite;
            Font = new Font("Segoe UI", 9.5F);

            Label title = new Label { Text = "Add New Author", Location = new Point(24, 20), AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
            Controls.Add(title);
            txtFirstName = AddTextBox("First Name *", 24, 70);
            txtMiddleName = AddTextBox("Middle Name", 222, 70);
            txtLastName = AddTextBox("Last Name *", 24, 135);
            txtBiography = AddTextBox("Biography", 24, 200);
            txtBiography.Multiline = true;
            txtBiography.Size = new Size(392, 70);

            Button btnCancel = new Button { Text = "Cancel", Location = new Point(198, 310), Size = new Size(96, 38), DialogResult = DialogResult.Cancel, BackColor = Color.White, ForeColor = Color.FromArgb(23, 43, 77), FlatStyle = FlatStyle.Flat };
            Button btnSave = new Button { Text = "Save Author", Location = new Point(302, 310), Size = new Size(114, 38), BackColor = Color.FromArgb(197, 160, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.Click += btnSave_Click;
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private TextBox AddTextBox(string labelText, int x, int y)
        {
            Label label = new Label { Text = labelText, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(23, 43, 77), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            TextBox textBox = new TextBox { Location = new Point(x, y + 22), Size = new Size(175, 28), BackColor = Color.White };
            Controls.Add(label);
            Controls.Add(textBox);
            return textBox;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First name and last name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string firstName = txtFirstName.Text.Trim();
                string middleName = txtMiddleName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                Author existing = authorService.GetAll().FirstOrDefault(author =>
                    string.Equals(author.FirstName, firstName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(author.MiddleName ?? string.Empty, middleName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(author.LastName, lastName, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    CreatedAuthorId = existing.AuthorId;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                CreatedAuthorId = authorService.Add(new Author
                {
                    FirstName = firstName,
                    MiddleName = middleName,
                    LastName = lastName,
                    Biography = txtBiography.Text.Trim(),
                    Status = "Active"
                });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show("The author could not be saved.\n\n" + exception.Message, "Save Author", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
