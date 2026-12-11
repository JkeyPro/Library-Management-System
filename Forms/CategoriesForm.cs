using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class CategoriesForm : Form
    {
        private List<CategoryEntry> tempCategories = new List<CategoryEntry>();
        private readonly CategoryService categoryService = new CategoryService();
        private int nextCategoryId = 1;

        public CategoriesForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            // Initialize the form
            InitializeComboBoxes();
            DisplayEmptyState();
        }

        private void InitializeComboBoxes()
        {
            // Add status options to combo box
            cmbStatus.Items.AddRange(new string[] { "Active", "Inactive" });
            cmbStatus.SelectedIndex = 0; // Default to Active
        }

        private void DisplayEmptyState()
        {
            // Display empty state message
            dgvCategories.DataSource = null;
            dgvCategories.Rows.Clear();
            dgvCategories.Rows.Add("No categories available. Click 'Add Category' to create a new entry.");
        }

        private void RefreshDataGrid()
        {
            // Refresh the DataGridView with current categories
            dgvCategories.DataSource = null;
            dgvCategories.Rows.Clear();

            if (tempCategories.Count == 0)
            {
                DisplayEmptyState();
            }
            else
            {
                foreach (CategoryEntry category in tempCategories)
                {
                    dgvCategories.Rows.Add(
                        category.CategoryId,
                        category.CategoryName,
                        category.Description,
                        category.Status
                    );
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Please enter a search term.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string searchTerm = txtSearch.Text.ToLower();
            dgvCategories.DataSource = null;
            dgvCategories.Rows.Clear();

            bool found = false;
            foreach (CategoryEntry category in tempCategories)
            {
                if (category.CategoryName.ToLower().Contains(searchTerm) || 
                    category.Description.ToLower().Contains(searchTerm))
                {
                    dgvCategories.Rows.Add(
                        category.CategoryId,
                        category.CategoryName,
                        category.Description,
                        category.Status
                    );
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No categories found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshDataGrid();
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Form cleared and ready for new category entry.\n\nNote: Changes are temporary and will not persist after closing.", 
                "Add Category", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Please enter Category Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategoryName.Focus();
                return;
            }

            if (cmbStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a Status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return;
            }

            // Create new category entry
            CategoryEntry newCategory = new CategoryEntry
            {
                CategoryId = nextCategoryId++,
                CategoryName = txtCategoryName.Text,
                Description = txtDescription.Text,
                Status = cmbStatus.SelectedItem.ToString()
            };

            try
            {
                categoryService.Add(new Category
                {
                    CategoryId = newCategory.CategoryId,
                    CategoryName = newCategory.CategoryName,
                    Description = newCategory.Description,
                    Status = newCategory.Status
                });
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Save Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tempCategories.Add(newCategory);

            MessageBox.Show("Category saved successfully (temporary).\n\nNote: Changes will not persist after closing the application.", 
                "Save Category", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            RefreshDataGrid();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Please enter Category Name to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Find the selected category and update it
            int selectedRowIndex = dgvCategories.SelectedRows[0].Index;
            if (selectedRowIndex < tempCategories.Count)
            {
                CategoryEntry category = tempCategories[selectedRowIndex];
                try
                {
                    categoryService.Update(new Category
                    {
                        CategoryId = category.CategoryId,
                        CategoryName = txtCategoryName.Text,
                        Description = txtDescription.Text,
                        Status = cmbStatus.SelectedItem.ToString()
                    });
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Update Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                category.CategoryName = txtCategoryName.Text;
                category.Description = txtDescription.Text;
                category.Status = cmbStatus.SelectedItem.ToString();

                MessageBox.Show("Category updated successfully (temporary).\n\nNote: Changes will not persist after closing the application.",
                    "Update Category", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                RefreshDataGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this category?\n\nThis action is temporary and cannot be undone until you close the application.", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int selectedRowIndex = dgvCategories.SelectedRows[0].Index;
                if (selectedRowIndex < tempCategories.Count)
                {
                    try
                    {
                        categoryService.Delete(tempCategories[selectedRowIndex].CategoryId);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message, "Delete Category", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    tempCategories.RemoveAt(selectedRowIndex);
                    MessageBox.Show("Category deleted successfully (temporary).", "Delete Category", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    RefreshDataGrid();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtCategoryName.Clear();
            txtDescription.Clear();
            cmbStatus.SelectedIndex = 0; // Default to Active
            txtCategoryName.Focus();
            dgvCategories.ClearSelection();
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Load selected category into form
            if (e.RowIndex >= 0 && e.RowIndex < tempCategories.Count)
            {
                CategoryEntry category = tempCategories[e.RowIndex];
                txtCategoryName.Text = category.CategoryName;
                txtDescription.Text = category.Description;
                cmbStatus.SelectedItem = category.Status;
            }
        }

        // Simple class to hold temporary category data
        private class CategoryEntry
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public string Description { get; set; }
            public string Status { get; set; }
        }
    }
}
