using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class PublisherDialogForm : Form
    {
        private readonly PublisherService publisherService = new PublisherService(new PublisherRepository());
        private TextBox txtPublisherName;
        private TextBox txtContactPerson;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private TextBox txtWebsite;
        public int CreatedPublisherId { get; private set; }

        public PublisherDialogForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            Text = "Add New Publisher";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 480);
            MinimumSize = new Size(480, 480);
            BackColor = UiTheme.WarmOffWhite;
            Font = new Font("Segoe UI", 9.5F);

            Label title = new Label { Text = "Add New Publisher", Location = new Point(24, 20), AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Color.FromArgb(23, 43, 77) };
            Controls.Add(title);
            txtPublisherName = AddTextBox("Publisher Name *", 24, 70, 432);
            txtContactPerson = AddTextBox("Contact Person", 24, 135, 432);
            txtEmail = AddTextBox("Email", 24, 200, 432);
            txtPhone = AddTextBox("Phone", 24, 265, 432);
            txtAddress = AddTextBox("Address", 24, 330, 205);
            txtWebsite = AddTextBox("Website", 251, 330, 205);

            Button cancel = new Button { Text = "Cancel", Location = new Point(252, 420), Size = new Size(96, 38), DialogResult = DialogResult.Cancel, BackColor = Color.White, ForeColor = Color.FromArgb(23, 43, 77), FlatStyle = FlatStyle.Flat };
            Button save = new Button { Text = "Save Publisher", Location = new Point(356, 420), Size = new Size(100, 38), BackColor = Color.FromArgb(197, 160, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            save.Click += btnSave_Click;
            Controls.Add(cancel);
            Controls.Add(save);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private TextBox AddTextBox(string labelText, int x, int y, int width)
        {
            Label label = new Label { Text = labelText, Location = new Point(x, y), AutoSize = true, ForeColor = Color.FromArgb(23, 43, 77), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            TextBox textBox = new TextBox { Location = new Point(x, y + 22), Size = new Size(width, 28), BackColor = Color.White };
            Controls.Add(label);
            Controls.Add(textBox);
            return textBox;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPublisherName.Text))
            {
                MessageBox.Show("Publisher name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string publisherName = txtPublisherName.Text.Trim();
                Publisher existing = publisherService.GetAll().FirstOrDefault(publisher =>
                    string.Equals(publisher.PublisherName, publisherName, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    CreatedPublisherId = existing.PublisherId;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                CreatedPublisherId = publisherService.Add(new Publisher
                {
                    PublisherName = publisherName,
                    ContactPerson = txtContactPerson.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    Website = txtWebsite.Text.Trim(),
                    Status = "Active"
                });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show("The publisher could not be saved.\n\n" + exception.Message, "Save Publisher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
