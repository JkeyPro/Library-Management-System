using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Reflection;
using System.IO;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class MembersForm : Form
    {
        private readonly MemberService memberService = new MemberService(new MemberRepository());
        private readonly List<Member> currentMembers = new List<Member>();
        private int pageSize = 10;
        private ComboBox cmbPageSize;

        private int currentPage = 1;
        private int selectedMemberId;
        private string selectedMemberStatus = string.Empty;
        private TableLayoutPanel pageLayout;
        private TableLayoutPanel membersWorkspace;
        private FlowLayoutPanel membersStats;
        private Panel membersToolbar;
        private Panel membersListCard;
        private Panel pnlEditor;
        private bool editorOpen;
        private Panel editorOverlay;
        private Panel editorCard;
        private Panel pnlListState;
        private StatCard lblTotalCount, lblActiveCount, lblInactiveCount;
        private Label lblPageInfo, lblFilterSummary, lblListState;
        private ThemedButton btnToolbarEdit, btnToolbarDelete, btnToolbarClear;
        private Label lblSumId, lblSumName, lblSumGender, lblSumEmail, lblSumStatus, lblSumJoin;
        private Label lblSumBorrowed, lblSumCurrent, lblSumFines;
        private const string Dash = "\u2014";
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        private ComboBox cmbTypeFilter, cmbStatusFilter;
        private Button btnRefresh, btnPrevious, btnNext, btnRetry;
        private Button btnReactivate, btnViewEdit, btnCancel;
        private TableLayoutPanel editorFields;
        private FlowLayoutPanel pagingButtons;
        private readonly List<Button> pageNumberButtons = new List<Button>();

        public MembersForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            BuildMembersLayout();
            UiTheme.Apply(this);
            ConfigureMembersTheme();
        }

        private void BuildMembersLayout()
        {
            SuspendLayout();
            Controls.Clear();
            FormBorderStyle = FormBorderStyle.None;
            BackColor = UiTheme.WarmOffWhite;
            MinimumSize = new Size(900, 620);

            pageLayout = new TableLayoutPanel
            {
                Name = "pnlMembersPage",
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                BackColor = UiTheme.WarmOffWhite,
                ColumnCount = 1,
                RowCount = 3
            };
            pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(pageLayout);

            Panel heading = BuildHeading();
            pageLayout.Controls.Add(heading, 0, 0);

            membersStats = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                Padding = new Padding(0, 5, 0, 8),
                BackColor = Color.Transparent
            };
            membersStats.Resize += MembersStats_Resize;
            lblTotalCount = CreateStatCard("Total Members", UiTheme.NavyLight);
            lblActiveCount = CreateStatCard("Active Members", UiTheme.Success);
            lblInactiveCount = CreateStatCard("Inactive Members", UiTheme.Danger);
            pageLayout.Controls.Add(membersStats, 0, 1);

            membersWorkspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 7, 0, 0)
            };
            membersWorkspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            membersWorkspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            membersWorkspace.Resize += MembersWorkspace_Resize;
            pageLayout.Controls.Add(membersWorkspace, 0, 2);

            BuildMembersList();
            BuildMemberEditor();
            BuildEditorOverlay();
            Resize += MembersForm_Resize;
            ResumeLayout(true);
        }

        private Panel BuildHeading()
        {
            Panel heading = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            MoveControl(lblTitle, heading);
            MoveControl(lblSubtitle, heading);
            lblTitle.Text = "Members Management";
            lblTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Navy;
            lblTitle.Location = new Point(0, 0);
            lblSubtitle.Text = "Manage registered library members";
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = UiTheme.SecondaryText;
            lblSubtitle.Location = new Point(2, 40);
            return heading;
        }

        private StatCard CreateStatCard(string caption, Color accent)
        {
            StatCard card = new StatCard
            {
                Caption = caption,
                Value = "...",
                IconName = "members",
                AccentColor = accent,
                Width = 220,
                Height = 74,
                Margin = new Padding(0, 0, 12, 0),
                BackColor = UiTheme.WarmOffWhite
            };
            membersStats.Controls.Add(card);
            MembersStats_Resize(membersStats, EventArgs.Empty);
            return card;
        }

        private void BuildMembersList()
        {
            CardPanel listCard = new CardPanel
            {
                Name = "pnlMembersList",
                Dock = DockStyle.Fill,
                BackColor = UiTheme.WarmOffWhite,
                CardColor = Color.White,
                CornerRadius = 12,
                ShowShadow = true,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 12, 0)
            };
            membersListCard = listCard;
            membersWorkspace.Controls.Add(listCard, 0, 0);

            Panel listContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            ConfigureMembersGrid();
            dgvMembers.Dock = DockStyle.Fill;
            listContent.Controls.Add(dgvMembers);
            pnlListState = BuildListState();
            listContent.Controls.Add(pnlListState);

            Panel footer = BuildPagingFooter();
            membersToolbar = BuildMembersToolbar();

            // Add docked controls in bottom/top/fill order so the grid receives the remaining space.
            listCard.Controls.Add(listContent);
            listCard.Controls.Add(footer);
            listCard.Controls.Add(membersToolbar);
        }

        private Panel BuildMembersToolbar()
        {
            Panel toolbar = new Panel
            {
                Name = "pnlMembersToolbar",
                Dock = DockStyle.Top,
                Height = 88,
                Padding = new Padding(8, 7, 8, 6),
                BackColor = Color.White
            };

            MoveControl(txtSearch, toolbar);
            txtSearch.Size = new Size(250, 28);
            txtSearch.Location = new Point(8, 7);
            txtSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            txtSearch.TextChanged += SearchCriteriaChanged;
            txtSearch.BackColor = UiTheme.WarmOffWhite;
            txtSearch.HandleCreated += (s, e) => SendMessage(txtSearch.Handle, EM_SETCUEBANNER, (IntPtr)1, "Search by member ID, name, or email...");
            if (txtSearch.IsHandleCreated) SendMessage(txtSearch.Handle, EM_SETCUEBANNER, (IntPtr)1, "Search by member ID, name, or email...");
            MoveControl(btnSearch, toolbar);
            btnSearch.Text = "Search";
            btnSearch.Size = new Size(80, 28);
            btnSearch.BackColor = UiTheme.Navy;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Cursor = Cursors.Hand;

            cmbTypeFilter = new ComboBox
            {
                Name = "cmbTypeFilter",
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Standard,
                Width = 130,
                Location = new Point(266, 7),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            cmbTypeFilter.Items.Add("All Member Types");
            cmbTypeFilter.SelectedIndex = 0;
            cmbTypeFilter.SelectedIndexChanged += SearchCriteriaChanged;
            toolbar.Controls.Add(cmbTypeFilter);

            cmbStatusFilter = new ComboBox
            {
                Name = "cmbStatusFilter",
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Standard,
                Width = 120,
                Location = new Point(402, 7),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            cmbStatusFilter.Items.AddRange(new object[] { "All Statuses", "Active", "Inactive", "Suspended" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += SearchCriteriaChanged;
            toolbar.Controls.Add(cmbStatusFilter);

            lblFilterSummary = new Label
            {
                AutoSize = true,
                Location = new Point(8, 53),
                ForeColor = UiTheme.SecondaryText,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
            };
            toolbar.Controls.Add(lblFilterSummary);

            btnRefresh = CreateThemedButton("Refresh", ThemedButtonStyle.Secondary, 84);
            btnRefresh.Click += (s, e) => LoadMembers();
            toolbar.Controls.Add(btnRefresh);

            btnAddMember.Text = "Add Member";
            btnAddMember.Size = new Size(142, 36);
            btnAddMember.ButtonStyle = ThemedButtonStyle.Primary;
            btnAddMember.IconName = "add";
            btnAddMember.CornerRadius = 8;
            toolbar.Controls.Add(btnAddMember);

            btnToolbarEdit = CreateThemedButton("Edit", ThemedButtonStyle.Secondary, 64);
            btnToolbarEdit.Click += btnToolbarEdit_Click;
            btnToolbarEdit.Visible = false;
            btnToolbarDelete = CreateThemedButton("Remove Member", ThemedButtonStyle.Danger, 110);
            btnToolbarDelete.Click += btnToolbarDelete_Click;
            toolbar.Controls.Add(btnToolbarDelete);
            btnToolbarClear = CreateThemedButton("Clear", ThemedButtonStyle.Secondary, 64);
            btnToolbarClear.Click += btnClear_Click;
            btnToolbarClear.Visible = false;

            toolbar.Resize += MembersToolbar_Resize;
            MembersToolbar_Resize(toolbar, EventArgs.Empty);
            return toolbar;
        }

        private Panel BuildListState()
        {
            Panel state = new Panel
            {
                Name = "pnlMembersListState",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Visible = false
            };
            lblListState = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = UiTheme.SecondaryText,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Padding = new Padding(22)
            };
            btnRetry = CreateButton("Retry", UiTheme.Gold, UiTheme.Navy);
            btnRetry.Size = new Size(90, 30);
            btnRetry.Anchor = AnchorStyles.None;
            btnRetry.Click += (s, e) => LoadMembers();
            state.Controls.Add(lblListState);
            state.Controls.Add(btnRetry);
            state.Resize += (s, e) => btnRetry.Location = new Point((state.ClientSize.Width - btnRetry.Width) / 2, (state.ClientSize.Height / 2) + 32);
            return state;
        }

        private Panel BuildPagingFooter()
        {
            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = Color.White };
            lblPageInfo = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Left,
                Width = 190,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = UiTheme.PrimaryText,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
            };
            footer.Controls.Add(lblPageInfo);
            Label lblShow = new Label { Text = "Show:", AutoSize = true, Location = new Point(196, 13), ForeColor = UiTheme.SecondaryText, Font = new Font("Segoe UI", 8.5F, FontStyle.Regular) };
            cmbPageSize = new ComboBox { Name = "cmbPageSize", DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Standard, Width = 56, Location = new Point(238, 9) };
            cmbPageSize.Items.AddRange(new object[] { "10", "25", "50" });
            cmbPageSize.SelectedIndex = 0;
            cmbPageSize.SelectedIndexChanged += (s, e) => { pageSize = int.Parse((string)cmbPageSize.SelectedItem); currentPage = 1; ApplyFilters(); };
            footer.Controls.Add(lblShow);
            footer.Controls.Add(cmbPageSize);

            pagingButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 270,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.White
            };
            btnNext = CreateButton("\u203A", Color.White, UiTheme.Navy);
            btnNext.Size = new Size(30, 28);
            btnNext.Click += (s, e) => { currentPage++; ApplyFilters(); };
            btnPrevious = CreateButton("\u2039", Color.White, UiTheme.Navy);
            btnPrevious.Size = new Size(30, 28);
            btnPrevious.Click += (s, e) => { currentPage = Math.Max(1, currentPage - 1); ApplyFilters(); };
            for (int i = 0; i < 5; i++)
            {
                Button pageButton = CreateButton((i + 1).ToString(), Color.White, UiTheme.Navy);
                pageButton.Size = new Size(30, 28);
                pageButton.Tag = i + 1;
                pageButton.Click += PageNumberButton_Click;
                pageNumberButtons.Add(pageButton);
            }
            pagingButtons.Controls.Add(btnNext);
            for (int i = pageNumberButtons.Count - 1; i >= 0; i--) pagingButtons.Controls.Add(pageNumberButtons[i]);
            pagingButtons.Controls.Add(btnPrevious);
            footer.Controls.Add(pagingButtons);
            return footer;
        }

        private void ConfigureMembersGrid()
        {
            if (dgvMembers.Parent != null) dgvMembers.Parent.Controls.Remove(dgvMembers);
            dgvMembers.Columns.Clear();
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.AllowUserToDeleteRows = false;
            dgvMembers.ReadOnly = true;
            dgvMembers.MultiSelect = false;
            dgvMembers.AutoGenerateColumns = false;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.RowHeadersVisible = false;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.RowTemplate.Height = 36;
            dgvMembers.ColumnHeadersHeight = 38;
            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn { Name = "MemberNumber", HeaderText = "Member ID", FillWeight = 72, MinimumWidth = 72 });
            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", HeaderText = "Full Name", FillWeight = 112, MinimumWidth = 95 });
            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Gender", HeaderText = "Gender", FillWeight = 62, MinimumWidth = 60 });
            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Email", FillWeight = 130, MinimumWidth = 110 });
            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Status", FillWeight = 66, MinimumWidth = 62 });
            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn { Name = "RegistrationDate", HeaderText = "Join Date", FillWeight = 82, MinimumWidth = 78 });
            dgvMembers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Contact", HeaderText = "Contact Number", FillWeight = 96, MinimumWidth = 88, Visible = false });
            dgvMembers.Columns.Add(new DataGridViewButtonColumn { Name = "ViewAction", HeaderText = "View", Text = "View", UseColumnTextForButtonValue = true, FlatStyle = FlatStyle.Flat, FillWeight = 44, MinimumWidth = 42, Visible = true });
            dgvMembers.Columns.Add(new DataGridViewButtonColumn { Name = "EditAction", HeaderText = "Edit", Text = "Edit", UseColumnTextForButtonValue = true, FlatStyle = FlatStyle.Flat, FillWeight = 44, MinimumWidth = 42, Visible = true });
            dgvMembers.Columns.Add(new DataGridViewButtonColumn { Name = "RemoveAction", HeaderText = "Remove Member", Text = "Remove Member", UseColumnTextForButtonValue = true, FlatStyle = FlatStyle.Flat, FillWeight = 92, MinimumWidth = 92, Visible = true });
            dgvMembers.CellClick -= dgvMembers_CellClick;
            dgvMembers.CellClick += dgvMembers_CellClick;
            dgvMembers.CellFormatting -= dgvMembers_CellFormatting;
            dgvMembers.CellFormatting += dgvMembers_CellFormatting;
        }

        private void BuildMemberEditor()
        {
            pnlEditor = pnlMemberForm;
            if (pnlEditor.Parent != null) pnlEditor.Parent.Controls.Remove(pnlEditor);
            pnlEditor.Controls.Clear();
            pnlEditor.Dock = DockStyle.Fill;
            pnlEditor.Padding = new Padding(0);
            pnlEditor.BackColor = Color.White;

            TableLayoutPanel splitLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.White,
                Margin = Padding.Empty
            };
            splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            pnlEditor.Controls.Add(splitLayout);

            Panel brandPanel = new Panel { Name = "pnlMemberBrandSidebar", Dock = DockStyle.Fill, BackColor = UiTheme.Navy, Padding = new Padding(18) };
            PictureBox logo = new PictureBox { Dock = DockStyle.Top, Height = 170, SizeMode = PictureBoxSizeMode.Zoom, BackColor = UiTheme.Navy };
            using (Stream logoStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Bonga_LMS.Resources.bonga-library-logo.png"))
                if (logoStream != null) using (Image source = Image.FromStream(logoStream)) logo.Image = new Bitmap(source);
            Label brandTitle = new Label { Text = "Bonga Library", Dock = DockStyle.Top, Height = 38, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI Semibold", 16F), ForeColor = Color.White };
            Label brandCaption = new Label { Text = "MEMBER REGISTRATION\r\n\r\nCreate and maintain member records with care. Member information is kept securely for library services.", Dock = DockStyle.Top, Height = 112, TextAlign = ContentAlignment.TopCenter, Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(225, 230, 239) };
            brandPanel.Controls.Add(brandCaption);
            brandPanel.Controls.Add(brandTitle);
            brandPanel.Controls.Add(logo);
            splitLayout.Controls.Add(brandPanel, 0, 0);

            Panel formPanel = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.White, Padding = new Padding(14, 0, 0, 0) };
            splitLayout.Controls.Add(formPanel, 1, 0);

            TableLayoutPanel editorLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White,
                Padding = Padding.Empty
            };
            editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            formPanel.Controls.Add(editorLayout);

            ConfigureEditorTitle();
            editorLayout.Controls.Add(pnlMemberFormTitle, 0, 0);

            Panel scrollArea = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White, Padding = new Padding(8, 4, 8, 4) };
            editorFields = new TableLayoutPanel
            {
                Name = "tblMemberFields",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 0,
                Padding = new Padding(0),
                BackColor = Color.White
            };
            editorFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            editorFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            scrollArea.Controls.Add(editorFields);
            editorFields.Resize += (s, e) => editorFields.Width = Math.Max(250, scrollArea.ClientSize.Width - 4);
            scrollArea.Resize += (s, e) => editorFields.Width = Math.Max(250, scrollArea.ClientSize.Width - 4);
            BuildEditorFields();
            editorLayout.Controls.Add(scrollArea, 0, 1);

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 6, 8, 5),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White
            };
            ConfigureEditorActions(actions);
            editorLayout.Controls.Add(actions, 0, 2);
        }

        private void BuildEditorOverlay()
        {
            editorOverlay = new Panel
            {
                Name = "pnlMemberEditorOverlay",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(236, 239, 245),
                Visible = false
            };
            editorOverlay.Resize += (s, e) => CenterEditorCard();

            editorCard = new Panel
            {
                Name = "pnlMemberEditorCard",
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(740, 560)
            };
            editorCard.Controls.Add(pnlEditor);
            editorOverlay.Controls.Add(editorCard);
            Controls.Add(editorOverlay);
            editorOverlay.BringToFront();
            CenterEditorCard();
        }

        private void CenterEditorCard()
        {
            if (editorOverlay == null || editorCard == null) return;
            bool existingMember = selectedMemberId > 0;
            int maxWidth = existingMember ? 840 : 760;
            int maxHeight = existingMember ? 680 : 580;
            int width = Math.Min(maxWidth, Math.Max(existingMember ? 700 : 600, editorOverlay.ClientSize.Width - 64));
            int height = Math.Min(maxHeight, Math.Max(existingMember ? 620 : 500, editorOverlay.ClientSize.Height - 64));
            editorCard.Size = new Size(width, height);
            editorCard.Location = new Point(
                Math.Max(0, (editorOverlay.ClientSize.Width - editorCard.Width) / 2),
                Math.Max(0, (editorOverlay.ClientSize.Height - editorCard.Height) / 2));
        }

        private void ConfigureEditorTitle()
        {
            if (pnlMemberFormTitle.Parent != null) pnlMemberFormTitle.Parent.Controls.Remove(pnlMemberFormTitle);
            pnlMemberFormTitle.Dock = DockStyle.Fill;
            pnlMemberFormTitle.BackColor = UiTheme.Navy;
            lblMemberFormTitle.Text = "Add Member";
            lblMemberFormTitle.ForeColor = Color.White;
            lblMemberFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMemberFormTitle.Location = new Point(12, 8);
            pnlMemberFormTitle.Controls.Clear();
            pnlMemberFormTitle.Controls.Add(lblMemberFormTitle);
            lblMemberFormTitle.Dock = DockStyle.Fill;
            lblMemberFormTitle.Padding = new Padding(12, 0, 0, 0);
            lblMemberFormTitle.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void BuildEditorFields()
        {
            lblMemberNumber.Text = "Member Number *";
            lblFirstName.Text = "First Name *";
            lblMiddleName.Text = "Middle Name";
            lblLastName.Text = "Last Name *";
            lblGender.Text = "Gender";
            lblMemberType.Text = "Member Type *";
            lblDepartment.Text = "Department";
            lblEmail.Text = "Email Address";
            lblContactNumber.Text = "Contact Number";
            lblAddress.Text = "Address";
            lblRegistrationDate.Text = "Registration Date *";
            lblStatus.Text = "Member Status";

            txtAddress.Multiline = true;
            txtAddress.ScrollBars = ScrollBars.Vertical;
            cmbMemberType.DropDownStyle = ComboBoxStyle.DropDown;
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDown;

            AddEditorSection("Personal Information");
            AddEditorRow(lblMemberNumber, txtMemberNumber, null, null);
            AddEditorRow(lblFirstName, txtFirstName, null, null);
            AddEditorRow(lblMiddleName, txtMiddleName, null, null);
            AddEditorRow(lblLastName, txtLastName, null, null);
            AddEditorRow(lblGender, cmbGender, null, null);
            AddEditorRow(lblMemberType, cmbMemberType, null, null);
            AddEditorRow(lblDepartment, cmbDepartment, null, null);

            AddEditorSection("Address Information");
            AddEditorRow(lblEmail, txtEmail, null, null);
            AddEditorRow(lblContactNumber, txtContactNumber, null, null);
            AddEditorRow(lblAddress, txtAddress, null, null, 68);

            lblRegistrationDate.Visible = false;
            dtpRegistrationDate.Visible = false;
            lblStatus.Visible = false;
            cmbStatus.Visible = false;
        }

        private void AddEditorSection(string caption)
        {
            int row = editorFields.RowCount++;
            editorFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            Label label = new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                ForeColor = UiTheme.Navy,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Padding = new Padding(4, 0, 0, 3)
            };
            editorFields.Controls.Add(label, 0, row);
            editorFields.SetColumnSpan(label, 2);
        }

        private void AddEditorRow(Label firstLabel, Control firstInput, Label secondLabel, Control secondInput, int height = 40)
        {
            int row = editorFields.RowCount++;
            editorFields.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            editorFields.Controls.Add(CreateEditorField(firstLabel, firstInput, height), 0, row);
            editorFields.SetColumnSpan(editorFields.GetControlFromPosition(0, row), 2);
            if (secondLabel == null || secondInput == null)
                return;
            int secondRow = editorFields.RowCount++;
            editorFields.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            editorFields.Controls.Add(CreateEditorField(secondLabel, secondInput, height), 0, secondRow);
            editorFields.SetColumnSpan(editorFields.GetControlFromPosition(0, secondRow), 2);
        }

        private Panel CreateEditorField(Label label, Control input, int height)
        {
            if (input.Parent != null) input.Parent.Controls.Remove(input);
            if (label.Parent != null) label.Parent.Controls.Remove(label);
            Panel field = new Panel { Dock = DockStyle.Fill, Height = height, Padding = new Padding(4, 2, 4, 2), BackColor = Color.White };
            label.AutoSize = false;
            label.Width = 120;
            label.BackColor = Color.White;
            label.Dock = DockStyle.Left;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = UiTheme.Navy;
            label.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(0);
            input.ForeColor = UiTheme.PrimaryText;
            if (input is TextBox) ((TextBox)input).BackColor = Color.FromArgb(248, 249, 252);
            if (input is ComboBox) ((ComboBox)input).BackColor = Color.FromArgb(248, 249, 252);
            field.Controls.Add(input);
            field.Controls.Add(label);
            return field;
        }

        private void ConfigureEditorActions(FlowLayoutPanel actions)
        {
            MoveControl(btnSave, actions);
            MoveControl(btnUpdate, actions);
            MoveControl(btnDelete, actions);
            MoveControl(btnClear, actions);

            btnSave.Text = "Submit";
            btnSave.Size = new Size(140, 34);
            btnSave.BackColor = UiTheme.Gold;
            btnSave.ForeColor = UiTheme.Navy;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.Text = "Save Changes";
            btnUpdate.Size = new Size(112, 30);
            btnDelete.Text = "Remove Member";
            btnDelete.Size = new Size(120, 30);
            btnClear.Text = "Clear";
            btnClear.Size = new Size(70, 30);

            btnReactivate = CreateButton("Reactivate", UiTheme.Success, Color.White);
            btnReactivate.Size = new Size(100, 30);
            btnReactivate.Click += (s, e) => ReactivateSelectedMember();
            actions.Controls.Add(btnReactivate);

            btnViewEdit = CreateButton("Edit", Color.White, UiTheme.Navy);
            btnViewEdit.Size = new Size(70, 30);
            btnViewEdit.Click += (s, e) => SetEditorMode(true, false);
            actions.Controls.Add(btnViewEdit);

            btnCancel = CreateButton("Cancel", Color.White, UiTheme.Navy);
            btnCancel.Size = new Size(76, 30);
            btnCancel.FlatAppearance.BorderColor = UiTheme.Border;
            btnCancel.Click += (s, e) => ClearFields();
            actions.Controls.Add(btnCancel);

        }

        private void ConfigureMembersTheme()
        {
            lblTitle.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Navy;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubtitle.ForeColor = UiTheme.SecondaryText;

            btnAddMember.ButtonStyle = ThemedButtonStyle.Primary;
            btnAddMember.IconName = "add";
            btnAddMember.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddMember.Visible = UserSession.HasPermission("MEMBER_CREATE");
            btnToolbarEdit.Visible = false;
            btnToolbarDelete.Visible = UserSession.HasPermission("MEMBER_DELETE");
            btnToolbarClear.Visible = false;
            MembersToolbar_Resize(membersToolbar, EventArgs.Empty);
            btnCancel.Visible = true;
            btnReactivate.BackColor = UiTheme.Success;
            btnReactivate.ForeColor = Color.White;
            btnRetry.BackColor = UiTheme.Gold;
            btnRetry.ForeColor = UiTheme.Navy;
            membersToolbar.BackColor = Color.White;
            lblFilterSummary.ForeColor = UiTheme.SecondaryText;
            lblPageInfo.ForeColor = UiTheme.PrimaryText;

            if (editorOverlay != null)
            {
                editorOverlay.BackColor = Color.FromArgb(236, 239, 245);
                editorOverlay.BorderStyle = BorderStyle.None;
            }
            if (editorCard != null)
            {
                editorCard.BackColor = Color.White;
                editorCard.BorderStyle = BorderStyle.FixedSingle;
            }

            dgvMembers.BackgroundColor = Color.White;
            dgvMembers.BorderStyle = BorderStyle.None;
            dgvMembers.GridColor = Color.FromArgb(236, 238, 243);
            dgvMembers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMembers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvMembers.RowHeadersVisible = false;
            dgvMembers.EnableHeadersVisualStyles = false;
            dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = UiTheme.Navy;
            dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMembers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvMembers.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiTheme.Navy;
            dgvMembers.DefaultCellStyle.ForeColor = UiTheme.PrimaryText;
            dgvMembers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 231, 198);
            dgvMembers.DefaultCellStyle.SelectionForeColor = UiTheme.Navy;
            dgvMembers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
            dgvMembers.DefaultCellStyle.Padding = new Padding(3);
            dgvMembers.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 231, 198);
            RemovePanelBorders(this);
        }

        private static void RemovePanelBorders(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                Panel panel = child as Panel;
                if (panel != null && panel.BorderStyle != BorderStyle.None) panel.BorderStyle = BorderStyle.None;
                RemovePanelBorders(child);
            }
        }

        private Button CreateButton(string text, Color back, Color fore)
        {
            return new Button
            {
                Text = text,
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Margin = new Padding(3)
            };
        }

        private static void MoveControl(Control control, Control newParent)
        {
            if (control == null || newParent == null) return;
            if (control.Parent != null) control.Parent.Controls.Remove(control);
            newParent.Controls.Add(control);
        }

        private void MembersForm_Load(object sender, EventArgs e)
        {
            InitializeComboBoxes();
            LoadMembers();
            SetEditorMode(false, false);
            ShowEditor(false);
        }

        private void ShowEditor(bool show)
        {
            editorOpen = show;
            if (editorOverlay == null || membersWorkspace == null || membersWorkspace.ColumnStyles.Count < 2) return;
            editorOverlay.Visible = show;
            membersWorkspace.SetColumnSpan(membersListCard, 2);
            membersWorkspace.ColumnStyles[0].Width = 100F;
            membersWorkspace.ColumnStyles[1].Width = 0F;
            if (show)
            {
                CenterEditorCard();
                editorOverlay.BringToFront();
            }
            membersWorkspace.PerformLayout();
        }

        private void MembersWorkspace_Resize(object sender, EventArgs e)
        {
            if (membersWorkspace == null || membersWorkspace.ColumnStyles.Count < 2 || !editorOpen) return;
            membersWorkspace.SetColumnSpan(membersListCard, 2);
            membersWorkspace.ColumnStyles[0].Width = 100F;
            membersWorkspace.ColumnStyles[1].Width = 0F;
        }

        private void MembersStats_Resize(object sender, EventArgs e)
        {
            if (membersStats == null || membersStats.Controls.Count == 0) return;
            int width = Math.Max(120, (membersStats.ClientSize.Width - 24) / 3);
            foreach (Control card in membersStats.Controls) card.Width = width;
        }

        private void InitializeComboBoxes()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Prefer not to say" });
            cmbGender.SelectedIndex = 0;

            cmbMemberType.Items.Clear();
            cmbMemberType.Items.AddRange(new object[] { "Student", "Faculty" });
            cmbMemberType.Text = "Student";

            cmbDepartment.Items.Clear();
            cmbDepartment.Items.AddRange(new object[] { "Engineering", "Science", "Arts", "Commerce", "Medical" });
            cmbDepartment.Text = string.Empty;

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive", "Suspended" });
            cmbStatus.SelectedItem = "Active";
        }

        private void LoadMembers()
        {
            if (lblListState == null) return;
            SetListState("Loading members...", false);
            lblListState.Refresh();
            btnRefresh.Enabled = false;
            try
            {
                List<Member> loaded = memberService.GetAll() ?? new List<Member>();
                currentMembers.Clear();
                currentMembers.AddRange(loaded);
                UpdateTypeFilter();
                UpdateStatistics();
                currentPage = 1;
                ApplyFilters();
            }
            catch (Exception exception)
            {
                SetListState("Members could not be loaded.\r\n" + exception.Message, true);
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private void UpdateTypeFilter()
        {
            string selected = Convert.ToString(cmbTypeFilter.SelectedItem);
            cmbTypeFilter.SelectedIndexChanged -= SearchCriteriaChanged;
            cmbTypeFilter.Items.Clear();
            cmbTypeFilter.Items.Add("All Member Types");
            foreach (string memberType in currentMembers.Select(member => member.MemberType).Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value))
                cmbTypeFilter.Items.Add(memberType);
            int selectedIndex = cmbTypeFilter.Items.IndexOf(selected);
            cmbTypeFilter.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
            cmbTypeFilter.SelectedIndexChanged += SearchCriteriaChanged;
        }

        private void UpdateStatistics()
        {
            lblTotalCount.Value = currentMembers.Count.ToString("N0");
            lblActiveCount.Value = currentMembers.Count(member => IsStatus(member, "Active")).ToString("N0");
            lblInactiveCount.Value = currentMembers.Count(member => IsStatus(member, "Inactive")).ToString("N0");
        }

        private static bool IsStatus(Member member, string status)
        {
            return member != null && string.Equals(member.Status, status, StringComparison.OrdinalIgnoreCase);
        }

        private void MembersToolbar_Resize(object sender, EventArgs e)
        {
            if (membersToolbar == null || txtSearch == null || cmbTypeFilter == null || cmbStatusFilter == null || btnRefresh == null || btnAddMember == null) return;
            if (btnToolbarEdit == null || btnToolbarDelete == null || btnToolbarClear == null || btnSearch == null) return;
            int width = membersToolbar.ClientSize.Width;
            cmbStatusFilter.Location = new Point(width - cmbStatusFilter.Width - 8, 8);
            cmbTypeFilter.Location = new Point(cmbStatusFilter.Left - cmbTypeFilter.Width - 7, 8);
            btnSearch.Location = new Point(cmbTypeFilter.Left - btnSearch.Width - 7, 8);
            txtSearch.Location = new Point(8, 8);
            txtSearch.Width = Math.Max(120, btnSearch.Left - 15);
            lblFilterSummary.Location = new Point(8, 58);

            int right = width - 8;
            foreach (Control button in new Control[] { btnToolbarClear, btnToolbarDelete, btnToolbarEdit, btnAddMember, btnRefresh })
            {
                if (!button.Visible) continue;
                button.Location = new Point(right - button.Width, 50);
                right = button.Left - 6;
            }
        }

        private void MembersForm_Resize(object sender, EventArgs e)
        {
            MembersStats_Resize(membersStats, EventArgs.Empty);
        }

        private void SearchCriteriaChanged(object sender, EventArgs e)
        {
            currentPage = 1;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (dgvMembers == null || cmbTypeFilter == null || cmbStatusFilter == null) return;
            string term = txtSearch.Text.Trim();
            string memberType = Convert.ToString(cmbTypeFilter.SelectedItem);
            string status = Convert.ToString(cmbStatusFilter.SelectedItem);

            List<Member> filtered = currentMembers.Where(member =>
                (term.Length == 0 || Contains(member.MemberNumber, term) || Contains(member.FullName, term) || Contains(member.Email, term)) &&
                (string.IsNullOrEmpty(memberType) || memberType == "All Member Types" || string.Equals(member.MemberType, memberType, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(status) || status == "All Statuses" || string.Equals(member.Status, status, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            lblFilterSummary.Text = filtered.Count.ToString("N0") + (filtered.Count == 1 ? " member" : " members");
            RenderCurrentPage(filtered);
        }

        private static bool Contains(string source, string value)
        {
            return !string.IsNullOrEmpty(source) && source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void RenderCurrentPage(List<Member> filtered)
        {
            int pageCount = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)pageSize));
            currentPage = Math.Max(1, Math.Min(currentPage, pageCount));
            List<Member> pageRows = filtered.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            dgvMembers.Rows.Clear();
            foreach (Member member in pageRows)
            {
                string removeAction = !IsStatus(member, "Inactive") && UserSession.HasPermission("MEMBER_DELETE")
                    ? "Remove Member"
                    : string.Empty;
                int row = dgvMembers.Rows.Add(
                    member.MemberNumber ?? string.Empty,
                    member.FullName,
                    member.Gender ?? string.Empty,
                    member.Email ?? string.Empty,
                    member.Status ?? string.Empty,
                    member.RegistrationDate.ToString("yyyy-MM-dd"),
                    member.ContactNumber ?? string.Empty,
                    "View",
                    UserSession.HasPermission("MEMBER_UPDATE") ? "Edit" : string.Empty,
                    removeAction);
                dgvMembers.Rows[row].Tag = member;
            }

            if (filtered.Count == 0)
            {
                string message = currentMembers.Count == 0 ? "No members found\r\nAdd a new member to get started." : "No members found\r\nTry adjusting your search criteria or filters.";
                SetListState(message, false);
            }
            else
            {
                pnlListState.Visible = false;
                dgvMembers.Visible = true;
            }

            lblPageInfo.Text = filtered.Count == 0
                ? "Showing 0 members"
                : "Showing " + ((currentPage - 1) * pageSize + 1) + " to " + Math.Min(currentPage * pageSize, filtered.Count) + " of " + filtered.Count;
            btnPrevious.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < pageCount;
            UpdatePageButtons(pageCount);
        }

        private void UpdatePageButtons(int pageCount)
        {
            int start = Math.Max(1, Math.Min(currentPage - 2, pageCount - pageNumberButtons.Count + 1));
            for (int i = 0; i < pageNumberButtons.Count; i++)
            {
                Button button = pageNumberButtons[i];
                int page = start + i;
                button.Visible = page <= pageCount;
                button.Tag = page;
                button.Text = page.ToString();
                bool current = page == currentPage;
                button.BackColor = current ? UiTheme.Gold : Color.White;
                button.ForeColor = UiTheme.Navy;
                button.FlatAppearance.BorderColor = current ? UiTheme.Gold : UiTheme.Border;
            }
        }

        private void PageNumberButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null || !(button.Tag is int)) return;
            currentPage = (int)button.Tag;
            ApplyFilters();
        }

        private void SetListState(string message, bool retry)
        {
            lblListState.Text = message;
            btnRetry.Visible = retry;
            pnlListState.Visible = true;
            pnlListState.BringToFront();
            dgvMembers.Visible = false;
        }

        private Member ReadForm()
        {
            return new Member
            {
                MemberId = selectedMemberId,
                MemberNumber = txtMemberNumber.Text.Trim(),
                FirstName = txtFirstName.Text.Trim(),
                MiddleName = txtMiddleName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Gender = Convert.ToString(cmbGender.SelectedItem),
                MemberType = cmbMemberType.Text.Trim(),
                Department = cmbDepartment.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                ContactNumber = txtContactNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RegistrationDate = dtpRegistrationDate.Value.Date,
                Status = Convert.ToString(cmbStatus.SelectedItem)
            };
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtMemberNumber.Text)) return ShowValidation("Member number is required.", txtMemberNumber);
            if (string.IsNullOrWhiteSpace(txtFirstName.Text)) return ShowValidation("First name is required.", txtFirstName);
            if (string.IsNullOrWhiteSpace(txtLastName.Text)) return ShowValidation("Last name is required.", txtLastName);
            if (string.IsNullOrWhiteSpace(cmbMemberType.Text)) return ShowValidation("Member type is required.", cmbMemberType);
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                try { new MailAddress(txtEmail.Text.Trim()); }
                catch (FormatException) { return ShowValidation("Enter a valid email address.", txtEmail); }
            }
            if (cmbStatus.SelectedItem == null) return ShowValidation("Select a member status.", cmbStatus);
            return true;
        }

        private static bool ShowValidation(string message, Control control)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            ApplyFilters();
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            if (!UserSession.HasPermission("MEMBER_CREATE")) return;
            ClearFields();
            SetNextMemberNumber();
            ShowEditor(true);
            txtFirstName.Focus();
        }

        private void SetNextMemberNumber()
        {
            string prefix = "MEM-" + DateTime.Today.Year + "-";
            int max = 0;
            foreach (Member member in currentMembers)
            {
                string number = member.MemberNumber ?? string.Empty;
                int dash = number.LastIndexOf('-');
                int value;
                if (number.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && dash >= 0 && int.TryParse(number.Substring(dash + 1), out value) && value > max) max = value;
            }
            txtMemberNumber.Text = prefix + (max + 1).ToString("D4");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;
            try
            {
                memberService.Add(ReadForm());
                ClearFields();
                LoadMembers();
            }
            catch (Exception exception) { DisplayError("Save Member", exception); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMemberId <= 0)
            {
                MessageBox.Show("Choose a member to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateForm()) return;

            try
            {
                Member existing = memberService.GetById(selectedMemberId);
                if (existing == null) throw new InvalidOperationException("The selected member could not be found.");
                Member updated = ReadForm();
                if (!string.Equals(existing.MemberNumber, updated.MemberNumber, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Member number cannot be changed after registration.");
                if (!string.Equals(existing.Status, updated.Status, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Use the member status action to deactivate or reactivate this record.");
                memberService.Update(updated);
                ClearFields();
                LoadMembers();
            }
            catch (Exception exception) { DisplayError("Update Member", exception); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMemberId <= 0) return;
            Member member = currentMembers.FirstOrDefault(item => item.MemberId == selectedMemberId);
            if (member != null) DeactivateMember(member);
        }

        private void DeactivateMember(Member member)
        {
            if (member == null || !UserSession.HasPermission("MEMBER_DELETE")) return;
            if (MessageBox.Show("Remove " + member.FullName + " from the active member list? Historical loan records will be preserved.", "Confirm Remove Member", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                memberService.Deactivate(member.MemberId);
                ClearFields();
                LoadMembers();
            }
            catch (Exception exception) { DisplayError("Remove Member", exception); }
        }

        private void ReactivateSelectedMember()
        {
            Member member = currentMembers.FirstOrDefault(item => item.MemberId == selectedMemberId);
            if (member != null) ReactivateMember(member);
        }

        private void ReactivateMember(Member member)
        {
            if (member == null || !UserSession.HasPermission("MEMBER_UPDATE")) return;
            if (MessageBox.Show("Reactivate " + member.FullName + "?", "Confirm Reactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                Member updated = memberService.GetById(member.MemberId);
                if (updated == null) throw new InvalidOperationException("The selected member could not be found.");
                updated.Status = "Active";
                memberService.Update(updated);
                ClearFields();
                LoadMembers();
            }
            catch (Exception exception) { DisplayError("Reactivate Member", exception); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); SetNextMemberNumber(); ShowEditor(true); }

        private void ClearFields()
        {
            selectedMemberId = 0;
            selectedMemberStatus = string.Empty;
            txtMemberNumber.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            cmbGender.SelectedIndex = cmbGender.Items.Count > 0 ? 0 : -1;
            cmbMemberType.Text = "Student";
            cmbDepartment.Text = string.Empty;
            txtEmail.Clear();
            txtContactNumber.Clear();
            txtAddress.Clear();
            dtpRegistrationDate.Value = DateTime.Today;
            cmbStatus.SelectedItem = "Active";
            dgvMembers.ClearSelection();
            UpdateMemberSummary(null);
            SetEditorMode(false, false);
            ShowEditor(false);
        }

        private void SetEditorMode(bool editing, bool viewOnly)
        {
            bool hasMember = selectedMemberId > 0;
            bool isInactive = string.Equals(selectedMemberStatus, "Inactive", StringComparison.OrdinalIgnoreCase);
            bool canCreate = UserSession.HasPermission("MEMBER_CREATE");
            bool canUpdate = UserSession.HasPermission("MEMBER_UPDATE");
            bool canDeactivate = UserSession.HasPermission("MEMBER_DELETE");

            btnSave.Visible = !hasMember && !viewOnly && canCreate;
            btnUpdate.Visible = hasMember && editing && canUpdate;
            btnDelete.Visible = hasMember && editing && !isInactive && canDeactivate;
            btnReactivate.Visible = hasMember && editing && isInactive && canUpdate;
            btnViewEdit.Visible = hasMember && viewOnly && canUpdate;
            btnClear.Visible = !viewOnly;
            btnCancel.Visible = true;

            lblMemberFormTitle.Text = viewOnly ? "View Member" : (editing ? "Edit Member" : "Add Member");
            txtMemberNumber.ReadOnly = true;
            cmbStatus.Enabled = !viewOnly && !editing;
            SetEditorFieldsEnabled(!viewOnly);
        }

        private void SetEditorFieldsEnabled(bool enabled)
        {
            foreach (Control control in new Control[] { txtFirstName, txtMiddleName, txtLastName, cmbGender, cmbMemberType, cmbDepartment, txtEmail, txtContactNumber, txtAddress, dtpRegistrationDate })
                control.Enabled = enabled;
            txtMemberNumber.Enabled = true;
            cmbStatus.Enabled = enabled && selectedMemberId == 0;
        }

        private void LoadMemberIntoEditor(Member member, bool viewOnly)
        {
            if (member == null) return;
            selectedMemberId = member.MemberId;
            selectedMemberStatus = member.Status ?? string.Empty;
            txtMemberNumber.Text = member.MemberNumber ?? string.Empty;
            txtFirstName.Text = member.FirstName ?? string.Empty;
            txtMiddleName.Text = member.MiddleName ?? string.Empty;
            txtLastName.Text = member.LastName ?? string.Empty;
            SelectComboValue(cmbGender, member.Gender);
            cmbMemberType.Text = member.MemberType ?? string.Empty;
            cmbDepartment.Text = member.Department ?? string.Empty;
            txtEmail.Text = member.Email ?? string.Empty;
            txtContactNumber.Text = member.ContactNumber ?? string.Empty;
            txtAddress.Text = member.Address ?? string.Empty;
            dtpRegistrationDate.Value = member.RegistrationDate < dtpRegistrationDate.MinDate || member.RegistrationDate > dtpRegistrationDate.MaxDate
                ? DateTime.Today
                : member.RegistrationDate;
            SelectComboValue(cmbStatus, member.Status);
            UpdateMemberSummary(member);
            SetEditorMode(!viewOnly, viewOnly);
            ShowEditor(true);
        }

        private static void SelectComboValue(ComboBox combo, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                combo.SelectedIndex = -1;
                return;
            }
            int index = combo.FindStringExact(value);
            if (index < 0 && combo.DropDownStyle != ComboBoxStyle.DropDownList)
            {
                combo.Text = value;
                return;
            }
            if (index < 0)
            {
                combo.Items.Add(value);
                index = combo.Items.Count - 1;
            }
            combo.SelectedIndex = index;
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvMembers.Rows.Count || e.ColumnIndex < 0 || e.ColumnIndex >= dgvMembers.Columns.Count) return;
            Member member = dgvMembers.Rows[e.RowIndex].Tag as Member;
            if (member == null) return;

            string column = dgvMembers.Columns[e.ColumnIndex].Name;
            if (column == "ViewAction")
            {
                LoadMemberIntoEditor(member, true);
                return;
            }
            if (column == "EditAction")
            {
                if (UserSession.HasPermission("MEMBER_UPDATE")) LoadMemberIntoEditor(member, false);
                return;
            }
            if (column == "RemoveAction")
            {
                string action = Convert.ToString(dgvMembers.Rows[e.RowIndex].Cells[e.ColumnIndex].Value);
                if (action == "Remove Member") DeactivateMember(member);
                return;
            }

            LoadMemberIntoEditor(member, true);
        }

        private void dgvMembers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgvMembers.Columns.Count) return;
            if (dgvMembers.Columns[e.ColumnIndex].Name != "Status" || e.Value == null) return;
            string status = Convert.ToString(e.Value);
            e.CellStyle.ForeColor = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ? UiTheme.Success
                : (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase) ? AppTheme.GoldDark : UiTheme.Danger);
            e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        }

        private ThemedButton CreateThemedButton(string text, ThemedButtonStyle style, int width)
        {
            return new ThemedButton { Text = text, ButtonStyle = style, Size = new Size(width, 32), Margin = new Padding(3) };
        }

        private Control BuildMemberSummary()
        {
            TableLayoutPanel table = new TableLayoutPanel
            {
                Name = "tblMemberSummary",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(8, 4, 8, 8),
                BackColor = UiTheme.WarmOffWhite
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            AddSummarySection(table, "Member Details");
            lblSumId = AddSummaryRow(table, "Member ID");
            lblSumName = AddSummaryRow(table, "Full Name");
            lblSumGender = AddSummaryRow(table, "Gender");
            lblSumEmail = AddSummaryRow(table, "Email");
            lblSumStatus = AddSummaryRow(table, "Status");
            lblSumJoin = AddSummaryRow(table, "Join Date");
            AddSummarySection(table, "Borrowing Summary");
            lblSumBorrowed = AddSummaryRow(table, "Total Borrowed");
            lblSumCurrent = AddSummaryRow(table, "Currently Borrowed");
            lblSumFines = AddSummaryRow(table, "Total Fines");
            return table;
        }

        private static void AddSummarySection(TableLayoutPanel table, string caption)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            Label label = new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, ForeColor = UiTheme.Navy, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            table.Controls.Add(label, 0, row);
            table.SetColumnSpan(label, 2);
        }

        private static Label AddSummaryRow(TableLayoutPanel table, string caption)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            table.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = UiTheme.SecondaryText, Font = new Font("Segoe UI", 8.5F) }, 0, row);
            Label value = new Label { Text = Dash, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = UiTheme.Navy, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), AutoEllipsis = true };
            table.Controls.Add(value, 1, row);
            return value;
        }

        private void UpdateMemberSummary(Member member)
        {
            if (lblSumId == null) return;
            lblSumId.Text = member == null || string.IsNullOrEmpty(member.MemberNumber) ? Dash : member.MemberNumber;
            lblSumName.Text = member == null ? Dash : member.FullName;
            lblSumGender.Text = member == null || string.IsNullOrEmpty(member.Gender) ? Dash : member.Gender;
            lblSumEmail.Text = member == null || string.IsNullOrEmpty(member.Email) ? Dash : member.Email;
            lblSumStatus.Text = member == null || string.IsNullOrEmpty(member.Status) ? Dash : member.Status;
            lblSumJoin.Text = member == null ? Dash : member.RegistrationDate.ToString("yyyy-MM-dd");
            lblSumBorrowed.Text = Dash;
            lblSumCurrent.Text = Dash;
            lblSumFines.Text = Dash;
        }

        private void btnToolbarEdit_Click(object sender, EventArgs e)
        {
            if (!UserSession.HasPermission("MEMBER_UPDATE")) return;
            Member member = currentMembers.FirstOrDefault(item => item.MemberId == selectedMemberId);
            if (member == null)
            {
                MessageBox.Show("Choose a member to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            LoadMemberIntoEditor(member, false);
        }

        private void btnToolbarDelete_Click(object sender, EventArgs e)
        {
            if (!UserSession.HasPermission("MEMBER_DELETE")) return;
            Member member = currentMembers.FirstOrDefault(item => item.MemberId == selectedMemberId);
            if (member == null)
            {
                MessageBox.Show("Choose a member to remove.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (IsStatus(member, "Inactive"))
            {
                MessageBox.Show("This member has already been removed. Use Edit, then Reactivate, to restore the member.", "Remove Member", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DeactivateMember(member);
        }

        private void DisplayError(string operation, Exception exception)
        {
            MessageBox.Show(operation + " failed.\r\n\r\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
