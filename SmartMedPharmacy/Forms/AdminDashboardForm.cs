using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private readonly MedicineRepository medicineRepo = new MedicineRepository();
        private readonly OrderRepository orderRepo = new OrderRepository();

        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            this.Text = "SmartMed Pharmacy - Welcome " + Session.CurrentAdmin.FullName;
            RefreshOverview();
        }

        private void RefreshOverview()
        {
            try
            {
                List<Medicine> medicines = medicineRepo.GetAll();
                int totalStock = 0;
                foreach (Medicine m in medicines) totalStock += m.Stock;

                List<Medicine> expiring = medicineRepo.GetNearExpiryMedicines(medicines);

                lblTotalSales.Text = "Total Sales (Delivered Orders): Rs. " + orderRepo.GetTotalSales().ToString("N2");
                lblStockCount.Text = "Medicines in Stock (units): " + totalStock;
                lblActiveOrders.Text = "Active Orders: " + orderRepo.GetActiveOrderCount();

                if (expiring.Count == 0)
                {
                    lblExpiryAlert.Text = "Expiry alerts: none in the next 30 days.";
                }
                else
                {
                    StringBuilder sb = new StringBuilder("Expiry alerts: ");
                    foreach (Medicine m in expiring) sb.Append(m.Name + "; ");
                    lblExpiryAlert.Text = sb.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load dashboard data:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnManageMedicine_Click(object sender, EventArgs e)
        {
            new ManageMedicineForm().ShowDialog();
            RefreshOverview();
        }

        private void btnManageCustomers_Click(object sender, EventArgs e)
        {
            new ManageCustomersForm().ShowDialog();
            RefreshOverview();
        }

        private void btnManageOrders_Click(object sender, EventArgs e)
        {
            new ManageOrdersForm().ShowDialog();
            RefreshOverview();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm().ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
