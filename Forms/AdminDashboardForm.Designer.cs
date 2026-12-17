namespace LibraryManagementSystem
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar, pnlMain, pnlHeader, pnlStats, pnlQuickNav, pnlRecent, pnlPopular;
        private System.Windows.Forms.Label lblSidebarTitle, lblTitle, lblSubtitle, lblWelcome, lblQuickNavTitle, lblRecentTitle, lblRecentBody, lblPopularTitle, lblPopularBody;
        private System.Windows.Forms.Panel pnlBooksStat, pnlMembersStat, pnlBorrowedStat, pnlOverdueStat;
        private System.Windows.Forms.Label lblBooksValue, lblBooksTitle, lblMembersValue, lblMembersTitle, lblBorrowedValue, lblBorrowedTitle, lblOverdueValue, lblOverdueTitle;
        private System.Windows.Forms.Panel pnlUsersShortcut, pnlReportsShortcut, pnlSettingsShortcut, pnlActivityShortcut, pnlBooksShortcut;
        private System.Windows.Forms.Label lblUsersShortcutDescription, lblReportsShortcutDescription, lblSettingsShortcutDescription, lblActivityShortcutDescription, lblBooksShortcutDescription;
        private System.Windows.Forms.Button btnDashboard, btnUsers, btnReports, btnSettings, btnActivity, btnBooks, btnLogout;
        private System.Windows.Forms.Button btnUsersShortcut, btnReportsShortcut, btnSettingsShortcut, btnActivityShortcut, btnBooksShortcut;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlSidebar = new System.Windows.Forms.Panel();
            pnlMain = new System.Windows.Forms.Panel();
            pnlHeader = new System.Windows.Forms.Panel();
            pnlStats = new System.Windows.Forms.Panel();
            pnlQuickNav = new System.Windows.Forms.Panel();
            pnlRecent = new System.Windows.Forms.Panel();
            pnlPopular = new System.Windows.Forms.Panel();
            lblSidebarTitle = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblWelcome = new System.Windows.Forms.Label();
            lblQuickNavTitle = new System.Windows.Forms.Label();
            lblRecentTitle = new System.Windows.Forms.Label();
            lblRecentBody = new System.Windows.Forms.Label();
            lblPopularTitle = new System.Windows.Forms.Label();
            lblPopularBody = new System.Windows.Forms.Label();
            pnlBooksStat = new System.Windows.Forms.Panel();
            pnlMembersStat = new System.Windows.Forms.Panel();
            pnlBorrowedStat = new System.Windows.Forms.Panel();
            pnlOverdueStat = new System.Windows.Forms.Panel();
            lblBooksValue = new System.Windows.Forms.Label();
            lblBooksTitle = new System.Windows.Forms.Label();
            lblMembersValue = new System.Windows.Forms.Label();
            lblMembersTitle = new System.Windows.Forms.Label();
            lblBorrowedValue = new System.Windows.Forms.Label();
            lblBorrowedTitle = new System.Windows.Forms.Label();
            lblOverdueValue = new System.Windows.Forms.Label();
            lblOverdueTitle = new System.Windows.Forms.Label();
            pnlUsersShortcut = new System.Windows.Forms.Panel();
            pnlReportsShortcut = new System.Windows.Forms.Panel();
            pnlSettingsShortcut = new System.Windows.Forms.Panel();
            pnlActivityShortcut = new System.Windows.Forms.Panel();
            pnlBooksShortcut = new System.Windows.Forms.Panel();
            lblUsersShortcutDescription = new System.Windows.Forms.Label();
            lblReportsShortcutDescription = new System.Windows.Forms.Label();
            lblSettingsShortcutDescription = new System.Windows.Forms.Label();
            lblActivityShortcutDescription = new System.Windows.Forms.Label();
            lblBooksShortcutDescription = new System.Windows.Forms.Label();
            btnDashboard = new System.Windows.Forms.Button();
            btnUsers = new System.Windows.Forms.Button();
            btnReports = new System.Windows.Forms.Button();
            btnSettings = new System.Windows.Forms.Button();
            btnActivity = new System.Windows.Forms.Button();
            btnBooks = new System.Windows.Forms.Button();
            btnLogout = new System.Windows.Forms.Button();
            btnUsersShortcut = new System.Windows.Forms.Button();
            btnReportsShortcut = new System.Windows.Forms.Button();
            btnSettingsShortcut = new System.Windows.Forms.Button();
            btnActivityShortcut = new System.Windows.Forms.Button();
            btnBooksShortcut = new System.Windows.Forms.Button();
            SuspendLayout();

            pnlSidebar.BackColor = System.Drawing.Color.FromArgb(23, 43, 77);
            pnlSidebar.Controls.Add(lblSidebarTitle);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnUsers);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(btnActivity);
            pnlSidebar.Controls.Add(btnBooks);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new System.Drawing.Size(250, 720);

            lblSidebarTitle.AutoSize = true;
            lblSidebarTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblSidebarTitle.ForeColor = System.Drawing.Color.FromArgb(224, 194, 119);
            lblSidebarTitle.Location = new System.Drawing.Point(22, 24);
            lblSidebarTitle.Name = "lblSidebarTitle";
            lblSidebarTitle.Text = "BONGA LMS";

            btnDashboard.BackColor = System.Drawing.Color.FromArgb(36, 61, 101); btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnDashboard.FlatAppearance.BorderSize = 0; btnDashboard.ForeColor = System.Drawing.Color.White; btnDashboard.Location = new System.Drawing.Point(18, 72); btnDashboard.Name = "btnDashboard"; btnDashboard.Padding = new System.Windows.Forms.Padding(14, 0, 4, 0); btnDashboard.Size = new System.Drawing.Size(214, 40); btnDashboard.Text = "Dashboard"; btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnDashboard.UseVisualStyleBackColor = false; btnDashboard.Click += btnDashboard_Click;
            btnUsers.BackColor = System.Drawing.Color.FromArgb(23, 43, 77); btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnUsers.FlatAppearance.BorderSize = 0; btnUsers.ForeColor = System.Drawing.Color.White; btnUsers.Location = new System.Drawing.Point(18, 120); btnUsers.Name = "btnUsers"; btnUsers.Padding = new System.Windows.Forms.Padding(14, 0, 4, 0); btnUsers.Size = new System.Drawing.Size(214, 40); btnUsers.Text = "User Management"; btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnUsers.UseVisualStyleBackColor = false; btnUsers.Click += btnUsers_Click;
            btnReports.BackColor = System.Drawing.Color.FromArgb(23, 43, 77); btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnReports.FlatAppearance.BorderSize = 0; btnReports.ForeColor = System.Drawing.Color.White; btnReports.Location = new System.Drawing.Point(18, 168); btnReports.Name = "btnReports"; btnReports.Padding = new System.Windows.Forms.Padding(14, 0, 4, 0); btnReports.Size = new System.Drawing.Size(214, 40); btnReports.Text = "Reports"; btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnReports.UseVisualStyleBackColor = false; btnReports.Click += btnReports_Click;
            btnSettings.BackColor = System.Drawing.Color.FromArgb(23, 43, 77); btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnSettings.FlatAppearance.BorderSize = 0; btnSettings.ForeColor = System.Drawing.Color.White; btnSettings.Location = new System.Drawing.Point(18, 216); btnSettings.Name = "btnSettings"; btnSettings.Padding = new System.Windows.Forms.Padding(14, 0, 4, 0); btnSettings.Size = new System.Drawing.Size(214, 40); btnSettings.Text = "System Settings"; btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnSettings.UseVisualStyleBackColor = false; btnSettings.Click += btnSettings_Click;
            btnActivity.BackColor = System.Drawing.Color.FromArgb(23, 43, 77); btnActivity.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnActivity.FlatAppearance.BorderSize = 0; btnActivity.ForeColor = System.Drawing.Color.White; btnActivity.Location = new System.Drawing.Point(18, 264); btnActivity.Name = "btnActivity"; btnActivity.Padding = new System.Windows.Forms.Padding(14, 0, 4, 0); btnActivity.Size = new System.Drawing.Size(214, 40); btnActivity.Text = "Activity Logs"; btnActivity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnActivity.UseVisualStyleBackColor = false; btnActivity.Click += btnActivity_Click;
            btnBooks.BackColor = System.Drawing.Color.FromArgb(23, 43, 77); btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnBooks.FlatAppearance.BorderSize = 0; btnBooks.ForeColor = System.Drawing.Color.White; btnBooks.Location = new System.Drawing.Point(18, 312); btnBooks.Name = "btnBooks"; btnBooks.Padding = new System.Windows.Forms.Padding(14, 0, 4, 0); btnBooks.Size = new System.Drawing.Size(214, 40); btnBooks.Text = "View Books"; btnBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnBooks.UseVisualStyleBackColor = false; btnBooks.Click += btnBooks_Click;
            btnLogout.BackColor = System.Drawing.Color.FromArgb(23, 43, 77); btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnLogout.FlatAppearance.BorderSize = 0; btnLogout.ForeColor = System.Drawing.Color.White; btnLogout.Location = new System.Drawing.Point(18, 650); btnLogout.Name = "btnLogout"; btnLogout.Padding = new System.Windows.Forms.Padding(14, 0, 4, 0); btnLogout.Size = new System.Drawing.Size(214, 40); btnLogout.Text = "Logout"; btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnLogout.UseVisualStyleBackColor = false; btnLogout.Click += btnLogout_Click;

            pnlMain.AutoScroll = true;
            pnlMain.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            pnlMain.Controls.Add(pnlRecent);
            pnlMain.Controls.Add(pnlPopular);
            pnlMain.Controls.Add(pnlQuickNav);
            pnlMain.Controls.Add(pnlStats);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new System.Windows.Forms.Padding(24);

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(23, 43, 77);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Height = 104;
            pnlHeader.Name = "pnlHeader";

            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(0, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Admin Dashboard";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(204, 218, 238);
            lblSubtitle.Location = new System.Drawing.Point(3, 59);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Library management overview";

            lblWelcome.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblWelcome.ForeColor = System.Drawing.Color.FromArgb(224, 194, 119);
            lblWelcome.Location = new System.Drawing.Point(640, 34);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Text = "Welcome back, Administrator";

            pnlStats.Controls.Add(pnlBooksStat);
            pnlStats.Controls.Add(pnlMembersStat);
            pnlStats.Controls.Add(pnlBorrowedStat);
            pnlStats.Controls.Add(pnlOverdueStat);
            pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            pnlStats.Height = 132;
            pnlStats.Name = "pnlStats";
            pnlStats.Padding = new System.Windows.Forms.Padding(0, 18, 0, 0);

            pnlBooksStat.BackColor = System.Drawing.Color.White; pnlBooksStat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlBooksStat.Location = new System.Drawing.Point(0, 18); pnlBooksStat.Name = "pnlBooksStat"; pnlBooksStat.Size = new System.Drawing.Size(210, 105); pnlBooksStat.Controls.Add(lblBooksValue); pnlBooksStat.Controls.Add(lblBooksTitle);
            lblBooksValue.AutoSize = true; lblBooksValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold); lblBooksValue.ForeColor = System.Drawing.Color.FromArgb(197, 160, 74); lblBooksValue.Location = new System.Drawing.Point(18, 10); lblBooksValue.Name = "lblBooksValue"; lblBooksValue.Text = "N/A";
            lblBooksTitle.AutoSize = true; lblBooksTitle.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblBooksTitle.Location = new System.Drawing.Point(18, 76); lblBooksTitle.Name = "lblBooksTitle"; lblBooksTitle.Text = "Total Books";
            pnlMembersStat.BackColor = System.Drawing.Color.White; pnlMembersStat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlMembersStat.Location = new System.Drawing.Point(225, 18); pnlMembersStat.Name = "pnlMembersStat"; pnlMembersStat.Size = new System.Drawing.Size(210, 105); pnlMembersStat.Controls.Add(lblMembersValue); pnlMembersStat.Controls.Add(lblMembersTitle);
            lblMembersValue.AutoSize = true; lblMembersValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold); lblMembersValue.ForeColor = System.Drawing.Color.FromArgb(36, 61, 101); lblMembersValue.Location = new System.Drawing.Point(18, 10); lblMembersValue.Name = "lblMembersValue"; lblMembersValue.Text = "N/A";
            lblMembersTitle.AutoSize = true; lblMembersTitle.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblMembersTitle.Location = new System.Drawing.Point(18, 76); lblMembersTitle.Name = "lblMembersTitle"; lblMembersTitle.Text = "Total Members";
            pnlBorrowedStat.BackColor = System.Drawing.Color.White; pnlBorrowedStat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlBorrowedStat.Location = new System.Drawing.Point(450, 18); pnlBorrowedStat.Name = "pnlBorrowedStat"; pnlBorrowedStat.Size = new System.Drawing.Size(210, 105); pnlBorrowedStat.Controls.Add(lblBorrowedValue); pnlBorrowedStat.Controls.Add(lblBorrowedTitle);
            lblBorrowedValue.AutoSize = true; lblBorrowedValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold); lblBorrowedValue.ForeColor = System.Drawing.Color.FromArgb(197, 160, 74); lblBorrowedValue.Location = new System.Drawing.Point(18, 10); lblBorrowedValue.Name = "lblBorrowedValue"; lblBorrowedValue.Text = "N/A";
            lblBorrowedTitle.AutoSize = true; lblBorrowedTitle.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblBorrowedTitle.Location = new System.Drawing.Point(18, 76); lblBorrowedTitle.Name = "lblBorrowedTitle"; lblBorrowedTitle.Text = "Borrowed Books";
            pnlOverdueStat.BackColor = System.Drawing.Color.White; pnlOverdueStat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlOverdueStat.Location = new System.Drawing.Point(675, 18); pnlOverdueStat.Name = "pnlOverdueStat"; pnlOverdueStat.Size = new System.Drawing.Size(210, 105); pnlOverdueStat.Controls.Add(lblOverdueValue); pnlOverdueStat.Controls.Add(lblOverdueTitle);
            lblOverdueValue.AutoSize = true; lblOverdueValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold); lblOverdueValue.ForeColor = System.Drawing.Color.FromArgb(36, 61, 101); lblOverdueValue.Location = new System.Drawing.Point(18, 10); lblOverdueValue.Name = "lblOverdueValue"; lblOverdueValue.Text = "N/A";
            lblOverdueTitle.AutoSize = true; lblOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblOverdueTitle.Location = new System.Drawing.Point(18, 76); lblOverdueTitle.Name = "lblOverdueTitle"; lblOverdueTitle.Text = "Overdue Books";

            pnlQuickNav.Controls.Add(lblQuickNavTitle);
            pnlQuickNav.Controls.Add(pnlUsersShortcut);
            pnlQuickNav.Controls.Add(pnlReportsShortcut);
            pnlQuickNav.Controls.Add(pnlSettingsShortcut);
            pnlQuickNav.Controls.Add(pnlActivityShortcut);
            pnlQuickNav.Controls.Add(pnlBooksShortcut);
            pnlQuickNav.Dock = System.Windows.Forms.DockStyle.Top;
            pnlQuickNav.Height = 174;
            pnlQuickNav.Name = "pnlQuickNav";

            lblQuickNavTitle.AutoSize = true;
            lblQuickNavTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblQuickNavTitle.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77);
            lblQuickNavTitle.Location = new System.Drawing.Point(0, 2);
            lblQuickNavTitle.Name = "lblQuickNavTitle";
            lblQuickNavTitle.Text = "Quick Navigation";

            pnlUsersShortcut.BackColor = System.Drawing.Color.White; pnlUsersShortcut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlUsersShortcut.Location = new System.Drawing.Point(20, 32); pnlUsersShortcut.Name = "pnlUsersShortcut"; pnlUsersShortcut.Size = new System.Drawing.Size(155, 125); pnlUsersShortcut.Controls.Add(btnUsersShortcut); pnlUsersShortcut.Controls.Add(lblUsersShortcutDescription);
            btnUsersShortcut.BackColor = System.Drawing.Color.White; btnUsersShortcut.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnUsersShortcut.FlatAppearance.BorderSize = 0; btnUsersShortcut.ForeColor = System.Drawing.Color.FromArgb(197, 160, 74); btnUsersShortcut.Location = new System.Drawing.Point(10, 10); btnUsersShortcut.Name = "btnUsersShortcut"; btnUsersShortcut.Size = new System.Drawing.Size(135, 70); btnUsersShortcut.Text = "USER MANAGEMENT"; btnUsersShortcut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnUsersShortcut.UseVisualStyleBackColor = false; btnUsersShortcut.Click += btnUsers_Click;
            lblUsersShortcutDescription.AutoEllipsis = true; lblUsersShortcutDescription.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblUsersShortcutDescription.Location = new System.Drawing.Point(10, 87); lblUsersShortcutDescription.Name = "btnUsersShortcutDescription"; lblUsersShortcutDescription.Size = new System.Drawing.Size(135, 32); lblUsersShortcutDescription.Text = "Manage application accounts";
            pnlReportsShortcut.BackColor = System.Drawing.Color.White; pnlReportsShortcut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlReportsShortcut.Location = new System.Drawing.Point(190, 32); pnlReportsShortcut.Name = "pnlReportsShortcut"; pnlReportsShortcut.Size = new System.Drawing.Size(155, 125); pnlReportsShortcut.Controls.Add(btnReportsShortcut); pnlReportsShortcut.Controls.Add(lblReportsShortcutDescription);
            btnReportsShortcut.BackColor = System.Drawing.Color.White; btnReportsShortcut.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnReportsShortcut.FlatAppearance.BorderSize = 0; btnReportsShortcut.ForeColor = System.Drawing.Color.FromArgb(36, 61, 101); btnReportsShortcut.Location = new System.Drawing.Point(10, 10); btnReportsShortcut.Name = "btnReportsShortcut"; btnReportsShortcut.Size = new System.Drawing.Size(135, 70); btnReportsShortcut.Text = "REPORTS"; btnReportsShortcut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnReportsShortcut.UseVisualStyleBackColor = false; btnReportsShortcut.Click += btnReports_Click;
            lblReportsShortcutDescription.AutoEllipsis = true; lblReportsShortcutDescription.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblReportsShortcutDescription.Location = new System.Drawing.Point(10, 87); lblReportsShortcutDescription.Name = "btnReportsShortcutDescription"; lblReportsShortcutDescription.Size = new System.Drawing.Size(135, 32); lblReportsShortcutDescription.Text = "Review operational reports";
            pnlSettingsShortcut.BackColor = System.Drawing.Color.White; pnlSettingsShortcut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlSettingsShortcut.Location = new System.Drawing.Point(360, 32); pnlSettingsShortcut.Name = "pnlSettingsShortcut"; pnlSettingsShortcut.Size = new System.Drawing.Size(155, 125); pnlSettingsShortcut.Controls.Add(btnSettingsShortcut); pnlSettingsShortcut.Controls.Add(lblSettingsShortcutDescription);
            btnSettingsShortcut.BackColor = System.Drawing.Color.White; btnSettingsShortcut.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnSettingsShortcut.FlatAppearance.BorderSize = 0; btnSettingsShortcut.ForeColor = System.Drawing.Color.FromArgb(197, 160, 74); btnSettingsShortcut.Location = new System.Drawing.Point(10, 10); btnSettingsShortcut.Name = "btnSettingsShortcut"; btnSettingsShortcut.Size = new System.Drawing.Size(135, 70); btnSettingsShortcut.Text = "SYSTEM SETTINGS"; btnSettingsShortcut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnSettingsShortcut.UseVisualStyleBackColor = false; btnSettingsShortcut.Click += btnSettings_Click;
            lblSettingsShortcutDescription.AutoEllipsis = true; lblSettingsShortcutDescription.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblSettingsShortcutDescription.Location = new System.Drawing.Point(10, 87); lblSettingsShortcutDescription.Name = "btnSettingsShortcutDescription"; lblSettingsShortcutDescription.Size = new System.Drawing.Size(135, 32); lblSettingsShortcutDescription.Text = "Configure library settings";
            pnlActivityShortcut.BackColor = System.Drawing.Color.White; pnlActivityShortcut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlActivityShortcut.Location = new System.Drawing.Point(530, 32); pnlActivityShortcut.Name = "pnlActivityShortcut"; pnlActivityShortcut.Size = new System.Drawing.Size(155, 125); pnlActivityShortcut.Controls.Add(btnActivityShortcut); pnlActivityShortcut.Controls.Add(lblActivityShortcutDescription);
            btnActivityShortcut.BackColor = System.Drawing.Color.White; btnActivityShortcut.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnActivityShortcut.FlatAppearance.BorderSize = 0; btnActivityShortcut.ForeColor = System.Drawing.Color.FromArgb(36, 61, 101); btnActivityShortcut.Location = new System.Drawing.Point(10, 10); btnActivityShortcut.Name = "btnActivityShortcut"; btnActivityShortcut.Size = new System.Drawing.Size(135, 70); btnActivityShortcut.Text = "ACTIVITY LOGS"; btnActivityShortcut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnActivityShortcut.UseVisualStyleBackColor = false; btnActivityShortcut.Click += btnActivity_Click;
            lblActivityShortcutDescription.AutoEllipsis = true; lblActivityShortcutDescription.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblActivityShortcutDescription.Location = new System.Drawing.Point(10, 87); lblActivityShortcutDescription.Name = "btnActivityShortcutDescription"; lblActivityShortcutDescription.Size = new System.Drawing.Size(135, 32); lblActivityShortcutDescription.Text = "Review audit history";
            pnlBooksShortcut.BackColor = System.Drawing.Color.White; pnlBooksShortcut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlBooksShortcut.Location = new System.Drawing.Point(700, 32); pnlBooksShortcut.Name = "pnlBooksShortcut"; pnlBooksShortcut.Size = new System.Drawing.Size(155, 125); pnlBooksShortcut.Controls.Add(btnBooksShortcut); pnlBooksShortcut.Controls.Add(lblBooksShortcutDescription);
            btnBooksShortcut.BackColor = System.Drawing.Color.White; btnBooksShortcut.FlatStyle = System.Windows.Forms.FlatStyle.Flat; btnBooksShortcut.FlatAppearance.BorderSize = 0; btnBooksShortcut.ForeColor = System.Drawing.Color.FromArgb(197, 160, 74); btnBooksShortcut.Location = new System.Drawing.Point(10, 10); btnBooksShortcut.Name = "btnBooksShortcut"; btnBooksShortcut.Size = new System.Drawing.Size(135, 70); btnBooksShortcut.Text = "VIEW BOOKS"; btnBooksShortcut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; btnBooksShortcut.UseVisualStyleBackColor = false; btnBooksShortcut.Click += btnBooks_Click;
            lblBooksShortcutDescription.AutoEllipsis = true; lblBooksShortcutDescription.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblBooksShortcutDescription.Location = new System.Drawing.Point(10, 87); lblBooksShortcutDescription.Name = "btnBooksShortcutDescription"; lblBooksShortcutDescription.Size = new System.Drawing.Size(135, 32); lblBooksShortcutDescription.Text = "Browse the catalog";

            pnlRecent.BackColor = System.Drawing.Color.White; pnlRecent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlRecent.Location = new System.Drawing.Point(0, 430); pnlRecent.Name = "pnlRecent"; pnlRecent.Size = new System.Drawing.Size(450, 180); pnlRecent.Controls.Add(lblRecentTitle); pnlRecent.Controls.Add(lblRecentBody);
            lblRecentTitle.AutoSize = true; lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold); lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblRecentTitle.Location = new System.Drawing.Point(18, 16); lblRecentTitle.Name = "lblRecentTitle"; lblRecentTitle.Text = "Recent Activity";
            lblRecentBody.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblRecentBody.Location = new System.Drawing.Point(18, 62); lblRecentBody.Name = "lblRecentBody"; lblRecentBody.Size = new System.Drawing.Size(410, 70); lblRecentBody.Text = "Unavailable: activity log integration is not implemented.";
            pnlPopular.BackColor = System.Drawing.Color.White; pnlPopular.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; pnlPopular.Location = new System.Drawing.Point(470, 430); pnlPopular.Name = "pnlPopular"; pnlPopular.Size = new System.Drawing.Size(450, 180); pnlPopular.Controls.Add(lblPopularTitle); pnlPopular.Controls.Add(lblPopularBody);
            lblPopularTitle.AutoSize = true; lblPopularTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold); lblPopularTitle.ForeColor = System.Drawing.Color.FromArgb(23, 43, 77); lblPopularTitle.Location = new System.Drawing.Point(18, 16); lblPopularTitle.Name = "lblPopularTitle"; lblPopularTitle.Text = "Popular Books";
            lblPopularBody.ForeColor = System.Drawing.Color.FromArgb(105, 112, 123); lblPopularBody.Location = new System.Drawing.Point(18, 62); lblPopularBody.Name = "lblPopularBody"; lblPopularBody.Size = new System.Drawing.Size(410, 70); lblPopularBody.Text = "Unavailable: popular-book reporting is not implemented.";
            pnlRecent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            pnlPopular.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            ClientSize = new System.Drawing.Size(1200, 720);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            MinimumSize = new System.Drawing.Size(1050, 700);
            Name = "AdminDashboardForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Bonga LMS - Admin Dashboard";
            Load += AdminDashboardForm_Load;
            ResumeLayout(false);
        }

    }
}
