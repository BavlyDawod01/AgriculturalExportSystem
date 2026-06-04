using AgriculturalExportSystem.Database;
using Microsoft.Data.SqlClient;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirm  = txtConfirmPassword.Text.Trim();
            string phone    = txtPhone.Text.Trim();
            string role     = cmbRole.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (UsernameExists(username))
            {
                MessageBox.Show("Username already taken. Please choose another.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RegisterUser(fullName, username, password, phone, role);
        }

        private bool UsernameExists(string username)
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@u", conn);
                cmd.Parameters.AddWithValue("@u", username);
                return (int)cmd.ExecuteScalar()! > 0;
            }
            catch { return false; }
        }

        private void RegisterUser(string fullName, string username,
            string password, string phone, string role)
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();

                string sqlUser = "INSERT INTO Users (FullName,Username,Password,Phone,Role) " +
                                 "OUTPUT INSERTED.UserID VALUES (@fn,@u,@p,@ph,@r)";
                using var cmdUser = new SqlCommand(sqlUser, conn);
                cmdUser.Parameters.AddWithValue("@fn", fullName);
                cmdUser.Parameters.AddWithValue("@u",  username);
                cmdUser.Parameters.AddWithValue("@p",  password);
                cmdUser.Parameters.AddWithValue("@ph", phone);
                cmdUser.Parameters.AddWithValue("@r",  role);
                int newUserID = (int)cmdUser.ExecuteScalar()!;

                if (role == "Farmer")
                {
                    using var cmdF = new SqlCommand(
                        "INSERT INTO Farmers (UserID,Name,Phone,ProductType) VALUES (@uid,@n,@ph,'General')", conn);
                    cmdF.Parameters.AddWithValue("@uid", newUserID);
                    cmdF.Parameters.AddWithValue("@n",   fullName);
                    cmdF.Parameters.AddWithValue("@ph",  phone);
                    cmdF.ExecuteNonQuery();
                }
                else if (role == "Customer")
                {
                    using var cmdC = new SqlCommand(
                        "INSERT INTO Customers (UserID,Name,Country,Phone) VALUES (@uid,@n,'Unknown',@ph)", conn);
                    cmdC.Parameters.AddWithValue("@uid", newUserID);
                    cmdC.Parameters.AddWithValue("@n",   fullName);
                    cmdC.Parameters.AddWithValue("@ph",  phone);
                    cmdC.ExecuteNonQuery();
                }

                MessageBox.Show("Account created successfully!\nYou can now log in.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating account: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
