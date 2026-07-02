using System.Drawing;
using System.Data;
using Microsoft.Data.SqlClient;

namespace choseOPtion
{
    public partial class TechnicianRegisterForm : Form
    {
        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        public TechnicianRegisterForm()
        {
            InitializeComponent();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            string name = txtName.Text.Trim();

            string gender = "";

            if (maleText.Checked)
                gender = "Male";
            else if (femaleText.Checked)
                gender = "Female";

            string ageText = txtAge1.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string phone = txtPhnNmbr.Text.Trim();
            string password = passwordTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||

                string.IsNullOrWhiteSpace(ageText) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Please complete the form.");
                return;
            }



            int age;
            if (!int.TryParse(ageText, out age))
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            if (age <= 18)
            {
                MessageBox.Show("Your age must be more than 18 years.");
                return;
            }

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

            if (password.Length <= 4)
            {
                MessageBox.Show("Password must be more than 4 characters.");
                return;
            }
            if (password != confirmPasswordTextBox.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Technician (Username,Gender,Age, Phone, Email, Password) " +
                "VALUES (@Username,@Gender,@Age, @Phone, @Email, @Password)",
                conn
            );

            cmd.Parameters.Add("@Username", SqlDbType.NVarChar).Value = name;
            cmd.Parameters.Add("@Gender", SqlDbType.NVarChar).Value = gender;
            cmd.Parameters.Add("@Age", SqlDbType.Int).Value = age;
            cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = email;
            cmd.Parameters.Add("@Phone", SqlDbType.NVarChar).Value = phone;
            cmd.Parameters.Add("@Password", SqlDbType.NVarChar).Value = password;

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Registered Successfully!");

            TechnicianLogin frm = new TechnicianLogin();
            frm.Show();
            this.Hide();
        }

        private void cnlbtn_Click(object sender, EventArgs e)
        {
            choseOp choose = new choseOp();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
