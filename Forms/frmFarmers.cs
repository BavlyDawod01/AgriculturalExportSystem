using AgriculturalExportSystem.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmFarmers : Form
    {
        public frmFarmers()
        {
            InitializeComponent();
        }

        private void frmFarmers_Load(object sender, EventArgs e)
        {
            LoadFarmers();
        }

        private void LoadFarmers()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                string sql = "SELECT FarmerID, Name, Phone, ProductType FROM Farmers ORDER BY FarmerID";
                using var adapter = new SqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvFarmers.DataSource = table;

                if (dgvFarmers.Columns.Count > 0)
                {
                    dgvFarmers.Columns["FarmerID"].HeaderText    = "ID";
                    dgvFarmers.Columns["Name"].HeaderText        = "Name";
                    dgvFarmers.Columns["Phone"].HeaderText       = "Phone";
                    dgvFarmers.Columns["ProductType"].HeaderText = "Product Type";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading farmers: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFarmers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFarmers.CurrentRow == null) return;
            var row = dgvFarmers.CurrentRow;
            txtFarmerID.Text    = row.Cells["FarmerID"].Value?.ToString();
            txtName.Text        = row.Cells["Name"].Value?.ToString();
            txtPhone.Text       = row.Cells["Phone"].Value?.ToString();
            txtProductType.Text = row.Cells["ProductType"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "INSERT INTO Farmers (Name, Phone, ProductType) VALUES (@n,@p,@pt)", conn);
                cmd.Parameters.AddWithValue("@n",  txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@p",  txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@pt", txtProductType.Text.Trim());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Farmer added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadFarmers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFarmerID.Text))
            {
                MessageBox.Show("Select a farmer to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInputs()) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "UPDATE Farmers SET Name=@n, Phone=@p, ProductType=@pt WHERE FarmerID=@id", conn);
                cmd.Parameters.AddWithValue("@n",  txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@p",  txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@pt", txtProductType.Text.Trim());
                cmd.Parameters.AddWithValue("@id", int.Parse(txtFarmerID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Farmer updated successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadFarmers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFarmerID.Text))
            {
                MessageBox.Show("Select a farmer to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirm = MessageBox.Show("Are you sure you want to delete this farmer?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Farmers WHERE FarmerID=@id", conn);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtFarmerID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Farmer deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadFarmers();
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
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Farmer name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtFarmerID.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtProductType.Clear();
        }
    }
}
