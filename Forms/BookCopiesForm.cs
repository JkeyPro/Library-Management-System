using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class BookCopiesForm : Form
    {
        private static readonly Color Navy = UiTheme.Navy;
        private static readonly Color NavyLight = UiTheme.NavyLight;
        private static readonly Color Gold = UiTheme.Gold;
        private static readonly Color Canvas = UiTheme.WarmOffWhite;
        private static readonly Color Muted = UiTheme.SecondaryText;

        private readonly BookCopyService bookCopyService;
        private List<Book> bookTitles = new List<Book>();
        private List<BookCopy> displayedCopies = new List<BookCopy>();
        private StatCard totalCopiesCard, availableCopiesCard, borrowedCopiesCard, damagedCopiesCard, lostCopiesCard;
        private Label emptyStateLabel;

        public BookCopiesForm()
            : this(new BookCopyService(new BookCopyRepository(), new BookRepository()))
        {
        }

        public BookCopiesForm(BookCopyService bookCopyService)
        {
            if (bookCopyService == null)
                throw new ArgumentNullException("bookCopyService");

            this.bookCopyService = bookCopyService;
            InitializeComponent();
            UiTheme.Apply(this);
            BuildModernLayout();
            ApplyBookCopiesTheme();
        }

        public int? CurrentUserId
        {
            get { return UserSession.IsAuthenticated ? (int?)UserSession.CurrentUserId : null; }
        }

        private void ApplyBookCopiesTheme()
        {
            BackColor = Canvas;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblBook.ForeColor = Navy;
            lblAccessionNumber.ForeColor = Navy;
            lblAccessionNumber.Text = "Copy number";
            lblCondition.ForeColor = Navy;
            lblAvailability.ForeColor = Navy;
            lblAcquisitionDate.ForeColor = Navy;
            lblShelfLocation.ForeColor = Navy;
            lblNotes.ForeColor = Navy;
            lblSearch.ForeColor = Navy;
            txtAccessionNumber.ReadOnly = true;
            txtAccessionNumber.BackColor = Color.FromArgb(244, 246, 250);
            btnAdd.Text = "Generate Copy";
            btnUpdate.Text = "Update Copy";
            StyleButton(btnAdd, Gold, Color.White);
            StyleButton(btnUpdate, NavyLight, Color.White);
            StyleButton(btnClear, Color.White, Navy);
            StyleButton(btnDeactivate, UiTheme.Danger, Color.White);
            StyleButton(btnSearch, NavyLight, Color.White);
            ConfigureCopyGrid();
        }

        private void BuildModernLayout()
        {
            SuspendLayout();
            Controls.Clear();
            BackColor = Canvas;
            MinimumSize = new Size(900, 620);

            TableLayoutPanel page = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Canvas,
                Padding = new Padding(18),
                ColumnCount = 1,
                RowCount = 3
            };
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel heading = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            heading.Controls.Add(new Label { Text = "Physical Book Copies", AutoSize = true, Location = new Point(0, 0), Font = new Font("Segoe UI", 21F, FontStyle.Bold), ForeColor = Navy });
            heading.Controls.Add(new Label { Text = "Track every physical copy, its condition, and its current availability.", AutoSize = true, Location = new Point(2, 39), Font = new Font("Segoe UI", 9.5F), ForeColor = Muted });
            page.Controls.Add(heading, 0, 0);

            FlowLayoutPanel summary = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 6),
                Margin = new Padding(0)
            };
            totalCopiesCard = CreateSummaryCard("Total Copies", "0", UiTheme.NavyLight, "books");
            availableCopiesCard = CreateSummaryCard("Available", "0", UiTheme.Success, "books");
            borrowedCopiesCard = CreateSummaryCard("Borrowed", "0", UiTheme.Gold, "borrow");
            damagedCopiesCard = CreateSummaryCard("Damaged", "0", UiTheme.Warning, "reports");
            lostCopiesCard = CreateSummaryCard("Lost", "0", UiTheme.Danger, "reports");
            summary.Controls.Add(totalCopiesCard);
            summary.Controls.Add(availableCopiesCard);
            summary.Controls.Add(borrowedCopiesCard);
            summary.Controls.Add(damagedCopiesCard);
            summary.Controls.Add(lostCopiesCard);
            summary.Resize += (s, e) => ResizeSummaryCards(summary);
            page.Controls.Add(summary, 0, 1);

            TableLayoutPanel workspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 6, 0, 0)
            };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            CardPanel listCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Canvas,
                CardColor = Color.White,
                BorderColor = UiTheme.Border,
                CornerRadius = 14,
                ShadowSize = 8,
                ShowShadow = true,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 10, 0)
            };
            TableLayoutPanel listLayout = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 1, RowCount = 3 };
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Panel listHeading = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            listHeading.Controls.Add(new Label { Text = "Copy inventory", AutoSize = true, Location = new Point(2, 2), Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Navy });
            listHeading.Controls.Add(new Label { Text = "Select a row to view or update its details.", AutoSize = true, Location = new Point(3, 29), Font = new Font("Segoe UI", 8.5F), ForeColor = Muted });
            listLayout.Controls.Add(listHeading, 0, 0);

            Panel listToolbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0, 5, 0, 5) };
            txtSearch.Size = new Size(300, 30);
            txtSearch.Location = new Point(0, 5);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.BackColor = Color.FromArgb(248, 249, 252);
            btnSearch.Text = "Search";
            btnSearch.Size = new Size(88, 30);
            btnSearch.Location = new Point(308, 5);
            listToolbar.Controls.Add(txtSearch);
            listToolbar.Controls.Add(btnSearch);
            listLayout.Controls.Add(listToolbar, 0, 1);

            Panel gridHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(0, 4, 0, 0) };
            dgvCopies.Dock = DockStyle.Fill;
            dgvCopies.Margin = new Padding(0);
            gridHost.Controls.Add(dgvCopies);
            emptyStateLabel = new Label
            {
                Text = "No physical copies for this title.\r\nGenerate a copy to begin.",
                AutoSize = false,
                Size = new Size(280, 58),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Muted,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                Visible = false
            };
            gridHost.Controls.Add(emptyStateLabel);
            gridHost.Resize += (s, e) => emptyStateLabel.Location = new Point(Math.Max(0, (gridHost.ClientSize.Width - emptyStateLabel.Width) / 2), Math.Max(0, (gridHost.ClientSize.Height - emptyStateLabel.Height) / 2));
            listLayout.Controls.Add(gridHost, 0, 2);
            listCard.Controls.Add(listLayout);
            workspace.Controls.Add(listCard, 0, 0);

            CardPanel editorCard = new CardPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Canvas,
                CardColor = Color.White,
                BorderColor = UiTheme.Border,
                CornerRadius = 14,
                ShadowSize = 8,
                ShowShadow = true,
                Padding = new Padding(12),
                Margin = new Padding(10, 0, 0, 0)
            };
            TableLayoutPanel editorLayout = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, ColumnCount = 1, RowCount = 3 };
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            Panel editorHeading = new Panel { Dock = DockStyle.Fill, BackColor = Navy, Padding = new Padding(10, 4, 10, 4) };
            editorHeading.Controls.Add(new Label { Text = "Copy details", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.White, BackColor = Navy });
            editorLayout.Controls.Add(editorHeading, 0, 0);

            Panel editorBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, AutoScroll = true, Padding = new Padding(4, 8, 4, 4) };
            TableLayoutPanel fields = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1, RowCount = 0, BackColor = Color.White };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            AddEditorField(fields, lblBook, cmbBook, "Book title");
            AddEditorField(fields, lblAccessionNumber, txtAccessionNumber, "Copy number");
            AddEditorField(fields, lblCondition, cmbCondition, "Condition");
            AddEditorField(fields, lblAvailability, cmbAvailability, "Availability");
            AddEditorField(fields, lblAcquisitionDate, dtpAcquisitionDate, "Acquisition date");
            AddEditorField(fields, lblShelfLocation, txtShelfLocation, "Shelf location");
            AddEditorField(fields, lblNotes, txtNotes, "Notes");
            editorBody.Controls.Add(fields);
            editorLayout.Controls.Add(editorBody, 0, 1);

            FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, BackColor = Color.White, Padding = new Padding(0, 6, 0, 2) };
            actions.Controls.Add(btnUpdate);
            actions.Controls.Add(btnAdd);
            actions.Controls.Add(btnDeactivate);
            actions.Controls.Add(btnClear);
            editorLayout.Controls.Add(actions, 0, 2);
            editorCard.Controls.Add(editorLayout);
            workspace.Controls.Add(editorCard, 1, 0);

            page.Controls.Add(workspace, 0, 2);
            Controls.Add(page);
            ResumeLayout(true);
            ResizeSummaryCards(summary);
        }

        private static StatCard CreateSummaryCard(string caption, string value, Color accent, string icon)
        {
            return new StatCard { Caption = caption, Value = value, IconName = icon, AccentColor = accent, Height = 86, Width = 190, Margin = new Padding(0, 0, 10, 0), BackColor = Canvas };
        }

        private static void ResizeSummaryCards(FlowLayoutPanel summary)
        {
            if (summary == null || summary.Controls.Count == 0) return;
            int width = Math.Max(130, (summary.ClientSize.Width - 50) / summary.Controls.Count);
            foreach (Control control in summary.Controls) control.Width = width;
        }

        private static void AddEditorField(TableLayoutPanel fields, Label label, Control input, string text)
        {
            int row = fields.RowCount;
            fields.RowCount += 2;
            label.Text = text;
            label.AutoSize = false;
            label.Dock = DockStyle.Fill;
            label.Height = 24;
            label.TextAlign = ContentAlignment.BottomLeft;
            label.ForeColor = Navy;
            label.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label.Margin = new Padding(0, 0, 0, 2);
            input.Dock = DockStyle.Fill;
            input.Height = input is TextBox && ((TextBox)input).Multiline ? 68 : 30;
            input.Margin = new Padding(0, 0, 0, 6);
            fields.Controls.Add(label, 0, row);
            fields.Controls.Add(input, 0, row + 1);
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, input.Height + 6));
        }

        private void ConfigureCopyGrid()
        {
            dgvCopies.AutoGenerateColumns = false;
            dgvCopies.ReadOnly = true;
            dgvCopies.AllowUserToAddRows = false;
            dgvCopies.AllowUserToDeleteRows = false;
            dgvCopies.AllowUserToResizeRows = false;
            dgvCopies.RowHeadersVisible = false;
            dgvCopies.MultiSelect = false;
            dgvCopies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCopies.BackgroundColor = Color.White;
            dgvCopies.BorderStyle = BorderStyle.None;
            dgvCopies.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCopies.GridColor = Color.FromArgb(231, 235, 241);
            dgvCopies.EnableHeadersVisualStyles = false;
            dgvCopies.ColumnHeadersHeight = 36;
            dgvCopies.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            dgvCopies.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCopies.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvCopies.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCopies.DefaultCellStyle.ForeColor = UiTheme.PrimaryText;
            dgvCopies.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 231, 198);
            dgvCopies.DefaultCellStyle.SelectionForeColor = UiTheme.PrimaryText;
            dgvCopies.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
            dgvCopies.RowTemplate.Height = 36;
            dgvCopies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCopies.CellFormatting -= dgvCopies_CellFormatting;
            dgvCopies.CellFormatting += dgvCopies_CellFormatting;
        }

        private void dgvCopies_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            string column = dgvCopies.Columns[e.ColumnIndex].Name;
            string value = Convert.ToString(e.Value);
            if (column == "colAvailability")
            {
                e.CellStyle.ForeColor = string.Equals(value, "Available", StringComparison.OrdinalIgnoreCase) ? UiTheme.Success : UiTheme.Danger;
                e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
            else if (column == "colCondition")
            {
                e.CellStyle.ForeColor = string.Equals(value, "Good", StringComparison.OrdinalIgnoreCase) ? UiTheme.Success : UiTheme.Warning;
                e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
        }

        private static void StyleButton(Button button, Color backColor, Color foreColor)
        {
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = UiTheme.Border;
            button.FlatAppearance.BorderSize = 1;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        private void BookCopiesForm_Load(object sender, EventArgs e)
        {
            cmbCondition.Items.Clear();
            cmbCondition.Items.AddRange(new object[] { "Good", "Fair", "Damaged", "Lost" });
            cmbAvailability.Items.Clear();
            cmbAvailability.Items.AddRange(new object[] { "Available", "Borrowed", "Lost", "Maintenance", "Retired" });
            cmbCondition.SelectedItem = "Good";
            cmbAvailability.SelectedItem = "Available";
            dtpAcquisitionDate.Checked = false;

            try
            {
                bookTitles = bookCopyService.GetBookTitles();
                cmbBook.DataSource = bookTitles;
                cmbBook.DisplayMember = "Title";
                cmbBook.ValueMember = "BookId";
                cmbBook.SelectedIndex = bookTitles.Count == 0 ? -1 : 0;
                LoadCopiesForSelectedBook();
            }
            catch (Exception exception)
            {
                DisplayError("Load Book Copies", exception);
            }
        }

        private void cmbBook_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
                LoadCopiesForSelectedBook();
        }

        private void LoadCopiesForSelectedBook()
        {
            int? bookId = GetSelectedBookId();
            if (!bookId.HasValue)
            {
                displayedCopies = new List<BookCopy>();
                RefreshGrid();
                UpdateSummaryCards(new BookCopySummary());
                return;
            }

            try
            {
                displayedCopies = bookCopyService.GetByBookId(bookId.Value);
                RefreshGrid();
                UpdateSummaryCards(bookCopyService.GetSummary(bookId.Value));
            }
            catch (Exception exception)
            {
                DisplayError("Load Book Copies", exception);
            }
        }

        private void RefreshGrid()
        {
            dgvCopies.DataSource = null;
            dgvCopies.DataSource = displayedCopies;
            if (emptyStateLabel != null)
                emptyStateLabel.Visible = displayedCopies.Count == 0;
        }

        private void UpdateSummaryCards(BookCopySummary summary)
        {
            if (summary == null) summary = new BookCopySummary();
            if (totalCopiesCard == null) return;
            totalCopiesCard.Value = summary.TotalCopies.ToString("N0");
            availableCopiesCard.Value = summary.AvailableCopies.ToString("N0");
            borrowedCopiesCard.Value = summary.BorrowedCopies.ToString("N0");
            damagedCopiesCard.Value = summary.DamagedCopies.ToString("N0");
            lostCopiesCard.Value = summary.LostCopies.ToString("N0");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    LoadCopiesForSelectedBook();
                    return;
                }

                displayedCopies = bookCopyService.Search(txtSearch.Text.Trim());
                RefreshGrid();
                if (displayedCopies.Count == 0)
                    MessageBox.Show("No physical copies matched the search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                DisplayError("Search Book Copies", exception);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int? bookId = GetSelectedBookId();
            if (!bookId.HasValue)
            {
                MessageBox.Show("Please select a book title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bookCopyService.AddCopies(bookId.Value, 1);
                MessageBox.Show("A physical copy was generated successfully.", "Book Copies", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCopiesForSelectedBook();
            }
            catch (Exception exception)
            {
                DisplayError("Save Book Copy", exception);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            BookCopy selected = GetSelectedCopy();
            if (selected == null)
            {
                MessageBox.Show("Please select a physical copy to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            BookCopy bookCopy = ReadForm();
            if (bookCopy == null)
                return;

            bookCopy.BookCopyId = selected.BookCopyId;
            try
            {
                bookCopyService.Update(bookCopy, CurrentUserId);
                MessageBox.Show("Book copy updated successfully.", "Book Copies", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCopiesForSelectedBook();
            }
            catch (Exception exception)
            {
                DisplayError("Update Book Copy", exception);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            BookCopy selected = GetSelectedCopy();
            if (selected == null)
            {
                MessageBox.Show("Please select a physical copy to retire.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Retire the selected physical copy?", "Confirm Retire", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                bookCopyService.Deactivate(selected.BookCopyId);
                MessageBox.Show("Book copy retired successfully.", "Book Copies", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCopiesForSelectedBook();
            }
            catch (Exception exception)
            {
                DisplayError("Retire Book Copy", exception);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvCopies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= displayedCopies.Count)
                return;

            BookCopy bookCopy = displayedCopies[e.RowIndex];
            SelectBook(bookCopy.BookId);
            txtAccessionNumber.Text = bookCopy.AccessionNumber;
            cmbCondition.SelectedItem = bookCopy.ConditionCode;
            cmbAvailability.SelectedItem = bookCopy.AvailabilityStatus;
            dtpAcquisitionDate.Value = bookCopy.AcquisitionDate ?? DateTime.Today;
            dtpAcquisitionDate.Checked = bookCopy.AcquisitionDate.HasValue;
            txtShelfLocation.Text = bookCopy.ShelfLocation;
            txtNotes.Text = bookCopy.Notes;
        }

        private BookCopy ReadForm()
        {
            int? bookId = GetSelectedBookId();
            if (!bookId.HasValue)
            {
                MessageBox.Show("Please select a book title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (cmbCondition.SelectedIndex < 0 || cmbAvailability.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a condition and availability status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new BookCopy
            {
                BookId = bookId.Value,
                AccessionNumber = txtAccessionNumber.Text.Trim(),
                ConditionCode = cmbCondition.SelectedItem.ToString(),
                AvailabilityStatus = cmbAvailability.SelectedItem.ToString(),
                AcquisitionDate = dtpAcquisitionDate.Checked ? dtpAcquisitionDate.Value.Date : (DateTime?)null,
                ShelfLocation = txtShelfLocation.Text.Trim(),
                Notes = txtNotes.Text.Trim()
            };
        }

        private BookCopy GetSelectedCopy()
        {
            if (dgvCopies.SelectedRows.Count == 0)
                return null;

            return dgvCopies.SelectedRows[0].DataBoundItem as BookCopy;
        }

        private int? GetSelectedBookId()
        {
            if (cmbBook.SelectedIndex < 0 || cmbBook.SelectedValue == null)
                return null;

            int bookId;
            return int.TryParse(Convert.ToString(cmbBook.SelectedValue), out bookId) && bookId > 0
                ? (int?)bookId
                : null;
        }

        private void SelectBook(int bookId)
        {
            for (int index = 0; index < cmbBook.Items.Count; index++)
            {
                Book book = cmbBook.Items[index] as Book;
                if (book != null && book.BookId == bookId)
                {
                    cmbBook.SelectedIndex = index;
                    return;
                }
            }
        }

        private void ClearFields()
        {
            txtAccessionNumber.Clear();
            cmbCondition.SelectedItem = "Good";
            cmbAvailability.SelectedItem = "Available";
            dtpAcquisitionDate.Value = DateTime.Today;
            dtpAcquisitionDate.Checked = false;
            txtShelfLocation.Clear();
            txtNotes.Clear();
            dgvCopies.ClearSelection();
            txtAccessionNumber.Focus();
        }

        private void DisplayError(string operation, Exception exception)
        {
            MessageBox.Show(operation + " failed.\n\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
