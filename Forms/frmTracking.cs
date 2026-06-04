using AgriculturalExportSystem.Database;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AgriculturalExportSystem.Forms
{
    public partial class frmTracking : Form
    {
        public frmTracking()
        {
            InitializeComponent();
        }

        private void frmTracking_Load(object sender, EventArgs e)
        {
            if (SessionManager.Role == "Customer" && SessionManager.LinkedCustomerID > 0)
            {
                lblInfo.Text = "Showing your shipments. Enter a Shipment ID to search for a specific one.";
                LoadAllForCustomer();
            }
            else
            {
                lblInfo.Text = "Enter a Shipment ID to search, or click Show All to view all shipments.";
            }
        }

        private void LoadAllForCustomer()
        {
            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                string sql =
                    "SELECT s.ShipmentID, s.OrderID, c.Name AS Customer, " +
                    "i.ProductName, o.Quantity, s.ShipmentMethod, s.Status, s.LastUpdated " +
                    "FROM Shipments s " +
                    "LEFT JOIN Orders o    ON s.OrderID    = o.OrderID " +
                    "LEFT JOIN Customers c ON o.CustomerID = c.CustomerID " +
                    "LEFT JOIN Inventory i ON o.ProductID  = i.ProductID " +
                    "WHERE o.CustomerID = @cid " +
                    "ORDER BY s.ShipmentID DESC";
                using var adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@cid", SessionManager.LinkedCustomerID);
                var table = new DataTable();
                adapter.Fill(table);
                dgvTracking.DataSource = table;
                StyleGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtShipmentID.Text.Trim(), out int shipID))
            {
                MessageBox.Show("Enter a valid Shipment ID (number).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();

                string sql =
                    "SELECT s.ShipmentID, s.OrderID, c.Name AS Customer, " +
                    "i.ProductName, o.Quantity, s.ShipmentMethod, s.Status, s.LastUpdated " +
                    "FROM Shipments s " +
                    "LEFT JOIN Orders o    ON s.OrderID    = o.OrderID " +
                    "LEFT JOIN Customers c ON o.CustomerID = c.CustomerID " +
                    "LEFT JOIN Inventory i ON o.ProductID  = i.ProductID " +
                    "WHERE s.ShipmentID = @sid";

                if (SessionManager.Role == "Customer" && SessionManager.LinkedCustomerID > 0)
                    sql += " AND o.CustomerID = " + SessionManager.LinkedCustomerID;

                using var adapter = new SqlDataAdapter(sql, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@sid", shipID);
                var table = new DataTable();
                adapter.Fill(table);

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("No shipment found with that ID.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvTracking.DataSource = null;
                    pnlDetail.Visible = false;
                    return;
                }

                dgvTracking.DataSource = table;
                StyleGrid();
                ShowDetail(table.Rows[0]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtShipmentID.Clear();
            pnlDetail.Visible = false;

            if (SessionManager.Role == "Customer")
            {
                LoadAllForCustomer();
                return;
            }

            try
            {
                using var conn = DBConnection.GetConnection();
                conn.Open();
                string sql =
                    "SELECT s.ShipmentID, s.OrderID, c.Name AS Customer, " +
                    "i.ProductName, o.Quantity, s.ShipmentMethod, s.Status, s.LastUpdated " +
                    "FROM Shipments s " +
                    "LEFT JOIN Orders o    ON s.OrderID    = o.OrderID " +
                    "LEFT JOIN Customers c ON o.CustomerID = c.CustomerID " +
                    "LEFT JOIN Inventory i ON o.ProductID  = i.ProductID " +
                    "ORDER BY s.ShipmentID DESC";
                using var adapter = new SqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvTracking.DataSource = table;
                StyleGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowDetail(DataRow row)
        {
            lblDetailShipID.Text   = "Shipment ID : " + row["ShipmentID"];
            lblDetailOrder.Text    = "Order ID    : " + row["OrderID"];
            lblDetailCustomer.Text = "Customer    : " + row["Customer"];
            lblDetailProduct.Text  = "Product     : " + row["ProductName"];
            lblDetailMethod.Text   = "Method      : " + row["ShipmentMethod"];
            lblDetailStatus.Text   = "Status      : " + row["Status"];
            lblDetailUpdated.Text  = "Last Update : " +
                Convert.ToDateTime(row["LastUpdated"]).ToString("dd MMM yyyy HH:mm");

            lblDetailStatus.ForeColor = row["Status"].ToString() switch
            {
                "Delivered" => System.Drawing.Color.FromArgb(46, 125, 50),
                "Shipped"   => System.Drawing.Color.FromArgb(245, 124, 0),
                _           => System.Drawing.Color.FromArgb(84, 110, 122)
            };

            pnlDetail.Visible = true;
        }

        private void StyleGrid()
        {
            if (dgvTracking.Columns.Count == 0) return;
            if (dgvTracking.Columns.Contains("ShipmentID"))     dgvTracking.Columns["ShipmentID"].HeaderText     = "Shipment ID";
            if (dgvTracking.Columns.Contains("OrderID"))        dgvTracking.Columns["OrderID"].HeaderText        = "Order ID";
            if (dgvTracking.Columns.Contains("Customer"))       dgvTracking.Columns["Customer"].HeaderText       = "Customer";
            if (dgvTracking.Columns.Contains("ProductName"))    dgvTracking.Columns["ProductName"].HeaderText    = "Product";
            if (dgvTracking.Columns.Contains("Quantity"))       dgvTracking.Columns["Quantity"].HeaderText       = "Qty";
            if (dgvTracking.Columns.Contains("ShipmentMethod")) dgvTracking.Columns["ShipmentMethod"].HeaderText = "Method";
            if (dgvTracking.Columns.Contains("Status"))         dgvTracking.Columns["Status"].HeaderText         = "Status";
            if (dgvTracking.Columns.Contains("LastUpdated"))    dgvTracking.Columns["LastUpdated"].HeaderText    = "Last Updated";
        }
    }
}
