namespace choseOPtion
{
    public partial class choseOp : Form
    {
        public choseOp()
        {
            InitializeComponent();
        }

        

        private void choseOp_Load(object sender, EventArgs e)
        {
            CenterCard();
        }

        private void choseOp_Resize(object sender, EventArgs e)
        {
            CenterCard();
        }

        private void CenterCard()
        {
            int rightAreaX = sidePanel.Width;
            int rightAreaWidth = this.ClientSize.Width - rightAreaX;

            panel1.Location = new System.Drawing.Point(
                rightAreaX + (rightAreaWidth - panel1.Width) / 2,
                            (this.ClientSize.Height - panel1.Height) / 2
            );
        }

        

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }

        

        private void adminText_Click(object sender, EventArgs e)
        {
            AdminLogin admin = new AdminLogin();
            admin.Show();
            this.Hide();
        }

        private void clientText_Click(object sender, EventArgs e)
        {
            ClientLogin clientLogin = new ClientLogin();
            clientLogin.FormClosed += (s, args) => this.Show();
            clientLogin.Show();
            this.Hide();
        }

        private void technicianText_Click(object sender, EventArgs e)
        {
            TechnicianLogin techLogin = new TechnicianLogin();
            techLogin.FormClosed += (s, args) => this.Show();
            techLogin.Show();
            this.Hide();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Exit_Click(object sender, EventArgs e) { }
    }
}