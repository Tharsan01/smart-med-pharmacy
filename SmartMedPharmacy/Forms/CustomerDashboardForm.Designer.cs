namespace SmartMedPharmacy.Forms
{
    partial class CustomerDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnSearchMedicines;
        private System.Windows.Forms.Button btnTrackOrders;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnLogout;

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnSearchMedicines = new System.Windows.Forms.Button();
            this.btnTrackOrders = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.Location = new System.Drawing.Point(30, 20);
            this.lblWelcome.Size = new System.Drawing.Size(400, 40);
            this.lblWelcome.Text = "Welcome";

            this.btnSearchMedicines.Location = new System.Drawing.Point(30, 80);
            this.btnSearchMedicines.Size = new System.Drawing.Size(340, 40);
            this.btnSearchMedicines.Text = "Search Medicines && Place Order";
            this.btnSearchMedicines.UseVisualStyleBackColor = true;
            this.btnSearchMedicines.Click += new System.EventHandler(this.btnSearchMedicines_Click);

            this.btnTrackOrders.Location = new System.Drawing.Point(30, 130);
            this.btnTrackOrders.Size = new System.Drawing.Size(340, 40);
            this.btnTrackOrders.Text = "Track My Orders";
            this.btnTrackOrders.UseVisualStyleBackColor = true;
            this.btnTrackOrders.Click += new System.EventHandler(this.btnTrackOrders_Click);

            this.btnProfile.Location = new System.Drawing.Point(30, 180);
            this.btnProfile.Size = new System.Drawing.Size(340, 40);
            this.btnProfile.Text = "My Profile";
            this.btnProfile.UseVisualStyleBackColor = true;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);

            this.btnLogout.Location = new System.Drawing.Point(30, 240);
            this.btnLogout.Size = new System.Drawing.Size(340, 35);
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.ClientSize = new System.Drawing.Size(400, 310);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnSearchMedicines);
            this.Controls.Add(this.btnTrackOrders);
            this.Controls.Add(this.btnProfile);
            this.Controls.Add(this.btnLogout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Customer";
            this.Load += new System.EventHandler(this.CustomerDashboardForm_Load);
            this.ResumeLayout(false);
        }
    }
}
