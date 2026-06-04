namespace AgriculturalExportSystem.Forms
{
    partial class frmTracking
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblSearchID = new System.Windows.Forms.Label();
            this.txtShipmentID = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.pnlDetail = new System.Windows.Forms.Panel();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.lblDetailShipID = new System.Windows.Forms.Label();
            this.lblDetailOrder = new System.Windows.Forms.Label();
            this.lblDetailCustomer = new System.Windows.Forms.Label();
            this.lblDetailProduct = new System.Windows.Forms.Label();
            this.lblDetailMethod = new System.Windows.Forms.Label();
            this.lblDetailStatus = new System.Windows.Forms.Label();
            this.lblDetailUpdated = new System.Windows.Forms.Label();
            this.dgvTracking = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvTracking).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(980, 58);
            this.pnlTop.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Shipment Tracking";

            // pnlSearch
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.pnlSearch.Controls.Add(this.btnShowAll);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtShipmentID);
            this.pnlSearch.Controls.Add(this.lblSearchID);
            this.pnlSearch.Controls.Add(this.lblInfo);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(0, 58);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(980, 85);
            this.pnlSearch.TabIndex = 1;

            // lblInfo
            this.lblInfo.AutoSize = false;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(60, 60, 120);
            this.lblInfo.Location = new System.Drawing.Point(15, 10);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(700, 20);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Enter a Shipment ID to search, or click Show All to view all shipments.";

            // lblSearchID
            this.lblSearchID.AutoSize = true;
            this.lblSearchID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearchID.Location = new System.Drawing.Point(15, 40);
            this.lblSearchID.Name = "lblSearchID";
            this.lblSearchID.TabIndex = 1;
            this.lblSearchID.Text = "Shipment ID:";

            // txtShipmentID
            this.txtShipmentID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtShipmentID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtShipmentID.Location = new System.Drawing.Point(110, 37);
            this.txtShipmentID.Name = "txtShipmentID";
            this.txtShipmentID.Size = new System.Drawing.Size(160, 25);
            this.txtShipmentID.TabIndex = 2;

            // btnSearch
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(285, 35);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 30);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnShowAll
            this.btnShowAll.BackColor = System.Drawing.Color.FromArgb(84, 110, 122);
            this.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAll.FlatAppearance.BorderSize = 0;
            this.btnShowAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowAll.ForeColor = System.Drawing.Color.White;
            this.btnShowAll.Location = new System.Drawing.Point(405, 35);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(110, 30);
            this.btnShowAll.TabIndex = 4;
            this.btnShowAll.Text = "Show All";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);

            // pnlDetail
            this.pnlDetail.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.pnlDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.lblDetailUpdated);
            this.pnlDetail.Controls.Add(this.lblDetailStatus);
            this.pnlDetail.Controls.Add(this.lblDetailMethod);
            this.pnlDetail.Controls.Add(this.lblDetailProduct);
            this.pnlDetail.Controls.Add(this.lblDetailCustomer);
            this.pnlDetail.Controls.Add(this.lblDetailOrder);
            this.pnlDetail.Controls.Add(this.lblDetailShipID);
            this.pnlDetail.Controls.Add(this.lblDetailTitle);
            this.pnlDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetail.Location = new System.Drawing.Point(0, 443);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Size = new System.Drawing.Size(980, 137);
            this.pnlDetail.TabIndex = 3;
            this.pnlDetail.Visible = false;

            // lblDetailTitle
            this.lblDetailTitle.AutoSize = false;
            this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblDetailTitle.Location = new System.Drawing.Point(15, 8);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(200, 22);
            this.lblDetailTitle.TabIndex = 0;
            this.lblDetailTitle.Text = "Shipment Details";

            // lblDetailShipID
            this.lblDetailShipID.AutoSize = false;
            this.lblDetailShipID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailShipID.Location = new System.Drawing.Point(15, 35);
            this.lblDetailShipID.Name = "lblDetailShipID";
            this.lblDetailShipID.Size = new System.Drawing.Size(380, 20);
            this.lblDetailShipID.TabIndex = 1;
            this.lblDetailShipID.Text = "Shipment ID:";

            // lblDetailOrder
            this.lblDetailOrder.AutoSize = false;
            this.lblDetailOrder.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailOrder.Location = new System.Drawing.Point(15, 55);
            this.lblDetailOrder.Name = "lblDetailOrder";
            this.lblDetailOrder.Size = new System.Drawing.Size(380, 20);
            this.lblDetailOrder.TabIndex = 2;
            this.lblDetailOrder.Text = "Order ID:";

            // lblDetailCustomer
            this.lblDetailCustomer.AutoSize = false;
            this.lblDetailCustomer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailCustomer.Location = new System.Drawing.Point(15, 75);
            this.lblDetailCustomer.Name = "lblDetailCustomer";
            this.lblDetailCustomer.Size = new System.Drawing.Size(380, 20);
            this.lblDetailCustomer.TabIndex = 3;
            this.lblDetailCustomer.Text = "Customer:";

            // lblDetailProduct
            this.lblDetailProduct.AutoSize = false;
            this.lblDetailProduct.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailProduct.Location = new System.Drawing.Point(430, 35);
            this.lblDetailProduct.Name = "lblDetailProduct";
            this.lblDetailProduct.Size = new System.Drawing.Size(380, 20);
            this.lblDetailProduct.TabIndex = 4;
            this.lblDetailProduct.Text = "Product:";

            // lblDetailMethod
            this.lblDetailMethod.AutoSize = false;
            this.lblDetailMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailMethod.Location = new System.Drawing.Point(430, 55);
            this.lblDetailMethod.Name = "lblDetailMethod";
            this.lblDetailMethod.Size = new System.Drawing.Size(380, 20);
            this.lblDetailMethod.TabIndex = 5;
            this.lblDetailMethod.Text = "Method:";

            // lblDetailStatus
            this.lblDetailStatus.AutoSize = false;
            this.lblDetailStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailStatus.Location = new System.Drawing.Point(430, 75);
            this.lblDetailStatus.Name = "lblDetailStatus";
            this.lblDetailStatus.Size = new System.Drawing.Size(380, 20);
            this.lblDetailStatus.TabIndex = 6;
            this.lblDetailStatus.Text = "Status:";

            // lblDetailUpdated
            this.lblDetailUpdated.AutoSize = false;
            this.lblDetailUpdated.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailUpdated.Location = new System.Drawing.Point(15, 105);
            this.lblDetailUpdated.Name = "lblDetailUpdated";
            this.lblDetailUpdated.Size = new System.Drawing.Size(500, 20);
            this.lblDetailUpdated.TabIndex = 7;
            this.lblDetailUpdated.Text = "Last Updated:";

            // dgvTracking
            this.dgvTracking.AllowUserToAddRows = false;
            this.dgvTracking.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTracking.BackgroundColor = System.Drawing.Color.White;
            this.dgvTracking.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTracking.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvTracking.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvTracking.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvTracking.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvTracking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTracking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTracking.Location = new System.Drawing.Point(0, 143);
            this.dgvTracking.MultiSelect = false;
            this.dgvTracking.Name = "dgvTracking";
            this.dgvTracking.ReadOnly = true;
            this.dgvTracking.RowHeadersVisible = false;
            this.dgvTracking.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTracking.Size = new System.Drawing.Size(980, 300);
            this.dgvTracking.TabIndex = 2;

            // frmTracking
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 580);
            this.Controls.Add(this.dgvTracking);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(980, 620);
            this.Name = "frmTracking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Shipment Tracking";
            this.Load += new System.EventHandler(this.frmTracking_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgvTracking).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblSearchID;
        private System.Windows.Forms.TextBox txtShipmentID;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblDetailShipID;
        private System.Windows.Forms.Label lblDetailOrder;
        private System.Windows.Forms.Label lblDetailCustomer;
        private System.Windows.Forms.Label lblDetailProduct;
        private System.Windows.Forms.Label lblDetailMethod;
        private System.Windows.Forms.Label lblDetailStatus;
        private System.Windows.Forms.Label lblDetailUpdated;
        private System.Windows.Forms.DataGridView dgvTracking;
    }
}
