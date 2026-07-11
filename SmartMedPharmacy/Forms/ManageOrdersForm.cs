using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class ManageOrdersForm : Form
    {
        private readonly OrderRepository orderRepo = new OrderRepository();
        private List<Order> currentList;

        public ManageOrdersForm()
        {
            InitializeComponent();
        }

        private void ManageOrdersForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                currentList = orderRepo.GetAllOrders();

                // Build a lightweight display list (avoid showing the nested Items collection in the grid).
                List<object> displayRows = new List<object>();
                foreach (Order o in currentList)
                {
                    displayRows.Add(new
                    {
                        o.OrderId,
                        o.CustomerName,
                        o.OrderDate,
                        o.Status,
                        o.TotalAmount
                    });
                }

                grid.DataSource = displayRows;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load orders:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || currentList == null) return;
            int rowIndex = grid.CurrentRow.Index;
            if (rowIndex < 0 || rowIndex >= currentList.Count) return;

            Order order = currentList[rowIndex];
            hiddenOrderId = order.OrderId;

            lstItems.Items.Clear();
            foreach (OrderItem item in order.Items)
            {
                lstItems.Items.Add(string.Format("{0} x {1} @ Rs.{2} = Rs.{3}",
                    item.MedicineName, item.Quantity, item.UnitPrice, item.LineTotal));
            }

            cmbStatus.SelectedItem = order.Status;
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (hiddenOrderId == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Select an order first.";
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Choose a status.";
                return;
            }

            try
            {
                orderRepo.UpdateStatus(hiddenOrderId, cmbStatus.SelectedItem.ToString());
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Order status updated.";
                LoadGrid();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error updating status: " + ex.Message;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
