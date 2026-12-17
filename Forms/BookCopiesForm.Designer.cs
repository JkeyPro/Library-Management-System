namespace LibraryManagementSystem
{
    partial class BookCopiesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.ComboBox cmbBook;
        private System.Windows.Forms.Label lblAccessionNumber;
        private System.Windows.Forms.TextBox txtAccessionNumber;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ComboBox cmbCondition;
        private System.Windows.Forms.Label lblAvailability;
        private System.Windows.Forms.ComboBox cmbAvailability;
        private System.Windows.Forms.Label lblAcquisitionDate;
        private System.Windows.Forms.DateTimePicker dtpAcquisitionDate;
        private System.Windows.Forms.Label lblShelfLocation;
        private System.Windows.Forms.TextBox txtShelfLocation;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDeactivate;
        private System.Windows.Forms.DataGridView dgvCopies;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCopyId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccessionNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCondition;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailability;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcquisitionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShelfLocation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblBook = new System.Windows.Forms.Label();
            this.cmbBook = new System.Windows.Forms.ComboBox();
            this.lblAccessionNumber = new System.Windows.Forms.Label();
            this.txtAccessionNumber = new System.Windows.Forms.TextBox();
            this.lblCondition = new System.Windows.Forms.Label();
            this.cmbCondition = new System.Windows.Forms.ComboBox();
            this.lblAvailability = new System.Windows.Forms.Label();
            this.cmbAvailability = new System.Windows.Forms.ComboBox();
            this.lblAcquisitionDate = new System.Windows.Forms.Label();
            this.dtpAcquisitionDate = new System.Windows.Forms.DateTimePicker();
            this.lblShelfLocation = new System.Windows.Forms.Label();
            this.txtShelfLocation = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDeactivate = new System.Windows.Forms.Button();
            this.dgvCopies = new System.Windows.Forms.DataGridView();
            this.colCopyId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBookId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBookTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccessionNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCondition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailability = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcquisitionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShelfLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCopies)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBook
            // 
            this.lblBook.AutoSize = true;
            this.lblBook.Location = new System.Drawing.Point(24, 22);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(72, 17);
            this.lblBook.Text = "Book title";
            // 
            // cmbBook
            // 
            this.cmbBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBook.FormattingEnabled = true;
            this.cmbBook.Location = new System.Drawing.Point(24, 43);
            this.cmbBook.Name = "cmbBook";
            this.cmbBook.Size = new System.Drawing.Size(330, 24);
            this.cmbBook.SelectedIndexChanged += new System.EventHandler(this.cmbBook_SelectedIndexChanged);
            // 
            // lblAccessionNumber
            // 
            this.lblAccessionNumber.AutoSize = true;
            this.lblAccessionNumber.Location = new System.Drawing.Point(375, 22);
            this.lblAccessionNumber.Name = "lblAccessionNumber";
            this.lblAccessionNumber.Size = new System.Drawing.Size(124, 17);
            this.lblAccessionNumber.Text = "Accession number";
            // 
            // txtAccessionNumber
            // 
            this.txtAccessionNumber.Location = new System.Drawing.Point(375, 43);
            this.txtAccessionNumber.Name = "txtAccessionNumber";
            this.txtAccessionNumber.Size = new System.Drawing.Size(190, 22);
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(585, 22);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(67, 17);
            this.lblCondition.Text = "Condition";
            // 
            // cmbCondition
            // 
            this.cmbCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCondition.FormattingEnabled = true;
            this.cmbCondition.Location = new System.Drawing.Point(585, 43);
            this.cmbCondition.Name = "cmbCondition";
            this.cmbCondition.Size = new System.Drawing.Size(150, 24);
            // 
            // lblAvailability
            // 
            this.lblAvailability.AutoSize = true;
            this.lblAvailability.Location = new System.Drawing.Point(755, 22);
            this.lblAvailability.Name = "lblAvailability";
            this.lblAvailability.Size = new System.Drawing.Size(77, 17);
            this.lblAvailability.Text = "Availability";
            // 
            // cmbAvailability
            // 
            this.cmbAvailability.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAvailability.FormattingEnabled = true;
            this.cmbAvailability.Location = new System.Drawing.Point(755, 43);
            this.cmbAvailability.Name = "cmbAvailability";
            this.cmbAvailability.Size = new System.Drawing.Size(180, 24);
            // 
            // lblAcquisitionDate
            // 
            this.lblAcquisitionDate.AutoSize = true;
            this.lblAcquisitionDate.Location = new System.Drawing.Point(24, 88);
            this.lblAcquisitionDate.Name = "lblAcquisitionDate";
            this.lblAcquisitionDate.Size = new System.Drawing.Size(111, 17);
            this.lblAcquisitionDate.Text = "Acquisition date";
            // 
            // dtpAcquisitionDate
            // 
            this.dtpAcquisitionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAcquisitionDate.Location = new System.Drawing.Point(24, 109);
            this.dtpAcquisitionDate.Name = "dtpAcquisitionDate";
            this.dtpAcquisitionDate.ShowCheckBox = true;
            this.dtpAcquisitionDate.Size = new System.Drawing.Size(160, 22);
            // 
            // lblShelfLocation
            // 
            this.lblShelfLocation.AutoSize = true;
            this.lblShelfLocation.Location = new System.Drawing.Point(210, 88);
            this.lblShelfLocation.Name = "lblShelfLocation";
            this.lblShelfLocation.Size = new System.Drawing.Size(99, 17);
            this.lblShelfLocation.Text = "Shelf location";
            // 
            // txtShelfLocation
            // 
            this.txtShelfLocation.Location = new System.Drawing.Point(210, 109);
            this.txtShelfLocation.Name = "txtShelfLocation";
            this.txtShelfLocation.Size = new System.Drawing.Size(180, 22);
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(415, 88);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(45, 17);
            this.lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(415, 109);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(520, 22);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(24, 153);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 32);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(145, 153);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 32);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(266, 153);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 32);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.Location = new System.Drawing.Point(387, 153);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(120, 32);
            this.btnDeactivate.Text = "Retire Copy";
            this.btnDeactivate.UseVisualStyleBackColor = true;
            this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(565, 161);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(53, 17);
            this.lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(625, 158);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(220, 22);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(850, 153);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(85, 32);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dgvCopies
            // 
            this.dgvCopies.AllowUserToAddRows = false;
            this.dgvCopies.AllowUserToDeleteRows = false;
            this.dgvCopies.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCopies.AutoGenerateColumns = false;
            this.dgvCopies.BackgroundColor = System.Drawing.Color.White;
            this.dgvCopies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCopies.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCopyId,
            this.colBookId,
            this.colBookTitle,
            this.colAccessionNumber,
            this.colCondition,
            this.colAvailability,
            this.colAcquisitionDate,
            this.colShelfLocation,
            this.colNotes});
            this.dgvCopies.Location = new System.Drawing.Point(24, 205);
            this.dgvCopies.MultiSelect = false;
            this.dgvCopies.Name = "dgvCopies";
            this.dgvCopies.ReadOnly = true;
            this.dgvCopies.RowHeadersWidth = 51;
            this.dgvCopies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCopies.Size = new System.Drawing.Size(911, 390);
            this.dgvCopies.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCopies_CellClick);
            // columns
            this.colCopyId.DataPropertyName = "BookCopyId";
            this.colCopyId.HeaderText = "Copy ID";
            this.colCopyId.Name = "colCopyId";
            this.colCopyId.Width = 45;
            this.colBookId.DataPropertyName = "BookId";
            this.colBookId.HeaderText = "Book ID";
            this.colBookId.Name = "colBookId";
            this.colBookId.Width = 58;
            this.colBookTitle.DataPropertyName = "BookTitle";
            this.colBookTitle.HeaderText = "Book title";
            this.colBookTitle.Name = "colBookTitle";
            this.colBookTitle.Width = 180;
            this.colAccessionNumber.DataPropertyName = "AccessionNumber";
            this.colAccessionNumber.HeaderText = "Accession number";
            this.colAccessionNumber.Name = "colAccessionNumber";
            this.colAccessionNumber.Width = 130;
            this.colCondition.DataPropertyName = "ConditionCode";
            this.colCondition.HeaderText = "Condition";
            this.colCondition.Name = "colCondition";
            this.colAvailability.DataPropertyName = "AvailabilityStatus";
            this.colAvailability.HeaderText = "Availability";
            this.colAvailability.Name = "colAvailability";
            this.colAvailability.Width = 100;
            this.colAcquisitionDate.DataPropertyName = "AcquisitionDate";
            this.colAcquisitionDate.HeaderText = "Acquisition date";
            this.colAcquisitionDate.Name = "colAcquisitionDate";
            this.colAcquisitionDate.Width = 105;
            this.colShelfLocation.DataPropertyName = "ShelfLocation";
            this.colShelfLocation.HeaderText = "Shelf";
            this.colShelfLocation.Name = "colShelfLocation";
            this.colNotes.DataPropertyName = "Notes";
            this.colNotes.HeaderText = "Notes";
            this.colNotes.Name = "colNotes";
            this.colNotes.Width = 150;
            // 
            // BookCopiesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Controls.Add(this.dgvCopies);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.btnDeactivate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.txtShelfLocation);
            this.Controls.Add(this.lblShelfLocation);
            this.Controls.Add(this.dtpAcquisitionDate);
            this.Controls.Add(this.lblAcquisitionDate);
            this.Controls.Add(this.cmbAvailability);
            this.Controls.Add(this.lblAvailability);
            this.Controls.Add(this.cmbCondition);
            this.Controls.Add(this.lblCondition);
            this.Controls.Add(this.txtAccessionNumber);
            this.Controls.Add(this.lblAccessionNumber);
            this.Controls.Add(this.cmbBook);
            this.Controls.Add(this.lblBook);
            this.MinimumSize = new System.Drawing.Size(976, 659);
            this.Name = "BookCopiesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Book Copies";
            this.Load += new System.EventHandler(this.BookCopiesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCopies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
