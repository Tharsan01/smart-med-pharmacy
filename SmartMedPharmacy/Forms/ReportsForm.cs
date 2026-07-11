using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly MedicineRepository medicineRepo = new MedicineRepository();
        private readonly OrderRepository orderRepo = new OrderRepository();
        private string currentReportName = "report";

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            try
            {
                List<Order> orders = orderRepo.GetAllOrders();
                List<object> rows = new List<object>();
                foreach (Order o in orders)
                {
                    rows.Add(new
                    {
                        o.OrderId,
                        o.CustomerName,
                        Date = o.OrderDate.ToShortDateString(),
                        o.Status,
                        Total = o.TotalAmount
                    });
                }
                grid.DataSource = rows;
                currentReportName = "sales_report";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not build sales report:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStockReport_Click(object sender, EventArgs e)
        {
            try
            {
                List<Medicine> medicines = medicineRepo.GetAll();
                List<object> rows = new List<object>();
                foreach (Medicine m in medicines)
                {
                    rows.Add(new
                    {
                        m.Name,
                        m.Category,
                        m.Stock,
                        m.Price,
                        Expiry = m.ExpiryDate.HasValue ? m.ExpiryDate.Value.ToShortDateString() : "-",
                        NearExpiry = m.IsNearExpiry ? "YES" : "",
                        LowStock = m.Stock < 20 ? "LOW" : ""
                    });
                }
                grid.DataSource = rows;
                currentReportName = "stock_report";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not build stock report:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOrderHistory_Click(object sender, EventArgs e)
        {
            try
            {
                List<Order> orders = orderRepo.GetAllOrders();
                List<object> rows = new List<object>();
                foreach (Order o in orders)
                {
                    foreach (OrderItem item in o.Items)
                    {
                        rows.Add(new
                        {
                            o.CustomerName,
                            o.OrderId,
                            Date = o.OrderDate.ToShortDateString(),
                            item.MedicineName,
                            item.Quantity,
                            item.UnitPrice,
                            LineTotal = item.LineTotal,
                            o.Status
                        });
                    }
                }
                grid.DataSource = rows;
                currentReportName = "customer_order_history";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not build order history:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show("Generate a report first.", "Nothing to export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV file (*.csv)|*.csv";
                dialog.FileName = currentReportName + ".csv";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();

                        // header row
                        for (int i = 0; i < grid.Columns.Count; i++)
                        {
                            sb.Append(grid.Columns[i].HeaderText);
                            if (i < grid.Columns.Count - 1) sb.Append(",");
                        }
                        sb.AppendLine();

                        // data rows
                        foreach (DataGridViewRow row in grid.Rows)
                        {
                            if (row.IsNewRow) continue;
                            for (int i = 0; i < grid.Columns.Count; i++)
                            {
                                object value = row.Cells[i].Value;
                                sb.Append(value == null ? "" : value.ToString().Replace(",", ";"));
                                if (i < grid.Columns.Count - 1) sb.Append(",");
                            }
                            sb.AppendLine();
                        }

                        File.WriteAllText(dialog.FileName, sb.ToString());
                        MessageBox.Show("Report exported successfully. It can be opened directly in Excel.",
                            "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not export report:\n" + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
