using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    /// <summary>
    /// The single authenticated application window. Existing forms are hosted here
    /// until their views are migrated to user controls.
    /// </summary>
    public partial class MainShellForm : Form
    {
        private readonly Dictionary<string, Button> navigationButtons = new Dictionary<string, Button>();
        private Form currentPage;
        private bool loggingOut;
        private readonly List<SidebarButton> navigationItems = new List<SidebarButton>();
        private readonly Dictionary<string, bool> navigationAllowed = new Dictionary<string, bool>();
        private bool catalogExpanded;
        private bool borrowExpanded;

        public MainShellForm()
        {
            InitializeComponent();
            ConfigureShell();
        }

        private void ConfigureShell()
        {
            Text = "Bonga LMS";
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            lblUser.Text = string.Empty; lblRole.Text = string.Empty; lblUser.Visible = false; lblRole.Visible = false;
            lblBrand.Text = string.Empty;
            using (Stream logoStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Bonga_LMS.Resources.bonga-library-logo.png"))
            {
                if (logoStream != null)
                {
                    using (Image logo = Image.FromStream(logoStream))
                    {
                        lblBrand.BackgroundImage = new Bitmap(logo);
                        lblBrand.BackgroundImageLayout = ImageLayout.Zoom;
                    }
                }
            }
            lblHeaderDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy  |  hh:mm tt");
            lblHeaderWelcome.Text = "Welcome, " + (string.IsNullOrWhiteSpace(UserSession.DisplayName) ? UserSession.Username : UserSession.DisplayName);
            lblHeaderRole.Text = (UserSession.Role ?? string.Empty).ToUpperInvariant();
            bool canSearch = UserSession.HasPermission("BOOK_VIEW"), canAdd = UserSession.HasPermission("BOOK_CREATE"), canCategories = UserSession.HasPermission("BOOK_UPDATE");
            AddNav("Dashboard", null, true, "Dashboard", "dashboard", false);
            AddNav("Catalog", null, canSearch || canAdd || canCategories, "Catalog", "books", false).Expandable = true;
            AddNav("Search Books", "BOOK_VIEW", canSearch, "Books", "books", true);
            AddNav("Add Books", "BOOK_CREATE", canAdd, "Add Books", "add", true);
            AddNav("Physical Copies", "BOOK_VIEW", canSearch, "Physical Copies", "books", true);
            AddNav("Categories", "BOOK_UPDATE", canCategories, "Categories", "books", true);
            AddNav("Members", "MEMBER_VIEW", UserSession.HasPermission("MEMBER_VIEW"), "Members", "members", false);
            bool canBorrow = UserSession.HasPermission("LOAN_CREATE"), canReturn = UserSession.HasPermission("LOAN_RETURN");
            AddNav("Borrowing", null, canBorrow || canReturn, "Borrowing", "borrow", false).Expandable = true;
            AddNav("Borrow Book", "LOAN_CREATE", canBorrow, "Borrow Book", "borrow", true);
            AddNav("Return Book", "LOAN_RETURN", canReturn, "Return Book", "return", true);
            AddNav("Fines & Payments", "PENALTY_VIEW", UserSession.HasPermission("PENALTY_VIEW"), "Fines & Payments", "reports", false);
            AddNav("Reports", "REPORT_VIEW", UserSession.HasPermission("REPORT_VIEW"), "Reports", "reports", false);
            AddNav("Audit Logs", "ACTIVITY_LOG_VIEW", UserSession.HasPermission("ACTIVITY_LOG_VIEW"), "Audit Logs", "auditlogs", false);
            AddNav("User Management", "USER_MANAGE", IsAdmin() && UserSession.HasPermission("USER_MANAGE"), "User Management", "members", false);
            AddNav("Settings", "SETTINGS_MANAGE", UserSession.HasPermission("SETTINGS_MANAGE"), "Settings", "settings", false);
            LayoutNavigation();
            pnlNavigation.Resize += pnlNavigation_Resize;
            btnLogout.Text = "Logout";
            btnLogout.Click += btnLogout_Click;
            Navigate("Dashboard");
        }

        private SidebarButton AddNav(string pageName, string permission, bool visible, string caption, string iconName, bool indent)
        {
            AddNavigation(pageName, permission, visible, caption, iconName);
            SidebarButton button = (SidebarButton)navigationButtons[pageName];
            button.Indent = indent;
            navigationItems.Add(button);
            navigationAllowed[pageName] = visible;
            return button;
        }

        private void LayoutNavigation()
        {
            int y = 0;
            int width = pnlNavigation.ClientSize.Width;
            foreach (SidebarButton item in navigationItems)
            {
                bool show = navigationAllowed[item.Name] && (!item.Indent || (IsBorrowChild(item.Name) ? borrowExpanded : catalogExpanded));
                item.Visible = show;
                if (!show) continue;
                item.Height = item.Indent ? 40 : 48;
                item.Location = new Point(0, y);
                item.Width = width;
                y += item.Height + 4;
            }
        }

        private static bool IsBorrowChild(string name)
        {
            return name == "Borrow Book" || name == "Return Book";
        }

        private void SetBorrowExpanded(bool expanded)
        {
            borrowExpanded = expanded;
            Button header;
            SidebarButton borrowing = navigationButtons.TryGetValue("Borrowing", out header) ? header as SidebarButton : null;
            if (borrowing != null) borrowing.Expanded = expanded;
            LayoutNavigation();
        }

        private void SetCatalogExpanded(bool expanded)
        {
            catalogExpanded = expanded;
            Button header;
            SidebarButton catalog = navigationButtons.TryGetValue("Catalog", out header) ? header as SidebarButton : null;
            if (catalog != null) catalog.Expanded = expanded;
            LayoutNavigation();
        }

        private static Form BuildPlaceholderPage(string title, string message)
        {
            Form page = new Form { BackColor = AppTheme.Cream };
            page.Controls.Add(new Label { Text = title, Font = AppTheme.FontTitle, ForeColor = AppTheme.Navy, AutoSize = true, Location = new Point(32, 28) });
            page.Controls.Add(new Label { Text = message, Font = AppTheme.FontBody, ForeColor = AppTheme.TextMuted, AutoSize = true, Location = new Point(34, 90) });
            return page;
        }

        private bool IsAdmin()
        {
            // Role names come from the database. Normalize whitespace as well as
            // casing so values such as "Admin " cannot fall through to the
            // librarian dashboard.
            return string.Equals((UserSession.Role ?? string.Empty).Trim(), "Admin", StringComparison.OrdinalIgnoreCase);
        }

        private void AddNavigation(string pageName, string permission, bool visible, string caption, string iconName)
        {
            SidebarButton button = new SidebarButton { Text = caption, IconName = iconName, Visible = visible, Tag = permission, Name = pageName, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Location = new Point(0, navigationButtons.Count * 52), Size = new Size(pnlNavigation.ClientSize.Width, 48) };
            button.Click += navigationButton_Click; navigationButtons.Add(pageName, button); pnlNavigation.Controls.Add(button);
        }

        private void pnlNavigation_Resize(object sender, EventArgs e) { LayoutNavigation(); }

        private void StyleNavigationButton(Button button, bool active)
        {
            SidebarButton item = button as SidebarButton;
            if (item != null) item.Active = active;
        }

        private void navigationButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;
            if (button.Name == "Catalog") SetCatalogExpanded(!catalogExpanded);
            else if (button.Name == "Borrowing") SetBorrowExpanded(!borrowExpanded);
            else Navigate(button.Name);
        }

        private void Navigate(string pageName)
        {
            string highlight = pageName == "Books" ? "Search Books" : (pageName == "Borrow / Return" || pageName == "Borrowing" ? "Borrow Book" : pageName);
            Button active;
            if (navigationButtons.TryGetValue(highlight, out active))
            {
                foreach (Button button in navigationButtons.Values) StyleNavigationButton(button, button == active);
                SidebarButton activeItem = active as SidebarButton;
                if (activeItem != null && activeItem.Indent && IsBorrowChild(activeItem.Name) && !borrowExpanded) SetBorrowExpanded(true);
                else if (activeItem != null && activeItem.Indent && !IsBorrowChild(activeItem.Name) && !catalogExpanded) SetCatalogExpanded(true);
            }

            switch (pageName)
            {
                case "Dashboard": ShowPage(new DashboardForm(true, Navigate)); break;
                case "Books":
                case "Search Books": ShowAuthorizedPage("BOOK_VIEW", () => new BooksForm()); break;
                case "Add Books": if (ShowAuthorizedPage("BOOK_CREATE", () => new BooksForm())) ((BooksForm)currentPage).ShowAddBook(); break;
                case "Physical Copies": ShowAuthorizedPage("BOOK_VIEW", () => new BookCopiesForm()); break;
                case "Categories": ShowAuthorizedPage("BOOK_UPDATE", () => new CategoriesForm()); break;
                case "Borrowing":
                case "Borrow Book":
                case "Borrow / Return": ShowAuthorizedPage("LOAN_CREATE", () => new LoansForm()); break;
                case "Return Book": ShowAuthorizedPage("LOAN_RETURN", () => new ReturnBookForm()); break;
                case "Members": ShowAuthorizedPage("MEMBER_VIEW", () => new MembersForm()); break;
                case "Reports": ShowAuthorizedPage("REPORT_VIEW", () => new ReportsForm()); break;
                case "Settings": ShowAuthorizedPage("SETTINGS_MANAGE", () => new SettingsForm()); break;
                case "Audit Logs": ShowAuthorizedPage("ACTIVITY_LOG_VIEW", () => new ActivityLogsForm()); break;
                case "User Management": ShowAuthorizedPage("USER_MANAGE", () => new UserManagementForm()); break;
                case "Fines & Payments": ShowAuthorizedPage("PENALTY_VIEW", () => new FinesPaymentsForm()); break;
            }
        }

        private bool ShowAuthorizedPage(string permission, Func<Form> createPage)
        {
            if (!UserSession.HasPermission(permission))
            {
                MessageBox.Show("You are not authorized to open this page.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            ShowPage(createPage());
            return true;
        }

        private void ShowPage(Form page)
        {
            if (currentPage != null)
            {
                pnlContent.Controls.Remove(currentPage);
                currentPage.Close();
                currentPage.Dispose();
                currentPage = null;
            }

            currentPage = page;
            currentPage.TopLevel = false;
            currentPage.FormBorderStyle = FormBorderStyle.None;
            currentPage.Dock = DockStyle.Fill;
            currentPage.ShowInTaskbar = false;
            pnlContent.Controls.Add(currentPage);
            currentPage.Show();
            currentPage.BringToFront();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            loggingOut = true;
            try { new AuthenticationService(new DBContext.UserRepository()).Logout(); }
            catch { UserSession.Clear(); MessageBox.Show("You were signed out, but the logout activity could not be recorded.", "Activity Logging", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (!loggingOut && UserSession.IsAuthenticated) UserSession.Clear();
            base.OnFormClosed(e);
        }
    }
}
