namespace AgriculturalExportSystem.Forms
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            string role = SessionManager.Role;
            string name = SessionManager.FullName;

            lblWelcome.Text = "Welcome, " + name;
            lblRole.Text    = "Role: " + role;


            btnFarmers.Visible    = false;
            btnCustomers.Visible  = false;
            btnUsers.Visible      = false;
            btnInventory.Visible  = false;
            btnOrders.Visible     = false;
            btnShipping.Visible   = false;
            btnTracking.Visible   = false;
            btnMyProducts.Visible = false;
            btnMyOrders.Visible   = false;

            switch (role)
            {
                case "Admin":
                    btnFarmers.Visible   = true;
                    btnCustomers.Visible = true;
                    btnUsers.Visible     = true;
                    btnInventory.Visible = true;
                    btnOrders.Visible    = true;
                    btnShipping.Visible  = true;
                    btnTracking.Visible  = true;
                    break;

                case "Farmer":
                    btnMyProducts.Visible = true;
                    btnInventory.Visible  = true;
                    break;

                case "Customer":
                    btnMyOrders.Visible = true;
                    btnTracking.Visible = true;
                    break;

                case "Employee":
                    btnInventory.Visible = true;
                    btnOrders.Visible    = true;
                    btnShipping.Visible  = true;
                    break;
            }
        }

        private void btnFarmers_Click(object sender, EventArgs e)
        {
            new frmFarmers().ShowDialog(this);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new frmCustomers().ShowDialog(this);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            new frmInventory().ShowDialog(this);
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            new frmOrders().ShowDialog(this);
        }

        private void btnShipping_Click(object sender, EventArgs e)
        {
            new frmShipping().ShowDialog(this);
        }

        private void btnTracking_Click(object sender, EventArgs e)
        {
            new frmTracking().ShowDialog(this);
        }

        private void btnMyProducts_Click(object sender, EventArgs e)
        {
            new frmInventory().ShowDialog(this);
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            new frmOrders().ShowDialog(this);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            new frmUsers().ShowDialog(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.Close();
            }
        }
    }
}
