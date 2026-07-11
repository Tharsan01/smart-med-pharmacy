using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class SearchMedicineForm : Form
    {
        private readonly MedicineRepository medicineRepo = new MedicineRepository();
        private readonly OrderRepository orderRepo = new OrderRepository();

        private List<Medicine> allMedicines;
        private List<Medicine> displayedMedicines;
        private List<OrderItem> cart = new List<OrderItem>();
        private string prescriptionFilePath;

        public SearchMedicineForm()
        {
            InitializeComponent();
        }

        private void SearchMedicineForm_Load(object sender, EventArgs e)
        {
            LoadAllMedicines();
        }

        private void LoadAllMedicines()
        {
            try
            {
                allMedicines = medicineRepo.GetAll();
                displayedMedicines = allMedicines;
                grid.DataSource = displayedMedicines;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load medicines:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtMinPrice.Clear();
            txtMaxPrice.Clear();
            displayedMedicines = allMedicines;
            grid.DataSource = displayedMedicines;
        }

        /// <summary>Keyword linear search, optionally narrowed further by a price range filter.</summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            List<Medicine> results = medicineRepo.LinearSearchByKeyword(allMedicines, txtSearch.Text);

            decimal min, max;
            bool hasMin = decimal.TryParse(txtMinPrice.Text, out min);
            bool hasMax = decimal.TryParse(txtMaxPrice.Text, out max);

            if (hasMin || hasMax)
            {
                if (!hasMin) min = 0;
                if (!hasMax) max = decimal.MaxValue;
                results = medicineRepo.FilterByPriceRange(results, min, max);
            }

            displayedMedicines = results;
            grid.DataSource = displayedMedicines;
            lblMessage.ForeColor = System.Drawing.Color.Blue;
            lblMessage.Text = results.Count + " result(s) found.";
        }

        /// <summary>Sorts the full list by name, then performs a binary search for an exact match.</summary>
        private void btnExactNameSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Type the exact medicine name in the search box first.";
                return;
            }

            List<Medicine> sorted = medicineRepo.SortByName(allMedicines);
            Medicine found = medicineRepo.BinarySearchByExactName(sorted, txtSearch.Text);

            if (found == null)
            {
                displayedMedicines = new List<Medicine>();
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "No exact match found.";
            }
            else
            {
                displayedMedicines = new List<Medicine> { found };
                lblMessage.ForeColor = System.Drawing.Color.Blue;
                lblMessage.Text = "Exact match found via binary search.";
            }
            grid.DataSource = displayedMedicines;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Select a medicine from the list first.";
                return;
            }

            Medicine medicine = (Medicine)grid.CurrentRow.DataBoundItem;
            int quantity = (int)numQuantity.Value;

            if (quantity > medicine.Stock)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Only " + medicine.Stock + " unit(s) of " + medicine.Name + " are in stock.";
                return;
            }

            if (medicine.RequiresPrescription && string.IsNullOrEmpty(prescriptionFilePath))
            {
                DialogResult choice = MessageBox.Show(
                    medicine.Name + " requires a prescription. Upload one now?",
                    "Prescription required", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (choice == DialogResult.Yes)
                {
                    using (OpenFileDialog dialog = new OpenFileDialog())
                    {
                        dialog.Filter = "Images and PDF|*.jpg;*.jpeg;*.png;*.pdf";
                        if (dialog.ShowDialog() == DialogResult.OK)
                            prescriptionFilePath = dialog.FileName;
                    }
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "A prescription is required to order " + medicine.Name + ".";
                    return;
                }
            }

            OrderItem existing = cart.Find(i => i.MedicineId == medicine.MedicineId);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new OrderItem
                {
                    MedicineId = medicine.MedicineId,
                    MedicineName = medicine.Name,
                    Quantity = quantity,
                    UnitPrice = medicine.DiscountedPrice
                });
            }

            RefreshCart();
            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = medicine.Name + " added to cart.";
        }

        private void RefreshCart()
        {
            lstCart.Items.Clear();
            decimal total = 0;
            foreach (OrderItem item in cart)
            {
                lstCart.Items.Add(string.Format("{0} x {1} @ Rs.{2:N2} = Rs.{3:N2}",
                    item.MedicineName, item.Quantity, item.UnitPrice, item.LineTotal));
                total += item.LineTotal;
            }
            lblCartTotal.Text = "Cart Total: Rs. " + total.ToString("N2");
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Your cart is empty.";
                return;
            }

            decimal total = 0;
            foreach (OrderItem item in cart) total += item.LineTotal;

            Order order = new Order
            {
                CustomerId = Session.CurrentCustomer.Id,
                Items = cart,
                TotalAmount = total,
                PrescriptionFilePath = prescriptionFilePath
            };

            try
            {
                orderRepo.PlaceOrder(order);
                MessageBox.Show("Order placed successfully! Total: Rs. " + total.ToString("N2"),
                    "Order confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cart = new List<OrderItem>();
                prescriptionFilePath = null;
                RefreshCart();
                LoadAllMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not place order:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
