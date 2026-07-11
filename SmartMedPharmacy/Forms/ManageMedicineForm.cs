using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Forms
{
    public partial class ManageMedicineForm : Form
    {
        private readonly MedicineRepository medicineRepo = new MedicineRepository();
        private List<Medicine> currentList;

        public ManageMedicineForm()
        {
            InitializeComponent();
        }

        private void ManageMedicineForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                currentList = medicineRepo.GetAll();
                grid.DataSource = null;
                grid.DataSource = currentList;

                if (grid.Columns["Dosage"] != null) { }
                HideTechnicalColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load medicines:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HideTechnicalColumns()
        {
            string[] hidden = { "IsNearExpiry", "DiscountedPrice" };
            foreach (string col in hidden)
                if (grid.Columns[col] != null) grid.Columns[col].Visible = false;
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem == null) return;

            Medicine m = (Medicine)grid.CurrentRow.DataBoundItem;
            hiddenMedicineId = m.MedicineId;
            txtName.Text = m.Name;
            txtCategory.Text = m.Category;
            txtDosage.Text = m.Dosage;
            txtPrice.Text = m.Price.ToString();
            txtStock.Text = m.Stock.ToString();
            txtSupplier.Text = m.Supplier;
            txtDiscount.Text = m.DiscountPercent.ToString();
            chkPrescription.Checked = m.RequiresPrescription;
            if (m.ExpiryDate.HasValue) dtpExpiry.Value = m.ExpiryDate.Value;
        }

        private bool TryBuildMedicineFromForm(out Medicine medicine, out string error)
        {
            medicine = null;
            error = null;

            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                error = "Name and Category are required.";
                return false;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price) || price < 0)
            {
                error = "Please enter a valid, non-negative price.";
                return false;
            }

            int stock;
            if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
            {
                error = "Please enter a valid, non-negative stock quantity.";
                return false;
            }

            decimal discount;
            if (!decimal.TryParse(txtDiscount.Text, out discount) || discount < 0 || discount > 100)
            {
                error = "Discount must be a number between 0 and 100.";
                return false;
            }

            medicine = new Medicine
            {
                MedicineId = hiddenMedicineId,
                Name = txtName.Text.Trim(),
                Category = txtCategory.Text.Trim(),
                Dosage = txtDosage.Text.Trim(),
                Price = price,
                Stock = stock,
                Supplier = txtSupplier.Text.Trim(),
                ExpiryDate = dtpExpiry.Value.Date,
                DiscountPercent = discount,
                RequiresPrescription = chkPrescription.Checked
            };
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Medicine medicine;
            string error;
            if (!TryBuildMedicineFromForm(out medicine, out error))
            {
                lblMessage.Text = error;
                return;
            }

            try
            {
                medicineRepo.Add(medicine);
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Medicine added successfully.";
                LoadGrid();
                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error adding medicine: " + ex.Message;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (hiddenMedicineId == 0)
            {
                lblMessage.Text = "Select a medicine from the list first.";
                return;
            }

            Medicine medicine;
            string error;
            if (!TryBuildMedicineFromForm(out medicine, out error))
            {
                lblMessage.Text = error;
                return;
            }

            try
            {
                medicineRepo.Update(medicine);
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Medicine updated successfully.";
                LoadGrid();
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error updating medicine: " + ex.Message;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (hiddenMedicineId == 0)
            {
                lblMessage.Text = "Select a medicine from the list first.";
                return;
            }

            DialogResult confirm = MessageBox.Show("Delete this medicine?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                medicineRepo.Delete(hiddenMedicineId);
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "Medicine deleted.";
                LoadGrid();
                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Error deleting medicine: " + ex.Message;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            hiddenMedicineId = 0;
            txtName.Clear();
            txtCategory.Clear();
            txtDosage.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtSupplier.Clear();
            txtDiscount.Text = "0";
            chkPrescription.Checked = false;
            dtpExpiry.Value = DateTime.Now.AddYears(1);
            lblMessage.Text = "";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
