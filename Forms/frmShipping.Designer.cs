namespace AgriculturalExportSystem.Forms
{
    partial class frmShipping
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
            this.pnlFields = new System.Windows.Forms.Panel();
            this.lblShipmentID = new System.Windows.Forms.Label();
            this.txtShipmentID = new System.Windows.Forms.TextBox();
            this.lblOrder = new System.Windows.Forms.Label();
            this.cmbOrderID = new System.Windows.Forms.ComboBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvShipments = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvShipments).BeginInit();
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
            this.lblTitle.Text = "Shipping Management";

            // pnlFields
            this.pnlFields.BackColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.pnlFields.Controls.Add(this.btnRefresh);
            this.pnlFields.Controls.Add(this.btnUpdateStatus);
            this.pnlFields.Controls.Add(this.btnCreate);
            this.pnlFields.Controls.Add(this.cmbStatus);
            this.pnlFields.Controls.Add(this.lblStatus);
            this.pnlFields.Controls.Add(this.cmbMethod);
            this.pnlFields.Controls.Add(this.lblMethod);
            this.pnlFields.Controls.Add(this.cmbOrderID);
            this.pnlFields.Controls.Add(this.lblOrder);
            this.pnlFields.Controls.Add(this.txtShipmentID);
            this.pnlFields.Controls.Add(this.lblShipmentID);
            this.pnlFields.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFields.Location = new System.Drawing.Point(0, 58);
            this.pnlFields.Name = "pnlFields";
            this.pnlFields.Size = new System.Drawing.Size(290, 462);
            this.pnlFields.TabIndex = 1;

            // lblShipmentID
            this.lblShipmentID.AutoSize = true;
            this.lblShipmentID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblShipmentID.Location = new System.Drawing.Point(15, 15);
            this.lblShipmentID.Name = "lblShipmentID";
            this.lblShipmentID.TabIndex = 0;
            this.lblShipmentID.Text = "Shipment ID (auto)";

            // txtShipmentID
            this.txtShipmentID.BackColor = System.Drawing.Color.LightGray;
            this.txtShipmentID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtShipmentID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtShipmentID.Location = new System.Drawing.Point(15, 35);
            this.txtShipmentID.Name = "txtShipmentID";
            this.txtShipmentID.ReadOnly = true;
            this.txtShipmentID.Size = new System.Drawing.Size(258, 25);
            this.txtShipmentID.TabIndex = 1;

            // lblOrder
            this.lblOrder.AutoSize = true;
            this.lblOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOrder.Location = new System.Drawing.Point(15, 75);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.TabIndex = 2;
            this.lblOrder.Text = "Order";

            // cmbOrderID
            this.cmbOrderID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrderID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOrderID.FormattingEnabled = true;
            this.cmbOrderID.Location = new System.Drawing.Point(15, 95);
            this.cmbOrderID.Name = "cmbOrderID";
            this.cmbOrderID.Size = new System.Drawing.Size(258, 25);
            this.cmbOrderID.TabIndex = 3;

            // lblMethod
            this.lblMethod.AutoSize = true;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMethod.Location = new System.Drawing.Point(15, 135);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.TabIndex = 4;
            this.lblMethod.Text = "Shipping Method";

            // cmbMethod
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMethod.FormattingEnabled = true;
            this.cmbMethod.Items.AddRange(new object[] { "Air", "Sea", "Land" });
            this.cmbMethod.Location = new System.Drawing.Point(15, 155);
            this.cmbMethod.Name = "cmbMethod";
            this.cmbMethod.Size = new System.Drawing.Size(258, 25);
            this.cmbMethod.TabIndex = 5;

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(15, 195);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status";

            // cmbStatus
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] { "Pending", "Shipped", "Delivered" });
            this.cmbStatus.Location = new System.Drawing.Point(15, 215);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(258, 25);
            this.cmbStatus.TabIndex = 7;

            // btnCreate
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(15, 265);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(258, 34);
            this.btnCreate.TabIndex = 8;
            this.btnCreate.Text = "Create Shipment";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

            // btnUpdateStatus
            this.btnUpdateStatus.BackColor = System.Drawing.Color.FromArgb(245, 124, 0);
            this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.FlatAppearance.BorderSize = 0;
            this.btnUpdateStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStatus.Location = new System.Drawing.Point(15, 310);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(258, 34);
            this.btnUpdateStatus.TabIndex = 9;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);

            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(84, 110, 122);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(15, 355);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(258, 34);
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // dgvShipments
            this.dgvShipments.AllowUserToAddRows = false;
            this.dgvShipments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvShipments.BackgroundColor = System.Drawing.Color.White;
            this.dgvShipments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvShipments.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvShipments.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvShipments.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvShipments.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvShipments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShipments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvShipments.Location = new System.Drawing.Point(290, 58);
            this.dgvShipments.MultiSelect = false;
            this.dgvShipments.Name = "dgvShipments";
            this.dgvShipments.ReadOnly = true;
            this.dgvShipments.RowHeadersVisible = false;
            this.dgvShipments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvShipments.Size = new System.Drawing.Size(690, 462);
            this.dgvShipments.TabIndex = 2;
            this.dgvShipments.SelectionChanged += new System.EventHandler(this.dgvShipments_SelectionChanged);

            // frmShipping
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 520);
            this.Controls.Add(this.dgvShipments);
            this.Controls.Add(this.pnlFields);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(980, 560);
            this.Name = "frmShipping";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Shipping Management";
            this.Load += new System.EventHandler(this.frmShipping_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlFields.ResumeLayout(false);
            this.pnlFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvShipments).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFields;
        private System.Windows.Forms.Label lblShipmentID;
        private System.Windows.Forms.TextBox txtShipmentID;
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.ComboBox cmbOrderID;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvShipments;
    }
}
