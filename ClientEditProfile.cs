using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class ClientEditProfile : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public int clientId;

        public ClientEditProfile()
        {
            InitializeComponent();
        }

        private void ClientEditProfile_Load(object sender, EventArgs e)
        {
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
                }
            }
        }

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

        private bool IsValidPhone(string phone)
        {
            if (phone.Length != 11) return false;
            if (!phone.StartsWith("01")) return false;
            foreach (char c in phone)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            // Empty check
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("All fields are required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Email check
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address (e.g. example@mail.com).",
                    "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Phone check - exactly 11 digits
            if (!IsValidPhone(phone))
            {
                MessageBox.Show("Phone number must be exactly 11 digits (numbers only).",
                    "Invalid Phone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Save to DB
            string query = "UPDATE Client SET Username=@name, Email=@email, Phone=@phone, Address=@address WHERE Id=@id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@id", clientId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Profile updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Client_Profile profileForm = new Client_Profile();
            profileForm.clientId = clientId;
            profileForm.Show();
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Client_Profile profileForm = new Client_Profile();
            profileForm.clientId = clientId;
            profileForm.Show();
            this.Close();
        }
    }
}
