using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace choseOPtion
{
    public partial class ClientProblemSelection : Form
    {
        public ClientProblemSelection()
        {
            InitializeComponent();
        }

        // Use this constructor so clientId is set before Load fires
        public ClientProblemSelection(int id)
        {
            clientId = id;
            InitializeComponent();
        }

        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public int clientId;

        private void ProblemSelection_Load(object sender, EventArgs e)
        {
            cmbProblemType.Items.Add("- Select -");
            cmbProblemType.Items.Add("Washing Machine");
            cmbProblemType.Items.Add("Fridge");
            cmbProblemType.Items.Add("TV");
            cmbProblemType.Items.Add("Others");
            cmbProblemType.SelectedIndex = 0;
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void rdoCash_CheckedChanged(object sender, EventArgs e) { }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Client_Profile frm = new Client_Profile();
            frm.clientId = clientId;
            frm.Show();
            this.Hide();
        }

        private void cmbProblemType_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbProblemType.SelectedIndex == 0)
            {
                MessageBox.Show("Please fill the form.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbProblemType.Text == "Others" && txtOtherProblem.Text.Trim() == "")
            {
                MessageBox.Show("Please fill the form.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(BudgetTextBox.Text) || !int.TryParse(BudgetTextBox.Text.Trim(), out int budget))
            {
                MessageBox.Show("Please enter a valid budget amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(LocationTxtBox.Text.Trim()))
            {
                MessageBox.Show("Please enter your location.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string problemType = cmbProblemType.Text;
            string description = txtOtherProblem.Text.Trim();
            string location = LocationTxtBox.Text.Trim();

            // FIX: ClientId is now included in the INSERT
            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO ClientRequest (ProblemType, Description, Location, Budget, ClientId) " +
                "VALUES (@ProblemType, @Description, @Location, @Budget, @ClientId)", conn);

            cmd.Parameters.AddWithValue("@ProblemType", problemType);
            cmd.Parameters.AddWithValue("@Description", description);
            cmd.Parameters.AddWithValue("@Location", location);
            cmd.Parameters.AddWithValue("@Budget", budget);
            cmd.Parameters.AddWithValue("@ClientId", clientId);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Submitted Successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Client_Profile frm = new Client_Profile();
            frm.clientId = clientId;
            frm.Show();
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}
