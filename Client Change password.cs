using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class ClientChangePassword : Form
    {
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=TechnicalPlatform;Integrated Security=True;Trust Server Certificate=True";
        public int clientId;

        public ClientChangePassword()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            string currentPass = txtCurrentPass.Text.Trim();
            string newPass = txtNewPass.Text.Trim();
            string confirmPass = txtConfirmPass.Text.Trim();

            // Check empty fields
            if (string.IsNullOrWhiteSpace(currentPass) ||
                string.IsNullOrWhiteSpace(newPass) ||
                string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("Please fill all fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check new pass and confirm match
            if (newPass != confirmPass)
            {
                MessageBox.Show("New Password and Confirm Password do not match.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check current password is correct
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT Password FROM Client WHERE Id = @id";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@id", clientId);

                string actualPassword = checkCmd.ExecuteScalar()?.ToString() ?? "";

                if (actualPassword != currentPass)
                {
                    MessageBox.Show("Current Password is incorrect.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtCurrentPass.Clear();
                    return;
                }

                // Update password
                string updateQuery = "UPDATE Client SET Password = @newPass WHERE Id = @id";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@newPass", newPass);
                updateCmd.Parameters.AddWithValue("@id", clientId);
                updateCmd.ExecuteNonQuery();

                MessageBox.Show("Password Changed Successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Go back to profile
                Client_Profile frm = new Client_Profile();
                frm.clientId = clientId;
                frm.Show();
                this.Close();
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Client_Profile frm = new Client_Profile();
            frm.clientId = clientId;
            frm.Show();
            this.Close();
        }

        private void txtCurrentPass_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
