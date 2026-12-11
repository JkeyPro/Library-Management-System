using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class AuthorsForm : Form
    {
        private List<AuthorEntry> tempAuthors = new List<AuthorEntry>();
        private readonly AuthorService authorService = new AuthorService();
        private int nextAuthorId = 1;

        public AuthorsForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void AuthorsForm_Load(object sender, EventArgs e)
        {
            // Initialize the form
            DisplayEmptyState();
        }

        private void DisplayEmptyState()
        {
            // Display empty state message
            dgvAuthors.DataSource = null;
            dgvAuthors.Rows.Clear();
            dgvAuthors.Rows.Add("No authors available. Click 'Add Author' to create a new entry.");
        }

        private void RefreshDataGrid()
        {
            // Refresh the DataGridView with current authors
            dgvAuthors.DataSource = null;
            dgvAuthors.Rows.Clear();

            if (tempAuthors.Count == 0)
            {
                DisplayEmptyState();
            }
            else
            {
                foreach (AuthorEntry author in tempAuthors)
                {
                    dgvAuthors.Rows.Add(
                        author.AuthorId,
                        author.FirstName,
                        author.MiddleName,
                        author.LastName,
                        author.Biography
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
            dgvAuthors.DataSource = null;
            dgvAuthors.Rows.Clear();

            bool found = false;
            foreach (AuthorEntry author in tempAuthors)
            {
                if (author.FirstName.ToLower().Contains(searchTerm) || 
                    author.LastName.ToLower().Contains(searchTerm) ||
                    author.MiddleName.ToLower().Contains(searchTerm) ||
                    author.Biography.ToLower().Contains(searchTerm))
                {
                    dgvAuthors.Rows.Add(
                        author.AuthorId,
                        author.FirstName,
                        author.MiddleName,
                        author.LastName,
                        author.Biography
                    );
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No authors found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshDataGrid();
            }
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Form cleared and ready for new author entry.\n\nNote: Changes are temporary and will not persist after closing.", 
                "Add Author", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter First Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter Last Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            // Create new author entry
            AuthorEntry newAuthor = new AuthorEntry
            {
                AuthorId = nextAuthorId++,
                FirstName = txtFirstName.Text,
                MiddleName = txtMiddleName.Text,
                LastName = txtLastName.Text,
                Biography = txtBiography.Text
            };

            try
            {
                authorService.Add(new Author
                {
                    AuthorId = newAuthor.AuthorId,
                    FirstName = newAuthor.FirstName,
                    MiddleName = newAuthor.MiddleName,
                    LastName = newAuthor.LastName,
                    Biography = newAuthor.Biography
                });
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Save Author", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tempAuthors.Add(newAuthor);

            MessageBox.Show("Author saved successfully (temporary).\n\nNote: Changes will not persist after closing the application.", 
                "Save Author", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            RefreshDataGrid();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter First Name and Last Name to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvAuthors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an author from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Find the selected author and update it
            int selectedRowIndex = dgvAuthors.SelectedRows[0].Index;
            if (selectedRowIndex < tempAuthors.Count)
            {
                AuthorEntry author = tempAuthors[selectedRowIndex];
                try
                {
                    authorService.Update(new Author
                    {
                        AuthorId = author.AuthorId,
                        FirstName = txtFirstName.Text,
                        MiddleName = txtMiddleName.Text,
                        LastName = txtLastName.Text,
                        Biography = txtBiography.Text
                    });
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Update Author", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                author.FirstName = txtFirstName.Text;
                author.MiddleName = txtMiddleName.Text;
                author.LastName = txtLastName.Text;
                author.Biography = txtBiography.Text;

                MessageBox.Show("Author updated successfully (temporary).\n\nNote: Changes will not persist after closing the application.",
                    "Update Author", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                RefreshDataGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAuthors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an author from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this author?\n\nThis action is temporary and cannot be undone until you close the application.", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int selectedRowIndex = dgvAuthors.SelectedRows[0].Index;
                if (selectedRowIndex < tempAuthors.Count)
                {
                    try
                    {
                        authorService.Delete(tempAuthors[selectedRowIndex].AuthorId);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message, "Delete Author", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    tempAuthors.RemoveAt(selectedRowIndex);
                    MessageBox.Show("Author deleted successfully (temporary).", "Delete Author", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtBiography.Clear();
            txtFirstName.Focus();
            dgvAuthors.ClearSelection();
        }

        private void dgvAuthors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Load selected author into form
            if (e.RowIndex >= 0 && e.RowIndex < tempAuthors.Count)
            {
                AuthorEntry author = tempAuthors[e.RowIndex];
                txtFirstName.Text = author.FirstName;
                txtMiddleName.Text = author.MiddleName;
                txtLastName.Text = author.LastName;
                txtBiography.Text = author.Biography;
            }
        }

        // Simple class to hold temporary author data
        private class AuthorEntry
        {
            public int AuthorId { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Biography { get; set; }
        }
    }
}
