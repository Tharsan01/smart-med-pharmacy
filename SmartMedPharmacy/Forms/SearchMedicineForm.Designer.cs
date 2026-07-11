namespace SmartMedPharmacy.Forms
{
    partial class SearchMedicineForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblMinPrice;
        private System.Windows.Forms.TextBox txtMinPrice;
        private System.Windows.Forms.Label lblMaxPrice;
        private System.Windows.Forms.TextBox txtMaxPrice;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnExactNameSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Label lblCart;
        private System.Windows.Forms.ListBox lstCart;
        private System.Windows.Forms.Label lblCartTotal;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblMessage;

        private void InitializeComponent()
        {
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblMinPrice = new System.Windows.Forms.Label();
            this.txtMinPrice = new System.Windows.Forms.TextBox();
            this.lblMaxPrice = new System.Windows.Forms.Label();
            this.txtMaxPrice = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnExactNameSearch = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.lblCart = new System.Windows.Forms.Label();
            this.lstCart = new System.Windows.Forms.ListBox();
            this.lblCartTotal = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();

            this.lblSearch.Text = "Search (name/category):";
            this.lblSearch.Location = new System.Drawing.Point(15, 15);
            this.lblSearch.Size = new System.Drawing.Size(150, 23);
            this.txtSearch.Location = new System.Drawing.Point(165, 12);
            this.txtSearch.Size = new System.Drawing.Size(180, 23);

            this.lblMinPrice.Text = "Min Price:";
            this.lblMinPrice.Location = new System.Drawing.Point(360, 15);
            this.lblMinPrice.Size = new System.Drawing.Size(65, 23);
            this.txtMinPrice.Location = new System.Drawing.Point(425, 12);
            this.txtMinPrice.Size = new System.Drawing.Size(70, 23);

            this.lblMaxPrice.Text = "Max Price:";
            this.lblMaxPrice.Location = new System.Drawing.Point(505, 15);
            this.lblMaxPrice.Size = new System.Drawing.Size(65, 23);
            this.txtMaxPrice.Location = new System.Drawing.Point(570, 12);
            this.txtMaxPrice.Size = new System.Drawing.Size(70, 23);

            this.btnSearch.Location = new System.Drawing.Point(655, 11);
            this.btnSearch.Size = new System.Drawing.Size(110, 25);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnExactNameSearch.Location = new System.Drawing.Point(165, 42);
            this.btnExactNameSearch.Size = new System.Drawing.Size(220, 25);
            this.btnExactNameSearch.Text = "Exact Name Search (binary)";
            this.btnExactNameSearch.UseVisualStyleBackColor = true;
            this.btnExactNameSearch.Click += new System.EventHandler(this.btnExactNameSearch_Click);

            this.btnShowAll.Location = new System.Drawing.Point(655, 42);
            this.btnShowAll.Size = new System.Drawing.Size(110, 25);
            this.btnShowAll.Text = "Show All";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);

            this.grid.Location = new System.Drawing.Point(15, 75);
            this.grid.Size = new System.Drawing.Size(750, 190);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.MultiSelect = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.lblQuantity.Text = "Quantity:";
            this.lblQuantity.Location = new System.Drawing.Point(15, 275);
            this.lblQuantity.Size = new System.Drawing.Size(65, 23);
            this.numQuantity.Location = new System.Drawing.Point(85, 273);
            this.numQuantity.Size = new System.Drawing.Size(60, 23);
            this.numQuantity.Minimum = 1;
            this.numQuantity.Maximum = 1000;
            this.numQuantity.Value = 1;

            this.btnAddToCart.Location = new System.Drawing.Point(160, 271);
            this.btnAddToCart.Size = new System.Drawing.Size(140, 27);
            this.btnAddToCart.Text = "Add to Cart";
            this.btnAddToCart.UseVisualStyleBackColor = true;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);

            this.lblCart.Text = "Cart:";
            this.lblCart.Location = new System.Drawing.Point(15, 305);
            this.lblCart.Size = new System.Drawing.Size(100, 23);

            this.lstCart.Location = new System.Drawing.Point(15, 328);
            this.lstCart.Size = new System.Drawing.Size(750, 90);

            this.lblCartTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCartTotal.Location = new System.Drawing.Point(15, 425);
            this.lblCartTotal.Size = new System.Drawing.Size(300, 23);
            this.lblCartTotal.Text = "Cart Total: Rs. 0.00";

            this.btnCheckout.Location = new System.Drawing.Point(500, 420);
            this.btnCheckout.Size = new System.Drawing.Size(130, 32);
            this.btnCheckout.Text = "Place Order";
            this.btnCheckout.UseVisualStyleBackColor = true;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            this.btnClose.Location = new System.Drawing.Point(635, 420);
            this.btnClose.Size = new System.Drawing.Size(130, 32);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            this.lblMessage.Location = new System.Drawing.Point(15, 460);
            this.lblMessage.Size = new System.Drawing.Size(750, 23);

            this.ClientSize = new System.Drawing.Size(780, 495);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblMinPrice);
            this.Controls.Add(this.txtMinPrice);
            this.Controls.Add(this.lblMaxPrice);
            this.Controls.Add(this.txtMaxPrice);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnExactNameSearch);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.btnAddToCart);
            this.Controls.Add(this.lblCart);
            this.Controls.Add(this.lstCart);
            this.Controls.Add(this.lblCartTotal);
            this.Controls.Add(this.btnCheckout);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblMessage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Search Medicines";
            this.Load += new System.EventHandler(this.SearchMedicineForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
