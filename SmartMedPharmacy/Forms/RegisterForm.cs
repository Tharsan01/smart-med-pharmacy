using System;
using System.Windows.Forms;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly CustomerRepository customerRepo = new CustomerRepository();

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                lblMessage.Text = "Username, password and full name are required.";
                return;
            }

            try
            {
                if (customerRepo.UsernameExists(username))
                {
                    lblMessage.Text = "That username is already taken.";
                    return;
                }

                Customer customer = new Customer(0, username, password, fullName,
                    txtEmail.Text.Trim(), txtPhone.Text.Trim(), txtAddress.Text.Trim());

                customerRepo.Register(customer);

                MessageBox.Show("Registration successful! You can now log in.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
