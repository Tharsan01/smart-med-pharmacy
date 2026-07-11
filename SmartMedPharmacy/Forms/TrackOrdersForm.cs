using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class TrackOrdersForm : Form
    {
        private readonly OrderRepository orderRepo = new OrderRepository();
        private List<Order> myOrders;

        public TrackOrdersForm()
        {
            InitializeComponent();
        }

        private void TrackOrdersForm_Load(object sender, EventArgs e)
        {
            try
            {
                myOrders = orderRepo.GetOrdersByCustomer(Session.CurrentCustomer.Id);

                List<object> rows = new List<object>();
                foreach (Order o in myOrders)
                {
                    rows.Add(new
                    {
                        o.OrderId,
                        Date = o.OrderDate.ToShortDateString(),
                        o.Status,
                        Total = o.TotalAmount
                    });
                }
                grid.DataSource = rows;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your orders:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || myOrders == null) return;
            int index = grid.CurrentRow.Index;
            if (index < 0 || index >= myOrders.Count) return;

            lstItems.Items.Clear();
            foreach (OrderItem item in myOrders[index].Items)
            {
                lstItems.Items.Add(string.Format("{0} x {1} @ Rs.{2:N2} = Rs.{3:N2}",
                    item.MedicineName, item.Quantity, item.UnitPrice, item.LineTotal));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
