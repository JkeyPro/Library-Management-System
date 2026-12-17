using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class BooksForm : Form
    {
        private readonly BookService bookService;
        private readonly AuthorService authorService;
        private readonly PublisherService publisherService;
        private readonly BookCopyService bookCopyService;
        private readonly List<Book> books = new List<Book>();
        private readonly List<Book> visibleBooks = new List<Book>();
        private Panel booksRoot, listPanel, editorHost, toolbar;
        private TableLayoutPanel editorFieldsGrid;
        private bool loaded, showAddPending, addOnly;
        private ComboBox cmbStatusFilter;
        private Button btnRefresh, btnPreviousPage, btnNextPage, btnCancelEditor;
        private Label lblPagination;
        private int currentPage, pageSize = 15;
        private bool editorOpen;
        private int editorBookId;
        private NumericUpDown numCopies;
        private Label lblCopyInput, lblCopySummary;
        private Button btnAddCopies;

        public BooksForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            bookService = new BookService(new BookRepository());
            authorService = new AuthorService(new AuthorRepository());
            publisherService = new PublisherService(new PublisherRepository());
            bookCopyService = new BookCopyService(new BookCopyRepository(), new BookRepository());
            ConfigureBooksLayout();
        }

        private void ConfigureBooksLayout()
        {
            Color navy = Color.FromArgb(8, 43, 91), gold = Color.FromArgb(249, 184, 31);
            BackColor = Color.FromArgb(243, 247, 253); Font = new Font("Segoe UI", 9F); MinimumSize = new Size(820, 560);
            pnlHeader.Controls.Clear(); pnlHeader.BackColor = Color.White; pnlHeader.Dock = DockStyle.Top; pnlHeader.Height = 122; pnlHeader.Padding = new Padding(22, 10, 22, 8);
            lblTitle.Text = "Books List"; lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitle.ForeColor = navy; lblTitle.Location = new Point(22, 8); lblTitle.AutoSize = true;
            lblSubtitle.Text = "Search and manage the library collection"; lblSubtitle.Font = new Font("Segoe UI", 9F); lblSubtitle.ForeColor = Color.FromArgb(91, 107, 132); lblSubtitle.Location = new Point(25, 48); lblSubtitle.AutoSize = true;
            cmbStatusFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Standard, Width = 130, Height = 30, Font = new Font("Segoe UI", 9F) };
            cmbStatusFilter.Items.AddRange(new object[] { "All statuses", "Active", "Inactive" }); cmbStatusFilter.SelectedIndex = 0; cmbStatusFilter.SelectedIndexChanged += (s, e) => { currentPage = 0; RefreshDataGrid(); };
            btnRefresh = new Button { Text = "↻ Refresh", Width = 95, Height = 32, FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = navy, Font = new Font("Segoe UI", 9F, FontStyle.Bold) }; btnRefresh.Click += (s, e) => { try { LoadBooks(); } catch (Exception ex) { DisplayDatabaseError("Refresh Books", ex); } };
            txtSearch.Width = 280; txtSearch.Height = 32; txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.TextChanged += (s, e) => { if (loaded) btnSearch_Click(s, e); };
            btnSearch.Text = "⌕ Search"; btnSearch.Width = 94; btnSearch.Height = 32; btnSearch.FlatStyle = FlatStyle.Flat; btnSearch.BackColor = navy; btnSearch.ForeColor = Color.White;
            btnAddBook.Text = "+  Add New Book"; btnAddBook.Width = 150; btnAddBook.Height = 34; btnAddBook.BackColor = gold; btnAddBook.ForeColor = navy; btnAddBook.FlatStyle = FlatStyle.Flat; btnAddBook.FlatAppearance.BorderSize = 0; btnAddBook.Visible = false;
            toolbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.White }; toolbar.Resize += (s, e) => BooksForm_Resize(s, e);
            toolbar.Controls.Add(txtSearch); toolbar.Controls.Add(btnSearch); toolbar.Controls.Add(cmbStatusFilter); toolbar.Controls.Add(btnRefresh); toolbar.Controls.Add(btnAddBook);
            pnlHeader.Controls.Add(lblTitle); pnlHeader.Controls.Add(lblSubtitle); pnlHeader.Visible = false;

            Controls.Clear(); listPanel = new CardPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(243, 247, 253), CardColor = Color.White, CornerRadius = 12, ShowShadow = true, Padding = new Padding(16), Margin = new Padding(12) };
            pnlGridTitle.Controls.Clear(); pnlGridTitle.Dock = DockStyle.Top; pnlGridTitle.Height = 42; pnlGridTitle.BackColor = Color.White;
            lblGridTitle.Text = "Book records"; lblGridTitle.ForeColor = navy; lblGridTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblGridTitle.Dock = DockStyle.Fill; lblGridTitle.TextAlign = ContentAlignment.MiddleLeft; pnlGridTitle.Controls.Add(lblGridTitle);
            ConfigureBookGrid(navy);
            TableLayoutPanel listLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = Color.White };
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58)); listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44)); listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            Panel listHeading = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            listHeading.Controls.Add(new Label { Text = "List of Books", AutoSize = true, Location = new Point(2, 2), Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = navy });
            listHeading.Controls.Add(new Label { Text = "Browse, search and manage every book in the library collection.", AutoSize = true, Location = new Point(4, 34), Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(91, 107, 132) });
            listLayout.Controls.Add(listHeading, 0, 0); listLayout.Controls.Add(toolbar, 0, 1); listLayout.Controls.Add(pnlGridTitle, 0, 2); listLayout.Controls.Add(dgvBooks, 0, 3);
            Panel paging = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            btnPreviousPage = new Button { Text = "‹ Previous", Size = new Size(95, 30), Location = new Point(4, 7), Enabled = false };
            btnNextPage = new Button { Text = "Next ›", Size = new Size(80, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right, Enabled = false };
            lblPagination = new Label { Text = "Page 1 of 1  •  0 records", AutoSize = true, Location = new Point(110, 14), ForeColor = Color.FromArgb(91, 107, 132) };
            btnPreviousPage.Click += (s, e) => { if (currentPage > 0) { currentPage--; RefreshDataGrid(); } };
            btnNextPage.Click += (s, e) => { currentPage++; RefreshDataGrid(); };
            paging.Controls.Add(btnPreviousPage); paging.Controls.Add(btnNextPage); paging.Controls.Add(lblPagination); paging.Resize += (s, e) => btnNextPage.Location = new Point(Math.Max(100, paging.ClientSize.Width - btnNextPage.Width - 4), 7);
            listLayout.Controls.Add(paging, 0, 4); listPanel.Controls.Add(listLayout);

            editorHost = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(243, 247, 253),
                CardColor = Color.White,
                BorderColor = Color.FromArgb(225, 230, 239),
                CornerRadius = 16,
                ShadowSize = 10,
                ShowShadow = true,
                Visible = false,
                Padding = new Padding(14),
                Margin = new Padding(18)
            };
            ConfigureEmbeddedEditor(navy, gold);
            TableLayoutPanel body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.FromArgb(243, 247, 253), Padding = new Padding(0, 0, 0, 0) };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0));
            body.Controls.Add(listPanel, 0, 0); body.Controls.Add(editorHost, 1, 0);
            booksRoot = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(243, 247, 253) }; booksRoot.Controls.Add(body); booksRoot.Tag = body;
            Controls.Add(booksRoot); Controls.Add(pnlHeader);
            Resize += BooksForm_Resize;
            if (!UserSession.HasPermission("BOOK_UPDATE")) btnUpdate.Visible = false;
            if (!UserSession.HasPermission("BOOK_DELETE")) btnDelete.Visible = false;
        }

        private void ConfigureBookGrid(Color navy)
        {
            dgvBooks.Columns.Clear(); dgvBooks.Rows.Clear(); dgvBooks.Dock = DockStyle.Fill; dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None; dgvBooks.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; dgvBooks.GridColor = Color.FromArgb(231, 235, 241);
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = navy; dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; dgvBooks.ColumnHeadersDefaultCellStyle.SelectionBackColor = navy;
            dgvBooks.ColumnHeadersHeight = 42; dgvBooks.RowTemplate.Height = 46; dgvBooks.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None; dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.DefaultCellStyle.BackColor = Color.White; dgvBooks.DefaultCellStyle.ForeColor = Color.FromArgb(31, 45, 66); dgvBooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 241, 250); dgvBooks.DefaultCellStyle.SelectionForeColor = navy; dgvBooks.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            dgvBooks.Columns.Add("BookID", "Book ID"); dgvBooks.Columns[0].Visible = false;
            dgvBooks.Columns.Add("Cover", ""); dgvBooks.Columns["Cover"].FillWeight = 32;
            dgvBooks.Columns.Add("ISBN", "ISBN"); dgvBooks.Columns.Add("Title", "Book Title"); dgvBooks.Columns.Add("Category", "Category");
            dgvBooks.Columns.Add("Author", "Author(s)"); dgvBooks.Columns.Add("Publisher", "Publisher"); dgvBooks.Columns.Add("PublicationYear", "Year");
            dgvBooks.Columns.Add("Edition", "Edition"); dgvBooks.Columns.Add("TotalCopies", "Copies"); dgvBooks.Columns.Add("AvailableCopies", "Available"); dgvBooks.Columns.Add("Status", "Status");
            foreach (string action in new[] { "View", "Edit", "Deactivate" }) { DataGridViewButtonColumn button = new DataGridViewButtonColumn { Name = action + "Action", HeaderText = action, Text = action, UseColumnTextForButtonValue = true, FillWeight = action == "Deactivate" ? 55 : 40, FlatStyle = FlatStyle.Flat }; dgvBooks.Columns.Add(button); }
            dgvBooks.Columns["EditAction"].Visible = UserSession.HasPermission("BOOK_UPDATE");
            dgvBooks.Columns["DeactivateAction"].Visible = UserSession.HasPermission("BOOK_DELETE");
            dgvBooks.Columns["Status"].FillWeight = 55; dgvBooks.Columns["TotalCopies"].FillWeight = 48; dgvBooks.Columns["AvailableCopies"].FillWeight = 58; dgvBooks.Columns["ISBN"].FillWeight = 90; dgvBooks.Columns["Title"].FillWeight = 130; dgvBooks.Columns["Author"].FillWeight = 100; dgvBooks.Columns["Publisher"].FillWeight = 80; dgvBooks.Columns["Category"].FillWeight = 80;
            dgvBooks.CellClick -= dgvBooks_CellClick; dgvBooks.CellClick += dgvBooks_CellClick;
            dgvBooks.CellFormatting += dgvBooks_CellFormatting;
        }

        private void ConfigureEmbeddedEditor(Color navy, Color gold)
        {
            pnlBookFormTitle.Controls.Clear(); pnlBookFormTitle.Dock = DockStyle.Top; pnlBookFormTitle.Height = 42; pnlBookFormTitle.BackColor = navy;
            lblBookFormTitle.Text = "Add New Book"; lblBookFormTitle.ForeColor = Color.White; lblBookFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); lblBookFormTitle.Dock = DockStyle.Fill; lblBookFormTitle.TextAlign = ContentAlignment.MiddleLeft; pnlBookFormTitle.Controls.Add(lblBookFormTitle);
            pnlBookForm.Controls.Clear(); pnlBookForm.Dock = DockStyle.Fill; pnlBookForm.AutoScroll = true; pnlBookForm.Padding = new Padding(10); pnlBookForm.BackColor = Color.White;
            TableLayoutPanel fields = new TableLayoutPanel { Name = "tblBookEditorFields", AutoSize = true, ColumnCount = 2, RowCount = 9, Padding = new Padding(0, 8, 0, 10), GrowStyle = TableLayoutPanelGrowStyle.FixedSize, Anchor = AnchorStyles.Top | AnchorStyles.Left };
            editorFieldsGrid = fields;
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112)); fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int r = 0; r < 9; r++) fields.RowStyles.Add(new RowStyle(SizeType.Absolute, r == 3 ? 138 : r == 4 ? 48 : r == 7 ? 94 : r == 8 ? 122 : 44));
            StyleEditorField(lblISBN, txtISBN, fields, 0); StyleEditorField(lblTitle2, txtTitle, fields, 1); StyleEditorField(lblCategory, cmbCategory, fields, 2);
            Panel authors = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 2, 0, 2) }; clbAuthors.Dock = DockStyle.Fill; clbAuthors.CheckOnClick = true; clbAuthors.IntegralHeight = false; clbAuthors.Font = new Font("Segoe UI", 9F); btnAddAuthor.Text = "+ Add Author"; btnAddAuthor.Dock = DockStyle.Bottom; btnAddAuthor.Height = 30; btnAddAuthor.Margin = new Padding(0, 4, 0, 0); authors.Controls.Add(clbAuthors); authors.Controls.Add(btnAddAuthor); AddEditorRow(fields, lblAuthor, authors, 3);
            TableLayoutPanel publisher = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 5, 0, 5) }; publisher.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); publisher.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            cmbPublisher.Dock = DockStyle.Fill; cmbPublisher.Margin = new Padding(0, 4, 5, 4); btnAddPublisher.Text = "+ Add"; btnAddPublisher.Dock = DockStyle.None; btnAddPublisher.Size = new Size(84, 30); btnAddPublisher.Anchor = AnchorStyles.Left; btnAddPublisher.Margin = new Padding(0, 5, 0, 0); publisher.Controls.Add(cmbPublisher, 0, 0); publisher.Controls.Add(btnAddPublisher, 1, 0); AddEditorRow(fields, lblPublisher, publisher, 4);
            StyleEditorField(lblPublicationYear, txtPublicationYear, fields, 5); StyleEditorField(lblEdition, txtEdition, fields, 6);
            AddEditorRow(fields, new Label { Text = "Physical Copies" }, BuildCopySection(navy, gold), 7);
            txtDescription.Multiline = true; txtDescription.ScrollBars = ScrollBars.Vertical; txtDescription.WordWrap = true; txtDescription.Dock = DockStyle.Fill; AddEditorRow(fields, lblDescription, txtDescription, 8);
            pnlBookForm.Controls.Add(fields);
            pnlBookForm.Resize += (s, e) => LayoutEditorFields();
            LayoutEditorFields();
            FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 5, 0, 3), BackColor = Color.White };
            btnCancelEditor = new Button { Text = "Cancel", Width = 66, Height = 32, BackColor = Color.FromArgb(245, 247, 250), ForeColor = Color.FromArgb(31, 45, 66), FlatStyle = FlatStyle.Flat }; btnCancelEditor.FlatAppearance.BorderColor = Color.FromArgb(210, 217, 227); btnCancelEditor.Click += (s, e) => CloseEditorPanel();
            btnSave.Width = 66; btnUpdate.Width = 66; btnDelete.Width = 78; btnClear.Width = 62;
            foreach (Button button in new[] { btnSave, btnUpdate, btnDelete, btnClear }) { button.Height = 32; button.Margin = new Padding(2, 0, 2, 0); button.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold); }
            btnSave.Text = "Save"; btnUpdate.Text = "Update"; btnDelete.Text = "Deactivate"; btnClear.Text = "Clear";
            btnSave.BackColor = gold; btnSave.ForeColor = navy; btnSave.FlatStyle = FlatStyle.Flat; btnSave.FlatAppearance.BorderSize = 0;
            btnClear.BackColor = Color.FromArgb(245, 247, 250); btnClear.ForeColor = Color.FromArgb(31, 45, 66); btnClear.FlatStyle = FlatStyle.Flat; btnClear.FlatAppearance.BorderColor = Color.FromArgb(210, 217, 227);
            btnCancelEditor.Margin = new Padding(2, 0, 0, 0); btnCancelEditor.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            actions.Controls.Add(btnCancelEditor); actions.Controls.Add(btnClear); actions.Controls.Add(btnDelete); actions.Controls.Add(btnUpdate); actions.Controls.Add(btnSave);
            editorHost.Controls.Add(pnlBookForm); editorHost.Controls.Add(pnlBookFormTitle); editorHost.Controls.Add(actions);
        }

        private Control BuildCopySection(Color navy, Color gold)
        {
            TableLayoutPanel section = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                BackColor = Color.FromArgb(248, 249, 252),
                Margin = new Padding(0, 4, 0, 4),
                Padding = new Padding(8, 5, 8, 5)
            };
            section.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            section.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

            lblCopySummary = new Label { Text = "New physical copies will be generated automatically.", Dock = DockStyle.Fill, ForeColor = UiTheme.SecondaryText, Font = new Font("Segoe UI", 8.5F), TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
            section.Controls.Add(lblCopySummary, 0, 0);
            section.SetColumnSpan(lblCopySummary, 2);

            lblCopyInput = new Label { Text = "Initial copies (0 allowed)", Dock = DockStyle.Fill, ForeColor = navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            section.Controls.Add(lblCopyInput, 0, 1);
            numCopies = new NumericUpDown { Minimum = 0, Maximum = 1000, Value = 1, Width = 116, Height = 26, Anchor = AnchorStyles.Left | AnchorStyles.Right, ThousandsSeparator = true, BorderStyle = BorderStyle.FixedSingle };
            section.Controls.Add(numCopies, 1, 1);

            btnAddCopies = new Button { Text = "Add Copies", Dock = DockStyle.Fill, BackColor = gold, ForeColor = navy, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Visible = false };
            btnAddCopies.FlatAppearance.BorderSize = 0;
            btnAddCopies.Click += btnAddCopies_Click;
            section.Controls.Add(btnAddCopies, 1, 2);
            return section;
        }

        private void LayoutEditorFields()
        {
            if (pnlBookForm == null || editorFieldsGrid == null) return;
            int availableWidth = Math.Max(420, pnlBookForm.ClientSize.Width - 28);
            int width = Math.Min(720, availableWidth);
            editorFieldsGrid.Width = width;
            editorFieldsGrid.Left = Math.Max(10, (pnlBookForm.ClientSize.Width - width) / 2);
            editorFieldsGrid.Top = 0;
        }

        private void StyleEditorField(Label label, Control input, TableLayoutPanel grid, int row)
        {
            input.Dock = DockStyle.Fill; input.Margin = new Padding(0, 6, 0, 6); input.Font = new Font("Segoe UI", 9F); AddEditorRow(grid, label, input, row);
        }
        private void AddEditorRow(TableLayoutPanel grid, Label label, Control input, int row)
        {
            label.Dock = DockStyle.Fill; label.TextAlign = ContentAlignment.MiddleLeft; label.ForeColor = Color.FromArgb(22, 42, 76); label.Font = new Font("Segoe UI", 9F, FontStyle.Bold); label.Margin = new Padding(2, 4, 8, 4); grid.Controls.Add(label, 0, row); input.Margin = new Padding(0, 4, 0, 4); grid.Controls.Add(input, 1, row);
        }
        private void BooksForm_Resize(object sender, EventArgs e)
        {
            if (toolbar == null) return;
            int width = toolbar.ClientSize.Width, right = width - 2;
            btnAddBook.Location = new Point(width, 4); right = width - 2;
            btnRefresh.Location = new Point(Math.Max(0, right - btnRefresh.Width), 5); right = btnRefresh.Left - 10;
            cmbStatusFilter.Location = new Point(Math.Max(0, right - cmbStatusFilter.Width), 5); right = cmbStatusFilter.Left - 10;
            btnSearch.Location = new Point(Math.Max(0, right - btnSearch.Width), 5); right = btnSearch.Left - 8;
            txtSearch.Location = new Point(0, 5); txtSearch.Width = Math.Max(120, right);
            if (editorOpen && !addOnly)
            {
                TableLayoutPanel body = booksRoot.Tag as TableLayoutPanel;
                if (body != null) body.ColumnStyles[1].Width = Math.Min(430, Math.Max(340, (int)(ClientSize.Width * .38)));
            }
        }
        private void OpenEditorPanel()
        {
            editorOpen = true; editorHost.Visible = true; TableLayoutPanel body = (TableLayoutPanel)booksRoot.Tag;
            body.ColumnStyles[1].Width = addOnly ? 100 : Math.Min(430, Math.Max(340, (int)(ClientSize.Width * .38))); body.ColumnStyles[1].SizeType = addOnly ? SizeType.Percent : SizeType.Absolute;
            body.ColumnStyles[0].Width = addOnly ? 0 : 100; body.ColumnStyles[0].SizeType = addOnly ? SizeType.Absolute : SizeType.Percent;
            editorHost.BringToFront();
        }
        private void CloseEditorPanel()
        {
            if (addOnly) { ClearFields(); SetAddMode(); OpenEditorPanel(); return; }
            editorOpen = false; editorHost.Visible = false; TableLayoutPanel body = (TableLayoutPanel)booksRoot.Tag;
            body.ColumnStyles[1].Width = 0; body.ColumnStyles[1].SizeType = SizeType.Absolute; body.ColumnStyles[0].Width = 100; body.ColumnStyles[0].SizeType = SizeType.Percent;
            ClearFields(); SetAddMode();
        }
        private void dgvBooks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return; string name = dgvBooks.Columns[e.ColumnIndex].Name;
            if (name == "Cover") { e.Value = "▤"; e.CellStyle.ForeColor = Color.FromArgb(197, 160, 74); e.CellStyle.Font = new Font("Segoe UI Symbol", 17F); e.FormattingApplied = true; }
            if (name == "Status") { string status = Convert.ToString(e.Value); e.CellStyle.ForeColor = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ? Color.FromArgb(33, 126, 82) : Color.FromArgb(128, 91, 36); }
            if (name == "DeactivateAction" && dgvBooks.Rows[e.RowIndex].Tag is Book && !string.Equals(((Book)dgvBooks.Rows[e.RowIndex].Tag).Status, "Active", StringComparison.OrdinalIgnoreCase)) { e.Value = "Inactive"; e.CellStyle.ForeColor = Color.FromArgb(128, 91, 36); e.FormattingApplied = true; }
        }

        private void BooksForm_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeComboBoxes();
                LoadBooks();
                SetAddMode();
                CloseEditorPanel();
                loaded = true;
                if (showAddPending) { showAddPending = false; btnAddBook_Click(this, EventArgs.Empty); }
            }
            catch (Exception exception)
            {
                DisplayDatabaseError("Initialize Books", exception);
            }
        }

        private void InitializeComboBoxes()
        {
            cmbCategory.DataSource = bookService.GetCategories();
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";
            cmbCategory.SelectedIndex = -1;

            cmbPublisher.DataSource = publisherService.GetAll();
            cmbPublisher.DisplayMember = "PublisherName";
            cmbPublisher.ValueMember = "PublisherId";
            cmbPublisher.SelectedIndex = -1;

            RefreshAuthors(null);
        }

        private void RefreshAuthors(IEnumerable<int> selectedAuthorIds)
        {
            HashSet<int> selected = selectedAuthorIds == null
                ? new HashSet<int>()
                : new HashSet<int>(selectedAuthorIds);
            clbAuthors.DataSource = null;
            clbAuthors.DataSource = authorService.GetAll();
            clbAuthors.DisplayMember = "FullName";
            for (int index = 0; index < clbAuthors.Items.Count; index++)
            {
                Author author = clbAuthors.Items[index] as Author;
                clbAuthors.SetItemChecked(index, author != null && selected.Contains(author.AuthorId));
            }
        }

        private void LoadBooks()
        {
            books.Clear();
            books.AddRange(bookService.GetAll());
            currentPage = 0;
            RefreshDataGrid();
        }

        private void RefreshDataGrid()
        {
            dgvBooks.Rows.Clear();
            IEnumerable<Book> filtered = books;
            if (cmbStatusFilter != null && cmbStatusFilter.SelectedIndex > 0)
            {
                string status = Convert.ToString(cmbStatusFilter.SelectedItem);
                filtered = filtered.Where(book => string.Equals(book.Status, status, StringComparison.OrdinalIgnoreCase));
            }
            List<Book> result = filtered.ToList();
            int totalPages = Math.Max(1, (int)Math.Ceiling(result.Count / (double)pageSize));
            if (currentPage >= totalPages) currentPage = totalPages - 1;
            visibleBooks.Clear(); visibleBooks.AddRange(result.Skip(currentPage * pageSize).Take(pageSize));
            foreach (Book book in visibleBooks)
            {
                int row = dgvBooks.Rows.Add(book.BookId, "▤", book.ISBN, book.Title, book.Category, book.Author, book.Publisher, book.PublicationYear, book.Edition, book.TotalCopies, book.AvailableCopies, book.Status, "View", "Edit", "Deactivate");
                dgvBooks.Rows[row].Tag = book;
            }
            if (lblPagination != null)
            {
                lblPagination.Text = "Page " + (currentPage + 1) + " of " + totalPages + "  •  " + result.Count + " records";
                btnPreviousPage.Enabled = currentPage > 0; btnNextPage.Enabled = currentPage + 1 < totalPages;
            }
            lblGridTitle.Text = "Book records  (" + result.Count + ")";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                books.Clear();
                books.AddRange(string.IsNullOrWhiteSpace(txtSearch.Text)
                    ? bookService.GetAll()
                    : bookService.Search(txtSearch.Text.Trim()));
                currentPage = 0;
                RefreshDataGrid();
            }
            catch (Exception exception)
            {
                DisplayDatabaseError("Search Books", exception);
            }
        }

        public void ShowAddBook()
        {
            if (!UserSession.HasPermission("BOOK_CREATE")) return;
            addOnly = true;
            if (!loaded) { showAddPending = true; return; }
            btnAddBook_Click(this, EventArgs.Empty);
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            SetAddMode();
            OpenEditorPanel();
            txtISBN.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int initialCopies = (int)numCopies.Value;
                bookService.Add(BuildBook(), initialCopies);
                MessageBox.Show("Book saved successfully with " + initialCopies + " physical cop" + (initialCopies == 1 ? "y." : "ies."), "Save Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
                ClearFields();
                SetAddMode();
                addOnly = false;
                CloseEditorPanel();
            }
            catch (Exception exception)
            {
                DisplayDatabaseError("Save Book", exception);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Book selectedBook = GetSelectedBook();
            if (selectedBook == null)
            {
                MessageBox.Show("Select a book from the list before editing.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Book updatedBook = BuildBook();
                updatedBook.BookId = selectedBook.BookId;
                updatedBook.Status = selectedBook.Status;
                bookService.Update(updatedBook);
                int additionalCopies = (int)numCopies.Value;
                if (additionalCopies > 0)
                    bookCopyService.AddCopies(selectedBook.BookId, additionalCopies);
                MessageBox.Show("Book updated successfully.", "Update Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
                ClearFields();
                SetAddMode();
                CloseEditorPanel();
            }
            catch (Exception exception)
            {
                DisplayDatabaseError("Update Book", exception);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Book selectedBook = GetSelectedBook();
            if (selectedBook == null)
            {
                MessageBox.Show("Select a book from the list before deleting.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Deactivate \"" + selectedBook.Title + "\"? Historical loan records are preserved.",
                "Deactivate Book",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            try
            {
                bookService.Deactivate(selectedBook.BookId);
                LoadBooks();
                ClearFields();
                SetAddMode();
                CloseEditorPanel();
            }
            catch (Exception exception)
            {
                DisplayDatabaseError("Deactivate Book", exception);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            SetAddMode();
        }

        private void btnAddCopies_Click(object sender, EventArgs e)
        {
            if (editorBookId <= 0)
            {
                MessageBox.Show("Save the book before adding physical copies.", "Physical Copies", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int count = (int)numCopies.Value;
            if (count < 1)
            {
                MessageBox.Show("Enter at least one additional copy.", "Physical Copies", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bookCopyService.AddCopies(editorBookId, count);
                numCopies.Value = 0;
                RefreshCopySummary(editorBookId);
                LoadBooks();
                MessageBox.Show(count + " physical cop" + (count == 1 ? "y was" : "ies were") + " added.", "Physical Copies", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                DisplayDatabaseError("Add Physical Copies", exception);
            }
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            using (AuthorDialogForm dialog = new AuthorDialogForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    List<int> selected = GetSelectedAuthorIds();
                    selected.Add(dialog.CreatedAuthorId);
                    RefreshAuthors(selected.Distinct());
                }
            }
        }

        private void btnAddPublisher_Click(object sender, EventArgs e)
        {
            using (PublisherDialogForm dialog = new PublisherDialogForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    int publisherId = dialog.CreatedPublisherId;
                    cmbPublisher.DataSource = null;
                    cmbPublisher.DataSource = publisherService.GetAll();
                    cmbPublisher.DisplayMember = "PublisherName";
                    cmbPublisher.ValueMember = "PublisherId";
                    cmbPublisher.SelectedValue = publisherId;
                }
            }
        }

        private Book BuildBook()
        {
            List<int> authorIds = GetSelectedAuthorIds();
            return new Book
            {
                ISBN = txtISBN.Text.Trim(),
                Title = txtTitle.Text.Trim(),
                CategoryId = GetSelectedId(cmbCategory),
                AuthorId = authorIds.Count == 0 ? (int?)null : authorIds[0],
                AuthorIds = authorIds,
                PublisherId = GetSelectedId(cmbPublisher),
                PublicationYear = txtPublicationYear.Text.Trim(),
                Edition = txtEdition.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };
        }

        private List<int> GetSelectedAuthorIds()
        {
            return clbAuthors.CheckedItems.Cast<Author>()
                .Select(author => author.AuthorId)
                .Where(authorId => authorId > 0)
                .Distinct()
                .ToList();
        }

        private static int? GetSelectedId(ComboBox comboBox)
        {
            if (comboBox.SelectedIndex < 0 || comboBox.SelectedValue == null)
                return null;
            int value;
            return int.TryParse(Convert.ToString(comboBox.SelectedValue), out value) && value > 0 ? (int?)value : null;
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvBooks.Rows.Count) return;
            Book book = dgvBooks.Rows[e.RowIndex].Tag as Book;
            if (book == null) return;
            dgvBooks.Rows[e.RowIndex].Selected = true;
            string column = dgvBooks.Columns[e.ColumnIndex].Name;
            if (column == "ViewAction") { ShowBookDetails(book); return; }
            if (column == "EditAction") { if (!UserSession.HasPermission("BOOK_UPDATE")) return; LoadBookIntoEditor(book); return; }
            if (column == "DeactivateAction") { if (!UserSession.HasPermission("BOOK_DELETE") || !string.Equals(book.Status, "Active", StringComparison.OrdinalIgnoreCase)) return; DeactivateBook(book); return; }
        }

        private void LoadBookIntoEditor(Book book)
        {
            editorBookId = book.BookId;
            txtISBN.Text = book.ISBN;
            txtTitle.Text = book.Title;
            cmbCategory.SelectedValue = book.CategoryId;
            cmbPublisher.SelectedValue = book.PublisherId.HasValue ? (object)book.PublisherId.Value : null;
            IEnumerable<int> selectedAuthorIds = book.AuthorIds == null || book.AuthorIds.Count == 0
                ? (IEnumerable<int>)new[] { book.AuthorId.GetValueOrDefault() }
                : book.AuthorIds;
            RefreshAuthors(selectedAuthorIds);
            txtPublicationYear.Text = book.PublicationYear;
            txtEdition.Text = book.Edition;
            txtDescription.Text = book.Description;
            numCopies.Value = 0;
            RefreshCopySummary(book.BookId);
            SetEditMode();
            OpenEditorPanel();
        }

        private void ShowBookDetails(Book book)
        {
            string details = "ISBN: " + book.ISBN + "\nTitle: " + book.Title + "\nCategory: " + book.Category + "\nAuthor(s): " + book.Author + "\nPublisher: " + book.Publisher + "\nPublication year: " + book.PublicationYear + "\nEdition: " + book.Edition + "\nStatus: " + book.Status + "\n\nPhysical copies: " + book.TotalCopies + " total, " + book.AvailableCopies + " available, " + book.BorrowedCopies + " borrowed, " + book.DamagedCopies + " damaged, " + book.LostCopies + " lost\n\n" + book.Description;
            MessageBox.Show(details, "Book Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeactivateBook(Book selectedBook)
        {
            DialogResult result = MessageBox.Show("Deactivate \"" + selectedBook.Title + "\"? Historical loan records are preserved.", "Deactivate Book", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            try { bookService.Deactivate(selectedBook.BookId); LoadBooks(); CloseEditorPanel(); }
            catch (Exception exception) { DisplayDatabaseError("Deactivate Book", exception); }
        }

        private Book GetSelectedBook()
        {
            if (dgvBooks.SelectedRows.Count == 0 || !UserSession.HasPermission("BOOK_UPDATE")) return null;
            return dgvBooks.SelectedRows[0].Tag as Book;
        }

        private void ClearFields()
        {
            txtISBN.Clear();
            txtTitle.Clear();
            cmbCategory.SelectedIndex = -1;
            cmbPublisher.SelectedIndex = -1;
            for (int index = 0; index < clbAuthors.Items.Count; index++)
                clbAuthors.SetItemChecked(index, false);
            txtPublicationYear.Clear();
            txtEdition.Clear();
            txtDescription.Clear();
            editorBookId = 0;
            if (numCopies != null) numCopies.Value = 1;
            if (lblCopySummary != null) lblCopySummary.Text = "New physical copies will be generated automatically.";
            dgvBooks.ClearSelection();
        }

        private void SetAddMode()
        {
            lblBookFormTitle.Text = "Add New Book";
            btnSave.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            if (numCopies != null) numCopies.Value = 1;
            if (lblCopyInput != null) lblCopyInput.Text = "Initial copies (0 allowed)";
            if (btnAddCopies != null) btnAddCopies.Visible = false;
            if (lblCopySummary != null) lblCopySummary.Text = "New physical copies will be generated automatically.";
        }

        private void SetEditMode()
        {
            lblBookFormTitle.Text = "Edit Book";
            btnSave.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            if (lblCopyInput != null) lblCopyInput.Text = "Additional copies";
            if (btnAddCopies != null) btnAddCopies.Visible = UserSession.HasPermission("BOOK_CREATE") || UserSession.HasPermission("BOOK_UPDATE");
        }

        private void RefreshCopySummary(int bookId)
        {
            if (lblCopySummary == null || bookId <= 0) return;
            try
            {
                BookCopySummary summary = bookCopyService.GetSummary(bookId);
                lblCopySummary.Text = summary.TotalCopies + " total  •  " + summary.AvailableCopies + " available  •  " + summary.BorrowedCopies + " borrowed  •  " + summary.DamagedCopies + " damaged  •  " + summary.LostCopies + " lost";
            }
            catch (Exception exception)
            {
                lblCopySummary.Text = "Copy summary unavailable: " + exception.Message;
            }
        }

        private void DisplayDatabaseError(string operation, Exception exception)
        {
            MessageBox.Show(operation + " failed.\n\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
