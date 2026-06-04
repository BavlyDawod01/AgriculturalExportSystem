using AgriculturalExportSystem.Database;
using AgriculturalExportSystem.Models;
using Microsoft.Data.SqlClient;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User? user = AuthenticateUser(username, password, role);

            if (user == null)
            {
                MessageBox.Show("Invalid username, password, or role.\nPlease try again.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                return;
            }

            SessionManager.CurrentUser = user;
            LoadLinkedIDs(user);

            this.Hide();
            var dashboard = new frmDashboard();
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();
        }

        private User? AuthenticateUser(string username, string password, string role)
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                string sql = "SELECT UserID, FullName, Username, Phone, Role FROM Users " +
                             "WHERE Username=@u AND Password=@p AND Role=@r";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.Parameters.AddWithValue("@r", role);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new User
                    {
                        UserID   = (int)reader["UserID"],
                        FullName = reader["FullName"].ToString()!,
                        Username = reader["Username"].ToString()!,
                        Phone    = reader["Phone"]?.ToString() ?? "",
                        Role     = reader["Role"].ToString()!
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        private void LoadLinkedIDs(User user)
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                if (user.Role == "Farmer")
                {
                    using var cmd = new SqlCommand(
                        "SELECT FarmerID FROM Farmers WHERE UserID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", user.UserID);
                    var result = cmd.ExecuteScalar();
                    SessionManager.LinkedFarmerID = result != null ? (int)result : 0;
                }
                else if (user.Role == "Customer")
                {
                    using var cmd = new SqlCommand(
                        "SELECT CustomerID FROM Customers WHERE UserID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", user.UserID);
                    var result = cmd.ExecuteScalar();
                    SessionManager.LinkedCustomerID = result != null ? (int)result : 0;
                }
            }
            catch { }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var register = new frmRegister();
            register.ShowDialog(this);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
