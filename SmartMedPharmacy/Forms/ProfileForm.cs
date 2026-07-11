using System;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;

namespace SmartMedPharmacy.Forms
{
    public partial class ProfileForm : Form
    {
        private readonly CustomerRepository customerRepo = new CustomerRepository();

        public ProfileForm()
        {
            InitializeComponent();
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            txtFullName.Text = Session.CurrentCustomer.FullName;
            txtEmail.Text = Session.CurrentCustomer.Email;
            txtPhone.Text = Session.CurrentCustomer.Phone;
            txtAddress.Text = Session.CurrentCustomer.Address;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Full name cannot be empty.";
                return;
            }

            try
            {
                Session.CurrentCustomer.FullName = txtFullName.Text.Trim();
                Session.CurrentCustomer.Email = txtEmail.Text.Trim();
                Session.CurrentCustomer.Phone = txtPhone.Text.Trim();
                Session.CurrentCustomer.Address = txtAddress.Text.Trim();

                customerRepo.UpdateProfile(Session.CurrentCustomer);

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Profile updated successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error saving profile: " + ex.Message;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
