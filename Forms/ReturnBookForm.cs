using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class ReturnBookForm : Form
    {
        private readonly LoanService service = new LoanService();
        private readonly DataGridView grid = new DataGridView();
        private readonly TextBox search = new TextBox();
        private readonly Label selectedInfo = new Label(), overdueInfo = new Label();
        private readonly DateTimePicker returnDate = new DateTimePicker();
        private readonly ComboBox condition = new ComboBox();
        private readonly Button process = new Button();
        private readonly Color navy = Color.FromArgb(8,43,91), gold = Color.FromArgb(249,184,31), canvas = Color.FromArgb(243,247,253);
        private List<Loan> records = new List<Loan>();
        private Loan selectedLoan;
        private decimal dailyRate;

        public ReturnBookForm()
        {
            Text = "Return Book"; BackColor = canvas; Font = new Font("Segoe UI", 9.5F); AutoScaleMode = AutoScaleMode.Font; MinimumSize = new Size(800, 550);
            BuildLayout(); Load += (s,e) => Reload();
        }

        private void BuildLayout()
        {
            Label heading = new Label { Text="Return Book", Dock=DockStyle.Top, Height=52, Font=new Font("Segoe UI",18F,FontStyle.Bold), ForeColor=navy, Padding=new Padding(16,6,0,0), TextAlign=ContentAlignment.MiddleLeft };
            Panel toolbar = new Panel { Dock=DockStyle.Top, Height=50, Padding=new Padding(12,8,12,8), BackColor=Color.White, BorderStyle=BorderStyle.FixedSingle };
            search.Dock=DockStyle.Left; search.Width=340; search.Font=new Font("Segoe UI",10F); search.BorderStyle=BorderStyle.FixedSingle; search.BackColor=Color.White; search.ForeColor=Color.FromArgb(32,43,60); search.TextChanged+=(s,e)=>Reload();
            Button find=new Button { Text="Search", Dock=DockStyle.Left, Width=92, BackColor=navy, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",9F,FontStyle.Bold), UseVisualStyleBackColor=false }; find.FlatAppearance.BorderSize=0; find.Click+=(s,e)=>Reload();
            Button refresh=new Button { Text="Refresh", Dock=DockStyle.Right, Width=92, BackColor=Color.White, ForeColor=navy, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",9F,FontStyle.Bold), UseVisualStyleBackColor=false }; refresh.FlatAppearance.BorderColor=Color.FromArgb(225,230,239); refresh.Click+=(s,e)=>Reload(); toolbar.Controls.Add(refresh); toolbar.Controls.Add(find); toolbar.Controls.Add(search);
            grid.Dock=DockStyle.Fill; grid.ReadOnly=true; grid.AllowUserToAddRows=false; grid.AllowUserToDeleteRows=false; grid.AllowUserToResizeRows=false; grid.RowHeadersVisible=false; grid.MultiSelect=false; grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect; grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill; grid.BackgroundColor=Color.White; grid.BorderStyle=BorderStyle.None; grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal; grid.GridColor=Color.FromArgb(225,230,239); grid.ColumnHeadersHeight=36; grid.RowTemplate.Height=32; grid.ColumnHeadersDefaultCellStyle.BackColor=navy; grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White; grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",9F,FontStyle.Bold); grid.ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft; grid.DefaultCellStyle.Font=new Font("Segoe UI",9F); grid.DefaultCellStyle.ForeColor=Color.FromArgb(32,43,60); grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(244,231,198); grid.DefaultCellStyle.SelectionForeColor=navy; grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(248,249,252); grid.EnableHeadersVisualStyles=false; grid.CellClick+=Grid_CellClick;
            grid.Columns.Add("LoanId","Loan ID"); grid.Columns.Add("Member","Member"); grid.Columns.Add("Book","Book Title / ISBN"); grid.Columns.Add("CopyNo","Copy No."); grid.Columns.Add("Borrowed","Borrowed"); grid.Columns.Add("Due","Due Date"); grid.Columns.Add("Overdue","Status"); grid.Columns.Add(new DataGridViewButtonColumn { Name="ReturnAction", HeaderText="Action", Text="Return", UseColumnTextForButtonValue=true });
            Panel editor=new Panel { Dock=DockStyle.Right, Width=320, BackColor=Color.White, Padding=new Padding(16), BorderStyle=BorderStyle.FixedSingle };
            selectedInfo.Dock=DockStyle.Top; selectedInfo.Height=104; selectedInfo.ForeColor=navy; selectedInfo.Font=new Font("Segoe UI",9.5F); selectedInfo.AutoEllipsis=true; selectedInfo.Text="Select an active loan to review its return.";
            Label dateLabel=new Label { Text="Return date", Dock=DockStyle.Top, Height=26, ForeColor=navy, Font=new Font("Segoe UI",9F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft }; returnDate.Dock=DockStyle.Top; returnDate.Height=30; returnDate.Font=new Font("Segoe UI",9.5F); returnDate.Value=DateTime.Now;
            Label conditionLabel=new Label { Text="Book condition", Dock=DockStyle.Top, Height=26, ForeColor=navy, Font=new Font("Segoe UI",9F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft }; condition.DropDownStyle=ComboBoxStyle.DropDownList; condition.FlatStyle=FlatStyle.Standard; condition.Font=new Font("Segoe UI",9.5F); condition.BackColor=Color.White; condition.ForeColor=Color.FromArgb(32,43,60); condition.Height=30; condition.Items.AddRange(new object[]{"Good","Fair","Damaged","Lost"}); condition.SelectedIndex=0; condition.Dock=DockStyle.Top; condition.SelectedIndexChanged+=(s,e)=>UpdatePreview(); returnDate.ValueChanged+=(s,e)=>UpdatePreview();
            overdueInfo.Dock=DockStyle.Top; overdueInfo.Height=60; overdueInfo.ForeColor=navy; overdueInfo.Font=new Font("Segoe UI",9.5F); overdueInfo.AutoEllipsis=true;
            process.Text="Confirm Return"; process.Dock=DockStyle.Bottom; process.Height=40; process.BackColor=gold; process.ForeColor=navy; process.FlatStyle=FlatStyle.Flat; process.Font=new Font("Segoe UI",9F,FontStyle.Bold); process.UseVisualStyleBackColor=false; process.FlatAppearance.BorderSize=0; process.Enabled=false; process.Click+=Process_Click;
            editor.Controls.Add(process); editor.Controls.Add(overdueInfo); editor.Controls.Add(condition); editor.Controls.Add(conditionLabel); editor.Controls.Add(returnDate); editor.Controls.Add(dateLabel); editor.Controls.Add(selectedInfo);
            Controls.Add(grid); Controls.Add(editor); Controls.Add(toolbar); Controls.Add(heading);
        }

        private void Reload()
        {
            try { UserSession.RequirePermission("LOAN_RETURN"); records=service.GetReturnableLoans(search.Text); dailyRate=service.GetDailyPenaltyRate(); grid.Rows.Clear(); foreach(Loan loan in records) { int days=LoanService.CalculateOverdueDays(loan.DueDate,DateTime.Today); int i=grid.Rows.Add(loan.LoanId,loan.MemberName,loan.BookTitle+" / "+loan.ISBN,loan.AccessionNumber,loan.BorrowDate.ToString("d"),loan.DueDate.ToString("d"),days>0?days+" days overdue":"On time"); grid.Rows[i].Tag=loan; } }
            catch(Exception ex) { MessageBox.Show("Could not load returnable loans or penalty setting.\n\n"+ex.Message,"Return Book",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ReturnBookForm
            // 
            this.ClientSize = new System.Drawing.Size(1084, 492);
            this.Name = "ReturnBookForm";
            this.ResumeLayout(false);

        }

        private void Grid_CellClick(object sender,DataGridViewCellEventArgs e) { if(e.RowIndex<0)return; selectedLoan=grid.Rows[e.RowIndex].Tag as Loan; if(selectedLoan==null)return; selectedInfo.Text="Member: "+selectedLoan.MemberName+"\r\nLoan #"+selectedLoan.LoanId+"\r\nBook: "+selectedLoan.BookTitle+"\r\nCopy: "+selectedLoan.AccessionNumber+"\r\nISBN: "+selectedLoan.ISBN; process.Enabled=true; UpdatePreview(); }
        private void UpdatePreview() { if(selectedLoan==null)return; int days=LoanService.CalculateOverdueDays(selectedLoan.DueDate,returnDate.Value); decimal amount=LoanService.CalculatePenalty(dailyRate,days); overdueInfo.Text="Overdue days: "+days+"\r\nDaily rate: "+dailyRate.ToString("C2")+"\r\nPenalty: "+amount.ToString("C2"); }
        private void Process_Click(object sender,EventArgs e) { if(selectedLoan==null)return; if(MessageBox.Show("Process return for "+selectedLoan.BookTitle+" ("+selectedLoan.AccessionNumber+")?","Confirm Return",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return; try { service.Return(selectedLoan.LoanId,returnDate.Value,Convert.ToString(condition.SelectedItem),string.Empty); MessageBox.Show("Book return processed.","Return Book",MessageBoxButtons.OK,MessageBoxIcon.Information); selectedLoan=null; process.Enabled=false; selectedInfo.Text="Select an active loan to review its return."; Reload(); } catch(Exception ex) { MessageBox.Show("Return failed.\r\n\r\n"+ex.Message,"Return Book",MessageBoxButtons.OK,MessageBoxIcon.Warning); } }
    }
}
