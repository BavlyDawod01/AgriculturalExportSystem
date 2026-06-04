using AgriculturalExportSystem.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmInventory : Form
    {
        public frmInventory()
        {
            InitializeComponent();
        }

        private void frmInventory_Load(object sender, EventArgs e)
        {
            LoadFarmerCombo();
            LoadInventory();

            string role = SessionManager.Role;
            bool isAdmin  = (role == "Admin");
            bool isFarmer = (role == "Farmer");

            btnDelete.Enabled = isAdmin;
            btnUpdate.Enabled = isAdmin || isFarmer;
            btnAdd.Enabled    = isAdmin || isFarmer;

            if (isFarmer)
            {
                cmbFarmerID.Enabled = false;
                foreach (DataRowView item in cmbFarmerID.Items)
                {
                    if (Convert.ToInt32(item["FarmerID"]) == SessionManager.LinkedFarmerID)
                    {
                        cmbFarmerID.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void LoadFarmerCombo()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var adapter = new SqlDataAdapter(
                    "SELECT FarmerID, Name FROM Farmers ORDER BY Name", conn);
                var table = new DataTable();
                adapter.Fill(table);
                cmbFarmerID.DataSource    = table;
                cmbFarmerID.DisplayMember = "Name";
                cmbFarmerID.ValueMember   = "FarmerID";
            }
            catch { }
        }

        private void LoadInventory()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();

                string sql;
                SqlDataAdapter adapter;

                if (SessionManager.Role == "Farmer" && SessionManager.LinkedFarmerID > 0)
                {
                    sql = "SELECT i.ProductID, i.ProductName, i.Quantity, f.Name AS FarmerName, i.DateAdded " +
                          "FROM Inventory i LEFT JOIN Farmers f ON i.FarmerID = f.FarmerID " +
                          "WHERE i.FarmerID = @fid ORDER BY i.ProductID";
                    adapter = new SqlDataAdapter(sql, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@fid", SessionManager.LinkedFarmerID);
                }
                else
                {
                    sql = "SELECT i.ProductID, i.ProductName, i.Quantity, f.Name AS FarmerName, i.DateAdded " +
                          "FROM Inventory i LEFT JOIN Farmers f ON i.FarmerID = f.FarmerID " +
                          "ORDER BY i.ProductID";
                    adapter = new SqlDataAdapter(sql, conn);
                }

                var table = new DataTable();
                adapter.Fill(table);
                dgvInventory.DataSource = table;

                if (dgvInventory.Columns.Count > 0)
                {
                    dgvInventory.Columns["ProductID"].HeaderText   = "ID";
                    dgvInventory.Columns["ProductName"].HeaderText = "Product Name";
                    dgvInventory.Columns["Quantity"].HeaderText    = "Quantity";
                    dgvInventory.Columns["FarmerName"].HeaderText  = "Farmer";
                    dgvInventory.Columns["DateAdded"].HeaderText   = "Date Added";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null) return;
            var row = dgvInventory.CurrentRow;
            txtProductID.Text   = row.Cells["ProductID"].Value?.ToString();
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
            txtQuantity.Text    = row.Cells["Quantity"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            try
            {
                int farmerID = SessionManager.Role == "Farmer"
                    ? SessionManager.LinkedFarmerID
                    : (cmbFarmerID.SelectedValue != null ? Convert.ToInt32(cmbFarmerID.SelectedValue) : 0);

                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "INSERT INTO Inventory (ProductName, Quantity, FarmerID, DateAdded) " +
                    "VALUES (@pn, @q, @fid, GETDATE())", conn);
                cmd.Parameters.AddWithValue("@pn",  txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@q",   int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@fid", farmerID);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product added to inventory.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductID.Text))
            {
                MessageBox.Show("Select a product to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInputs()) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "UPDATE Inventory SET ProductName=@pn, Quantity=@q WHERE ProductID=@id", conn);
                cmd.Parameters.AddWithValue("@pn", txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@q",  int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@id", int.Parse(txtProductID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductID.Text))
            {
                MessageBox.Show("Select a product to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Delete this product?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Inventory WHERE ProductID=@id", conn);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtProductID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Product deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Product name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Enter a valid quantity (0 or more).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtQuantity.Clear();
        }
    }
}
