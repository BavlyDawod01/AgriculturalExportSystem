using AgriculturalExportSystem.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmCustomers : Form
    {
        public frmCustomers()
        {
            InitializeComponent();
        }

        private void frmCustomers_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var adapter = new SqlDataAdapter(
                    "SELECT CustomerID, Name, Country, Phone FROM Customers ORDER BY CustomerID", conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvCustomers.DataSource = table;

                if (dgvCustomers.Columns.Count > 0)
                {
                    dgvCustomers.Columns["CustomerID"].HeaderText = "ID";
                    dgvCustomers.Columns["Name"].HeaderText       = "Name";
                    dgvCustomers.Columns["Country"].HeaderText    = "Country";
                    dgvCustomers.Columns["Phone"].HeaderText      = "Phone";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;
            var row = dgvCustomers.CurrentRow;
            txtCustomerID.Text = row.Cells["CustomerID"].Value?.ToString();
            txtName.Text       = row.Cells["Name"].Value?.ToString();
            txtCountry.Text    = row.Cells["Country"].Value?.ToString();
            txtPhone.Text      = row.Cells["Phone"].Value?.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "INSERT INTO Customers (Name, Country, Phone) VALUES (@n,@c,@p)", conn);
                cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@c", txtCountry.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer added.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerID.Text))
            {
                MessageBox.Show("Select a customer to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInputs()) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "UPDATE Customers SET Name=@n, Country=@c, Phone=@p WHERE CustomerID=@id", conn);
                cmd.Parameters.AddWithValue("@n",  txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@c",  txtCountry.Text.Trim());
                cmd.Parameters.AddWithValue("@p",  txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@id", int.Parse(txtCustomerID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerID.Text))
            {
                MessageBox.Show("Select a customer to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Delete this customer?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerID=@id", conn);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtCustomerID.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadCustomers();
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
                MessageBox.Show("Customer name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtCustomerID.Clear();
            txtName.Clear();
            txtCountry.Clear();
            txtPhone.Clear();
        }
    }
}
