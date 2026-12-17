using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class AuthorsForm : Form
    {
        private readonly AuthorService authorService = new AuthorService(new AuthorRepository());
        private List<Author> authors = new List<Author>();

        public AuthorsForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { SearchAuthors(false); }

        private void AuthorsForm_Load(object sender, EventArgs e) { LoadAuthors(); }

        private void LoadAuthors()
        {
            try { authors = authorService.GetAll(); RefreshDataGrid(); }
            catch (Exception exception) { DisplayError("Load Authors", exception); }
        }

        private void RefreshDataGrid()
        {
            dgvAuthors.DataSource = null;
            dgvAuthors.Rows.Clear();
            if (authors.Count == 0)
            {
                dgvAuthors.Rows.Add("No authors available. Click 'Add Author' to create a new entry.");
                return;
            }
            foreach (Author author in authors)
                dgvAuthors.Rows.Add(author.AuthorId, author.FirstName, author.MiddleName, author.LastName, author.Biography);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchAuthors(true);
        }

        private void SearchAuthors(bool notify)
        {
            try
            {
                authors = string.IsNullOrWhiteSpace(txtSearch.Text) ? authorService.GetAll() : authorService.Search(txtSearch.Text.Trim());
                RefreshDataGrid();
                if (notify && authors.Count == 0) MessageBox.Show("No authors found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) { DisplayError("Search Authors", exception); }
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Form cleared and ready for a new author.", "Add Author", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Author author = ReadForm();
            if (author == null) return;
            try
            {
                authorService.Add(author);
                MessageBox.Show("Author saved successfully.", "Authors", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAuthors();
            }
            catch (Exception exception) { DisplayError("Save Author", exception); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Author selected = GetSelectedAuthor();
            if (selected == null)
            {
                MessageBox.Show("Please select an author to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Author author = ReadForm();
            if (author == null) return;
            author.AuthorId = selected.AuthorId;
            author.Status = selected.Status;
            try
            {
                authorService.Update(author);
                MessageBox.Show("Author updated successfully.", "Authors", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAuthors();
            }
            catch (Exception exception) { DisplayError("Update Author", exception); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Author selected = GetSelectedAuthor();
            if (selected == null)
            {
                MessageBox.Show("Please select an author to deactivate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Deactivate the selected author?", "Confirm Deactivate", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                authorService.Deactivate(selected.AuthorId);
                MessageBox.Show("Author deactivated successfully.", "Authors", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAuthors();
            }
            catch (Exception exception) { DisplayError("Deactivate Author", exception); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void dgvAuthors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Author selected = GetAuthorAt(e.RowIndex);
            if (selected == null) return;
            txtFirstName.Text = selected.FirstName;
            txtMiddleName.Text = selected.MiddleName;
            txtLastName.Text = selected.LastName;
            txtBiography.Text = selected.Biography;
        }

        private Author ReadForm()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First name and last name are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return new Author { FirstName = txtFirstName.Text.Trim(), MiddleName = txtMiddleName.Text.Trim(), LastName = txtLastName.Text.Trim(), Biography = txtBiography.Text.Trim() };
        }

        private Author GetSelectedAuthor() { return dgvAuthors.SelectedRows.Count == 0 ? null : GetAuthorAt(dgvAuthors.SelectedRows[0].Index); }
        private Author GetAuthorAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvAuthors.Rows.Count) return null;
            int id;
            if (!int.TryParse(Convert.ToString(dgvAuthors.Rows[rowIndex].Cells[0].Value), out id)) return null;
            return authors.Find(item => item.AuthorId == id);
        }
        private void ClearFields()
        {
            txtFirstName.Clear(); txtMiddleName.Clear(); txtLastName.Clear(); txtBiography.Clear();
            dgvAuthors.ClearSelection(); txtFirstName.Focus();
        }
        private void DisplayError(string operation, Exception exception)
        {
            MessageBox.Show(operation + " failed.\n\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
