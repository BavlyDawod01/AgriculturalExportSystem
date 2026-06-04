namespace AgriculturalExportSystem.Forms
{
    partial class frmDashboard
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlNav = new System.Windows.Forms.Panel();
            this.lblNavTitle = new System.Windows.Forms.Label();
            this.btnFarmers = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnOrders = new System.Windows.Forms.Button();
            this.btnShipping = new System.Windows.Forms.Button();
            this.btnTracking = new System.Windows.Forms.Button();
            this.btnMyProducts = new System.Windows.Forms.Button();
            this.btnMyOrders = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.pnlNav.SuspendLayout();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.pnlTop.Controls.Add(this.btnLogout);
            this.pnlTop.Controls.Add(this.lblRole);
            this.pnlTop.Controls.Add(this.lblWelcome);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(860, 80);
            this.pnlTop.TabIndex = 0;

            // lblWelcome
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(20, 12);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(560, 34);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome";

            // lblRole
            this.lblRole.AutoSize = false;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(187, 222, 251);
            this.lblRole.Location = new System.Drawing.Point(22, 48);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(300, 22);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Role:";

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(740, 22);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 36);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // pnlNav
            this.pnlNav.AutoScroll = true;
            this.pnlNav.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
            this.pnlNav.Controls.Add(this.btnMyOrders);
            this.pnlNav.Controls.Add(this.btnMyProducts);
            this.pnlNav.Controls.Add(this.btnUsers);
            this.pnlNav.Controls.Add(this.btnTracking);
            this.pnlNav.Controls.Add(this.btnShipping);
            this.pnlNav.Controls.Add(this.btnOrders);
            this.pnlNav.Controls.Add(this.btnInventory);
            this.pnlNav.Controls.Add(this.btnCustomers);
            this.pnlNav.Controls.Add(this.btnFarmers);
            this.pnlNav.Controls.Add(this.lblNavTitle);
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNav.Location = new System.Drawing.Point(0, 80);
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Size = new System.Drawing.Size(860, 440);
            this.pnlNav.TabIndex = 1;

            // lblNavTitle
            this.lblNavTitle.AutoSize = false;
            this.lblNavTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNavTitle.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblNavTitle.Location = new System.Drawing.Point(30, 22);
            this.lblNavTitle.Name = "lblNavTitle";
            this.lblNavTitle.Size = new System.Drawing.Size(200, 28);
            this.lblNavTitle.TabIndex = 0;
            this.lblNavTitle.Text = "Main Menu";

            // btnFarmers
            this.btnFarmers.BackColor = System.Drawing.Color.White;
            this.btnFarmers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFarmers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnFarmers.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnFarmers.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnFarmers.Location = new System.Drawing.Point(30, 65);
            this.btnFarmers.Name = "btnFarmers";
            this.btnFarmers.Size = new System.Drawing.Size(255, 68);
            this.btnFarmers.TabIndex = 1;
            this.btnFarmers.Text = "Farmers";
            this.btnFarmers.UseVisualStyleBackColor = false;
            this.btnFarmers.Click += new System.EventHandler(this.btnFarmers_Click);

            // btnCustomers
            this.btnCustomers.BackColor = System.Drawing.Color.White;
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnCustomers.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnCustomers.Location = new System.Drawing.Point(300, 65);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(255, 68);
            this.btnCustomers.TabIndex = 2;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += new System.EventHandler(this.btnCustomers_Click);

            // btnUsers
            this.btnUsers.BackColor = System.Drawing.Color.White;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnUsers.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnUsers.Location = new System.Drawing.Point(570, 65);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(255, 68);
            this.btnUsers.TabIndex = 3;
            this.btnUsers.Text = "All Users";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);

            // btnInventory
            this.btnInventory.BackColor = System.Drawing.Color.White;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnInventory.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnInventory.Location = new System.Drawing.Point(30, 150);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(255, 68);
            this.btnInventory.TabIndex = 4;
            this.btnInventory.Text = "Inventory";
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);

            // btnOrders
            this.btnOrders.BackColor = System.Drawing.Color.White;
            this.btnOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrders.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnOrders.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnOrders.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnOrders.Location = new System.Drawing.Point(300, 150);
            this.btnOrders.Name = "btnOrders";
            this.btnOrders.Size = new System.Drawing.Size(255, 68);
            this.btnOrders.TabIndex = 5;
            this.btnOrders.Text = "Orders";
            this.btnOrders.UseVisualStyleBackColor = false;
            this.btnOrders.Click += new System.EventHandler(this.btnOrders_Click);

            // btnShipping
            this.btnShipping.BackColor = System.Drawing.Color.White;
            this.btnShipping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShipping.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnShipping.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnShipping.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnShipping.Location = new System.Drawing.Point(570, 150);
            this.btnShipping.Name = "btnShipping";
            this.btnShipping.Size = new System.Drawing.Size(255, 68);
            this.btnShipping.TabIndex = 6;
            this.btnShipping.Text = "Shipping";
            this.btnShipping.UseVisualStyleBackColor = false;
            this.btnShipping.Click += new System.EventHandler(this.btnShipping_Click);

            // btnTracking
            this.btnTracking.BackColor = System.Drawing.Color.White;
            this.btnTracking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTracking.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnTracking.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnTracking.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnTracking.Location = new System.Drawing.Point(30, 235);
            this.btnTracking.Name = "btnTracking";
            this.btnTracking.Size = new System.Drawing.Size(255, 68);
            this.btnTracking.TabIndex = 7;
            this.btnTracking.Text = "Tracking";
            this.btnTracking.UseVisualStyleBackColor = false;
            this.btnTracking.Click += new System.EventHandler(this.btnTracking_Click);

            // btnMyProducts
            this.btnMyProducts.BackColor = System.Drawing.Color.White;
            this.btnMyProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyProducts.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnMyProducts.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnMyProducts.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnMyProducts.Location = new System.Drawing.Point(30, 65);
            this.btnMyProducts.Name = "btnMyProducts";
            this.btnMyProducts.Size = new System.Drawing.Size(255, 68);
            this.btnMyProducts.TabIndex = 8;
            this.btnMyProducts.Text = "My Products";
            this.btnMyProducts.UseVisualStyleBackColor = false;
            this.btnMyProducts.Click += new System.EventHandler(this.btnMyProducts_Click);

            // btnMyOrders
            this.btnMyOrders.BackColor = System.Drawing.Color.White;
            this.btnMyOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyOrders.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.btnMyOrders.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnMyOrders.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnMyOrders.Location = new System.Drawing.Point(30, 65);
            this.btnMyOrders.Name = "btnMyOrders";
            this.btnMyOrders.Size = new System.Drawing.Size(255, 68);
            this.btnMyOrders.TabIndex = 9;
            this.btnMyOrders.Text = "My Orders";
            this.btnMyOrders.UseVisualStyleBackColor = false;
            this.btnMyOrders.Click += new System.EventHandler(this.btnMyOrders_Click);

            // frmDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(860, 520);
            this.Controls.Add(this.pnlNav);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(860, 560);
            this.Name = "frmDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Agricultural Export System - Dashboard";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlNav.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlNav;
        private System.Windows.Forms.Label lblNavTitle;
        private System.Windows.Forms.Button btnFarmers;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnShipping;
        private System.Windows.Forms.Button btnTracking;
        private System.Windows.Forms.Button btnMyProducts;
        private System.Windows.Forms.Button btnMyOrders;
        private System.Windows.Forms.Button btnUsers;
    }
}
