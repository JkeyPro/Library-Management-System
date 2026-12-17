using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public class ActivityLogsForm : Form
    {
        private readonly ActivityLogService service = new ActivityLogService(new ActivityLogRepository());
        private readonly DataGridView grid = new DataGridView();
        private readonly TextBox search = new TextBox();
        private readonly ComboBox action = new ComboBox();
        private readonly DateTimePicker from = new DateTimePicker(), through = new DateTimePicker();
        private readonly CheckBox useFrom = new CheckBox(), useThrough = new CheckBox();
        private readonly Label pageLabel = new Label();
        private readonly Button previous = new Button(), next = new Button();
        private int page, pageSize = 50, total;
        private readonly Color navy = Color.FromArgb(8,43,91), gold = Color.FromArgb(249,184,31), canvas = Color.FromArgb(243,247,253);

        public ActivityLogsForm()
        {
            Text="Activity Logs"; BackColor=canvas; Font=new Font("Segoe UI",9.5F); AutoScaleMode=AutoScaleMode.Font; MinimumSize=new Size(850,560);
            BuildLayout(); Load+=(s,e)=>LoadActionsAndRows();
        }
        private void BuildLayout()
        {
            Label title=new Label { Text="Activity Logs", Dock=DockStyle.Top, Height=52, Padding=new Padding(18,6,0,0), ForeColor=navy, Font=new Font("Segoe UI",19F,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft };
            Panel filters=new Panel { Dock=DockStyle.Top, Height=104, BackColor=Color.White, Padding=new Padding(14,10,14,8), BorderStyle=BorderStyle.FixedSingle };
            search.SetBounds(14,10,260,30); search.Font=new Font("Segoe UI",9.5F); search.BorderStyle=BorderStyle.FixedSingle; search.BackColor=Color.White; search.ForeColor=Color.FromArgb(32,43,60); search.TextChanged+=(s,e)=>{page=0;LoadRows();};
            action.SetBounds(284,10,170,30); action.DropDownStyle=ComboBoxStyle.DropDownList; action.FlatStyle=FlatStyle.Standard; action.Font=new Font("Segoe UI",9.5F); action.BackColor=Color.White; action.ForeColor=Color.FromArgb(32,43,60);
            useFrom.Text="From"; useFrom.SetBounds(464,13,58,24); useFrom.AutoSize=true; useFrom.ForeColor=navy; from.SetBounds(526,10,145,30); from.Format=DateTimePickerFormat.Short; from.Font=new Font("Segoe UI",9.5F);
            useThrough.Text="To"; useThrough.SetBounds(681,13,38,24); useThrough.AutoSize=true; useThrough.ForeColor=navy; through.SetBounds(727,10,145,30); through.Format=DateTimePickerFormat.Short; through.Font=new Font("Segoe UI",9.5F);
            Button refresh=new Button { Text="Refresh", Bounds=new Rectangle(14,54,92,30), BackColor=navy, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",9F,FontStyle.Bold), UseVisualStyleBackColor=false }; refresh.FlatAppearance.BorderSize=0; refresh.Click+=(s,e)=>{page=0;LoadRows();};
            Button find=new Button { Text="Search", Bounds=new Rectangle(114,54,92,30), BackColor=gold, ForeColor=navy, FlatStyle=FlatStyle.Flat, Font=new Font("Segoe UI",9F,FontStyle.Bold), UseVisualStyleBackColor=false }; find.FlatAppearance.BorderSize=0; find.Click+=(s,e)=>{page=0;LoadRows();};
            filters.Controls.AddRange(new Control[]{search,action,useFrom,from,useThrough,through,refresh,find});
            grid.Dock=DockStyle.Fill; grid.ReadOnly=true; grid.AllowUserToAddRows=false; grid.AllowUserToDeleteRows=false; grid.AllowUserToResizeRows=false; grid.RowHeadersVisible=false; grid.MultiSelect=false; grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect; grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill; grid.BackgroundColor=Color.White; grid.BorderStyle=BorderStyle.None; grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal; grid.GridColor=Color.FromArgb(225,230,239); grid.EnableHeadersVisualStyles=false; grid.ColumnHeadersHeight=36; grid.RowTemplate.Height=32; grid.ColumnHeadersDefaultCellStyle.BackColor=navy; grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White; grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",9F,FontStyle.Bold); grid.ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleLeft; grid.DefaultCellStyle.Font=new Font("Segoe UI",9F); grid.DefaultCellStyle.ForeColor=Color.FromArgb(32,43,60); grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(244,231,198); grid.DefaultCellStyle.SelectionForeColor=navy; grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(248,249,252);
            grid.Columns.Add("Time","Date and Time"); grid.Columns.Add("User","User"); grid.Columns.Add("Role","Role"); grid.Columns.Add("Action","Action"); grid.Columns.Add("Description","Description"); grid.Columns.Add("Entity","Related Entity");
            grid.Columns["Time"].FillWeight=105; grid.Columns["User"].FillWeight=90; grid.Columns["Role"].FillWeight=65; grid.Columns["Action"].FillWeight=95; grid.Columns["Description"].FillWeight=180; grid.Columns["Entity"].FillWeight=90;
            Panel footer=new Panel { Dock=DockStyle.Bottom, Height=48, BackColor=Color.White, Padding=new Padding(8,7,8,7), BorderStyle=BorderStyle.FixedSingle };
            previous.Text="‹ Previous"; previous.SetBounds(8,6,95,30); previous.Click+=(s,e)=>{if(page>0){page--;LoadRows();}};
            next.Text="Next ›"; next.SetBounds(110,6,80,30); next.Click+=(s,e)=>{if((page+1)*pageSize<total){page++;LoadRows();}};
            pageLabel.SetBounds(212,11,420,24); pageLabel.ForeColor=Color.FromArgb(91,107,132); pageLabel.TextAlign=ContentAlignment.MiddleLeft;
            previous.Font=new Font("Segoe UI",9F,FontStyle.Bold); previous.FlatStyle=FlatStyle.Flat; previous.FlatAppearance.BorderColor=Color.FromArgb(225,230,239); previous.BackColor=Color.White; previous.ForeColor=navy; previous.UseVisualStyleBackColor=false;
            next.Font=new Font("Segoe UI",9F,FontStyle.Bold); next.FlatStyle=FlatStyle.Flat; next.FlatAppearance.BorderColor=Color.FromArgb(225,230,239); next.BackColor=Color.White; next.ForeColor=navy; next.UseVisualStyleBackColor=false;
            footer.Controls.AddRange(new Control[]{previous,next,pageLabel});
            Controls.Add(grid); Controls.Add(footer); Controls.Add(filters); Controls.Add(title);
        }
        private void LoadActionsAndRows()
        {
            try { UserSession.RequirePermission("ACTIVITY_LOG_VIEW"); action.Items.Clear(); action.Items.Add("All actions"); foreach(string code in service.GetActionCodes()) action.Items.Add(code); action.SelectedIndex=0; LoadRows(); }
            catch(Exception ex) { MessageBox.Show("Activity logs could not be loaded.\r\n\r\n"+ex.Message,"Activity Logs",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }
        private void LoadRows()
        {
            try
            {
                DateTime? start=useFrom.Checked?(DateTime?)from.Value.Date:null; DateTime? end=useThrough.Checked?(DateTime?)through.Value.Date:null;
                string filter=action.SelectedItem==null?"All actions":Convert.ToString(action.SelectedItem);
                total=service.Count(search.Text,start,end,filter); int pages=Math.Max(1,(int)Math.Ceiling(total/(double)pageSize)); if(page>=pages)page=pages-1;
                grid.Rows.Clear(); foreach(ActivityLog item in service.Search(search.Text,start,end,filter,page*pageSize,pageSize))
                    grid.Rows.Add(item.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),string.IsNullOrWhiteSpace(item.DisplayName)?item.Username:item.DisplayName,item.RoleName,item.ActionCode,item.Description,(item.EntityName+" "+item.EntityId).Trim());
                pageLabel.Text="Page "+(page+1)+" of "+pages+"   •   "+total+" records"; previous.Enabled=page>0; next.Enabled=(page+1)*pageSize<total;
            }
            catch(Exception ex) { MessageBox.Show("Activity log search failed.\r\n\r\n"+ex.Message,"Activity Logs",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }
    }
}
