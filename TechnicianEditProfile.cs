using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class TechnicianEditProfile : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public int technicianId;

        public TechnicianEditProfile()
        {
            InitializeComponent();
        }

        private void TechnicianEditProfile_Load(object sender, EventArgs e)
        {
            string query = "SELECT Username, Email, Phone FROM Technician WHERE Id = @id";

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

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("All fields are required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address (e.g. example@mail.com).",
                    "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("Phone number must be exactly 11 digits (numbers only).",
                    "Invalid Phone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "UPDATE Technician SET Username=@name, Email=@email, Phone=@phone WHERE Id=@id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@id", technicianId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Profile updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Technician_Profile profileForm = new Technician_Profile();
            profileForm.technicianId = technicianId;
            profileForm.Show();
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Technician_Profile profileForm = new Technician_Profile();
            profileForm.technicianId = technicianId;
            profileForm.Show();
            this.Close();
        }
    }
}
