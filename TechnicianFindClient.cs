using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class TechnicianFindClient : Form
    {
        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public int technicianId;

        public TechnicianFindClient()
        {
            InitializeComponent();
        }

        public TechnicianFindClient(int id)
        {
            technicianId = id;
            InitializeComponent();
        }

        private void TechnicianFindClient_Load(object sender, EventArgs e)
        {
            LoadClientRequests();
        }

        private void LoadClientRequests()
        {
            string query = @"
                SELECT cr.Id, c.Username AS ClientName, c.Phone, c.Email,
                       cr.ProblemType, cr.Description, cr.Location, cr.Budget, cr.SubmittedAt
                FROM ClientRequest cr
                INNER JOIN client c ON cr.ClientId = c.Id
                WHERE (cr.IsConfirmed = 0 OR cr.IsConfirmed IS NULL)
                  AND cr.Id NOT IN (
                      SELECT RequestId FROM TechnicianCancelledRequests
                      WHERE TechnicianId = @techId
                  )
                ORDER BY cr.SubmittedAt DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@techId", technicianId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }

            // Hide ID
            dataGridView1.Columns["Id"].Visible = false;

            // Rename headers
            dataGridView1.Columns["ClientName"].HeaderText = "Client Name";
            dataGridView1.Columns["Phone"].HeaderText = "Phone";
            dataGridView1.Columns["Email"].HeaderText = "Email";
            dataGridView1.Columns["ProblemType"].HeaderText = "Problem Type";
            dataGridView1.Columns["Description"].HeaderText = "Description";
            dataGridView1.Columns["Location"].HeaderText = "Location";
            dataGridView1.Columns["Budget"].HeaderText = "Budget (BDT)";
            dataGridView1.Columns["SubmittedAt"].HeaderText = "Submitted At";

            // Fill mode then FillWeight
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns["ClientName"].FillWeight = 100;
            dataGridView1.Columns["Phone"].FillWeight = 120;
            dataGridView1.Columns["Email"].FillWeight = 160;
            dataGridView1.Columns["ProblemType"].FillWeight = 115;
            dataGridView1.Columns["Description"].FillWeight = 185;
            dataGridView1.Columns["Location"].FillWeight = 110;
            dataGridView1.Columns["Budget"].FillWeight = 100;
            dataGridView1.Columns["SubmittedAt"].FillWeight = 140;

            // Description wraps
            dataGridView1.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Style
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dataGridView1.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ScrollBars = ScrollBars.Horizontal;
        }

        private void confirmBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            string client = dataGridView1.SelectedRows[0].Cells["ClientName"].Value?.ToString() ?? "";

            if (MessageBox.Show($"Are you sure you want to confirm the request from '{client}'?",
                "Confirm Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1. Mark request as confirmed
                SqlCommand cmd = new SqlCommand(
                    "UPDATE ClientRequest SET IsConfirmed=1, TechnicianId=@techId, ConfirmedAt=GETDATE() WHERE Id=@reqId", conn);
                cmd.Parameters.AddWithValue("@techId", technicianId);
                cmd.Parameters.AddWithValue("@reqId", requestId);
                cmd.ExecuteNonQuery();

                // 2. Get the ClientId from the request
                SqlCommand getClient = new SqlCommand(
                    "SELECT ClientId, ProblemType FROM ClientRequest WHERE Id = @reqId", conn);
                getClient.Parameters.AddWithValue("@reqId", requestId);
                SqlDataReader dr = getClient.ExecuteReader();
                int clientId = 0;
                string problemType = "";
                if (dr.Read())
                {
                    clientId = Convert.ToInt32(dr["ClientId"]);
                    problemType = dr["ProblemType"].ToString();
                }
                dr.Close();

                // 3. Insert notification for the client
                if (clientId > 0)
                {
                    SqlCommand notif = new SqlCommand(@"
                        INSERT INTO ClientNotifications (ClientId, TechnicianId, RequestId, Message, CreatedAt, IsRead)
                        VALUES (@clientId, @techId, @reqId, @msg, GETDATE(), 0)", conn);
                    notif.Parameters.AddWithValue("@clientId", clientId);
                    notif.Parameters.AddWithValue("@techId", technicianId);
                    notif.Parameters.AddWithValue("@reqId", requestId);
                    notif.Parameters.AddWithValue("@msg", $"{client} has confirmed your {problemType} request. Get ready!");
                    notif.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Request confirmed!", "✔ Confirmed",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadClientRequests();
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
            string client = dataGridView1.SelectedRows[0].Cells["ClientName"].Value?.ToString() ?? "";

            if (MessageBox.Show($"Are you sure you want to cancel the request from '{client}'?",
                "Cancel Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    @"IF NOT EXISTS (SELECT 1 FROM TechnicianCancelledRequests WHERE TechnicianId=@techId AND RequestId=@reqId)
                      INSERT INTO TechnicianCancelledRequests (TechnicianId, RequestId, CancelledAt)
                      VALUES (@techId, @reqId, GETDATE())", conn);
                cmd.Parameters.AddWithValue("@techId", technicianId);
                cmd.Parameters.AddWithValue("@reqId", requestId);
                cmd.ExecuteNonQuery();
            }

            LoadClientRequests();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Technician_Profile frm = new Technician_Profile();
            frm.technicianId = technicianId;
            frm.Show();
            this.Close();
        }
    }
}