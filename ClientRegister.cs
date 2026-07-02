using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace choseOPtion
{
    public partial class ClientRegister : Form
    {
        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public ClientRegister()
        {
            InitializeComponent();
        }

        private void txtPhNmbr_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // 1. Check empty fields
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please complete the form.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Name validation
            if (name.Length < 3)
            {
                MessageBox.Show("Name must be at least 3 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Email validation
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. Phone validation


            if (phone.Length != 11)
            {
                MessageBox.Show("Phone number must be exactly 11 digits.");
                return;
            }

            if (!phone.StartsWith("01"))
            {
                MessageBox.Show("Phone number must start with 01.");
                return;
            }

            for (int i = 0; i < phone.Length; i++)
            {
                if (!char.IsDigit(phone[i]))
                {
                    MessageBox.Show("Phone number must contain only digits.");
                    return;
                }
            }

            // 5. Password validation
            if (password.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 6. Confirm password match
            if (password != confirmPassword)
            {
                MessageBox.Show("Password and Confirm Password must be the same.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 7. Save to database
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO client (Username, Email, Phone, Address, Password) " +
"VALUES (@Username, @Email, @Phone, @Address, @Password)", conn);

            cmd.Parameters.Add("@Username", SqlDbType.NVarChar).Value = name;
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;
            cmd.Parameters.Add("@Phone", SqlDbType.NVarChar).Value = phone;
            cmd.Parameters.Add("@Address", SqlDbType.NVarChar).Value = address;
            cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = password;

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Account Created Successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClientLogin frm = new ClientLogin();
            frm.Show();
            this.Hide();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void cnlbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e) { }

        private void txtOfferedBill_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void radioCashOnDelivery_CheckedChanged(object sender, EventArgs e) { }

        private void ClientRegister_Load(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void lblOfferedBill_Click(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void txtIssue_TextChanged(object sender, EventArgs e) { }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
