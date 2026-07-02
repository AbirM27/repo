using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class ClientPendingReq : Form
    {
        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        private int clientId;
        private bool openedFromAdmin = false; // ? new field

        public ClientPendingReq(int id, bool showBackButton = true, bool fromAdmin = false)
        {
            InitializeComponent();
            clientId = id;
            backBtn.Visible = showBackButton;
            openedFromAdmin = fromAdmin; // ? store it
        }

        private void ClientPendingReq_Load(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void LoadRequests()
        {
            if (clientId == 0) return;

            string query = "SELECT Id, ProblemType, Description, Location, Budget, SubmittedAt FROM ClientRequest WHERE ClientId = @id ORDER BY SubmittedAt DESC";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@id", clientId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }

            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].Visible = false;
            if (dataGridView1.Columns["ProblemType"] != null)
                dataGridView1.Columns["ProblemType"].HeaderText = "Problem Type";
            if (dataGridView1.Columns["Budget"] != null)
                dataGridView1.Columns["Budget"].HeaderText = "Budget (BDT)";
            if (dataGridView1.Columns["SubmittedAt"] != null)
                dataGridView1.Columns["SubmittedAt"].HeaderText = "Submitted At";

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            if (openedFromAdmin)
            {
                this.Close(); 
            }
            else
            {
                Client_Profile frm = new Client_Profile();
                frm.clientId = clientId;
                frm.Show();
                this.Close();
            }
        }

        private void topPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}