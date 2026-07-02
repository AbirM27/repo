namespace choseOPtion
{
    partial class ClientRegister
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
            topPanel = new Panel();
            label1 = new Label();
            label5 = new Label();
            cardPanel = new Panel();
            txtUsername = new Label();
            txtName = new TextBox();
            txtIssue1 = new Label();
            txtEmail = new TextBox();
            txtPhNmbr = new Label();
            txtPhone = new TextBox();
            label3 = new Label();
            txtAddress = new TextBox();
            lblOfferedBill = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            txtConfirmPassword = new TextBox();
            cnlbtn = new Button();
            btnSignIn = new Button();
            label2 = new Label();
            topPanel.SuspendLayout();
            cardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(18, 28, 58);
            topPanel.Controls.Add(label1);
            topPanel.Controls.Add(label5);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(1200, 90);
            topPanel.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(20, 10);
            label1.Name = "label1";
            label1.Size = new Size(323, 37);
            label1.TabIndex = 0;
            label1.Text = "👤 Create Your Account";
            label1.Click += label1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.LightCyan;
            label5.Location = new Point(24, 55);
            label5.Name = "label5";
            label5.Size = new Size(203, 19);
            label5.TabIndex = 1;
            label5.Text = "Fill in your details to get started";
            // 
            // cardPanel
            // 
            cardPanel.Anchor = AnchorStyles.None;
            cardPanel.BackColor = Color.White;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.Controls.Add(txtUsername);
            cardPanel.Controls.Add(txtName);
            cardPanel.Controls.Add(txtIssue1);
            cardPanel.Controls.Add(txtEmail);
            cardPanel.Controls.Add(txtPhNmbr);
            cardPanel.Controls.Add(txtPhone);
            cardPanel.Controls.Add(label3);
            cardPanel.Controls.Add(txtAddress);
            cardPanel.Controls.Add(lblOfferedBill);
            cardPanel.Controls.Add(txtPassword);
            cardPanel.Controls.Add(label4);
            cardPanel.Controls.Add(txtConfirmPassword);
            cardPanel.Controls.Add(cnlbtn);
            cardPanel.Controls.Add(btnSignIn);
            cardPanel.Location = new Point(230, 110);
            cardPanel.Name = "cardPanel";
            cardPanel.Size = new Size(740, 560);
            cardPanel.TabIndex = 0;
            // 
            // txtUsername
            // 
            txtUsername.AutoSize = true;
            txtUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtUsername.ForeColor = Color.FromArgb(30, 30, 80);
            txtUsername.Location = new Point(30, 40);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(53, 19);
            txtUsername.TabIndex = 0;
            txtUsername.Text = "Name:";
            // 
            // txtName
            // 
            txtName.BackColor = Color.Gainsboro;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(220, 36);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Enter your name";
            txtName.Size = new Size(480, 25);
            txtName.TabIndex = 1;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // txtIssue1
            // 
            txtIssue1.AutoSize = true;
            txtIssue1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtIssue1.ForeColor = Color.FromArgb(30, 30, 80);
            txtIssue1.Location = new Point(30, 100);
            txtIssue1.Name = "txtIssue1";
            txtIssue1.Size = new Size(49, 19);
            txtIssue1.TabIndex = 2;
            txtIssue1.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.Gainsboro;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(220, 96);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "example@mail.com";
            txtEmail.Size = new Size(480, 25);
            txtEmail.TabIndex = 2;
            txtEmail.TextChanged += txtIssue_TextChanged;
            // 
            // txtPhNmbr
            // 
            txtPhNmbr.AutoSize = true;
            txtPhNmbr.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtPhNmbr.ForeColor = Color.FromArgb(30, 30, 80);
            txtPhNmbr.Location = new Point(30, 160);
            txtPhNmbr.Name = "txtPhNmbr";
            txtPhNmbr.Size = new Size(55, 19);
            txtPhNmbr.TabIndex = 3;
            txtPhNmbr.Text = "Phone:";
            txtPhNmbr.Click += txtPhNmbr_Click;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.Gainsboro;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(220, 156);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "11 digit phone number";
            txtPhone.Size = new Size(480, 25);
            txtPhone.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(30, 30, 80);
            label3.Location = new Point(30, 220);
            label3.Name = "label3";
            label3.Size = new Size(67, 19);
            label3.TabIndex = 4;
            label3.Text = "Address:";
            label3.Click += label3_Click;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.Gainsboro;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 10F);
            txtAddress.Location = new Point(220, 216);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Your address";
            txtAddress.Size = new Size(480, 25);
            txtAddress.TabIndex = 4;
            // 
            // lblOfferedBill
            // 
            lblOfferedBill.AutoSize = true;
            lblOfferedBill.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOfferedBill.ForeColor = Color.FromArgb(30, 30, 80);
            lblOfferedBill.Location = new Point(30, 280);
            lblOfferedBill.Name = "lblOfferedBill";
            lblOfferedBill.Size = new Size(77, 19);
            lblOfferedBill.TabIndex = 5;
            lblOfferedBill.Text = "Password:";
            lblOfferedBill.Click += lblOfferedBill_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.Gainsboro;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(220, 276);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Enter password";
            txtPassword.Size = new Size(480, 25);
            txtPassword.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(30, 30, 80);
            label4.Location = new Point(30, 340);
            label4.Name = "label4";
            label4.Size = new Size(135, 19);
            label4.TabIndex = 6;
            label4.Text = "Confirm Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BackColor = Color.Gainsboro;
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(220, 336);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.PlaceholderText = "Confirm your password";
            txtConfirmPassword.Size = new Size(480, 25);
            txtConfirmPassword.TabIndex = 6;
            txtConfirmPassword.TextChanged += txtConfirmPassword_TextChanged;
            // 
            // cnlbtn
            // 
            cnlbtn.BackColor = Color.FromArgb(18, 28, 58);
            cnlbtn.FlatAppearance.BorderSize = 0;
            cnlbtn.FlatStyle = FlatStyle.Flat;
            cnlbtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cnlbtn.ForeColor = Color.White;
            cnlbtn.Location = new Point(30, 490);
            cnlbtn.Name = "cnlbtn";
            cnlbtn.Size = new Size(130, 42);
            cnlbtn.TabIndex = 7;
            cnlbtn.Text = "Cancel";
            cnlbtn.UseVisualStyleBackColor = false;
            cnlbtn.Click += cnlbtn_Click;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = Color.FromArgb(18, 28, 58);
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.FlatStyle = FlatStyle.Flat;
            btnSignIn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSignIn.ForeColor = Color.White;
            btnSignIn.Location = new Point(580, 490);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new Size(130, 42);
            btnSignIn.TabIndex = 8;
            btnSignIn.Text = "Sign Up ✔";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += btnSave_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 99;
            label2.Visible = false;
            label2.Click += label2_Click;
            // 
            // ClientRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1200, 720);
            Controls.Add(topPanel);
            Controls.Add(cardPanel);
            Controls.Add(label2);
            DoubleBuffered = true;
            MinimumSize = new Size(900, 680);
            Name = "ClientRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Client Register";
            WindowState = FormWindowState.Maximized;
            Load += ClientRegister_Load;
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            cardPanel.ResumeLayout(false);
            cardPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel topPanel;
        private Label label1;
        private Label label5;
        private Panel cardPanel;
        private Label txtUsername;
        private TextBox txtName;
        private Label txtIssue1;
        private TextBox txtEmail;
        private Label txtPhNmbr;
        private TextBox txtPhone;
        private Label label3;
        private TextBox txtAddress;
        private Label lblOfferedBill;
        private TextBox txtPassword;
        private Label label4;
        private TextBox txtConfirmPassword;
        private Button cnlbtn;
        private Button btnSignIn;
        private Label label2;
    }
}
