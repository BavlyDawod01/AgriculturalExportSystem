using AgriculturalExportSystem.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 3; // default: Employee
            txtPassword.PasswordChar = '*';
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var adapter = new SqlDataAdapter(
                    "SELECT UserID, FullName, Username, Phone, Role " +
                    "FROM Users ORDER BY Role, FullName", conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvUsers.DataSource = table;

                if (dgvUsers.Columns.Count > 0)
                {
                    dgvUsers.Columns["UserID"].HeaderText   = "ID";
                    dgvUsers.Columns["FullName"].HeaderText = "Full Name";
                    dgvUsers.Columns["Username"].HeaderText = "Username";
                    dgvUsers.Columns["Phone"].HeaderText    = "Phone";
                    dgvUsers.Columns["Role"].HeaderText     = "Role";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            var row = dgvUsers.CurrentRow;
            txtUserID.Text   = row.Cells["UserID"].Value?.ToString();
            txtFullName.Text = row.Cells["FullName"].Value?.ToString();
            txtUsername.Text = row.Cells["Username"].Value?.ToString();
            txtPhone.Text    = row.Cells["Phone"].Value?.ToString();
            txtPassword.Clear();

            string? role = row.Cells["Role"].Value?.ToString();
            if (role != null && cmbRole.Items.Contains(role))
                cmbRole.SelectedItem = role;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Full name, username, and password are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();

                using var chk = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@u", conn);
                chk.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                if ((int)chk.ExecuteScalar()! > 0)
                {
                    MessageBox.Show("Username already exists.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string role = cmbRole.SelectedItem!.ToString()!;

                using var cmd = new SqlCommand(
                    "INSERT INTO Users (FullName, Username, Password, Phone, Role) " +
                    "OUTPUT INSERTED.UserID VALUES (@fn, @u, @p, @ph, @r)", conn);
                cmd.Parameters.AddWithValue("@fn", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@u",  txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@p",  txtPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@r",  role);
                int newID = (int)cmd.ExecuteScalar()!;

                if (role == "Farmer")
                {
                    using var cf = new SqlCommand(
                        "INSERT INTO Farmers (UserID, Name, Phone, ProductType) VALUES (@uid, @n, @ph, 'General')", conn);
                    cf.Parameters.AddWithValue("@uid", newID);
                    cf.Parameters.AddWithValue("@n",   txtFullName.Text.Trim());
                    cf.Parameters.AddWithValue("@ph",  txtPhone.Text.Trim());
                    cf.ExecuteNonQuery();
                }
                else if (role == "Customer")
                {
                    using var cc = new SqlCommand(
                        "INSERT INTO Customers (UserID, Name, Country, Phone) VALUES (@uid, @n, 'Unknown', @ph)", conn);
                    cc.Parameters.AddWithValue("@uid", newID);
                    cc.Parameters.AddWithValue("@n",   txtFullName.Text.Trim());
                    cc.Parameters.AddWithValue("@ph",  txtPhone.Text.Trim());
                    cc.ExecuteNonQuery();
                }

                MessageBox.Show("User created successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserID.Text))
            {
                MessageBox.Show("Select a user to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int uid = int.Parse(txtUserID.Text);
            if (uid == SessionManager.CurrentUser?.UserID)
            {
                MessageBox.Show("You cannot delete your own account.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this user?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM Users WHERE UserID=@id", conn);
                cmd.Parameters.AddWithValue("@id", uid);
                cmd.ExecuteNonQuery();
                MessageBox.Show("User deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadUsers();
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

        private void ClearInputs()
        {
            txtUserID.Clear();
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtPhone.Clear();
            cmbRole.SelectedIndex = 3;
        }
    }
}
