using System;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AdminRepository adminRepo = new AdminRepository();
        private readonly CustomerRepository customerRepo = new CustomerRepository();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                if (cmbRole.SelectedItem.ToString() == "Admin")
                {
                    Admin admin = adminRepo.ValidateLogin(username, password);
                    if (admin == null)
                    {
                        lblMessage.Text = "Invalid admin credentials.";
                        return;
                    }
                    Session.CurrentAdmin = admin;
                    this.Hide();
                    new AdminDashboardForm().ShowDialog();
                    Session.Clear();
                    this.Show();
                }
                else
                {
                    Customer customer = customerRepo.ValidateLogin(username, password);
                    if (customer == null)
                    {
                        lblMessage.Text = "Invalid customer credentials.";
                        return;
                    }
                    Session.CurrentCustomer = customer;
                    this.Hide();
                    new CustomerDashboardForm().ShowDialog();
                    Session.Clear();
                    this.Show();
                }

                txtUsername.Clear();
                txtPassword.Clear();
                lblMessage.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to the database:\n" + ex.Message,
                    "Connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm form = new RegisterForm();
            form.ShowDialog();
        }
    }
}
