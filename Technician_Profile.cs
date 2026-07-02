using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class Technician_Profile : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public int technicianId;

        public Technician_Profile()
        {
            InitializeComponent();
            this.Activated += (s, e) => LoadProfile();
        }

        private void LoadProfile()
        {
            if (technicianId == 0) return;

            string query = "SELECT Username, Email, Phone, Gender, Age FROM Technician WHERE Id = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", technicianId);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtName.Text = dr["Username"].ToString();
                    txtEmail.Text = dr["Email"].ToString();
                    txtPhone.Text = dr["Phone"].ToString();
                    txtGender.Text = dr["Gender"].ToString();
                    txtAge.Text = dr["Age"].ToString();
                    welcomeLabel.Text = "Welcome, " + dr["Username"].ToString() + "! 👋";
                }
            }
        }

        private void Technician_Profile_Load(object sender, EventArgs e)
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
            TechnicianChangePassword frm = new TechnicianChangePassword();
            frm.technicianId = technicianId;
            frm.Show();
            this.Hide();
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            TechnicianEditProfile editForm = new TechnicianEditProfile();
            editForm.technicianId = technicianId;
            editForm.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
        }

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            TechnicianLogin frm = new TechnicianLogin();
            frm.Show();
            this.Close();
        }

        private void findClientbtn_Click(object sender, EventArgs e)
        {
            TechnicianFindClient frm = new TechnicianFindClient(technicianId);
            frm.Show();
            this.Hide();
        }

        private void historyBtn_Click(object sender, EventArgs e)
        {
            TechnicianHistory frm = new TechnicianHistory(technicianId);
            frm.Show();
            this.Hide();
        }
    }
}
