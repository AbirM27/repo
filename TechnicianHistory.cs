using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace choseOPtion
{
    public partial class TechnicianHistory : Form
    {


        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public string username;

        public int technicianId;
        private int TechnicianId;
        private bool openedFromAdmin = false; // ? add this field at the top

        public TechnicianHistory(int id, bool showBackButton = true, bool fromAdmin = false)
        {
            technicianId = id;
            InitializeComponent();
            TechnicianId = technicianId;
            this.username = username;
            backBtn.Visible = showBackButton;
            openedFromAdmin = fromAdmin; // ? store it
        }



        private void TechnicianHistory_Load(object sender, EventArgs e)
        {
            backBtn.Location = new System.Drawing.Point(topPanel.Width - backBtn.Width - 20, 27);
            LoadHistory();
        }

        private void LoadHistory()
        {
            if (technicianId == 0) return;

            // Load all confirmed requests by this technician
            string query = @"SELECT cr.Id, c.Username AS ClientName, c.Phone, c.Email,
                                    cr.ProblemType, cr.Description, cr.Location, cr.Budget, cr.ConfirmedAt
                             FROM ClientRequest cr
                             INNER JOIN Client c ON cr.ClientId = c.Id
                             WHERE cr.TechnicianId = @techId AND cr.IsConfirmed = 1
                             ORDER BY cr.ConfirmedAt DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@techId", technicianId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["Id"].Visible = false;
            }

            // Style the grid
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Rename columns
            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].HeaderText = "#";
            if (dataGridView1.Columns["ClientName"] != null)
                dataGridView1.Columns["ClientName"].HeaderText = "Client Name";
            if (dataGridView1.Columns["Phone"] != null)
                dataGridView1.Columns["Phone"].HeaderText = "Phone";
            if (dataGridView1.Columns["ProblemType"] != null)
                dataGridView1.Columns["ProblemType"].HeaderText = "Problem Type";
            if (dataGridView1.Columns["Description"] != null)
                dataGridView1.Columns["Description"].HeaderText = "Description";
            if (dataGridView1.Columns["Location"] != null)
                dataGridView1.Columns["Location"].HeaderText = "Location";
            if (dataGridView1.Columns["Budget"] != null)
                dataGridView1.Columns["Budget"].HeaderText = "Budget (BDT)";
            if (dataGridView1.Columns["Email"] != null)
                dataGridView1.Columns["Email"].HeaderText = "Email";
            if (dataGridView1.Columns["ConfirmedAt"] != null)
                dataGridView1.Columns["ConfirmedAt"].HeaderText = "Confirmed At";
        }


        private void backBtn_Click(object sender, EventArgs e)
        {
            if (openedFromAdmin)
            {
                this.Close(); // Admin_Overview shows itself via FormClosed event
            }
            else
            {
                Technician_Profile frm = new Technician_Profile();
                frm.technicianId = technicianId;
                frm.Show();
                this.Close();
            }
        }
        private void topPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
