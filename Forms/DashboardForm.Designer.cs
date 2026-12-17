namespace LibraryManagementSystem
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlMain = new System.Windows.Forms.Panel();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblWelcomeMessage = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.statTotalBooks = new LibraryManagementSystem.StatCard();
            this.statAvailableBooks = new LibraryManagementSystem.StatCard();
            this.statBorrowedBooks = new LibraryManagementSystem.StatCard();
            this.statOverdueBooks = new LibraryManagementSystem.StatCard();
            this.statTotalMembers = new LibraryManagementSystem.StatCard();
            this.statUnpaidFines = new LibraryManagementSystem.StatCard();
            this.pnlActions = new LibraryManagementSystem.CardPanel();
            this.tlpActions = new System.Windows.Forms.TableLayoutPanel();
            this.btnQuickAddBook = new LibraryManagementSystem.ThemedButton();
            this.btnQuickViewBooks = new LibraryManagementSystem.ThemedButton();
            this.btnQuickBorrow = new LibraryManagementSystem.ThemedButton();
            this.btnQuickReturn = new LibraryManagementSystem.ThemedButton();
            this.lblActionsTitle = new System.Windows.Forms.Label();
            this.tlpMiddle = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChart = new LibraryManagementSystem.CardPanel();
            this.lblChartLegend = new System.Windows.Forms.Label();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlPopular = new LibraryManagementSystem.CardPanel();
            this.dgvPopular = new LibraryManagementSystem.ThemedGrid();
            this.colPopTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPopCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPopularEmpty = new System.Windows.Forms.Label();
            this.lblPopularTitle = new System.Windows.Forms.Label();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRecent = new LibraryManagementSystem.CardPanel();
            this.dgvRecent = new LibraryManagementSystem.ThemedGrid();
            this.colRecDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecMember = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecBook = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRecentEmpty = new System.Windows.Forms.Label();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.pnlOverdue = new LibraryManagementSystem.CardPanel();
            this.dgvOverdue = new LibraryManagementSystem.ThemedGrid();
            this.colOvMember = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvBook = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvDue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOvDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblOverdueEmpty = new System.Windows.Forms.Label();
            this.lblOverdueTitle = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.tlpActions.SuspendLayout();
            this.tlpMiddle.SuspendLayout();
            this.pnlChart.SuspendLayout();
            this.pnlPopular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPopular)).BeginInit();
            this.tlpBottom.SuspendLayout();
            this.pnlRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.pnlOverdue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdue)).BeginInit();
            this.SuspendLayout();
            // 
            // dataTip
            // 
            this.dataTip.AutoPopDelay = 8000;
            this.dataTip.InitialDelay = 400;
            this.dataTip.ReshowDelay = 100;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.AutoScrollMinSize = new System.Drawing.Size(980, 1080);
            this.pnlMain.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.pnlMain.Controls.Add(this.tlpRoot);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlMain.Size = new System.Drawing.Size(1220, 768);
            this.pnlMain.TabIndex = 0;
            // 
            // tlpRoot
            // 
            this.tlpRoot.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpStats, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlActions, 0, 2);
            this.tlpRoot.Controls.Add(this.tlpMiddle, 0, 3);
            this.tlpRoot.Controls.Add(this.tlpBottom, 0, 4);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(20, 16);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 5;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 208F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpRoot.Size = new System.Drawing.Size(1180, 736);
            this.tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.pnlHeader.Controls.Add(this.lblWelcomeMessage);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(3, 3);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1174, 78);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblWelcomeMessage
            // 
            this.lblWelcomeMessage.AutoSize = true;
            this.lblWelcomeMessage.Font = LibraryManagementSystem.AppTheme.FontSmall;
            this.lblWelcomeMessage.ForeColor = LibraryManagementSystem.AppTheme.GoldDark;
            this.lblWelcomeMessage.Location = new System.Drawing.Point(6, 62);
            this.lblWelcomeMessage.Name = "lblWelcomeMessage";
            this.lblWelcomeMessage.Size = new System.Drawing.Size(66, 20);
            this.lblWelcomeMessage.TabIndex = 2;
            this.lblWelcomeMessage.Text = "Welcome";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = LibraryManagementSystem.AppTheme.FontBody;
            this.lblSubtitle.ForeColor = LibraryManagementSystem.AppTheme.TextMuted;
            this.lblSubtitle.Location = new System.Drawing.Point(6, 42);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(198, 23);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Library overview and activity";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = LibraryManagementSystem.AppTheme.FontTitle;
            this.lblTitle.ForeColor = LibraryManagementSystem.AppTheme.Navy;
            this.lblTitle.Location = new System.Drawing.Point(2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            // 
            // tlpStats
            // 
            this.tlpStats.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.tlpStats.ColumnCount = 3;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpStats.Controls.Add(this.statTotalBooks, 0, 0);
            this.tlpStats.Controls.Add(this.statAvailableBooks, 1, 0);
            this.tlpStats.Controls.Add(this.statBorrowedBooks, 2, 0);
            this.tlpStats.Controls.Add(this.statOverdueBooks, 0, 1);
            this.tlpStats.Controls.Add(this.statTotalMembers, 1, 1);
            this.tlpStats.Controls.Add(this.statUnpaidFines, 2, 1);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStats.Location = new System.Drawing.Point(3, 87);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 2;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStats.Size = new System.Drawing.Size(1174, 202);
            this.tlpStats.TabIndex = 1;
            // 
            // statTotalBooks
            // 
            this.statTotalBooks.AccentColor = LibraryManagementSystem.AppTheme.Gold;
            this.statTotalBooks.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.statTotalBooks.Caption = "Total Books";
            this.statTotalBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statTotalBooks.IconName = "books";
            this.statTotalBooks.Margin = new System.Windows.Forms.Padding(4);
            this.statTotalBooks.Name = "statTotalBooks";
            this.statTotalBooks.TabIndex = 0;
            // 
            // statAvailableBooks
            // 
            this.statAvailableBooks.AccentColor = LibraryManagementSystem.AppTheme.Success;
            this.statAvailableBooks.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.statAvailableBooks.Caption = "Available Books";
            this.statAvailableBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statAvailableBooks.IconName = "books";
            this.statAvailableBooks.Margin = new System.Windows.Forms.Padding(4);
            this.statAvailableBooks.Name = "statAvailableBooks";
            this.statAvailableBooks.TabIndex = 1;
            // 
            // statBorrowedBooks
            // 
            this.statBorrowedBooks.AccentColor = LibraryManagementSystem.AppTheme.NavyLight;
            this.statBorrowedBooks.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.statBorrowedBooks.Caption = "Borrowed Books";
            this.statBorrowedBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statBorrowedBooks.IconName = "borrow";
            this.statBorrowedBooks.Margin = new System.Windows.Forms.Padding(4);
            this.statBorrowedBooks.Name = "statBorrowedBooks";
            this.statBorrowedBooks.TabIndex = 2;
            // 
            // statOverdueBooks
            // 
            this.statOverdueBooks.AccentColor = LibraryManagementSystem.AppTheme.Danger;
            this.statOverdueBooks.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.statOverdueBooks.Caption = "Overdue Books";
            this.statOverdueBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statOverdueBooks.IconName = "return";
            this.statOverdueBooks.Margin = new System.Windows.Forms.Padding(4);
            this.statOverdueBooks.Name = "statOverdueBooks";
            this.statOverdueBooks.TabIndex = 3;
            // 
            // statTotalMembers
            // 
            this.statTotalMembers.AccentColor = LibraryManagementSystem.AppTheme.Gold;
            this.statTotalMembers.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.statTotalMembers.Caption = "Total Members";
            this.statTotalMembers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statTotalMembers.IconName = "members";
            this.statTotalMembers.Margin = new System.Windows.Forms.Padding(4);
            this.statTotalMembers.Name = "statTotalMembers";
            this.statTotalMembers.TabIndex = 4;
            // 
            // statUnpaidFines
            // 
            this.statUnpaidFines.AccentColor = LibraryManagementSystem.AppTheme.GoldDark;
            this.statUnpaidFines.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.statUnpaidFines.Caption = "Unpaid Fines";
            this.statUnpaidFines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statUnpaidFines.IconName = "reports";
            this.statUnpaidFines.Margin = new System.Windows.Forms.Padding(4);
            this.statUnpaidFines.Name = "statUnpaidFines";
            this.statUnpaidFines.TabIndex = 5;
            // 
            // pnlActions
            // 
            this.pnlActions.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.pnlActions.CardColor = System.Drawing.Color.White;
            this.pnlActions.Controls.Add(this.tlpActions);
            this.pnlActions.Controls.Add(this.lblActionsTitle);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActions.Margin = new System.Windows.Forms.Padding(4);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlActions.TabIndex = 2;
            // 
            // tlpActions
            // 
            this.tlpActions.BackColor = System.Drawing.Color.White;
            this.tlpActions.ColumnCount = 4;
            this.tlpActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpActions.Controls.Add(this.btnQuickAddBook, 0, 0);
            this.tlpActions.Controls.Add(this.btnQuickViewBooks, 1, 0);
            this.tlpActions.Controls.Add(this.btnQuickBorrow, 2, 0);
            this.tlpActions.Controls.Add(this.btnQuickReturn, 3, 0);
            this.tlpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpActions.Name = "tlpActions";
            this.tlpActions.RowCount = 1;
            this.tlpActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpActions.TabIndex = 1;
            // 
            // btnQuickAddBook
            // 
            this.btnQuickAddBook.AccessibleName = "Quick add book";
            this.btnQuickAddBook.ButtonStyle = LibraryManagementSystem.ThemedButtonStyle.Primary;
            this.btnQuickAddBook.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuickAddBook.IconName = "add";
            this.btnQuickAddBook.Margin = new System.Windows.Forms.Padding(0, 6, 8, 2);
            this.btnQuickAddBook.Name = "btnQuickAddBook";
            this.btnQuickAddBook.TabIndex = 0;
            this.btnQuickAddBook.Text = "Quick Add Book";
            this.dataTip.SetToolTip(this.btnQuickAddBook, "Open the Add Books editor");
            this.btnQuickAddBook.Click += new System.EventHandler(this.btnQuickAddBook_Click);
            // 
            // btnQuickViewBooks
            // 
            this.btnQuickViewBooks.AccessibleName = "View books";
            this.btnQuickViewBooks.ButtonStyle = LibraryManagementSystem.ThemedButtonStyle.Secondary;
            this.btnQuickViewBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuickViewBooks.IconName = "books";
            this.btnQuickViewBooks.Margin = new System.Windows.Forms.Padding(4, 6, 4, 2);
            this.btnQuickViewBooks.Name = "btnQuickViewBooks";
            this.btnQuickViewBooks.TabIndex = 1;
            this.btnQuickViewBooks.Text = "View Books";
            this.dataTip.SetToolTip(this.btnQuickViewBooks, "Browse and search the book list");
            this.btnQuickViewBooks.Click += new System.EventHandler(this.btnQuickViewBooks_Click);
            // 
            // btnQuickBorrow
            // 
            this.btnQuickBorrow.AccessibleName = "Borrow book";
            this.btnQuickBorrow.ButtonStyle = LibraryManagementSystem.ThemedButtonStyle.Secondary;
            this.btnQuickBorrow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuickBorrow.IconName = "borrow";
            this.btnQuickBorrow.Margin = new System.Windows.Forms.Padding(4, 6, 4, 2);
            this.btnQuickBorrow.Name = "btnQuickBorrow";
            this.btnQuickBorrow.TabIndex = 2;
            this.btnQuickBorrow.Text = "Borrow Book";
            this.dataTip.SetToolTip(this.btnQuickBorrow, "Issue a book to a member");
            this.btnQuickBorrow.Click += new System.EventHandler(this.btnQuickBorrow_Click);
            // 
            // btnQuickReturn
            // 
            this.btnQuickReturn.AccessibleName = "Return book";
            this.btnQuickReturn.ButtonStyle = LibraryManagementSystem.ThemedButtonStyle.Secondary;
            this.btnQuickReturn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuickReturn.IconName = "return";
            this.btnQuickReturn.Margin = new System.Windows.Forms.Padding(8, 6, 0, 2);
            this.btnQuickReturn.Name = "btnQuickReturn";
            this.btnQuickReturn.TabIndex = 3;
            this.btnQuickReturn.Text = "Return Book";
            this.dataTip.SetToolTip(this.btnQuickReturn, "Process a book return");
            this.btnQuickReturn.Click += new System.EventHandler(this.btnQuickReturn_Click);
            // 
            // lblActionsTitle
            // 
            this.lblActionsTitle.BackColor = System.Drawing.Color.White;
            this.lblActionsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActionsTitle.Font = LibraryManagementSystem.AppTheme.FontHeading;
            this.lblActionsTitle.ForeColor = LibraryManagementSystem.AppTheme.Navy;
            this.lblActionsTitle.Name = "lblActionsTitle";
            this.lblActionsTitle.Size = new System.Drawing.Size(200, 30);
            this.lblActionsTitle.TabIndex = 0;
            this.lblActionsTitle.Text = "Quick Actions";
            this.lblActionsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpMiddle
            // 
            this.tlpMiddle.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.tlpMiddle.ColumnCount = 2;
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpMiddle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpMiddle.Controls.Add(this.pnlChart, 0, 0);
            this.tlpMiddle.Controls.Add(this.pnlPopular, 1, 0);
            this.tlpMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMiddle.Name = "tlpMiddle";
            this.tlpMiddle.RowCount = 1;
            this.tlpMiddle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMiddle.TabIndex = 3;
            // 
            // pnlChart
            // 
            this.pnlChart.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.pnlChart.CardColor = System.Drawing.Color.White;
            this.pnlChart.Controls.Add(this.lblChartLegend);
            this.pnlChart.Controls.Add(this.lblChartTitle);
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Margin = new System.Windows.Forms.Padding(4);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlChart.TabIndex = 0;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            // 
            // lblChartLegend
            // 
            this.lblChartLegend.BackColor = System.Drawing.Color.White;
            this.lblChartLegend.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblChartLegend.Font = LibraryManagementSystem.AppTheme.FontSmall;
            this.lblChartLegend.ForeColor = LibraryManagementSystem.AppTheme.TextMuted;
            this.lblChartLegend.Name = "lblChartLegend";
            this.lblChartLegend.Size = new System.Drawing.Size(200, 26);
            this.lblChartLegend.TabIndex = 1;
            this.lblChartLegend.Text = "Gold bars: borrowings per day   |   Returns: not implemented";
            this.lblChartLegend.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.BackColor = System.Drawing.Color.White;
            this.lblChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartTitle.Font = LibraryManagementSystem.AppTheme.FontHeading;
            this.lblChartTitle.ForeColor = LibraryManagementSystem.AppTheme.Navy;
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(200, 30);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "Borrowing Activity - Last 7 Days";
            this.lblChartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPopular
            // 
            this.pnlPopular.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.pnlPopular.CardColor = System.Drawing.Color.White;
            this.pnlPopular.Controls.Add(this.dgvPopular);
            this.pnlPopular.Controls.Add(this.lblPopularEmpty);
            this.pnlPopular.Controls.Add(this.lblPopularTitle);
            this.pnlPopular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPopular.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPopular.Name = "pnlPopular";
            this.pnlPopular.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlPopular.TabIndex = 1;
            // 
            // dgvPopular
            // 
            this.dgvPopular.AccessibleName = "Most borrowed books";
            this.dgvPopular.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPopTitle,
            this.colPopCount});
            this.dgvPopular.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPopular.Name = "dgvPopular";
            this.dgvPopular.TabIndex = 2;
            // 
            // colPopTitle
            // 
            this.colPopTitle.FillWeight = 75F;
            this.colPopTitle.HeaderText = "Book";
            this.colPopTitle.Name = "colPopTitle";
            // 
            // colPopCount
            // 
            this.colPopCount.FillWeight = 25F;
            this.colPopCount.HeaderText = "Borrows";
            this.colPopCount.Name = "colPopCount";
            // 
            // lblPopularEmpty
            // 
            this.lblPopularEmpty.BackColor = System.Drawing.Color.White;
            this.lblPopularEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPopularEmpty.Font = LibraryManagementSystem.AppTheme.FontBody;
            this.lblPopularEmpty.ForeColor = LibraryManagementSystem.AppTheme.TextMuted;
            this.lblPopularEmpty.Name = "lblPopularEmpty";
            this.lblPopularEmpty.TabIndex = 1;
            this.lblPopularEmpty.Text = "No borrowing records yet.";
            this.lblPopularEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPopularEmpty.Visible = false;
            // 
            // lblPopularTitle
            // 
            this.lblPopularTitle.BackColor = System.Drawing.Color.White;
            this.lblPopularTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPopularTitle.Font = LibraryManagementSystem.AppTheme.FontHeading;
            this.lblPopularTitle.ForeColor = LibraryManagementSystem.AppTheme.Navy;
            this.lblPopularTitle.Name = "lblPopularTitle";
            this.lblPopularTitle.Size = new System.Drawing.Size(200, 30);
            this.lblPopularTitle.TabIndex = 0;
            this.lblPopularTitle.Text = "Most Borrowed Books";
            this.lblPopularTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpBottom
            // 
            this.tlpBottom.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.Controls.Add(this.pnlRecent, 0, 0);
            this.tlpBottom.Controls.Add(this.pnlOverdue, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.TabIndex = 4;
            // 
            // pnlRecent
            // 
            this.pnlRecent.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.pnlRecent.CardColor = System.Drawing.Color.White;
            this.pnlRecent.Controls.Add(this.dgvRecent);
            this.pnlRecent.Controls.Add(this.lblRecentEmpty);
            this.pnlRecent.Controls.Add(this.lblRecentTitle);
            this.pnlRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecent.Margin = new System.Windows.Forms.Padding(4);
            this.pnlRecent.Name = "pnlRecent";
            this.pnlRecent.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlRecent.TabIndex = 0;
            // 
            // dgvRecent
            // 
            this.dgvRecent.AccessibleName = "Recent transactions";
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRecDate,
            this.colRecMember,
            this.colRecBook,
            this.colRecStatus});
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.TabIndex = 2;
            // 
            // colRecDate
            // 
            this.colRecDate.FillWeight = 22F;
            this.colRecDate.HeaderText = "Date";
            this.colRecDate.Name = "colRecDate";
            // 
            // colRecMember
            // 
            this.colRecMember.FillWeight = 28F;
            this.colRecMember.HeaderText = "Member";
            this.colRecMember.Name = "colRecMember";
            // 
            // colRecBook
            // 
            this.colRecBook.FillWeight = 34F;
            this.colRecBook.HeaderText = "Book";
            this.colRecBook.Name = "colRecBook";
            // 
            // colRecStatus
            // 
            this.colRecStatus.FillWeight = 16F;
            this.colRecStatus.HeaderText = "Status";
            this.colRecStatus.Name = "colRecStatus";
            // 
            // lblRecentEmpty
            // 
            this.lblRecentEmpty.BackColor = System.Drawing.Color.White;
            this.lblRecentEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRecentEmpty.Font = LibraryManagementSystem.AppTheme.FontBody;
            this.lblRecentEmpty.ForeColor = LibraryManagementSystem.AppTheme.TextMuted;
            this.lblRecentEmpty.Name = "lblRecentEmpty";
            this.lblRecentEmpty.TabIndex = 1;
            this.lblRecentEmpty.Text = "No transactions yet.";
            this.lblRecentEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRecentEmpty.Visible = false;
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.BackColor = System.Drawing.Color.White;
            this.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentTitle.Font = LibraryManagementSystem.AppTheme.FontHeading;
            this.lblRecentTitle.ForeColor = LibraryManagementSystem.AppTheme.Navy;
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(200, 30);
            this.lblRecentTitle.TabIndex = 0;
            this.lblRecentTitle.Text = "Recent Transactions";
            this.lblRecentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlOverdue
            // 
            this.pnlOverdue.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.pnlOverdue.CardColor = System.Drawing.Color.White;
            this.pnlOverdue.Controls.Add(this.dgvOverdue);
            this.pnlOverdue.Controls.Add(this.lblOverdueEmpty);
            this.pnlOverdue.Controls.Add(this.lblOverdueTitle);
            this.pnlOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOverdue.Margin = new System.Windows.Forms.Padding(4);
            this.pnlOverdue.Name = "pnlOverdue";
            this.pnlOverdue.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlOverdue.TabIndex = 1;
            // 
            // dgvOverdue
            // 
            this.dgvOverdue.AccessibleName = "Overdue members";
            this.dgvOverdue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOvMember,
            this.colOvBook,
            this.colOvDue,
            this.colOvDays});
            this.dgvOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOverdue.Name = "dgvOverdue";
            this.dgvOverdue.TabIndex = 2;
            // 
            // colOvMember
            // 
            this.colOvMember.FillWeight = 30F;
            this.colOvMember.HeaderText = "Member";
            this.colOvMember.Name = "colOvMember";
            // 
            // colOvBook
            // 
            this.colOvBook.FillWeight = 34F;
            this.colOvBook.HeaderText = "Book";
            this.colOvBook.Name = "colOvBook";
            // 
            // colOvDue
            // 
            this.colOvDue.FillWeight = 20F;
            this.colOvDue.HeaderText = "Due Date";
            this.colOvDue.Name = "colOvDue";
            // 
            // colOvDays
            // 
            this.colOvDays.FillWeight = 16F;
            this.colOvDays.HeaderText = "Days Late";
            this.colOvDays.Name = "colOvDays";
            // 
            // lblOverdueEmpty
            // 
            this.lblOverdueEmpty.BackColor = System.Drawing.Color.White;
            this.lblOverdueEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOverdueEmpty.Font = LibraryManagementSystem.AppTheme.FontBody;
            this.lblOverdueEmpty.ForeColor = LibraryManagementSystem.AppTheme.TextMuted;
            this.lblOverdueEmpty.Name = "lblOverdueEmpty";
            this.lblOverdueEmpty.TabIndex = 1;
            this.lblOverdueEmpty.Text = "No overdue loans.";
            this.lblOverdueEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblOverdueEmpty.Visible = false;
            // 
            // lblOverdueTitle
            // 
            this.lblOverdueTitle.BackColor = System.Drawing.Color.White;
            this.lblOverdueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOverdueTitle.Font = LibraryManagementSystem.AppTheme.FontHeading;
            this.lblOverdueTitle.ForeColor = LibraryManagementSystem.AppTheme.Navy;
            this.lblOverdueTitle.Name = "lblOverdueTitle";
            this.lblOverdueTitle.Size = new System.Drawing.Size(200, 30);
            this.lblOverdueTitle.TabIndex = 0;
            this.lblOverdueTitle.Text = "Overdue Members";
            this.lblOverdueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = LibraryManagementSystem.AppTheme.Cream;
            this.ClientSize = new System.Drawing.Size(1220, 768);
            this.Controls.Add(this.pnlMain);
            this.Font = LibraryManagementSystem.AppTheme.FontBody;
            this.MinimumSize = new System.Drawing.Size(640, 480);
            this.Name = "DashboardForm";
            this.Text = "Bonga LMS";
            this.pnlMain.ResumeLayout(false);
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlpStats.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.tlpActions.ResumeLayout(false);
            this.tlpMiddle.ResumeLayout(false);
            this.pnlChart.ResumeLayout(false);
            this.pnlPopular.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPopular)).EndInit();
            this.tlpBottom.ResumeLayout(false);
            this.pnlRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.pnlOverdue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverdue)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolTip dataTip;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblWelcomeMessage;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private LibraryManagementSystem.StatCard statTotalBooks;
        private LibraryManagementSystem.StatCard statAvailableBooks;
        private LibraryManagementSystem.StatCard statBorrowedBooks;
        private LibraryManagementSystem.StatCard statOverdueBooks;
        private LibraryManagementSystem.StatCard statTotalMembers;
        private LibraryManagementSystem.StatCard statUnpaidFines;
        private LibraryManagementSystem.CardPanel pnlActions;
        private System.Windows.Forms.Label lblActionsTitle;
        private System.Windows.Forms.TableLayoutPanel tlpActions;
        private LibraryManagementSystem.ThemedButton btnQuickAddBook;
        private LibraryManagementSystem.ThemedButton btnQuickViewBooks;
        private LibraryManagementSystem.ThemedButton btnQuickBorrow;
        private LibraryManagementSystem.ThemedButton btnQuickReturn;
        private System.Windows.Forms.TableLayoutPanel tlpMiddle;
        private LibraryManagementSystem.CardPanel pnlChart;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartLegend;
        private LibraryManagementSystem.CardPanel pnlPopular;
        private System.Windows.Forms.Label lblPopularTitle;
        private System.Windows.Forms.Label lblPopularEmpty;
        private LibraryManagementSystem.ThemedGrid dgvPopular;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPopTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPopCount;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private LibraryManagementSystem.CardPanel pnlRecent;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.Label lblRecentEmpty;
        private LibraryManagementSystem.ThemedGrid dgvRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecMember;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecBook;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecStatus;
        private LibraryManagementSystem.CardPanel pnlOverdue;
        private System.Windows.Forms.Label lblOverdueTitle;
        private System.Windows.Forms.Label lblOverdueEmpty;
        private LibraryManagementSystem.ThemedGrid dgvOverdue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvMember;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvBook;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvDue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOvDays;
    }
}
