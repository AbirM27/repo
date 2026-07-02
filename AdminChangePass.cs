using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class AdminChangePass : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public AdminChangePass()
        {
            InitializeComponent();
        }

        private void saveChangesBtn_Click(object sender, EventArgs e)
        {
            string previousName = previousNameTxt.Text.Trim();
            string newName = newNameTxt.Text.Trim();
            string previousPassword = previousPasswordTxt.Text.Trim();
            string newPassword = newPassTxt.Text.Trim();

            // ── Validation ────────────────────────────────────────────────────
            if (string.IsNullOrEmpty(previousName) || string.IsNullOrEmpty(newName) ||
                string.IsNullOrEmpty(previousPassword) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("All fields are required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newName == previousName && newPassword == previousPassword)
            {
                MessageBox.Show("New name and new password must be different from the previous ones.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Check previous name + password match in DB ────────────────────
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Admin WHERE Username = @username AND Password = @password";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@username", previousName);
                checkCmd.Parameters.AddWithValue("@password", previousPassword);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show("Previous name or password is incorrect.", "Authentication Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ── Update both name and password ─────────────────────────────
                string updateQuery = "UPDATE Admin SET Username = @newName, Password = @newPassword WHERE Username = @previousName AND Password = @previousPassword";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@newName", newName);
                updateCmd.Parameters.AddWithValue("@newPassword", newPassword);
                updateCmd.Parameters.AddWithValue("@previousName", previousName);
                updateCmd.Parameters.AddWithValue("@previousPassword", previousPassword);

                int affected = updateCmd.ExecuteNonQuery();

                if (affected > 0)
                {
                    MessageBox.Show("Admin details updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Admin_Overview frm = new Admin_Overview();
                    frm.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Update failed. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            Admin_Overview frm = new Admin_Overview();
            frm.Show();
            this.Close();
        }
    }
}
