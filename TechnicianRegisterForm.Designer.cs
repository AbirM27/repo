namespace choseOPtion
{
    partial class TechnicianRegisterForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            cnlbtn = new Button();
            lblName = new Label();
            btnSave = new Button();
            txtName = new TextBox();
            confirmPasswordTextBox = new TextBox();
            passwordTextBox = new TextBox();
            txtPhnNmbr = new TextBox();
            emailTextBox = new TextBox();
            txtAge1 = new TextBox();
            panel1 = new Panel();
            maleText = new RadioButton();
            femaleText = new RadioButton();
            lblConfirmPass = new Label();
            lblPassword = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            lblAge = new Label();
            lblGender = new Label();
            topPanel.SuspendLayout();
            cardPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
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
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(20, 10);
            label1.Name = "label1";
            label1.Size = new Size(399, 37);
            label1.TabIndex = 0;
            label1.Text = "🔧 Create Technician Account";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left | AnchorStyles.Right;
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
            cardPanel.BackColor = Color.White;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.Controls.Add(tableLayoutPanel1);
            cardPanel.Dock = DockStyle.Fill;
            cardPanel.Location = new Point(0, 0);
            cardPanel.Name = "cardPanel";
            cardPanel.Size = new Size(1200, 749);
            cardPanel.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(cnlbtn, 0, 7);
            tableLayoutPanel1.Controls.Add(lblName, 0, 0);
            tableLayoutPanel1.Controls.Add(btnSave, 1, 7);
            tableLayoutPanel1.Controls.Add(txtName, 1, 0);
            tableLayoutPanel1.Controls.Add(confirmPasswordTextBox, 1, 6);
            tableLayoutPanel1.Controls.Add(passwordTextBox, 1, 5);
            tableLayoutPanel1.Controls.Add(txtPhnNmbr, 1, 4);
            tableLayoutPanel1.Controls.Add(emailTextBox, 1, 3);
            tableLayoutPanel1.Controls.Add(txtAge1, 1, 2);
            tableLayoutPanel1.Controls.Add(panel1, 1, 1);
            tableLayoutPanel1.Controls.Add(lblConfirmPass, 0, 6);
            tableLayoutPanel1.Controls.Add(lblPassword, 0, 5);
            tableLayoutPanel1.Controls.Add(lblPhone, 0, 4);
            tableLayoutPanel1.Controls.Add(lblEmail, 0, 3);
            tableLayoutPanel1.Controls.Add(lblAge, 0, 2);
            tableLayoutPanel1.Controls.Add(lblGender, 0, 1);
            tableLayoutPanel1.Location = new Point(306, 189);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 8;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.Size = new Size(599, 384);
            tableLayoutPanel1.TabIndex = 10;
            // 
            // cnlbtn
            // 
            cnlbtn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cnlbtn.BackColor = Color.FromArgb(18, 28, 58);
            cnlbtn.FlatAppearance.BorderSize = 0;
            cnlbtn.FlatStyle = FlatStyle.Flat;
            cnlbtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cnlbtn.ForeColor = Color.White;
            cnlbtn.Location = new Point(3, 342);
            cnlbtn.Name = "cnlbtn";
            cnlbtn.Size = new Size(293, 35);
            cnlbtn.TabIndex = 8;
            cnlbtn.Text = "Cancel";
            cnlbtn.UseVisualStyleBackColor = false;
            cnlbtn.Click += cnlbtn_Click;
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(30, 30, 80);
            lblName.Location = new Point(3, 14);
            lblName.Name = "lblName";
            lblName.Size = new Size(293, 19);
            lblName.TabIndex = 0;
            lblName.Text = "Username:";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(18, 28, 58);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(302, 342);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(294, 35);
            btnSave.TabIndex = 9;
            btnSave.Text = "Sign Up ✔";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtName.BackColor = Color.Gainsboro;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(302, 11);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Enter your name";
            txtName.Size = new Size(294, 25);
            txtName.TabIndex = 1;
            // 
            // confirmPasswordTextBox
            // 
            confirmPasswordTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            confirmPasswordTextBox.BackColor = Color.Gainsboro;
            confirmPasswordTextBox.BorderStyle = BorderStyle.FixedSingle;
            confirmPasswordTextBox.Font = new Font("Segoe UI", 10F);
            confirmPasswordTextBox.Location = new Point(302, 299);
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.PasswordChar = '*';
            confirmPasswordTextBox.PlaceholderText = "Confirm your password";
            confirmPasswordTextBox.Size = new Size(294, 25);
            confirmPasswordTextBox.TabIndex = 7;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            passwordTextBox.BackColor = Color.Gainsboro;
            passwordTextBox.BorderStyle = BorderStyle.FixedSingle;
            passwordTextBox.Font = new Font("Segoe UI", 10F);
            passwordTextBox.Location = new Point(302, 251);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.PlaceholderText = "Enter password";
            passwordTextBox.Size = new Size(294, 25);
            passwordTextBox.TabIndex = 6;
            // 
            // txtPhnNmbr
            // 
            txtPhnNmbr.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPhnNmbr.BackColor = Color.Gainsboro;
            txtPhnNmbr.BorderStyle = BorderStyle.FixedSingle;
            txtPhnNmbr.Font = new Font("Segoe UI", 10F);
            txtPhnNmbr.Location = new Point(302, 203);
            txtPhnNmbr.Name = "txtPhnNmbr";
            txtPhnNmbr.PlaceholderText = "11 digit phone number";
            txtPhnNmbr.Size = new Size(294, 25);
            txtPhnNmbr.TabIndex = 5;
            // 
            // emailTextBox
            // 
            emailTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            emailTextBox.BackColor = Color.Gainsboro;
            emailTextBox.BorderStyle = BorderStyle.FixedSingle;
            emailTextBox.Font = new Font("Segoe UI", 10F);
            emailTextBox.Location = new Point(302, 155);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.PlaceholderText = "example@mail.com";
            emailTextBox.Size = new Size(294, 25);
            emailTextBox.TabIndex = 4;
            // 
            // txtAge1
            // 
            txtAge1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAge1.BackColor = Color.Gainsboro;
            txtAge1.BorderStyle = BorderStyle.FixedSingle;
            txtAge1.Font = new Font("Segoe UI", 10F);
            txtAge1.Location = new Point(302, 107);
            txtAge1.Name = "txtAge1";
            txtAge1.PlaceholderText = "Enter your age (must be > 18)";
            txtAge1.Size = new Size(294, 25);
            txtAge1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.GhostWhite;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(maleText);
            panel1.Controls.Add(femaleText);
            panel1.Location = new Point(302, 51);
            panel1.Name = "panel1";
            panel1.Size = new Size(294, 42);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // maleText
            // 
            maleText.AutoSize = true;
            maleText.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            maleText.Location = new Point(10, 8);
            maleText.Name = "maleText";
            maleText.Size = new Size(60, 23);
            maleText.TabIndex = 0;
            maleText.Text = "Male";
            // 
            // femaleText
            // 
            femaleText.AutoSize = true;
            femaleText.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            femaleText.Location = new Point(93, 8);
            femaleText.Name = "femaleText";
            femaleText.Size = new Size(75, 23);
            femaleText.TabIndex = 1;
            femaleText.Text = "Female";
            // 
            // lblConfirmPass
            // 
            lblConfirmPass.Anchor = AnchorStyles.Left;
            lblConfirmPass.AutoSize = true;
            lblConfirmPass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConfirmPass.ForeColor = Color.FromArgb(30, 30, 80);
            lblConfirmPass.Location = new Point(3, 302);
            lblConfirmPass.Name = "lblConfirmPass";
            lblConfirmPass.Size = new Size(135, 19);
            lblConfirmPass.TabIndex = 7;
            lblConfirmPass.Text = "Confirm Password:";
            // 
            // lblPassword
            // 
            lblPassword.Anchor = AnchorStyles.Left;
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(30, 30, 80);
            lblPassword.Location = new Point(3, 254);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(77, 19);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Password:";
            // 
            // lblPhone
            // 
            lblPhone.Anchor = AnchorStyles.Left;
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(30, 30, 80);
            lblPhone.Location = new Point(3, 206);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(55, 19);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Phone:";
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(30, 30, 80);
            lblEmail.Location = new Point(3, 158);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 19);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // lblAge
            // 
            lblAge.Anchor = AnchorStyles.Left;
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAge.ForeColor = Color.FromArgb(30, 30, 80);
            lblAge.Location = new Point(3, 110);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(40, 19);
            lblAge.TabIndex = 3;
            lblAge.Text = "Age:";
            // 
            // lblGender
            // 
            lblGender.Anchor = AnchorStyles.Left;
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGender.ForeColor = Color.FromArgb(30, 30, 80);
            lblGender.Location = new Point(3, 62);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(63, 19);
            lblGender.TabIndex = 2;
            lblGender.Text = "Gender:";
            // 
            // TechnicianRegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1200, 749);
            Controls.Add(topPanel);
            Controls.Add(cardPanel);
            DoubleBuffered = true;
            MinimumSize = new Size(900, 718);
            Name = "TechnicianRegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            cardPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel topPanel;
        private Label label1;
        private Label label5;
        private Panel cardPanel;
        private Label lblName;
        private TextBox txtName;
        private Label lblGender;
        private Panel panel1;
        private RadioButton maleText;
        private RadioButton femaleText;
        private Label lblAge;
        private TextBox txtAge1;
        private Label lblEmail;
        private TextBox emailTextBox;
        private Label lblPhone;
        private TextBox txtPhnNmbr;
        private Label lblPassword;
        private TextBox passwordTextBox;
        private Label lblConfirmPass;
        private TextBox confirmPasswordTextBox;
        private Button cnlbtn;
        private Button btnSave;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
