using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class Client_Profile : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public int clientId;

        public Client_Profile()
        {
            InitializeComponent();
            
        }

        private void LoadProfile()
        {
            if (clientId == 0) return;

            string query = "SELECT Username, Email, Phone, Address FROM Client WHERE Id = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", clientId);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtName.Text = dr["Username"].ToString();
                    txtEmail.Text = dr["Email"].ToString();
                    txtPhone.Text = dr["Phone"].ToString();
                    txtAddress.Text = dr["Address"].ToString();
                    welcomeLabel.Text = "Welcome, " + dr["Username"].ToString() + "! 👋";
                }
            }
        }

        private void Client_Profile_Load(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void profilePhoto_Click(object sender, EventArgs e)
        {
        }

        private void profileButton_Click(object sender, EventArgs e)
        {
            panel1.Visible = !panel1.Visible;
            profileButton.Visible = false;
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            profileButton.Visible = true;
        }

        private void changePassBtn_Click(object sender, EventArgs e)
        {
            ClientChangePassword frm = new ClientChangePassword();
            frm.clientId = clientId;
            frm.Show();
            this.Hide();
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            ClientEditProfile editForm = new ClientEditProfile();
            editForm.clientId = clientId;
            editForm.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            ClientLogin frm = new ClientLogin();
            frm.Show();
            this.Close();
        }

        private void notificationbtn_Click(object sender, EventArgs e)
        {
            ClientNotifications frm = new ClientNotifications(clientId);
            frm.Show();
            this.Hide();
        }

        private void findTechbtn_Click(object sender, EventArgs e)
        {
            ClientProblemSelection frm = new ClientProblemSelection(clientId);
            frm.Show();
            this.Hide();
        }

        private void pendingReqBtn_Click(object sender, EventArgs e)
        {
            ClientPendingReq frm = new ClientPendingReq(clientId); // pass via constructor so it's ready before Load
            frm.Show();
            this.Hide();
        }
    }
}