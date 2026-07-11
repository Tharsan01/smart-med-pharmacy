namespace SmartMedPharmacy.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnSalesReport;
        private System.Windows.Forms.Button btnStockReport;
        private System.Windows.Forms.Button btnOrderHistory;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Button btnClose;

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnSalesReport = new System.Windows.Forms.Button();
            this.btnStockReport = new System.Windows.Forms.Button();
            this.btnOrderHistory = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Size = new System.Drawing.Size(400, 30);
            this.lblTitle.Text = "Reports";

            this.btnSalesReport.Location = new System.Drawing.Point(15, 60);
            this.btnSalesReport.Size = new System.Drawing.Size(180, 32);
            this.btnSalesReport.Text = "Sales Report";
            this.btnSalesReport.UseVisualStyleBackColor = true;
            this.btnSalesReport.Click += new System.EventHandler(this.btnSalesReport_Click);

            this.btnStockReport.Location = new System.Drawing.Point(205, 60);
            this.btnStockReport.Size = new System.Drawing.Size(180, 32);
            this.btnStockReport.Text = "Stock Report";
            this.btnStockReport.UseVisualStyleBackColor = true;
            this.btnStockReport.Click += new System.EventHandler(this.btnStockReport_Click);

            this.btnOrderHistory.Location = new System.Drawing.Point(395, 60);
            this.btnOrderHistory.Size = new System.Drawing.Size(200, 32);
            this.btnOrderHistory.Text = "Customer Order History";
            this.btnOrderHistory.UseVisualStyleBackColor = true;
            this.btnOrderHistory.Click += new System.EventHandler(this.btnOrderHistory_Click);

            this.btnExportCsv.Location = new System.Drawing.Point(605, 60);
            this.btnExportCsv.Size = new System.Drawing.Size(155, 32);
            this.btnExportCsv.Text = "Export to Excel (CSV)";
            this.btnExportCsv.UseVisualStyleBackColor = true;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            this.grid.Location = new System.Drawing.Point(15, 105);
            this.grid.Size = new System.Drawing.Size(745, 330);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.btnClose.Location = new System.Drawing.Point(645, 445);
            this.btnClose.Size = new System.Drawing.Size(115, 32);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.ClientSize = new System.Drawing.Size(775, 495);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnSalesReport);
            this.Controls.Add(this.btnStockReport);
            this.Controls.Add(this.btnOrderHistory);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
