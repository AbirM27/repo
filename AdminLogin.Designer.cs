namespace choseOPtion
{
    partial class AdminLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminLogin));
            sidePanel = new Panel();
            appTitle = new Label();
            appSubtitle = new Label();
            badgeLabel = new Label();
            panelCard = new Panel();
            loginInfo = new Label();
            lblSubtitle = new Label();
            divider1 = new Panel();
            NameText = new Label();
            txtName = new TextBox();
            PassText = new Label();
            txtPassword = new TextBox();
            loginBtn = new Button();
            btnCancel = new Button();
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
            badgeLabel.Location = new Point(30, 315);
            badgeLabel.Name = "badgeLabel";
            badgeLabel.Size = new Size(150, 26);
            badgeLabel.TabIndex = 2;
            badgeLabel.Text = "  [ ADMIN PORTAL ]";
            badgeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Controls.Add(loginInfo);
            panelCard.Controls.Add(lblSubtitle);
            panelCard.Controls.Add(divider1);
            panelCard.Controls.Add(NameText);
            panelCard.Controls.Add(txtName);
            panelCard.Controls.Add(PassText);
            panelCard.Controls.Add(txtPassword);
            panelCard.Controls.Add(loginBtn);
            panelCard.Controls.Add(btnCancel);
            panelCard.Location = new Point(430, 130);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(340, 370);
            panelCard.TabIndex = 1;
            // 
            // loginInfo
            // 
            loginInfo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            loginInfo.ForeColor = Color.FromArgb(18, 28, 58);
            loginInfo.Location = new Point(20, 28);
            loginInfo.Name = "loginInfo";
            loginInfo.Size = new Size(298, 36);
            loginInfo.TabIndex = 0;
            loginInfo.Text = "Admin Login";
            loginInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(130, 140, 170);
            lblSubtitle.Location = new Point(20, 66);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(298, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Sign in to your admin account";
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
            // NameText
            // 
            NameText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            NameText.ForeColor = Color.FromArgb(18, 28, 58);
            NameText.Location = new Point(20, 110);
            NameText.Name = "NameText";
            NameText.Size = new Size(298, 18);
            NameText.TabIndex = 2;
            NameText.Text = "Username";
            NameText.Click += NameText_Click;
            // 
            // txtName
            // 
            txtName.BackColor = Color.FromArgb(245, 247, 253);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.ForeColor = Color.FromArgb(18, 28, 58);
            txtName.Location = new Point(20, 132);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Enter username";
            txtName.Size = new Size(298, 25);
            txtName.TabIndex = 3;
            // 
            // PassText
            // 
            PassText.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            PassText.ForeColor = Color.FromArgb(18, 28, 58);
            PassText.Location = new Point(20, 168);
            PassText.Name = "PassText";
            PassText.Size = new Size(298, 18);
            PassText.TabIndex = 4;
            PassText.Text = "Password";
            PassText.Click += PassText_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(245, 247, 253);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.FromArgb(18, 28, 58);
            txtPassword.Location = new Point(20, 190);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(298, 25);
            txtPassword.TabIndex = 5;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // loginBtn
            // 
            loginBtn.BackColor = Color.FromArgb(18, 28, 58);
            loginBtn.Cursor = Cursors.Hand;
            loginBtn.FlatAppearance.BorderSize = 0;
            loginBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 50, 100);
            loginBtn.FlatStyle = FlatStyle.Flat;
            loginBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            loginBtn.ForeColor = Color.White;
            loginBtn.ImageAlign = ContentAlignment.MiddleRight;
            loginBtn.Location = new Point(20, 232);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(298, 44);
            loginBtn.TabIndex = 6;
            loginBtn.Text = "Log In";
            loginBtn.UseVisualStyleBackColor = false;
            loginBtn.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 235, 250);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F);
            btnCancel.ForeColor = Color.FromArgb(80, 100, 160);
            btnCancel.Location = new Point(95, 290);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(148, 30);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "<- Back to Home";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AdminLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(235, 238, 248);
            ClientSize = new Size(860, 560);
            Controls.Add(panelCard);
            Controls.Add(sidePanel);
            MinimumSize = new Size(760, 500);
            Name = "AdminLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TechCoord — Admin Login";
            WindowState = FormWindowState.Maximized;
            Load += AdminLogin_Load;
            Resize += AdminLogin_Resize;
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
        private System.Windows.Forms.Label loginInfo;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel divider1;
        private System.Windows.Forms.Label NameText;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label PassText;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button loginBtn;
        private System.Windows.Forms.Button btnCancel;
    }
}