using AgriculturalExportSystem.Database;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmWelcome : Form
    {
        public frmWelcome()
        {
            InitializeComponent();
        }

        private void frmWelcome_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            if (!DBConnection.TestConnection())
            {
                MessageBox.Show(
                    "Cannot connect to SQL Server.\n\n" +
                    "Please make sure:\n" +
                    "1. SQL Server is running\n" +
                    "2. The database 'AgriculturalExportDB' exists\n" +
                    "3. Run Database.sql in SSMS first\n\n" +
                    "Connection: Server=.\\SQLEXPRESS",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            var login = new frmLogin();
            login.Show();
            this.Hide();
        }
    }
}
