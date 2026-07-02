using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class TechnicianChangePassword : Form
    {
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=TechnicalPlatform;Integrated Security=True;Trust Server Certificate=True";
        public int technicianId;

        public TechnicianChangePassword()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            string currentPass = txtCurrentPass.Text.Trim();
            string newPass = txtNewPass.Text.Trim();
            string confirmPass = txtConfirmPass.Text.Trim();

            if (string.IsNullOrWhiteSpace(currentPass) ||
                string.IsNullOrWhiteSpace(newPass) ||
                string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("Please fill all fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("New Password and Confirm Password do not match.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT Password FROM Technician WHERE Id = @id";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@id", technicianId);

                string actualPassword = checkCmd.ExecuteScalar()?.ToString() ?? "";

                if (actualPassword != currentPass)
                {
                    MessageBox.Show("Current Password is incorrect.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtCurrentPass.Clear();
                    return;
                }

                string updateQuery = "UPDATE Technician SET Password = @newPass WHERE Id = @id";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@newPass", newPass);
                updateCmd.Parameters.AddWithValue("@id", technicianId);
                updateCmd.ExecuteNonQuery();

                MessageBox.Show("Password Changed Successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Technician_Profile frm = new Technician_Profile();
                frm.technicianId = technicianId;
                frm.Show();
                this.Close();
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Technician_Profile frm = new Technician_Profile();
            frm.technicianId = technicianId;
            frm.Show();
            this.Close();
        }

        private void txtCurrentPass_TextChanged(object sender, EventArgs e)
        {
        }

        private void TechnicianChangePassword_Load(object sender, EventArgs e)
        {

        }
    }
}
