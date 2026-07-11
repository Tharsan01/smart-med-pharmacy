namespace SmartMedPharmacy.Forms
{
    partial class ManageMedicineForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label lblDosage;
        private System.Windows.Forms.TextBox txtDosage;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.CheckBox chkPrescription;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblMessage;
        private int hiddenMedicineId;

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.lblDosage = new System.Windows.Forms.Label();
            this.txtDosage = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.lblExpiry = new System.Windows.Forms.Label();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.chkPrescription = new System.Windows.Forms.CheckBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            this.grid.Location = new System.Drawing.Point(15, 15);
            this.grid.Size = new System.Drawing.Size(760, 220);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.MultiSelect = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);

            this.grpDetails.Text = "Medicine Details";
            this.grpDetails.Location = new System.Drawing.Point(15, 245);
            this.grpDetails.Size = new System.Drawing.Size(760, 175);

            AddField(this.lblName, this.txtName, "Name:", 10, 15);
            AddField(this.lblCategory, this.txtCategory, "Category:", 260, 15);
            AddField(this.lblDosage, this.txtDosage, "Dosage:", 510, 15);
            AddField(this.lblPrice, this.txtPrice, "Price:", 10, 50);
            AddField(this.lblStock, this.txtStock, "Stock:", 260, 50);
            AddField(this.lblSupplier, this.txtSupplier, "Supplier:", 510, 50);

            this.lblExpiry.Text = "Expiry Date:";
            this.lblExpiry.Location = new System.Drawing.Point(10, 90);
            this.lblExpiry.Size = new System.Drawing.Size(90, 23);
            this.dtpExpiry.Location = new System.Drawing.Point(100, 87);
            this.dtpExpiry.Size = new System.Drawing.Size(140, 23);
            this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblDiscount.Text = "Discount %:";
            this.lblDiscount.Location = new System.Drawing.Point(260, 90);
            this.lblDiscount.Size = new System.Drawing.Size(90, 23);
            this.txtDiscount.Location = new System.Drawing.Point(350, 87);
            this.txtDiscount.Size = new System.Drawing.Size(80, 23);
            this.txtDiscount.Text = "0";

            this.chkPrescription.Text = "Requires Prescription";
            this.chkPrescription.Location = new System.Drawing.Point(510, 88);
            this.chkPrescription.Size = new System.Drawing.Size(180, 23);

            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtName);
            this.grpDetails.Controls.Add(this.lblCategory);
            this.grpDetails.Controls.Add(this.txtCategory);
            this.grpDetails.Controls.Add(this.lblDosage);
            this.grpDetails.Controls.Add(this.txtDosage);
            this.grpDetails.Controls.Add(this.lblPrice);
            this.grpDetails.Controls.Add(this.txtPrice);
            this.grpDetails.Controls.Add(this.lblStock);
            this.grpDetails.Controls.Add(this.txtStock);
            this.grpDetails.Controls.Add(this.lblSupplier);
            this.grpDetails.Controls.Add(this.txtSupplier);
            this.grpDetails.Controls.Add(this.lblExpiry);
            this.grpDetails.Controls.Add(this.dtpExpiry);
            this.grpDetails.Controls.Add(this.lblDiscount);
            this.grpDetails.Controls.Add(this.txtDiscount);
            this.grpDetails.Controls.Add(this.chkPrescription);

            this.btnAdd.Location = new System.Drawing.Point(15, 430);
            this.btnAdd.Size = new System.Drawing.Size(110, 32);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new System.Drawing.Point(135, 430);
            this.btnUpdate.Size = new System.Drawing.Size(110, 32);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(255, 430);
            this.btnDelete.Size = new System.Drawing.Size(110, 32);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Location = new System.Drawing.Point(375, 430);
            this.btnClear.Size = new System.Drawing.Size(110, 32);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.btnClose.Location = new System.Drawing.Point(665, 430);
            this.btnClose.Size = new System.Drawing.Size(110, 32);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            this.lblMessage.Location = new System.Drawing.Point(15, 470);
            this.lblMessage.Size = new System.Drawing.Size(760, 23);

            this.ClientSize = new System.Drawing.Size(790, 505);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblMessage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Medicine Details";
            this.Load += new System.EventHandler(this.ManageMedicineForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        private void AddField(System.Windows.Forms.Label label, System.Windows.Forms.TextBox textBox, string text, int x, int y)
        {
            label.Text = text;
            label.Location = new System.Drawing.Point(x, y);
            label.Size = new System.Drawing.Size(80, 23);
            textBox.Location = new System.Drawing.Point(x + 80, y - 3);
            textBox.Size = new System.Drawing.Size(160, 23);
        }
    }
}
