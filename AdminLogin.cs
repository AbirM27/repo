
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        // ?? Form events ???????????????????????????????????????????????????????

        private void AdminLogin_Load(object sender, EventArgs e)
        {
            CenterCard();
        }

        private void AdminLogin_Resize(object sender, EventArgs e)
        {
            CenterCard();
        }

        private void CenterCard()
        {
            int rightAreaX = sidePanel.Width;
            int rightAreaWidth = this.ClientSize.Width - rightAreaX;

            panelCard.Location = new System.Drawing.Point(
                rightAreaX + (rightAreaWidth - panelCard.Width) / 2,
                            (this.ClientSize.Height - panelCard.Height) / 2
            );
        }

        // ?? Label clicks (no-op) ??????????????????????????????????????????????
        private void NameText_Click(object sender, EventArgs e) { }
        private void PassText_Click(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }

        // ?? Login button ??????????????????????????????????????????????????????
        private void btnOk_Click(object sender, EventArgs e)
        {
            string username = txtName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.", "TechCoord",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // ? Use parameterized query to prevent SQL injection
                    string query = "SELECT * FROM Admin WHERE username = @username AND password = @password";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                Admin_Overview d = new Admin_Overview();
                                d.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Wrong username or password.", "TechCoord",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtPassword.Clear();
                                txtPassword.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "TechCoord",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ?? Back button ???????????????????????????????????????????????????????
        private void btnCancel_Click(object sender, EventArgs e)
        {
            choseOp main = new choseOp();
            main.Show();
            this.Hide();
        }
    }
}