namespace AgriculturalExportSystem.Forms
{
    partial class frmFarmers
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
            this.lblIDLabel = new System.Windows.Forms.Label();
            this.txtFarmerID = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblProductType = new System.Windows.Forms.Label();
            this.txtProductType = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvFarmers = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvFarmers).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(880, 58);
            this.pnlTop.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 34);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Farmers Management";

            // pnlFields
            this.pnlFields.BackColor = System.Drawing.Color.FromArgb(240, 245, 255);
            this.pnlFields.Controls.Add(this.btnClear);
            this.pnlFields.Controls.Add(this.btnDelete);
            this.pnlFields.Controls.Add(this.btnUpdate);
            this.pnlFields.Controls.Add(this.btnAdd);
            this.pnlFields.Controls.Add(this.txtProductType);
            this.pnlFields.Controls.Add(this.lblProductType);
            this.pnlFields.Controls.Add(this.txtPhone);
            this.pnlFields.Controls.Add(this.lblPhone);
            this.pnlFields.Controls.Add(this.txtName);
            this.pnlFields.Controls.Add(this.lblName);
            this.pnlFields.Controls.Add(this.txtFarmerID);
            this.pnlFields.Controls.Add(this.lblIDLabel);
            this.pnlFields.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFields.Location = new System.Drawing.Point(0, 58);
            this.pnlFields.Name = "pnlFields";
            this.pnlFields.Size = new System.Drawing.Size(270, 462);
            this.pnlFields.TabIndex = 1;

            // lblIDLabel
            this.lblIDLabel.AutoSize = true;
            this.lblIDLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIDLabel.Location = new System.Drawing.Point(15, 15);
            this.lblIDLabel.Name = "lblIDLabel";
            this.lblIDLabel.TabIndex = 0;
            this.lblIDLabel.Text = "Farmer ID (auto)";

            // txtFarmerID
            this.txtFarmerID.BackColor = System.Drawing.Color.LightGray;
            this.txtFarmerID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFarmerID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFarmerID.Location = new System.Drawing.Point(15, 35);
            this.txtFarmerID.Name = "txtFarmerID";
            this.txtFarmerID.ReadOnly = true;
            this.txtFarmerID.Size = new System.Drawing.Size(238, 25);
            this.txtFarmerID.TabIndex = 1;

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(15, 75);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Name *";

            // txtName
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Location = new System.Drawing.Point(15, 95);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(238, 25);
            this.txtName.TabIndex = 3;

            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(15, 135);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 4;
            this.lblPhone.Text = "Phone";

            // txtPhone
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(15, 155);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(238, 25);
            this.txtPhone.TabIndex = 5;

            // lblProductType
            this.lblProductType.AutoSize = true;
            this.lblProductType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProductType.Location = new System.Drawing.Point(15, 195);
            this.lblProductType.Name = "lblProductType";
            this.lblProductType.TabIndex = 6;
            this.lblProductType.Text = "Product Type";

            // txtProductType
            this.txtProductType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProductType.Location = new System.Drawing.Point(15, 215);
            this.txtProductType.Name = "txtProductType";
            this.txtProductType.Size = new System.Drawing.Size(238, 25);
            this.txtProductType.TabIndex = 7;

            // btnAdd
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(15, 265);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(112, 34);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnUpdate
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(245, 124, 0);
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(141, 265);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(112, 34);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(15, 310);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(112, 34);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(84, 110, 122);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(141, 310);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(112, 34);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // dgvFarmers
            this.dgvFarmers.AllowUserToAddRows = false;
            this.dgvFarmers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFarmers.BackgroundColor = System.Drawing.Color.White;
            this.dgvFarmers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFarmers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvFarmers.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvFarmers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvFarmers.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvFarmers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFarmers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFarmers.Location = new System.Drawing.Point(270, 58);
            this.dgvFarmers.MultiSelect = false;
            this.dgvFarmers.Name = "dgvFarmers";
            this.dgvFarmers.ReadOnly = true;
            this.dgvFarmers.RowHeadersVisible = false;
            this.dgvFarmers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFarmers.Size = new System.Drawing.Size(610, 462);
            this.dgvFarmers.TabIndex = 2;
            this.dgvFarmers.SelectionChanged += new System.EventHandler(this.dgvFarmers_SelectionChanged);

            // frmFarmers
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 520);
            this.Controls.Add(this.dgvFarmers);
            this.Controls.Add(this.pnlFields);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(880, 560);
            this.Name = "frmFarmers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Farmers Management";
            this.Load += new System.EventHandler(this.frmFarmers_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlFields.ResumeLayout(false);
            this.pnlFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvFarmers).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFields;
        private System.Windows.Forms.Label lblIDLabel;
        private System.Windows.Forms.TextBox txtFarmerID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblProductType;
        private System.Windows.Forms.TextBox txtProductType;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvFarmers;
    }
}
