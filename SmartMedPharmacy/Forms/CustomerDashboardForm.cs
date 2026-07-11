using System;
using System.Windows.Forms;
using SmartMedPharmacy.Common;

namespace SmartMedPharmacy.Forms
{
    public partial class CustomerDashboardForm : Form
    {
        public CustomerDashboardForm()
        {
            InitializeComponent();
        }

        private void CustomerDashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + Session.CurrentCustomer.FullName + "!";
        }

        private void btnSearchMedicines_Click(object sender, EventArgs e)
        {
            new SearchMedicineForm().ShowDialog();
        }

        private void btnTrackOrders_Click(object sender, EventArgs e)
        {
            new TrackOrdersForm().ShowDialog();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            new ProfileForm().ShowDialog();
            lblWelcome.Text = "Welcome, " + Session.CurrentCustomer.FullName + "!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
