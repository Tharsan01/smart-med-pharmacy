namespace SmartMedPharmacy.Forms
{
    partial class ManageCustomersForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblMessage;
        private int hiddenCustomerId;

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            this.grid.Location = new System.Drawing.Point(15, 15);
            this.grid.Size = new System.Drawing.Size(700, 220);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.MultiSelect = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);

            this.grpDetails.Text = "Customer Details (view / update)";
            this.grpDetails.Location = new System.Drawing.Point(15, 245);
            this.grpDetails.Size = new System.Drawing.Size(700, 150);

            this.lblFullName.Text = "Full Name:";
            this.lblFullName.Location = new System.Drawing.Point(15, 25);
            this.lblFullName.Size = new System.Drawing.Size(90, 23);
            this.txtFullName.Location = new System.Drawing.Point(110, 22);
            this.txtFullName.Size = new System.Drawing.Size(220, 23);

            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(360, 25);
            this.lblEmail.Size = new System.Drawing.Size(60, 23);
            this.txtEmail.Location = new System.Drawing.Point(430, 22);
            this.txtEmail.Size = new System.Drawing.Size(220, 23);

            this.lblPhone.Text = "Phone:";
            this.lblPhone.Location = new System.Drawing.Point(15, 60);
            this.lblPhone.Size = new System.Drawing.Size(90, 23);
            this.txtPhone.Location = new System.Drawing.Point(110, 57);
            this.txtPhone.Size = new System.Drawing.Size(220, 23);

            this.lblAddress.Text = "Address:";
            this.lblAddress.Location = new System.Drawing.Point(360, 60);
            this.lblAddress.Size = new System.Drawing.Size(60, 23);
            this.txtAddress.Location = new System.Drawing.Point(430, 57);
            this.txtAddress.Size = new System.Drawing.Size(220, 23);

            this.grpDetails.Controls.Add(this.lblFullName);
            this.grpDetails.Controls.Add(this.txtFullName);
            this.grpDetails.Controls.Add(this.lblEmail);
            this.grpDetails.Controls.Add(this.txtEmail);
            this.grpDetails.Controls.Add(this.lblPhone);
            this.grpDetails.Controls.Add(this.txtPhone);
            this.grpDetails.Controls.Add(this.lblAddress);
            this.grpDetails.Controls.Add(this.txtAddress);

            this.btnUpdate.Location = new System.Drawing.Point(15, 405);
            this.btnUpdate.Size = new System.Drawing.Size(150, 32);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(175, 405);
            this.btnDelete.Size = new System.Drawing.Size(150, 32);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClose.Location = new System.Drawing.Point(565, 405);
            this.btnClose.Size = new System.Drawing.Size(150, 32);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            this.lblMessage.Location = new System.Drawing.Point(15, 445);
            this.lblMessage.Size = new System.Drawing.Size(700, 23);

            this.ClientSize = new System.Drawing.Size(730, 480);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblMessage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Customer Details";
            this.Load += new System.EventHandler(this.ManageCustomersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
