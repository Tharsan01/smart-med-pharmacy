namespace SmartMedPharmacy.Forms
{
    partial class TrackOrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblItems;
        private System.Windows.Forms.ListBox lstItems;
        private System.Windows.Forms.Button btnClose;

        private void InitializeComponent()
        {
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblItems = new System.Windows.Forms.Label();
            this.lstItems = new System.Windows.Forms.ListBox();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();

            this.grid.Location = new System.Drawing.Point(15, 15);
            this.grid.Size = new System.Drawing.Size(600, 220);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.MultiSelect = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);

            this.lblItems.Text = "Order items:";
            this.lblItems.Location = new System.Drawing.Point(15, 245);
            this.lblItems.Size = new System.Drawing.Size(150, 23);

            this.lstItems.Location = new System.Drawing.Point(15, 270);
            this.lstItems.Size = new System.Drawing.Size(600, 110);

            this.btnClose.Location = new System.Drawing.Point(505, 390);
            this.btnClose.Size = new System.Drawing.Size(110, 32);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.ClientSize = new System.Drawing.Size(630, 435);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblItems);
            this.Controls.Add(this.lstItems);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Track My Orders";
            this.Load += new System.EventHandler(this.TrackOrdersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
