using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class MainShellForm
    {
        private Panel pnlSidebar;
        private Panel pnlNavigation;
        private Panel pnlContent;
        private Label lblBrand;
        private Label lblUser;
        private Label lblRole;
        private Panel pnlHeader;
        private Label lblHeaderBrand;
        private Label lblHeaderTagline;
        private Label lblHeaderDate;
        private Label lblHeaderWelcome;
        private Label lblHeaderRole;
        private SidebarButton btnLogout;
        private Panel pnlHeaderLine;

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNavigation = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderDate = new System.Windows.Forms.Label();
            this.lblHeaderRole = new System.Windows.Forms.Label();
            this.lblHeaderWelcome = new System.Windows.Forms.Label();
            this.lblHeaderTagline = new System.Windows.Forms.Label();
            this.lblHeaderBrand = new System.Windows.Forms.Label();
            this.pnlHeaderLine = new System.Windows.Forms.Panel();
            this.btnLogout = new LibraryManagementSystem.SidebarButton();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(27)))), ((int)(((byte)(53)))));
            this.pnlSidebar.Controls.Add(this.pnlNavigation);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.lblUser);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlSidebar.Size = new System.Drawing.Size(240, 602);
            this.pnlSidebar.TabIndex = 3;
            // 
            // pnlNavigation
            // 
            this.pnlNavigation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(27)))), ((int)(((byte)(53)))));
            this.pnlNavigation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNavigation.Location = new System.Drawing.Point(0, 128);
            this.pnlNavigation.Name = "pnlNavigation";
            this.pnlNavigation.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.pnlNavigation.Size = new System.Drawing.Size(240, 414);
            this.pnlNavigation.TabIndex = 0;
            // 
            // lblRole
            // 
            this.lblRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(218)))), ((int)(((byte)(238)))));
            this.lblRole.Location = new System.Drawing.Point(0, 104);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(240, 24);
            this.lblRole.TabIndex = 2;
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            this.lblUser.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblUser.Location = new System.Drawing.Point(0, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(100, 23);
            this.lblUser.TabIndex = 3;
            // 
            // lblBrand
            // 
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(168)))), ((int)(((byte)(79)))));
            this.lblBrand.Location = new System.Drawing.Point(0, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(240, 104);
            this.lblBrand.TabIndex = 4;
            this.lblBrand.Text = "BONGA\r\nLMS";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(240, 73);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(16);
            this.pnlContent.Size = new System.Drawing.Size(991, 529);
            this.pnlContent.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.pnlHeader.Controls.Add(this.lblHeaderDate);
            this.pnlHeader.Controls.Add(this.lblHeaderRole);
            this.pnlHeader.Controls.Add(this.lblHeaderWelcome);
            this.pnlHeader.Controls.Add(this.lblHeaderTagline);
            this.pnlHeader.Controls.Add(this.lblHeaderBrand);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(240, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(28, 8, 28, 8);
            this.pnlHeader.Size = new System.Drawing.Size(991, 72);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblHeaderDate
            // 
            this.lblHeaderDate.AutoEllipsis = true;
            this.lblHeaderDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHeaderDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHeaderDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(117)))), ((int)(((byte)(137)))));
            this.lblHeaderDate.Location = new System.Drawing.Point(363, 8);
            this.lblHeaderDate.Name = "lblHeaderDate";
            this.lblHeaderDate.Size = new System.Drawing.Size(270, 56);
            this.lblHeaderDate.TabIndex = 0;
            this.lblHeaderDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderRole
            // 
            this.lblHeaderRole.AutoEllipsis = true;
            this.lblHeaderRole.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHeaderRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblHeaderRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(138)))), ((int)(((byte)(50)))));
            this.lblHeaderRole.Location = new System.Drawing.Point(633, 8);
            this.lblHeaderRole.Name = "lblHeaderRole";
            this.lblHeaderRole.Size = new System.Drawing.Size(100, 56);
            this.lblHeaderRole.TabIndex = 1;
            this.lblHeaderRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHeaderWelcome
            // 
            this.lblHeaderWelcome.AutoEllipsis = true;
            this.lblHeaderWelcome.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHeaderWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblHeaderWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(27)))), ((int)(((byte)(53)))));
            this.lblHeaderWelcome.Location = new System.Drawing.Point(733, 8);
            this.lblHeaderWelcome.Name = "lblHeaderWelcome";
            this.lblHeaderWelcome.Size = new System.Drawing.Size(230, 56);
            this.lblHeaderWelcome.TabIndex = 2;
            this.lblHeaderWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderTagline
            // 
            this.lblHeaderTagline.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHeaderTagline.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHeaderTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(117)))), ((int)(((byte)(137)))));
            this.lblHeaderTagline.Location = new System.Drawing.Point(28, 8);
            this.lblHeaderTagline.Name = "lblHeaderTagline";
            this.lblHeaderTagline.Size = new System.Drawing.Size(240, 56);
            this.lblHeaderTagline.TabIndex = 3;
            this.lblHeaderTagline.Text = "Library Management System";
            this.lblHeaderTagline.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeaderBrand
            // 
            this.lblHeaderBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHeaderBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            this.lblHeaderBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(27)))), ((int)(((byte)(53)))));
            this.lblHeaderBrand.Location = new System.Drawing.Point(28, 8);
            this.lblHeaderBrand.Name = "lblHeaderBrand";
            this.lblHeaderBrand.Size = new System.Drawing.Size(0, 56);
            this.lblHeaderBrand.TabIndex = 4;
            this.lblHeaderBrand.Text = "BONGA_LMS";
            this.lblHeaderBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeaderBrand.Visible = false;
            // 
            // pnlHeaderLine
            // 
            this.pnlHeaderLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(223)))), ((int)(((byte)(207)))));
            this.pnlHeaderLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeaderLine.Location = new System.Drawing.Point(240, 72);
            this.pnlHeaderLine.Name = "pnlHeaderLine";
            this.pnlHeaderLine.Size = new System.Drawing.Size(991, 1);
            this.pnlHeaderLine.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.IconName = "logout";
            this.btnLogout.Location = new System.Drawing.Point(0, 542);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(240, 48);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MainShellForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.ClientSize = new System.Drawing.Size(1231, 602);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeaderLine);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "MainShellForm";
            this.Text = "Bonga LMS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
