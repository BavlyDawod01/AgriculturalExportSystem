using AgriculturalExportSystem.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmOrders : Form
    {
        public frmOrders()
        {
            InitializeComponent();
        }

        private void frmOrders_Load(object sender, EventArgs e)
        {
            LoadCustomerCombo();
            LoadProductCombo();
            LoadOrders();
            
            string role = SessionManager.Role;
            btnDelete.Enabled = (role == "Admin");
            btnAdd.Enabled    = (role == "Admin" || role == "Customer");

            if (role == "Customer" && SessionManager.LinkedCustomerID > 0)
            {
                cmbCustomer.Enabled = false;
                foreach (DataRowView item in cmbCustomer.Items)
                {
                    if (Convert.ToInt32(item["CustomerID"]) == SessionManager.LinkedCustomerID)
                    {
                        cmbCustomer.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void LoadCustomerCombo()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var adapter = new SqlDataAdapter(
                    "SELECT CustomerID, Name FROM Customers ORDER BY Name", conn);
                var table = new DataTable();
                adapter.Fill(table);
                cmbCustomer.DataSource    = table;
                cmbCustomer.DisplayMember = "Name";
                cmbCustomer.ValueMember   = "CustomerID";
            }
            catch { }
        }

        private void LoadProductCombo()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var adapter = new SqlDataAdapter(
                    "SELECT ProductID, ProductName, Quantity FROM Inventory " +
                    "WHERE Quantity > 0 ORDER BY ProductName", conn);
                var table = new DataTable();
                adapter.Fill(table);
                cmbProduct.DataSource    = table;
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember   = "ProductID";
            }
            catch { }
        }

        private void LoadOrders()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();

                string sql = "SELECT o.OrderID, c.Name AS CustomerName, i.ProductName, " +
                             "o.Quantity, o.OrderDate, o.Status " +
                             "FROM Orders o " +
                             "LEFT JOIN Customers c ON o.CustomerID = c.CustomerID " +
                             "LEFT JOIN Inventory i ON o.ProductID  = i.ProductID";

                if (SessionManager.Role == "Customer" && SessionManager.LinkedCustomerID > 0)
                    sql += " WHERE o.CustomerID = " + SessionManager.LinkedCustomerID;

                sql += " ORDER BY o.OrderID DESC";

                using var adapter = new SqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvOrders.DataSource = table;

                if (dgvOrders.Columns.Count > 0)
                {
                    dgvOrders.Columns["OrderID"].HeaderText      = "Order ID";
                    dgvOrders.Columns["CustomerName"].HeaderText = "Customer";
                    dgvOrders.Columns["ProductName"].HeaderText  = "Product";
                    dgvOrders.Columns["Quantity"].HeaderText     = "Qty";
                    dgvOrders.Columns["OrderDate"].HeaderText    = "Date";
                    dgvOrders.Columns["Status"].HeaderText       = "Status";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            txtOrderID.Text = dgvOrders.CurrentRow.Cells["OrderID"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue == null || cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer and product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter a valid quantity.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerID = Convert.ToInt32(cmbCustomer.SelectedValue);
            int productID  = Convert.ToInt32(cmbProduct.SelectedValue);

            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();

                using var cmdCheck = new SqlCommand(
                    "SELECT Quantity FROM Inventory WHERE ProductID=@pid", conn);
                cmdCheck.Parameters.AddWithValue("@pid", productID);
                int stock = Convert.ToInt32(cmdCheck.ExecuteScalar() ?? 0);

                if (qty > stock)
                {
                    MessageBox.Show(
                        "Insufficient stock!\nAvailable: " + stock + " units\nRequested: " + qty + " units",
                        "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var cmdOrder = new SqlCommand(
                    "INSERT INTO Orders (CustomerID, ProductID, Quantity, OrderDate, Status) " +
                    "VALUES (@cid, @pid, @q, GETDATE(), 'Pending')", conn);
                cmdOrder.Parameters.AddWithValue("@cid", customerID);
                cmdOrder.Parameters.AddWithValue("@pid", productID);
                cmdOrder.Parameters.AddWithValue("@q",   qty);
                cmdOrder.ExecuteNonQuery();

                using var cmdStock = new SqlCommand(
                    "UPDATE Inventory SET Quantity = Quantity - @q WHERE ProductID=@pid", conn);
                cmdStock.Parameters.AddWithValue("@q",   qty);
                cmdStock.Parameters.AddWithValue("@pid", productID);
                cmdStock.ExecuteNonQuery();

                MessageBox.Show("Order placed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtQuantity.Clear();
                LoadOrders();
                LoadProductCombo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOrderID.Text))
            {
                MessageBox.Show("Select an order to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Delete this order?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Orders WHERE OrderID=@id", conn);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtOrderID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Order deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtOrderID.Clear();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
            LoadProductCombo();
        }
    }
}
