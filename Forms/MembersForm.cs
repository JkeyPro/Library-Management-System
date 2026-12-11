using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class MembersForm : Form
    {
        private List<MemberEntry> tempMembers = new List<MemberEntry>();
        private readonly MemberService memberService = new MemberService();
        private int nextMemberId = 1;

        public MembersForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void MembersForm_Load(object sender, EventArgs e)
        {
            // Initialize the form
            InitializeComboBoxes();
            DisplayEmptyState();
        }

        private void InitializeComboBoxes()
        {
            // Add gender options
            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Prefer not to say" });
            cmbGender.SelectedIndex = 0;

            // Add member type options
            cmbMemberType.Items.AddRange(new string[] { "Student", "Faculty" });
            cmbMemberType.SelectedIndex = 0;

            // Add department options (placeholder - should be populated from database)
            cmbDepartment.Items.AddRange(new string[] { "Engineering", "Science", "Arts", "Commerce", "Medical" });
            cmbDepartment.SelectedIndex = 0;

            // Add status options
            cmbStatus.Items.AddRange(new string[] { "Active", "Inactive", "Suspended" });
            cmbStatus.SelectedIndex = 0;
        }

        private void DisplayEmptyState()
        {
            // Display empty state message
            dgvMembers.DataSource = null;
            dgvMembers.Rows.Clear();
            dgvMembers.Rows.Add("No members available. Click 'Add Member' to create a new entry.");
        }

        private void RefreshDataGrid()
        {
            // Refresh the DataGridView with current members
            dgvMembers.DataSource = null;
            dgvMembers.Rows.Clear();

            if (tempMembers.Count == 0)
            {
                DisplayEmptyState();
            }
            else
            {
                foreach (MemberEntry member in tempMembers)
                {
                    string fullName = member.FirstName + " " + member.LastName;
                    if (!string.IsNullOrWhiteSpace(member.MiddleName))
                    {
                        fullName = member.FirstName + " " + member.MiddleName + " " + member.LastName;
                    }

                    dgvMembers.Rows.Add(
                        member.MemberId,
                        member.MemberNumber,
                        fullName,
                        member.Gender,
                        member.MemberType,
                        member.Department,
                        member.Email,
                        member.ContactNumber,
                        member.RegistrationDate.ToShortDateString(),
                        member.Status
                    );
                }
            }
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return true; // Email is optional
            }

            try
            {
                // Basic email validation pattern
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Please enter a search term.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string searchTerm = txtSearch.Text.ToLower();
            dgvMembers.DataSource = null;
            dgvMembers.Rows.Clear();

            bool found = false;
            foreach (MemberEntry member in tempMembers)
            {
                string fullName = member.FirstName + " " + member.LastName;
                if (!string.IsNullOrWhiteSpace(member.MiddleName))
                {
                    fullName = member.FirstName + " " + member.MiddleName + " " + member.LastName;
                }

                if (member.MemberNumber.ToLower().Contains(searchTerm) ||
                    fullName.ToLower().Contains(searchTerm) ||
                    member.Email.ToLower().Contains(searchTerm) ||
                    member.ContactNumber.ToLower().Contains(searchTerm))
                {
                    dgvMembers.Rows.Add(
                        member.MemberId,
                        member.MemberNumber,
                        fullName,
                        member.Gender,
                        member.MemberType,
                        member.Department,
                        member.Email,
                        member.ContactNumber,
                        member.RegistrationDate.ToShortDateString(),
                        member.Status
                    );
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No members found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshDataGrid();
            }
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Form cleared and ready for new member entry.\n\nNote: Changes are temporary and will not persist after closing.", 
                "Add Member", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtMemberNumber.Text))
            {
                MessageBox.Show("Please enter Member Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMemberNumber.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter First Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter Last Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            if (cmbMemberType.SelectedIndex < 0)
            {
                MessageBox.Show("Please select Member Type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMemberType.Focus();
                return;
            }

            if (cmbStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Please select Status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStatus.Focus();
                return;
            }

            // Validate email format if provided
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address (e.g., example@domain.com).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // Create new member entry
            MemberEntry newMember = new MemberEntry
            {
                MemberId = nextMemberId++,
                MemberNumber = txtMemberNumber.Text,
                FirstName = txtFirstName.Text,
                MiddleName = txtMiddleName.Text,
                LastName = txtLastName.Text,
                Gender = cmbGender.SelectedItem?.ToString() ?? "Male",
                MemberType = cmbMemberType.SelectedItem?.ToString() ?? "Student",
                Department = cmbDepartment.SelectedItem?.ToString() ?? "Engineering",
                Email = txtEmail.Text,
                ContactNumber = txtContactNumber.Text,
                Address = txtAddress.Text,
                RegistrationDate = dtpRegistrationDate.Value,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Active"
            };

            try
            {
                memberService.Add(new Member
                {
                    MemberNumber = newMember.MemberNumber,
                    FirstName = newMember.FirstName,
                    MiddleName = newMember.MiddleName,
                    LastName = newMember.LastName,
                    Email = newMember.Email,
                    ContactNumber = newMember.ContactNumber,
                    Status = newMember.Status
                });
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Save Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tempMembers.Add(newMember);
            newMember.SharedRecord = TemporaryLibraryData.Members.Find(item => item.MemberNumber == newMember.MemberNumber);

            MessageBox.Show("Member saved successfully (temporary).\n\nNote: Changes will not persist after closing the application.", 
                "Save Member", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            RefreshDataGrid();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMemberNumber.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter Member Number, First Name, and Last Name to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbMemberType.SelectedIndex < 0 || cmbStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Please select Member Type and Status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address (e.g., example@domain.com).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Find the selected member and update it
            int selectedRowIndex = dgvMembers.SelectedRows[0].Index;
            if (selectedRowIndex < tempMembers.Count)
            {
                MemberEntry member = tempMembers[selectedRowIndex];
                if (member.SharedRecord == null)
                {
                    MessageBox.Show("The temporary member record could not be found.", "Update Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string existingMemberNumber = member.SharedRecord.MemberNumber;
                Member updatedMember = new Member
                {
                    MemberNumber = txtMemberNumber.Text.Trim(),
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = txtMiddleName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    ContactNumber = txtContactNumber.Text.Trim(),
                    Status = cmbStatus.SelectedItem?.ToString() ?? "Active"
                };

                try
                {
                    memberService.Update(existingMemberNumber, updatedMember);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Update Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                member.MemberNumber = updatedMember.MemberNumber;
                member.FirstName = updatedMember.FirstName;
                member.MiddleName = updatedMember.MiddleName;
                member.LastName = updatedMember.LastName;
                member.Gender = cmbGender.SelectedItem?.ToString() ?? "Male";
                member.MemberType = cmbMemberType.SelectedItem?.ToString() ?? "Student";
                member.Department = cmbDepartment.SelectedItem?.ToString() ?? "Engineering";
                member.Email = updatedMember.Email;
                member.ContactNumber = updatedMember.ContactNumber;
                member.Address = txtAddress.Text;
                member.RegistrationDate = dtpRegistrationDate.Value;
                member.Status = updatedMember.Status;

                MessageBox.Show("Member updated successfully (temporary).\n\nNote: Changes will not persist after closing the application.",
                    "Update Member", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                RefreshDataGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a member from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this member?\n\nThis action is temporary and cannot be undone until you close the application.", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int selectedRowIndex = dgvMembers.SelectedRows[0].Index;
                if (selectedRowIndex < tempMembers.Count)
                {
                    MemberEntry member = tempMembers[selectedRowIndex];
                    if (member.SharedRecord == null)
                    {
                        MessageBox.Show("The temporary member record could not be found.", "Delete Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        memberService.Delete(member.SharedRecord.MemberNumber);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message, "Delete Member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    tempMembers.RemoveAt(selectedRowIndex);
                    MessageBox.Show("Member deleted successfully (temporary).", "Delete Member", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    RefreshDataGrid();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtMemberNumber.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            cmbGender.SelectedIndex = 0;
            cmbMemberType.SelectedIndex = 0;
            cmbDepartment.SelectedIndex = 0;
            txtEmail.Clear();
            txtContactNumber.Clear();
            txtAddress.Clear();
            dtpRegistrationDate.Value = DateTime.Now;
            cmbStatus.SelectedIndex = 0;
            txtMemberNumber.Focus();
            dgvMembers.ClearSelection();
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Load selected member into form
            if (e.RowIndex >= 0 && e.RowIndex < tempMembers.Count)
            {
                MemberEntry member = tempMembers[e.RowIndex];
                txtMemberNumber.Text = member.MemberNumber;
                txtFirstName.Text = member.FirstName;
                txtMiddleName.Text = member.MiddleName;
                txtLastName.Text = member.LastName;
                cmbGender.SelectedItem = member.Gender;
                cmbMemberType.SelectedItem = member.MemberType;
                cmbDepartment.SelectedItem = member.Department;
                txtEmail.Text = member.Email;
                txtContactNumber.Text = member.ContactNumber;
                txtAddress.Text = member.Address;
                dtpRegistrationDate.Value = member.RegistrationDate;
                cmbStatus.SelectedItem = member.Status;
            }
        }

        // Simple class to hold temporary member data
        private class MemberEntry
        {
            public int MemberId { get; set; }
            public string MemberNumber { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Gender { get; set; }
            public string MemberType { get; set; }
            public string Department { get; set; }
            public string Email { get; set; }
            public string ContactNumber { get; set; }
            public string Address { get; set; }
            public DateTime RegistrationDate { get; set; }
            public string Status { get; set; }
            public MemberRecord SharedRecord { get; set; }
        }
    }
}
