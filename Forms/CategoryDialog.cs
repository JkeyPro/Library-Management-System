using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class CategoryDialog : Form
    {
        private readonly CategoryService categoryService;
        private readonly Category category;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private ComboBox cmbStatus;

        public CategoryDialog(CategoryService categoryService, Category category = null)
        {
            if (categoryService == null) throw new ArgumentNullException("categoryService");
            this.categoryService = categoryService;
            this.category = category;
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            Text = category == null ? "Add Category" : "Edit Category";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 390);
            BackColor = UiTheme.WarmOffWhite;

            Label title = new Label { Text = Text, Location = new Point(24, 20), AutoSize = true, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = UiTheme.Navy };
            Controls.Add(title);
            txtCategoryName = AddField("Category Name *", 24, 68, category == null ? string.Empty : category.CategoryName);
            AddLabel("Description", 24, 125);
            txtDescription = new TextBox { Location = new Point(24, 147), Size = new Size(432, 70), Multiline = true, ScrollBars = ScrollBars.Vertical, Text = category == null ? string.Empty : category.Description };
            Controls.Add(txtDescription);
            AddLabel("Status", 24, 236);
            cmbStatus = new ComboBox { Location = new Point(24, 258), Size = new Size(432, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.SelectedItem = category == null ? "Active" : category.Status;
            Controls.Add(cmbStatus);

            Button cancel = new Button { Text = "Cancel", Location = new Point(244, 322), Size = new Size(96, 36), DialogResult = DialogResult.Cancel, BackColor = Color.White, ForeColor = UiTheme.Navy, FlatStyle = FlatStyle.Flat };
            Button save = new Button { Text = category == null ? "Save" : "Update", Location = new Point(360, 322), Size = new Size(96, 36), BackColor = UiTheme.Gold, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            save.Click += save_Click;
            Controls.Add(cancel);
            Controls.Add(save);
            AcceptButton = save;
            CancelButton = cancel;
        }

        private Label AddLabel(string text, int x, int y)
        {
            Label label = new Label { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = UiTheme.SecondaryText };
            Controls.Add(label);
            return label;
        }

        private TextBox AddField(string caption, int x, int y, string value)
        {
            AddLabel(caption, x, y);
            TextBox textBox = new TextBox { Location = new Point(x, y + 22), Size = new Size(432, 26), Text = value };
            Controls.Add(textBox);
            return textBox;
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text) || cmbStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Category name and status are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Category value = new Category { CategoryId = category == null ? 0 : category.CategoryId, CategoryName = txtCategoryName.Text.Trim(), Description = txtDescription.Text.Trim(), Status = Convert.ToString(cmbStatus.SelectedItem) };
                if (category == null) categoryService.Add(value); else categoryService.Update(value);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Save Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
