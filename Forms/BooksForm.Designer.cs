namespace LibraryManagementSystem
{
    partial class BooksForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader, pnlBookFormTitle, pnlBookForm, pnlGridTitle;
        private System.Windows.Forms.Label lblTitle, lblSubtitle, lblBookFormTitle, lblGridTitle;
        private System.Windows.Forms.Label lblISBN, lblTitle2, lblCategory, lblAuthor, lblPublisher, lblPublicationYear, lblEdition, lblDescription, lblAuthorHint;
        private System.Windows.Forms.TextBox txtSearch, txtISBN, txtTitle, txtPublicationYear, txtEdition, txtDescription;
        private System.Windows.Forms.ComboBox cmbCategory, cmbPublisher;
        private System.Windows.Forms.CheckedListBox clbAuthors;
        private System.Windows.Forms.Button btnSearch, btnAddBook, btnSave, btnUpdate, btnDelete, btnClear, btnAddAuthor, btnAddPublisher;
        private System.Windows.Forms.DataGridView dgvBooks;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlHeader = new System.Windows.Forms.Panel();
            pnlBookFormTitle = new System.Windows.Forms.Panel();
            pnlBookForm = new System.Windows.Forms.Panel();
            pnlGridTitle = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblBookFormTitle = new System.Windows.Forms.Label();
            lblGridTitle = new System.Windows.Forms.Label();
            lblISBN = new System.Windows.Forms.Label();
            lblTitle2 = new System.Windows.Forms.Label();
            lblCategory = new System.Windows.Forms.Label();
            lblAuthor = new System.Windows.Forms.Label();
            lblPublisher = new System.Windows.Forms.Label();
            lblPublicationYear = new System.Windows.Forms.Label();
            lblEdition = new System.Windows.Forms.Label();
            lblDescription = new System.Windows.Forms.Label();
            lblAuthorHint = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            txtISBN = new System.Windows.Forms.TextBox();
            txtTitle = new System.Windows.Forms.TextBox();
            txtPublicationYear = new System.Windows.Forms.TextBox();
            txtEdition = new System.Windows.Forms.TextBox();
            txtDescription = new System.Windows.Forms.TextBox();
            cmbCategory = new System.Windows.Forms.ComboBox();
            cmbPublisher = new System.Windows.Forms.ComboBox();
            clbAuthors = new System.Windows.Forms.CheckedListBox();
            btnSearch = new System.Windows.Forms.Button();
            btnAddBook = new System.Windows.Forms.Button();
            btnSave = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            btnAddAuthor = new System.Windows.Forms.Button();
            btnAddPublisher = new System.Windows.Forms.Button();
            dgvBooks = new System.Windows.Forms.DataGridView();
            SuspendLayout();

            pnlHeader.BackColor = System.Drawing.Color.FromArgb(23, 43, 77);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(btnSearch);
            pnlHeader.Controls.Add(btnAddBook);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Height = 118;
            pnlHeader.Name = "pnlHeader";

            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(28, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Books Management";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(204, 218, 238);
            lblSubtitle.Location = new System.Drawing.Point(31, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Search, create, edit, and manage the library collection";

            txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            txtSearch.BackColor = System.Drawing.Color.White;
            txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtSearch.Location = new System.Drawing.Point(925, 70);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(280, 25);

            btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSearch.BackColor = System.Drawing.Color.FromArgb(197, 160, 74);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSearch.ForeColor = System.Drawing.Color.White;
            btnSearch.Location = new System.Drawing.Point(1215, 69);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(85, 28);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += new System.EventHandler(btnSearch_Click);

            btnAddBook.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnAddBook.BackColor = System.Drawing.Color.FromArgb(197, 160, 74);
            btnAddBook.FlatAppearance.BorderSize = 0;
            btnAddBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnAddBook.ForeColor = System.Drawing.Color.White;
            btnAddBook.Location = new System.Drawing.Point(1235, 18);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new System.Drawing.Size(150, 38);
            btnAddBook.Text = "Add New Book";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += new System.EventHandler(btnAddBook_Click);

            pnlBookFormTitle.BackColor = System.Drawing.Color.FromArgb(36, 61, 101);
            pnlBookFormTitle.Controls.Add(lblBookFormTitle);
            pnlBookFormTitle.Location = new System.Drawing.Point(24, 138);
            pnlBookFormTitle.Name = "pnlBookFormTitle";
            pnlBookFormTitle.Size = new System.Drawing.Size(460, 46);

            lblBookFormTitle.AutoSize = true;
            lblBookFormTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblBookFormTitle.ForeColor = System.Drawing.Color.White;
            lblBookFormTitle.Location = new System.Drawing.Point(18, 10);
            lblBookFormTitle.Name = "lblBookFormTitle";
            lblBookFormTitle.Text = "Add New Book";

            pnlBookForm.BackColor = System.Drawing.Color.White;
            pnlBookForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlBookForm.Controls.Add(lblISBN);
            pnlBookForm.Controls.Add(txtISBN);
            pnlBookForm.Controls.Add(lblTitle2);
            pnlBookForm.Controls.Add(txtTitle);
            pnlBookForm.Controls.Add(lblCategory);
            pnlBookForm.Controls.Add(cmbCategory);
            pnlBookForm.Controls.Add(lblAuthor);
            pnlBookForm.Controls.Add(clbAuthors);
            pnlBookForm.Controls.Add(lblAuthorHint);
            pnlBookForm.Controls.Add(btnAddAuthor);
            pnlBookForm.Controls.Add(lblPublisher);
            pnlBookForm.Controls.Add(cmbPublisher);
            pnlBookForm.Controls.Add(btnAddPublisher);
            pnlBookForm.Controls.Add(lblPublicationYear);
            pnlBookForm.Controls.Add(txtPublicationYear);
            pnlBookForm.Controls.Add(lblEdition);
            pnlBookForm.Controls.Add(txtEdition);
            pnlBookForm.Controls.Add(lblDescription);
            pnlBookForm.Controls.Add(txtDescription);
            pnlBookForm.Controls.Add(btnSave);
            pnlBookForm.Controls.Add(btnUpdate);
            pnlBookForm.Controls.Add(btnDelete);
            pnlBookForm.Controls.Add(btnClear);
            pnlBookForm.Location = new System.Drawing.Point(24, 184);
            pnlBookForm.Name = "pnlBookForm";
            pnlBookForm.Size = new System.Drawing.Size(460, 650);

            lblISBN.AutoSize = true; lblISBN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblISBN.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblISBN.Location = new System.Drawing.Point(18, 16); lblISBN.Name = "lblISBN"; lblISBN.Text = "ISBN *";
            txtISBN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; txtISBN.Location = new System.Drawing.Point(18, 38); txtISBN.Name = "txtISBN"; txtISBN.Size = new System.Drawing.Size(420, 25);
            lblTitle2.AutoSize = true; lblTitle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblTitle2.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblTitle2.Location = new System.Drawing.Point(18, 72); lblTitle2.Name = "lblTitle2"; lblTitle2.Text = "Book Title *";
            txtTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; txtTitle.Location = new System.Drawing.Point(18, 94); txtTitle.Name = "txtTitle"; txtTitle.Size = new System.Drawing.Size(420, 25);
            lblCategory.AutoSize = true; lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblCategory.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblCategory.Location = new System.Drawing.Point(18, 128); lblCategory.Name = "lblCategory"; lblCategory.Text = "Category *";
            cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; cmbCategory.FormattingEnabled = true; cmbCategory.Location = new System.Drawing.Point(18, 150); cmbCategory.Name = "cmbCategory"; cmbCategory.Size = new System.Drawing.Size(420, 25);
            lblAuthor.AutoSize = true; lblAuthor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblAuthor.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblAuthor.Location = new System.Drawing.Point(18, 184); lblAuthor.Name = "lblAuthor"; lblAuthor.Text = "Author(s) *";
            clbAuthors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; clbAuthors.CheckOnClick = true; clbAuthors.FormattingEnabled = true; clbAuthors.Location = new System.Drawing.Point(18, 206); clbAuthors.Name = "clbAuthors"; clbAuthors.Size = new System.Drawing.Size(300, 78);
            lblAuthorHint.AutoSize = true; lblAuthorHint.Font = new System.Drawing.Font("Segoe UI", 8F); lblAuthorHint.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblAuthorHint.Location = new System.Drawing.Point(20, 288); lblAuthorHint.Name = "lblAuthorHint"; lblAuthorHint.Text = "Select one or more authors";
            btnAddAuthor.BackColor = System.Drawing.Color.FromArgb(197, 160, 74); btnAddAuthor.FlatAppearance.BorderSize = 0; btnAddAuthor.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnAddAuthor.ForeColor = System.Drawing.Color.White; btnAddAuthor.Location = new System.Drawing.Point(326, 206); btnAddAuthor.Name = "btnAddAuthor"; btnAddAuthor.Size = new System.Drawing.Size(112, 34); btnAddAuthor.Text = "Add Author"; btnAddAuthor.UseVisualStyleBackColor = false; btnAddAuthor.Click += new System.EventHandler(btnAddAuthor_Click);
            lblPublisher.AutoSize = true; lblPublisher.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblPublisher.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblPublisher.Location = new System.Drawing.Point(18, 316); lblPublisher.Name = "lblPublisher"; lblPublisher.Text = "Publisher";
            cmbPublisher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; cmbPublisher.FormattingEnabled = true; cmbPublisher.Location = new System.Drawing.Point(18, 338); cmbPublisher.Name = "cmbPublisher"; cmbPublisher.Size = new System.Drawing.Size(300, 25);
            btnAddPublisher.BackColor = System.Drawing.Color.FromArgb(197, 160, 74); btnAddPublisher.FlatAppearance.BorderSize = 0; btnAddPublisher.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnAddPublisher.ForeColor = System.Drawing.Color.White; btnAddPublisher.Location = new System.Drawing.Point(326, 337); btnAddPublisher.Name = "btnAddPublisher"; btnAddPublisher.Size = new System.Drawing.Size(112, 28); btnAddPublisher.Text = "Add Publisher"; btnAddPublisher.UseVisualStyleBackColor = false; btnAddPublisher.Click += new System.EventHandler(btnAddPublisher_Click);
            lblPublicationYear.AutoSize = true; lblPublicationYear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblPublicationYear.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblPublicationYear.Location = new System.Drawing.Point(18, 374); lblPublicationYear.Name = "lblPublicationYear"; lblPublicationYear.Text = "Publication Year";
            txtPublicationYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; txtPublicationYear.Location = new System.Drawing.Point(18, 396); txtPublicationYear.Name = "txtPublicationYear"; txtPublicationYear.Size = new System.Drawing.Size(200, 25);
            lblEdition.AutoSize = true; lblEdition.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblEdition.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblEdition.Location = new System.Drawing.Point(230, 374); lblEdition.Name = "lblEdition"; lblEdition.Text = "Edition";
            txtEdition.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; txtEdition.Location = new System.Drawing.Point(230, 396); txtEdition.Name = "txtEdition"; txtEdition.Size = new System.Drawing.Size(208, 25);
            lblDescription.AutoSize = true; lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblDescription.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblDescription.Location = new System.Drawing.Point(18, 430); lblDescription.Name = "lblDescription"; lblDescription.Text = "Description";
            txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; txtDescription.Location = new System.Drawing.Point(18, 452); txtDescription.Multiline = true; txtDescription.Name = "txtDescription"; txtDescription.Size = new System.Drawing.Size(420, 54);
            btnSave.BackColor = System.Drawing.Color.FromArgb(197, 160, 74); btnSave.FlatAppearance.BorderSize = 0; btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnSave.ForeColor = System.Drawing.Color.White; btnSave.Location = new System.Drawing.Point(18, 570); btnSave.Name = "btnSave"; btnSave.Size = new System.Drawing.Size(102, 36); btnSave.Text = "Save Book"; btnSave.UseVisualStyleBackColor = false; btnSave.Click += new System.EventHandler(btnSave_Click);
            btnUpdate.BackColor = System.Drawing.Color.FromArgb(36, 61, 101); btnUpdate.FlatAppearance.BorderSize = 0; btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnUpdate.ForeColor = System.Drawing.Color.White; btnUpdate.Location = new System.Drawing.Point(128, 570); btnUpdate.Name = "btnUpdate"; btnUpdate.Size = new System.Drawing.Size(102, 36); btnUpdate.Text = "Update"; btnUpdate.UseVisualStyleBackColor = false; btnUpdate.Visible = false; btnUpdate.Click += new System.EventHandler(btnUpdate_Click);
            btnDelete.BackColor = System.Drawing.Color.FromArgb(180, 65, 65); btnDelete.FlatAppearance.BorderSize = 0; btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnDelete.ForeColor = System.Drawing.Color.White; btnDelete.Location = new System.Drawing.Point(238, 570); btnDelete.Name = "btnDelete"; btnDelete.Size = new System.Drawing.Size(92, 36); btnDelete.Text = "Delete"; btnDelete.UseVisualStyleBackColor = false; btnDelete.Visible = false; btnDelete.Click += new System.EventHandler(btnDelete_Click);
            btnClear.BackColor = System.Drawing.Color.White; btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(218, 220, 224); btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnClear.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); btnClear.Location = new System.Drawing.Point(338, 570); btnClear.Name = "btnClear"; btnClear.Size = new System.Drawing.Size(100, 36); btnClear.Text = "Clear"; btnClear.UseVisualStyleBackColor = false; btnClear.Click += new System.EventHandler(btnClear_Click);

            pnlGridTitle.BackColor = System.Drawing.Color.FromArgb(36, 61, 101);
            pnlGridTitle.Controls.Add(lblGridTitle);
            pnlGridTitle.Location = new System.Drawing.Point(510, 138);
            pnlGridTitle.Name = "pnlGridTitle";
            pnlGridTitle.Size = new System.Drawing.Size(875, 46);
            lblGridTitle.AutoSize = true; lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold); lblGridTitle.ForeColor = System.Drawing.Color.White; lblGridTitle.Location = new System.Drawing.Point(18, 10); lblGridTitle.Name = "lblGridTitle"; lblGridTitle.Text = "Books List";

            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeRows = false;
            dgvBooks.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgvBooks.BackgroundColor = System.Drawing.Color.White;
            dgvBooks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgvBooks.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle { BackColor = System.Drawing.Color.FromArgb(23, 43, 77), ForeColor = System.Drawing.Color.White, Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold) };
            dgvBooks.ColumnHeadersHeight = 34;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.Location = new System.Drawing.Point(510, 184);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new System.Drawing.Size(875, 650);
            dgvBooks.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvBooks_CellClick);
            dgvBooks.Columns.Add("BookID", "Book ID");
            dgvBooks.Columns.Add("ISBN", "ISBN");
            dgvBooks.Columns.Add("Title", "Book Title");
            dgvBooks.Columns.Add("Category", "Category");
            dgvBooks.Columns.Add("Author", "Author(s)");
            dgvBooks.Columns.Add("Publisher", "Publisher");
            dgvBooks.Columns.Add("PublicationYear", "Publication Year");
            dgvBooks.Columns.Add("Edition", "Edition");
            dgvBooks.Columns.Add("Status", "Status");
            dgvBooks.Columns["BookID"].Visible = false;
            dgvBooks.Columns["ISBN"].Width = 105;
            dgvBooks.Columns["Title"].Width = 170;
            dgvBooks.Columns["Category"].Width = 105;
            dgvBooks.Columns["Author"].Width = 170;
            dgvBooks.Columns["Publisher"].Width = 120;
            dgvBooks.Columns["PublicationYear"].Width = 105;
            dgvBooks.Columns["Edition"].Width = 75;
            dgvBooks.Columns["Status"].Width = 75;

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            ClientSize = new System.Drawing.Size(1420, 860);
            Controls.Add(dgvBooks);
            Controls.Add(pnlGridTitle);
            Controls.Add(pnlBookForm);
            Controls.Add(pnlBookFormTitle);
            Controls.Add(pnlHeader);
            MinimumSize = new System.Drawing.Size(1200, 760);
            Name = "BooksForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Bonga LMS - Books Management";
            Load += new System.EventHandler(BooksForm_Load);
            ResumeLayout(false);
        }
    }
}
