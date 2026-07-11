namespace SmartMedPharmacy.Forms
{
    partial class ManageOrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblOrderItems;
        private System.Windows.Forms.ListBox lstItems;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblMessage;
        private int hiddenOrderId;

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblOrderItems = new System.Windows.Forms.Label();
            this.lstItems = new System.Windows.Forms.ListBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();

            this.grid.Location = new System.Drawing.Point(15, 15);
            this.grid.Size = new System.Drawing.Size(760, 220);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.MultiSelect = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);

            this.lblOrderItems.Text = "Order items:";
            this.lblOrderItems.Location = new System.Drawing.Point(15, 245);
            this.lblOrderItems.Size = new System.Drawing.Size(150, 23);

            this.lstItems.Location = new System.Drawing.Point(15, 270);
            this.lstItems.Size = new System.Drawing.Size(760, 100);

            this.lblStatus.Text = "Order Status:";
            this.lblStatus.Location = new System.Drawing.Point(15, 385);
            this.lblStatus.Size = new System.Drawing.Size(90, 23);

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "Pending", "Ready for Pickup", "Delivered" });
            this.cmbStatus.Location = new System.Drawing.Point(110, 382);
            this.cmbStatus.Size = new System.Drawing.Size(180, 23);

            this.btnUpdateStatus.Location = new System.Drawing.Point(310, 380);
            this.btnUpdateStatus.Size = new System.Drawing.Size(150, 30);
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);

            this.btnClose.Location = new System.Drawing.Point(665, 380);
            this.btnClose.Size = new System.Drawing.Size(110, 30);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.lblMessage.ForeColor = System.Drawing.Color.Green;
            this.lblMessage.Location = new System.Drawing.Point(15, 420);
            this.lblMessage.Size = new System.Drawing.Size(760, 23);

            this.ClientSize = new System.Drawing.Size(790, 460);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblOrderItems);
            this.Controls.Add(this.lstItems);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.btnUpdateStatus);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblMessage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Orders";
            this.Load += new System.EventHandler(this.ManageOrdersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
