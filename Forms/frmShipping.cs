using AgriculturalExportSystem.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmShipping : Form
    {
        public frmShipping()
        {
            InitializeComponent();
        }

        private void frmShipping_Load(object sender, EventArgs e)
        {
            cmbMethod.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            LoadOrderCombo();
            LoadShipments();
        }

        private void LoadOrderCombo()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                string sql =
                    "SELECT o.OrderID, " +
                    "CAST(o.OrderID AS VARCHAR) + ' - ' + c.Name + ' (' + i.ProductName + ')' AS OrderLabel " +
                    "FROM Orders o " +
                    "LEFT JOIN Customers c ON o.CustomerID = c.CustomerID " +
                    "LEFT JOIN Inventory i ON o.ProductID  = i.ProductID " +
                    "ORDER BY o.OrderID DESC";
                using var adapter = new SqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                cmbOrderID.DataSource    = table;
                cmbOrderID.DisplayMember = "OrderLabel";
                cmbOrderID.ValueMember   = "OrderID";
            }
            catch { }
        }

        private void LoadShipments()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                string sql =
                    "SELECT s.ShipmentID, s.OrderID, c.Name AS Customer, " +
                    "i.ProductName, s.ShipmentMethod, s.Status, s.LastUpdated " +
                    "FROM Shipments s " +
                    "LEFT JOIN Orders o    ON s.OrderID    = o.OrderID " +
                    "LEFT JOIN Customers c ON o.CustomerID = c.CustomerID " +
                    "LEFT JOIN Inventory i ON o.ProductID  = i.ProductID " +
                    "ORDER BY s.ShipmentID DESC";
                using var adapter = new SqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvShipments.DataSource = table;

                if (dgvShipments.Columns.Count > 0)
                {
                    dgvShipments.Columns["ShipmentID"].HeaderText     = "Shipment ID";
                    dgvShipments.Columns["OrderID"].HeaderText        = "Order ID";
                    dgvShipments.Columns["Customer"].HeaderText       = "Customer";
                    dgvShipments.Columns["ProductName"].HeaderText    = "Product";
                    dgvShipments.Columns["ShipmentMethod"].HeaderText = "Method";
                    dgvShipments.Columns["Status"].HeaderText         = "Status";
                    dgvShipments.Columns["LastUpdated"].HeaderText    = "Last Updated";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading shipments: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvShipments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvShipments.CurrentRow == null) return;
            var row = dgvShipments.CurrentRow;
            txtShipmentID.Text = row.Cells["ShipmentID"].Value?.ToString();

            string? method = row.Cells["ShipmentMethod"].Value?.ToString();
            string? status = row.Cells["Status"].Value?.ToString();

            if (method != null && cmbMethod.Items.Contains(method))
                cmbMethod.SelectedItem = method;
            if (status != null && cmbStatus.Items.Contains(status))
                cmbStatus.SelectedItem = status;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (cmbOrderID.SelectedValue == null)
            {
                MessageBox.Show("Select an order to create a shipment.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int orderID = Convert.ToInt32(cmbOrderID.SelectedValue);
                using var conn = DBConnection.GetConnection();
                conn.Open();

                using var cmd = new SqlCommand(
                    "INSERT INTO Shipments (OrderID, ShipmentMethod, Status, LastUpdated) " +
                    "VALUES (@oid, @m, 'Pending', GETDATE())", conn);
                cmd.Parameters.AddWithValue("@oid", orderID);
                cmd.Parameters.AddWithValue("@m",   cmbMethod.SelectedItem!.ToString());
                cmd.ExecuteNonQuery();

                using var cmdOrder = new SqlCommand(
                    "UPDATE Orders SET Status='Shipped' WHERE OrderID=@oid", conn);
                cmdOrder.Parameters.AddWithValue("@oid", orderID);
                cmdOrder.ExecuteNonQuery();

                MessageBox.Show("Shipment created successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadShipments();
                LoadOrderCombo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtShipmentID.Text))
            {
                MessageBox.Show("Select a shipment to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                using var cmd = new SqlCommand(
                    "UPDATE Shipments SET Status=@s, LastUpdated=GETDATE() WHERE ShipmentID=@id", conn);
                cmd.Parameters.AddWithValue("@s",  cmbStatus.SelectedItem!.ToString());
                cmd.Parameters.AddWithValue("@id", int.Parse(txtShipmentID.Text));
                cmd.ExecuteNonQuery();

                MessageBox.Show("Shipment status updated.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadShipments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadShipments();
            LoadOrderCombo();
        }
    }
}
