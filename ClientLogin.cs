using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace choseOPtion
{
    public partial class ClientLogin : Form
    {
        private readonly string connectionString =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public ClientLogin()
        {
            InitializeComponent();
        }

        // ?? Form events ???????????????????????????????????????????????????????

        private void ClientLogin_Load(object sender, EventArgs e)
        {
            CenterCard();
        }

        private void ClientLogin_Resize(object sender, EventArgs e)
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

        // ?? Email validation ??????????????????????????????????????????????????

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            int atIndex = email.IndexOf('@');
            if (atIndex <= 0) return false;
            int dotIndex = email.IndexOf('.', atIndex);
            if (dotIndex <= atIndex + 1) return false;
            string afterDot = email.Substring(dotIndex + 1);
            if (string.IsNullOrWhiteSpace(afterDot) || afterDot.Length < 2) return false;
            if (email.Contains(" ")) return false;
            return true;
        }

        // ?? Login button ??????????????????????????????????????????????????????

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your email and password.", "TechCoord",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "TechCoord",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Client WHERE Email = @Email AND Password = @Password";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                reader.Read();
                                Client_Profile frm = new Client_Profile();
                                frm.clientId = Convert.ToInt32(reader["Id"]);
                                frm.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid email or password.", "TechCoord",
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

        // ?? Sign Up button ????????????????????????????????????????????????????

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            ClientRegister signUp = new ClientRegister();
            signUp.FormClosed += (s, args) => this.Show();
            signUp.Show();
            this.Hide();
        }

        // ?? Back button ???????????????????????????????????????????????????????

        private void btnBack_Click(object sender, EventArgs e)
        {
            choseOp mainForm = new choseOp();
            mainForm.Show();
            this.Close();
        }
    }
}
