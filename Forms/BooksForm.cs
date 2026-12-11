using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class BooksForm : Form
    {
        private readonly List<BookEntry> tempBooks = new List<BookEntry>();
        private readonly BookService bookService = new BookService();
        private int nextBookId = 1;

        public BooksForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void BooksForm_Load(object sender, EventArgs e)
        {
            // Initialize the form
            InitializeComboBoxes();
            DisplayEmptyState();
        }

        private void InitializeComboBoxes()
        {
            cmbCategory.Items.Clear();
            cmbAuthor.Items.Clear();
            cmbPublisher.Items.Clear();

            cmbCategory.Items.AddRange(new string[] { "Fiction", "Non-Fiction", "Science", "History", "Technology", "Biography" });
            cmbAuthor.Items.AddRange(new string[] { "Author 1", "Author 2", "Author 3", "Author 4", "Author 5" });
            cmbPublisher.Items.AddRange(new string[] { "Publisher A", "Publisher B", "Publisher C", "Publisher D" });
        }

        private void DisplayEmptyState()
        {
            // Display empty state message
            dgvBooks.DataSource = null;
            dgvBooks.Rows.Clear();
            dgvBooks.Rows.Add("No books available. Click 'Add Book' to create a new entry.");
        }

        private void RefreshDataGrid()
        {
            dgvBooks.DataSource = null;
            dgvBooks.Rows.Clear();

            if (tempBooks.Count == 0)
            {
                DisplayEmptyState();
                return;
            }

            foreach (BookEntry book in tempBooks)
            {
                AddBookRow(book);
            }
        }

        private void AddBookRow(BookEntry book)
        {
            dgvBooks.Rows.Add(
                book.BookId,
                book.ISBN,
                book.Title,
                book.Category,
                book.Author,
                book.Publisher,
                book.PublicationYear,
                book.Edition);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Please enter a search term.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string searchTerm = txtSearch.Text.Trim();
            dgvBooks.DataSource = null;
            dgvBooks.Rows.Clear();

            bool found = false;
            foreach (Book bookResult in bookService.Search(searchTerm))
            {
                BookEntry book = tempBooks.Find(item => item.ISBN == bookResult.ISBN);
                if (book != null)
                {
                    AddBookRow(book);
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No books found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshDataGrid();
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Form cleared and ready for new book entry.\n\nNote: Changes are temporary and will not persist after closing.",
                "Add Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("Please enter ISBN.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtISBN.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter Book Title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a Category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            if (cmbAuthor.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an Author.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAuthor.Focus();
                return;
            }

            if (cmbPublisher.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a Publisher.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPublisher.Focus();
                return;
            }

            BookEntry newBook = new BookEntry
            {
                BookId = nextBookId++,
                ISBN = txtISBN.Text.Trim(),
                Title = txtTitle.Text.Trim(),
                Category = cmbCategory.SelectedItem.ToString(),
                Author = cmbAuthor.SelectedItem.ToString(),
                Publisher = cmbPublisher.SelectedItem.ToString(),
                PublicationYear = txtPublicationYear.Text.Trim(),
                Edition = txtEdition.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                bookService.Add(new Book
                {
                    ISBN = newBook.ISBN,
                    Title = newBook.Title,
                    Category = newBook.Category,
                    Author = newBook.Author,
                    Publisher = newBook.Publisher,
                    PublicationYear = newBook.PublicationYear,
                    Edition = newBook.Edition,
                    Description = newBook.Description
                });
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Save Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tempBooks.Add(newBook);
            newBook.SharedRecord = TemporaryLibraryData.Books.Find(item => item.ISBN == newBook.ISBN);

            MessageBox.Show("Book saved successfully (temporary).\n\nNote: Changes will not persist after closing the application.",
                "Save Book", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            RefreshDataGrid();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("Please enter ISBN of the book to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            BookEntry book = GetSelectedBook();
            if (book != null)
            {
                if (book.SharedRecord == null)
                {
                    MessageBox.Show("The temporary book record could not be found.", "Update Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string existingIsbn = book.SharedRecord.ISBN;
                Book updatedBook = new Book
                {
                    ISBN = txtISBN.Text.Trim(),
                    Title = txtTitle.Text.Trim(),
                    Category = cmbCategory.SelectedItem == null ? string.Empty : cmbCategory.SelectedItem.ToString(),
                    Author = cmbAuthor.SelectedItem == null ? string.Empty : cmbAuthor.SelectedItem.ToString(),
                    Publisher = cmbPublisher.SelectedItem == null ? string.Empty : cmbPublisher.SelectedItem.ToString(),
                    PublicationYear = txtPublicationYear.Text.Trim(),
                    Edition = txtEdition.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    IsBorrowed = book.SharedRecord.IsBorrowed
                };

                try
                {
                    bookService.Update(existingIsbn, updatedBook);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Update Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                book.ISBN = updatedBook.ISBN;
                book.Title = updatedBook.Title;
                book.Category = updatedBook.Category;
                book.Author = updatedBook.Author;
                book.Publisher = updatedBook.Publisher;
                book.PublicationYear = updatedBook.PublicationYear;
                book.Edition = updatedBook.Edition;
                book.Description = updatedBook.Description;

                MessageBox.Show("Book updated successfully (temporary).\n\nNote: Changes will not persist after closing the application.",
                    "Update Book", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                RefreshDataGrid();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtISBN.Clear();
            txtTitle.Clear();
            cmbCategory.SelectedIndex = -1;
            cmbAuthor.SelectedIndex = -1;
            cmbPublisher.SelectedIndex = -1;
            txtPublicationYear.Clear();
            txtEdition.Clear();
            txtDescription.Clear();
            txtISBN.Focus();
            dgvBooks.ClearSelection();
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BookEntry book = GetBookFromRow(e.RowIndex);
                if (book == null)
                    return;

                txtISBN.Text = book.ISBN;
                txtTitle.Text = book.Title;
                cmbCategory.SelectedItem = book.Category;
                cmbAuthor.SelectedItem = book.Author;
                cmbPublisher.SelectedItem = book.Publisher;
                txtPublicationYear.Text = book.PublicationYear;
                txtEdition.Text = book.Edition;
                txtDescription.Text = book.Description;
            }
        }

        private BookEntry GetSelectedBook()
        {
            if (dgvBooks.SelectedRows.Count == 0)
                return null;

            return GetBookFromRow(dgvBooks.SelectedRows[0].Index);
        }

        private BookEntry GetBookFromRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvBooks.Rows.Count)
                return null;

            int bookId;
            if (!int.TryParse(Convert.ToString(dgvBooks.Rows[rowIndex].Cells[0].Value), out bookId))
                return null;

            return tempBooks.Find(book => book.BookId == bookId);
        }

        private class BookEntry
        {
            public int BookId { get; set; }
            public string ISBN { get; set; }
            public string Title { get; set; }
            public string Category { get; set; }
            public string Author { get; set; }
            public string Publisher { get; set; }
            public string PublicationYear { get; set; }
            public string Edition { get; set; }
            public string Description { get; set; }
            public BookRecord SharedRecord { get; set; }
        }
    }
}
