using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class ManageCustomersForm : Form
    {
        private readonly CustomerRepository customerRepo = new CustomerRepository();
        private List<Customer> currentList;

        public ManageCustomersForm()
        {
            InitializeComponent();
        }

        private void ManageCustomersForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                currentList = customerRepo.GetAll();
                grid.DataSource = null;
                grid.DataSource = currentList;
                if (grid.Columns["Password"] != null) grid.Columns["Password"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load customers:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) return;

            Customer c = (Customer)grid.CurrentRow.DataBoundItem;
            hiddenCustomerId = c.Id;
            txtFullName.Text = c.FullName;
            txtEmail.Text = c.Email;
            txtPhone.Text = c.Phone;
            txtAddress.Text = c.Address;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (hiddenCustomerId == 0)
            {
                lblMessage.Text = "Select a customer from the list first.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                lblMessage.Text = "Full name cannot be empty.";
                return;
            }

            try
            {
                Customer customer = new Customer(hiddenCustomerId, "", "", txtFullName.Text.Trim(),
                    txtEmail.Text.Trim(), txtPhone.Text.Trim(), txtAddress.Text.Trim());
                customerRepo.UpdateProfile(customer);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Customer updated successfully.";
                LoadGrid();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error updating customer: " + ex.Message;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (hiddenCustomerId == 0)
            {
                lblMessage.Text = "Select a customer from the list first.";
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Delete this customer? This does not delete their past orders.", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                customerRepo.Delete(hiddenCustomerId);
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Customer deleted.";
                hiddenCustomerId = 0;
                LoadGrid();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error deleting customer: " + ex.Message;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
