using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class PublishersForm : Form
    {
        private List<PublisherEntry> tempPublishers = new List<PublisherEntry>();
        private readonly PublisherService publisherService = new PublisherService();
        private int nextPublisherId = 1;

        public PublishersForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void PublishersForm_Load(object sender, EventArgs e)
        {
            // Initialize the form
            DisplayEmptyState();
        }

        private void DisplayEmptyState()
        {
            // Display empty state message
            dgvPublishers.DataSource = null;
            dgvPublishers.Rows.Clear();
            dgvPublishers.Rows.Add("No publishers available. Click 'Add Publisher' to create a new entry.");
        }

        private void RefreshDataGrid()
        {
            // Refresh the DataGridView with current publishers
            dgvPublishers.DataSource = null;
            dgvPublishers.Rows.Clear();

            if (tempPublishers.Count == 0)
            {
                DisplayEmptyState();
            }
            else
            {
                foreach (PublisherEntry publisher in tempPublishers)
                {
                    dgvPublishers.Rows.Add(
                        publisher.PublisherId,
                        publisher.PublisherName,
                        publisher.ContactPerson,
                        publisher.Email,
                        publisher.Phone,
                        publisher.Address,
                        publisher.Website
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
            dgvPublishers.DataSource = null;
            dgvPublishers.Rows.Clear();

            bool found = false;
            foreach (PublisherEntry publisher in tempPublishers)
            {
                if (publisher.PublisherName.ToLower().Contains(searchTerm) || 
                    publisher.ContactPerson.ToLower().Contains(searchTerm) ||
                    publisher.Email.ToLower().Contains(searchTerm) ||
                    publisher.Phone.ToLower().Contains(searchTerm) ||
                    publisher.Address.ToLower().Contains(searchTerm))
                {
                    dgvPublishers.Rows.Add(
                        publisher.PublisherId,
                        publisher.PublisherName,
                        publisher.ContactPerson,
                        publisher.Email,
                        publisher.Phone,
                        publisher.Address,
                        publisher.Website
                    );
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No publishers found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshDataGrid();
            }
        }

        private void btnAddPublisher_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Form cleared and ready for new publisher entry.\n\nNote: Changes are temporary and will not persist after closing.", 
                "Add Publisher", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(txtPublisherName.Text))
            {
                MessageBox.Show("Please enter Publisher Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPublisherName.Focus();
                return;
            }

            // Validate email format if provided
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address (e.g., example@domain.com).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // Create new publisher entry
            PublisherEntry newPublisher = new PublisherEntry
            {
                PublisherId = nextPublisherId++,
                PublisherName = txtPublisherName.Text,
                ContactPerson = txtContactPerson.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text,
                Website = txtWebsite.Text
            };

            try
            {
                publisherService.Add(new Publisher
                {
                    PublisherId = newPublisher.PublisherId,
                    PublisherName = newPublisher.PublisherName,
                    ContactPerson = newPublisher.ContactPerson,
                    Email = newPublisher.Email,
                    Phone = newPublisher.Phone,
                    Address = newPublisher.Address,
                    Website = newPublisher.Website
                });
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "Save Publisher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tempPublishers.Add(newPublisher);

            MessageBox.Show("Publisher saved successfully (temporary).\n\nNote: Changes will not persist after closing the application.", 
                "Save Publisher", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            RefreshDataGrid();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPublisherName.Text))
            {
                MessageBox.Show("Please enter Publisher Name to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address (e.g., example@domain.com).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (dgvPublishers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a publisher from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Find the selected publisher and update it
            int selectedRowIndex = dgvPublishers.SelectedRows[0].Index;
            if (selectedRowIndex < tempPublishers.Count)
            {
                PublisherEntry publisher = tempPublishers[selectedRowIndex];
                try
                {
                    publisherService.Update(new Publisher
                    {
                        PublisherId = publisher.PublisherId,
                        PublisherName = txtPublisherName.Text,
                        ContactPerson = txtContactPerson.Text,
                        Email = txtEmail.Text,
                        Phone = txtPhone.Text,
                        Address = txtAddress.Text,
                        Website = txtWebsite.Text
                    });
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message, "Update Publisher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                publisher.PublisherName = txtPublisherName.Text;
                publisher.ContactPerson = txtContactPerson.Text;
                publisher.Email = txtEmail.Text;
                publisher.Phone = txtPhone.Text;
                publisher.Address = txtAddress.Text;
                publisher.Website = txtWebsite.Text;

                MessageBox.Show("Publisher updated successfully (temporary).\n\nNote: Changes will not persist after closing the application.",
                    "Update Publisher", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                RefreshDataGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPublishers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a publisher from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this publisher?\n\nThis action is temporary and cannot be undone until you close the application.", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int selectedRowIndex = dgvPublishers.SelectedRows[0].Index;
                if (selectedRowIndex < tempPublishers.Count)
                {
                    try
                    {
                        publisherService.Delete(tempPublishers[selectedRowIndex].PublisherId);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message, "Delete Publisher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    tempPublishers.RemoveAt(selectedRowIndex);
                    MessageBox.Show("Publisher deleted successfully (temporary).", "Delete Publisher", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            txtPublisherName.Clear();
            txtContactPerson.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtWebsite.Clear();
            txtPublisherName.Focus();
            dgvPublishers.ClearSelection();
        }

        private void dgvPublishers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Load selected publisher into form
            if (e.RowIndex >= 0 && e.RowIndex < tempPublishers.Count)
            {
                PublisherEntry publisher = tempPublishers[e.RowIndex];
                txtPublisherName.Text = publisher.PublisherName;
                txtContactPerson.Text = publisher.ContactPerson;
                txtEmail.Text = publisher.Email;
                txtPhone.Text = publisher.Phone;
                txtAddress.Text = publisher.Address;
                txtWebsite.Text = publisher.Website;
            }
        }

        // Simple class to hold temporary publisher data
        private class PublisherEntry
        {
            public int PublisherId { get; set; }
            public string PublisherName { get; set; }
            public string ContactPerson { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public string Website { get; set; }
        }
    }
}
