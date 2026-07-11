namespace SmartMedPharmacy.Forms
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.GroupBox grpOverview;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblStockCount;
        private System.Windows.Forms.Label lblActiveOrders;
        private System.Windows.Forms.Label lblExpiryAlert;
        private System.Windows.Forms.Button btnManageMedicine;
        private System.Windows.Forms.Button btnManageCustomers;
        private System.Windows.Forms.Button btnManageOrders;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.grpOverview = new System.Windows.Forms.GroupBox();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblStockCount = new System.Windows.Forms.Label();
            this.lblActiveOrders = new System.Windows.Forms.Label();
            this.lblExpiryAlert = new System.Windows.Forms.Label();
            this.btnManageMedicine = new System.Windows.Forms.Button();
            this.btnManageCustomers = new System.Windows.Forms.Button();
            this.btnManageOrders = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.grpOverview.SuspendLayout();
            this.SuspendLayout();

            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(30, 20);
            this.lblWelcome.Size = new System.Drawing.Size(500, 30);
            this.lblWelcome.Text = "Admin Dashboard";

            this.grpOverview.Text = "Overview";
            this.grpOverview.Location = new System.Drawing.Point(30, 65);
            this.grpOverview.Size = new System.Drawing.Size(500, 140);
            this.grpOverview.Controls.Add(this.lblTotalSales);
            this.grpOverview.Controls.Add(this.lblStockCount);
            this.grpOverview.Controls.Add(this.lblActiveOrders);
            this.grpOverview.Controls.Add(this.lblExpiryAlert);

            this.lblTotalSales.Location = new System.Drawing.Point(15, 25);
            this.lblTotalSales.Size = new System.Drawing.Size(460, 23);
            this.lblTotalSales.Text = "Total Sales (Delivered Orders): ...";

            this.lblStockCount.Location = new System.Drawing.Point(15, 50);
            this.lblStockCount.Size = new System.Drawing.Size(460, 23);
            this.lblStockCount.Text = "Medicines in Stock: ...";

            this.lblActiveOrders.Location = new System.Drawing.Point(15, 75);
            this.lblActiveOrders.Size = new System.Drawing.Size(460, 23);
            this.lblActiveOrders.Text = "Active Orders: ...";

            this.lblExpiryAlert.Location = new System.Drawing.Point(15, 100);
            this.lblExpiryAlert.Size = new System.Drawing.Size(460, 30);
            this.lblExpiryAlert.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblExpiryAlert.Text = "Expiry alerts: ...";

            this.btnManageMedicine.Location = new System.Drawing.Point(30, 220);
            this.btnManageMedicine.Size = new System.Drawing.Size(230, 40);
            this.btnManageMedicine.Text = "Manage Medicine Details";
            this.btnManageMedicine.UseVisualStyleBackColor = true;
            this.btnManageMedicine.Click += new System.EventHandler(this.btnManageMedicine_Click);

            this.btnManageCustomers.Location = new System.Drawing.Point(270, 220);
            this.btnManageCustomers.Size = new System.Drawing.Size(230, 40);
            this.btnManageCustomers.Text = "Manage Customer Details";
            this.btnManageCustomers.UseVisualStyleBackColor = true;
            this.btnManageCustomers.Click += new System.EventHandler(this.btnManageCustomers_Click);

            this.btnManageOrders.Location = new System.Drawing.Point(30, 270);
            this.btnManageOrders.Size = new System.Drawing.Size(230, 40);
            this.btnManageOrders.Text = "Manage Orders";
            this.btnManageOrders.UseVisualStyleBackColor = true;
            this.btnManageOrders.Click += new System.EventHandler(this.btnManageOrders_Click);

            this.btnReports.Location = new System.Drawing.Point(270, 270);
            this.btnReports.Size = new System.Drawing.Size(230, 40);
            this.btnReports.Text = "Generate Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            this.btnLogout.Location = new System.Drawing.Point(30, 330);
            this.btnLogout.Size = new System.Drawing.Size(470, 35);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.ClientSize = new System.Drawing.Size(560, 400);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.grpOverview);
            this.Controls.Add(this.btnManageMedicine);
            this.Controls.Add(this.btnManageCustomers);
            this.Controls.Add(this.btnManageOrders);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnLogout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Admin";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.grpOverview.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
