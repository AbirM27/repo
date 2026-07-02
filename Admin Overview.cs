

using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class Admin_Overview : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        int selectedID = 0;
        string selectedTableSearch = "";

        public Admin_Overview()
        {
            InitializeComponent();

            // Draw divider line under sidebar title
            panelMenu.Paint += panelMenu_Paint;

            // Draw bottom border under panelTop
            panelTop.Paint += panelTop_Paint;
        }

        // ?? Paint events ??????????????????????????????????????????????????????

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(40, 60, 110), 1))
                e.Graphics.DrawLine(pen, 14, 58, 206, 58);
        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(210, 215, 235), 1))
                e.Graphics.DrawLine(pen, 0, panelTop.Height - 1, panelTop.Width, panelTop.Height - 1);
        }

        // ?? Load ??????????????????????????????????????????????????????????????

        private void Admin_Overview_Load(object sender, EventArgs e)
        {
            dataView.AllowUserToAddRows = false;
            LoadCounts();
        }

        // ?? Stats ?????????????????????????????????????????????????????????????

        private void LoadCounts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand techCmd = new SqlCommand("SELECT COUNT(*) FROM Technician", conn);
                int totalTechnician = Convert.ToInt32(techCmd.ExecuteScalar());
                totalTech.Text = totalTechnician.ToString();

                SqlCommand clientCmd = new SqlCommand("SELECT COUNT(*) FROM client", conn);
                int totalClients = Convert.ToInt32(clientCmd.ExecuteScalar());
                totalCl.Text = totalClients.ToString();

                totalRec.Text = (totalTechnician + totalClients).ToString();
            }
        }

        // ?? Sidebar buttons ???????????????????????????????????????????????????

        private void technicianBtn_Click(object sender, EventArgs e) { }

        private void technicianBtn_Click_1(object sender, EventArgs e)
        {
            LoadCounts();

            string query = "SELECT id, Username, Gender, Age, Phone, Email FROM Technician";
            SqlDataAdapter da = new SqlDataAdapter(query, connectionString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataView.DataSource = dt;
            dataView.Columns["id"].Visible = false;

            foreach (DataGridViewRow row in dataView.Rows)
            {
                if (row.Cells["id"].Value == DBNull.Value || row.Cells["id"].Value == null)
                    row.Visible = false;
            }

            if (dataView.Columns.Contains("RequestDeskBtn"))
                dataView.Columns.Remove("RequestDeskBtn");
            if (dataView.Columns.Contains("ServiceHistoryBtn"))
                dataView.Columns.Remove("ServiceHistoryBtn");

            DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
            btnCol.Name = "ServiceHistoryBtn";
            btnCol.HeaderText = "Service History";
            btnCol.Text = "Service History";
            btnCol.UseColumnTextForButtonValue = true;
            btnCol.Width = 130;
            dataView.Columns.Add(btnCol);

            selectedTableSearch = "Technician";
        }

        private void clientsBtn_Click(object sender, EventArgs e)
        {
            string query = "SELECT id, Username, Email, Phone, Address FROM client";
            SqlDataAdapter da = new SqlDataAdapter(query, connectionString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataView.DataSource = dt;
            dataView.Columns["id"].Visible = false;

            foreach (DataGridViewRow row in dataView.Rows)
            {
                if (row.Cells["id"].Value == DBNull.Value || row.Cells["id"].Value == null)
                    row.Visible = false;
            }

            if (dataView.Columns.Contains("ServiceHistoryBtn"))
                dataView.Columns.Remove("ServiceHistoryBtn");
            if (dataView.Columns.Contains("RequestDeskBtn"))
                dataView.Columns.Remove("RequestDeskBtn");

            DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
            btnCol.Name = "RequestDeskBtn";
            btnCol.HeaderText = "Request Desk";
            btnCol.Text = "Request Desk";
            btnCol.UseColumnTextForButtonValue = true;
            btnCol.Width = 130;
            dataView.Columns.Add(btnCol);

            selectedTableSearch = "Client";
        }

        // ?? DataGridView cell click ???????????????????????????????????????????

        private void dataView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // ?? Service History button (Technician rows) ??????????????????????
            bool isServiceHistoryColumn = dataView.Columns.Contains("ServiceHistoryBtn")
                                          && e.ColumnIndex == dataView.Columns["ServiceHistoryBtn"].Index;
            if (isServiceHistoryColumn)
            {
                int technicianId = Convert.ToInt32(dataView.Rows[e.RowIndex].Cells["id"].Value);

                TechnicianHistory historyForm = new TechnicianHistory(technicianId, showBackButton: true, fromAdmin: true);
                historyForm.FormClosed += historyForm_FormClosed;
                historyForm.Show();
                this.Hide();
            }

            // ?? Request Desk button (Client rows) ?????????????????????????????
            bool isRequestDeskColumn = dataView.Columns.Contains("RequestDeskBtn")
                                       && e.ColumnIndex == dataView.Columns["RequestDeskBtn"].Index;
            if (isRequestDeskColumn)
            {
                int clientId = Convert.ToInt32(dataView.Rows[e.RowIndex].Cells["id"].Value);

                ClientPendingReq requestForm = new ClientPendingReq(clientId, showBackButton: true, fromAdmin: true);
                requestForm.FormClosed += requestForm_FormClosed;
                requestForm.Show();
                this.Hide();
            }
        }

        // When TechnicianHistory closes, bring Admin back
        private void historyForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        // When ClientPendingReq closes, bring Admin back
        private void requestForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        // ?? Delete ????????????????????????????????????????????????????????????

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row.");
                return;
            }

            int id = Convert.ToInt32(dataView.SelectedRows[0].Cells["id"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                if (selectedTableSearch == "Client")
                {
                    SqlCommand deleteRequests = new SqlCommand("DELETE FROM ClientRequest WHERE ClientId = @id", conn);
                    deleteRequests.Parameters.AddWithValue("@id", id);
                    deleteRequests.ExecuteNonQuery();

                    SqlCommand deleteClient = new SqlCommand("DELETE FROM client WHERE id = @id", conn);
                    deleteClient.Parameters.AddWithValue("@id", id);
                    deleteClient.ExecuteNonQuery();
                }
                else if (selectedTableSearch == "Technician")
                {
                    SqlCommand deleteTech = new SqlCommand("DELETE FROM Technician WHERE id = @id", conn);
                    deleteTech.Parameters.AddWithValue("@id", id);
                    deleteTech.ExecuteNonQuery();
                }
                else
                {
                    MessageBox.Show("Please select Client or Technician first.");
                    return;
                }

                MessageBox.Show("Deleted successfully.");
                LoadCounts();

                if (selectedTableSearch == "Client")
                    clientsBtn.PerformClick();
                else if (selectedTableSearch == "Technician")
                    technicianBtn.PerformClick();
            }
        }

        // ?? Search ????????????????????????????????????????????????????????????

        private void searchBtn_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            string query = "";

            if (selectedTableSearch == "Client")
                query = "SELECT id, Username, Email, Phone FROM Client WHERE Username LIKE @search OR Email LIKE @search";
            else if (selectedTableSearch == "Technician")
                query = "SELECT id, Username, Gender, Age, Phone, Email FROM Technician WHERE Username LIKE @search OR Email LIKE @search";
            else
            {
                MessageBox.Show("Please select Client or Technician first.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataView.DataSource = dt;
            }
        }

        // ?? Other buttons ?????????????????????????????????????????????????????

        private void changePassBtn_Click(object sender, EventArgs e)
        {
            AdminChangePass frm = new AdminChangePass();
            frm.Show();
            this.Close();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            choseOp frm = new choseOp();
            frm.Show();
            this.Close();
        }

        // ?? No-op label clicks ????????????????????????????????????????????????

        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
    }
}