using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class CategoriesForm : Form
    {
        private readonly CategoryService categoryService = new CategoryService(new CategoryRepository());
        private List<Category> categories = new List<Category>();

        public CategoriesForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            BuildCardLayout();
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { SearchCategories(false); }

        private void BuildCardLayout()
        {
            SuspendLayout();
            Controls.Clear();
            BackColor = UiTheme.WarmOffWhite;
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.BackColor = Color.Transparent;
            pnlHeader.BorderStyle = BorderStyle.None;
            lblTitle.Location = new Point(0, 0);
            lblTitle.ForeColor = UiTheme.Navy;
            lblSubtitle.Text = "Organize and manage book categories";
            lblSubtitle.ForeColor = UiTheme.Navy;
            lblSubtitle.Location = new Point(2, 42);
            pnlHeader.Resize += (s, e) =>
            {
                btnAddCategory.Location = new Point(pnlHeader.ClientSize.Width - btnAddCategory.Width, 8);
                btnSearch.Location = new Point(btnAddCategory.Left - btnSearch.Width - 8, 8);
                txtSearch.Location = new Point(btnSearch.Left - txtSearch.Width - 8, 9);
            };

             pnlCategoryForm.Visible = false;
             pnlCategoryFormTitle.Visible = false;

            CardPanel listCard = new CardPanel { Dock = DockStyle.Fill, BackColor = UiTheme.WarmOffWhite, CardColor = Color.White, CornerRadius = 12, ShowShadow = true };
            pnlGridTitle.Dock = DockStyle.Top;
            pnlGridTitle.BackColor = Color.White;
            pnlGridTitle.BorderStyle = BorderStyle.None;
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            listCard.Controls.Add(dgvCategories);
            listCard.Controls.Add(pnlGridTitle);

             TableLayoutPanel body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 1, BackColor = Color.Transparent, Padding = new Padding(0, 8, 0, 0) };
             body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
             body.Controls.Add(listCard, 0, 0);

            TableLayoutPanel page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(18), BackColor = Color.Transparent };
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            page.Controls.Add(pnlHeader, 0, 0);
            page.Controls.Add(body, 0, 1);
            Controls.Add(page);
            ResumeLayout(true);
        }

        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.SelectedItem = "Active";
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                categories = categoryService.GetAll();
                RefreshDataGrid();
            }
            catch (Exception exception) { DisplayError("Load Categories", exception); }
        }

        private void RefreshDataGrid()
        {
            dgvCategories.DataSource = null;
            dgvCategories.Rows.Clear();
            if (categories.Count == 0)
            {
                dgvCategories.Rows.Add("No categories available. Click 'Add Category' to create a new entry.");
                return;
            }
            foreach (Category category in categories)
                dgvCategories.Rows.Add(category.CategoryId, category.CategoryName, category.Description, category.Status);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchCategories(true);
        }

        private void SearchCategories(bool notify)
        {
            try
            {
                categories = string.IsNullOrWhiteSpace(txtSearch.Text) ? categoryService.GetAll() : categoryService.Search(txtSearch.Text.Trim());
                RefreshDataGrid();
                if (notify && categories.Count == 0) MessageBox.Show("No categories found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) { DisplayError("Search Categories", exception); }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            using (CategoryDialog dialog = new CategoryDialog(categoryService))
                if (dialog.ShowDialog(this) == DialogResult.OK) LoadCategories();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text) || cmbStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Category name and status are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                categoryService.Add(new Category { CategoryName = txtCategoryName.Text.Trim(), Description = txtDescription.Text.Trim(), Status = cmbStatus.SelectedItem.ToString() });
                MessageBox.Show("Category saved successfully.", "Categories", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCategories();
            }
            catch (Exception exception) { DisplayError("Save Category", exception); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Category selected = GetSelectedCategory();
            if (selected == null)
            {
                MessageBox.Show("Please select a category to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text) || cmbStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Category name and status are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                categoryService.Update(new Category { CategoryId = selected.CategoryId, CategoryName = txtCategoryName.Text.Trim(), Description = txtDescription.Text.Trim(), Status = cmbStatus.SelectedItem.ToString() });
                MessageBox.Show("Category updated successfully.", "Categories", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCategories();
            }
            catch (Exception exception) { DisplayError("Update Category", exception); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Category selected = GetSelectedCategory();
            if (selected == null)
            {
                MessageBox.Show("Please select a category to deactivate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Deactivate the selected category?", "Confirm Deactivate", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                categoryService.Deactivate(selected.CategoryId);
                MessageBox.Show("Category deactivated successfully.", "Categories", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCategories();
            }
            catch (Exception exception) { DisplayError("Deactivate Category", exception); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Category selected = GetCategoryAt(e.RowIndex);
            if (selected == null) return;
            txtCategoryName.Text = selected.CategoryName;
            txtDescription.Text = selected.Description;
            cmbStatus.SelectedItem = selected.Status;
        }

        private Category GetSelectedCategory()
        {
            return dgvCategories.SelectedRows.Count == 0 ? null : GetCategoryAt(dgvCategories.SelectedRows[0].Index);
        }

        private Category GetCategoryAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvCategories.Rows.Count) return null;
            int id;
            if (!int.TryParse(Convert.ToString(dgvCategories.Rows[rowIndex].Cells[0].Value), out id)) return null;
            return categories.Find(item => item.CategoryId == id);
        }

        private void ClearFields()
        {
            txtCategoryName.Clear();
            txtDescription.Clear();
            cmbStatus.SelectedItem = "Active";
            dgvCategories.ClearSelection();
            txtCategoryName.Focus();
        }

        private void DisplayError(string operation, Exception exception)
        {
            MessageBox.Show(operation + " failed.\n\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
