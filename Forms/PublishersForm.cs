using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem
{
    public partial class PublishersForm : Form
    {
        private readonly PublisherService publisherService = new PublisherService(new PublisherRepository());
        private List<Publisher> publishers = new List<Publisher>();

        public PublishersForm()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) { SearchPublishers(false); }

        private void PublishersForm_Load(object sender, EventArgs e) { LoadPublishers(); }

        private void LoadPublishers()
        {
            try { publishers = publisherService.GetAll(); RefreshDataGrid(); }
            catch (Exception exception) { DisplayError("Load Publishers", exception); }
        }

        private void RefreshDataGrid()
        {
            dgvPublishers.DataSource = null;
            dgvPublishers.Rows.Clear();
            if (publishers.Count == 0)
            {
                dgvPublishers.Rows.Add("No publishers available. Click 'Add Publisher' to create a new entry.");
                return;
            }
            foreach (Publisher publisher in publishers)
                dgvPublishers.Rows.Add(publisher.PublisherId, publisher.PublisherName, publisher.ContactPerson, publisher.Email, publisher.Phone, publisher.Address, publisher.Website);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchPublishers(true);
        }

        private void SearchPublishers(bool notify)
        {
            try
            {
                publishers = string.IsNullOrWhiteSpace(txtSearch.Text) ? publisherService.GetAll() : publisherService.Search(txtSearch.Text.Trim());
                RefreshDataGrid();
                if (notify && publishers.Count == 0) MessageBox.Show("No publishers found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) { DisplayError("Search Publishers", exception); }
        }

        private void btnAddPublisher_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Form cleared and ready for a new publisher.", "Add Publisher", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Publisher publisher = ReadForm();
            if (publisher == null) return;
            try
            {
                publisherService.Add(publisher);
                MessageBox.Show("Publisher saved successfully.", "Publishers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadPublishers();
            }
            catch (Exception exception) { DisplayError("Save Publisher", exception); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Publisher selected = GetSelectedPublisher();
            if (selected == null)
            {
                MessageBox.Show("Please select a publisher to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Publisher publisher = ReadForm();
            if (publisher == null) return;
            publisher.PublisherId = selected.PublisherId;
            publisher.Status = selected.Status;
            try
            {
                publisherService.Update(publisher);
                MessageBox.Show("Publisher updated successfully.", "Publishers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadPublishers();
            }
            catch (Exception exception) { DisplayError("Update Publisher", exception); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Publisher selected = GetSelectedPublisher();
            if (selected == null)
            {
                MessageBox.Show("Please select a publisher to deactivate.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Deactivate the selected publisher?", "Confirm Deactivate", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                publisherService.Deactivate(selected.PublisherId);
                MessageBox.Show("Publisher deactivated successfully.", "Publishers", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPublishers();
            }
            catch (Exception exception) { DisplayError("Deactivate Publisher", exception); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void dgvPublishers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Publisher selected = GetPublisherAt(e.RowIndex);
            if (selected == null) return;
            txtPublisherName.Text = selected.PublisherName;
            txtContactPerson.Text = selected.ContactPerson;
            txtEmail.Text = selected.Email;
            txtPhone.Text = selected.Phone;
            txtAddress.Text = selected.Address;
            txtWebsite.Text = selected.Website;
        }

        private Publisher ReadForm()
        {
            if (string.IsNullOrWhiteSpace(txtPublisherName.Text))
            {
                MessageBox.Show("Publisher name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return new Publisher
            {
                PublisherName = txtPublisherName.Text.Trim(), ContactPerson = txtContactPerson.Text.Trim(),
                Email = txtEmail.Text.Trim(), Phone = txtPhone.Text.Trim(), Address = txtAddress.Text.Trim(), Website = txtWebsite.Text.Trim()
            };
        }

        private Publisher GetSelectedPublisher() { return dgvPublishers.SelectedRows.Count == 0 ? null : GetPublisherAt(dgvPublishers.SelectedRows[0].Index); }
        private Publisher GetPublisherAt(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvPublishers.Rows.Count) return null;
            int id;
            if (!int.TryParse(Convert.ToString(dgvPublishers.Rows[rowIndex].Cells[0].Value), out id)) return null;
            return publishers.Find(item => item.PublisherId == id);
        }
        private void ClearFields()
        {
            txtPublisherName.Clear(); txtContactPerson.Clear(); txtEmail.Clear(); txtPhone.Clear(); txtAddress.Clear(); txtWebsite.Clear();
            dgvPublishers.ClearSelection(); txtPublisherName.Focus();
        }
        private void DisplayError(string operation, Exception exception)
        {
            MessageBox.Show(operation + " failed.\n\n" + exception.Message, operation, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
