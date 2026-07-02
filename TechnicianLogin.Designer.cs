namespace choseOPtion
{
    partial class TechnicianLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TechnicianLogin));
            sidePanel = new Panel();
            appTitle = new Label();
            appSubtitle = new Label();
            badgeLabel = new Label();
            panelCard = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            divider1 = new Panel();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            divider2 = new Panel();
            lblNoAccount = new Label();
            btnSignUp = new Button();
            btnBack = new Button();
            sidePanel.SuspendLayout();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // sidePanel
            // 
            sidePanel.BackColor = Color.FromArgb(18, 28, 58);
            sidePanel.Controls.Add(appTitle);
            sidePanel.Controls.Add(appSubtitle);
            sidePanel.Controls.Add(badgeLabel);
            sidePanel.Dock = DockStyle.Left;
            sidePanel.Location = new Point(0, 0);
            sidePanel.Name = "sidePanel";
            sidePanel.Size = new Size(340, 560);
            sidePanel.TabIndex = 0;
            // 
            // appTitle
            // 
            appTitle.BackColor = Color.Transparent;
            appTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            appTitle.ForeColor = Color.White;
            appTitle.Location = new Point(30, 200);
            appTitle.Name = "appTitle";
            appTitle.Size = new Size(280, 60);
            appTitle.TabIndex = 0;
            appTitle.Text = "TechCoord";
            appTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // appSubtitle
            // 
            appSubtitle.BackColor = Color.Transparent;
            appSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            appSubtitle.ForeColor = Color.FromArgb(140, 165, 220);
            appSubtitle.Location = new Point(30, 260);
            appSubtitle.Name = "appSubtitle";
            appSubtitle.Size = new Size(280, 40);
            appSubtitle.TabIndex = 1;
            appSubtitle.Text = "Technician Coordination Platform";
            // 
            // badgeLabel
            // 
            badgeLabel.BackColor = Color.FromArgb(30, 50, 100);
            badgeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            badgeLabel.ForeColor = Color.FromArgb(140, 165, 220);
            badgeLabel.Image = (Image)resources.GetObject("badgeLabel.Image");
            badgeLabel.ImageAlign = ContentAlignment.MiddleRight;
            badgeLabel.Location = new Point(30, 309);
            badgeLabel.Name = "badgeLabel";
            badgeLabel.Size = new Size(177, 32);
            badgeLabel.TabIndex = 2;
            badgeLabel.Text = "  [ TECHNICIAN PORTAL ]";
            badgeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(lblSubtitle);
            panelCard.Controls.Add(divider1);
            panelCard.Controls.Add(lblEmail);
            panelCard.Controls.Add(txtEmail);
            panelCard.Controls.Add(lblPassword);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(btnLogin);
            panelCard.Controls.Add(divider2);
            panelCard.Controls.Add(lblNoAccount);
            panelCard.Controls.Add(btnSignUp);
            panelCard.Controls.Add(btnBack);
            panelCard.Location = new Point(430, 100);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(340, 430);
            panelCard.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(18, 28, 58);
            lblTitle.Location = new Point(20, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(298, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Technician Login";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(130, 140, 170);
            lblSubtitle.Location = new Point(20, 66);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(298, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Sign in to your technician account";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // divider1
            // 
            divider1.BackColor = Color.FromArgb(220, 228, 245);
            divider1.Location = new Point(20, 94);
            divider1.Name = "divider1";
            divider1.Size = new Size(298, 1);
            divider1.TabIndex = 10;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(18, 28, 58);
            lblEmail.Location = new Point(20, 110);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(298, 18);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(245, 247, 253);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.ForeColor = Color.FromArgb(18, 28, 58);
            txtEmail.Location = new Point(20, 132);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@mail.com";
            txtEmail.Size = new Size(298, 25);
            txtEmail.TabIndex = 3;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(18, 28, 58);
            lblPassword.Location = new Point(20, 170);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(298, 18);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(245, 247, 253);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.FromArgb(18, 28, 58);
            txtPassword.Location = new Point(20, 192);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(298, 25);
            txtPassword.TabIndex = 5;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(18, 28, 58);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 50, 100);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(20, 234);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(298, 44);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Log In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // divider2
            // 
            divider2.BackColor = Color.FromArgb(220, 228, 245);
            divider2.Location = new Point(20, 292);
            divider2.Name = "divider2";
            divider2.Size = new Size(298, 1);
            divider2.TabIndex = 11;
            // 
            // lblNoAccount
            // 
            lblNoAccount.Font = new Font("Segoe UI", 9F);
            lblNoAccount.ForeColor = Color.FromArgb(130, 140, 170);
            lblNoAccount.Location = new Point(20, 308);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(160, 22);
            lblNoAccount.TabIndex = 7;
            lblNoAccount.Text = "Don't have an account?";
            lblNoAccount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.Transparent;
            btnSignUp.Cursor = Cursors.Hand;
            btnSignUp.FlatAppearance.BorderSize = 0;
            btnSignUp.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSignUp.FlatStyle = FlatStyle.Flat;
            btnSignUp.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Underline);
            btnSignUp.ForeColor = Color.FromArgb(18, 28, 58);
            btnSignUp.Location = new Point(178, 305);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(70, 26);
            btnSignUp.TabIndex = 8;
            btnSignUp.Text = "Sign Up";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 235, 250);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F);
            btnBack.ForeColor = Color.FromArgb(80, 100, 160);
            btnBack.Location = new Point(95, 378);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(148, 30);
            btnBack.TabIndex = 9;
            btnBack.Text = "<- Back to Home";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // TechnicianLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(235, 238, 248);
            ClientSize = new Size(860, 560);
            Controls.Add(panelCard);
            Controls.Add(sidePanel);
            MinimumSize = new Size(760, 500);
            Name = "TechnicianLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TechCoord — Technician Login";
            WindowState = FormWindowState.Maximized;
            Load += TechnicianLogin_Load;
            Resize += TechnicianLogin_Resize;
            sidePanel.ResumeLayout(false);
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Label appTitle;
        private System.Windows.Forms.Label appSubtitle;
        private System.Windows.Forms.Label badgeLabel;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel divider1;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Panel divider2;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.Button btnSignUp;
        private System.Windows.Forms.Button btnBack;
    }
}