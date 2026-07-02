namespace choseOPtion
{
    partial class TechnicianChangePassword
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TechnicianChangePassword));
            panelCard = new Panel();
            lblTitle = new Label();
            saveBtn = new Button();
            lblCurrent = new Label();
            txtCurrentPass = new TextBox();
            lblNew = new Label();
            txtNewPass = new TextBox();
            lblConfirm = new Label();
            txtConfirmPass = new TextBox();
            backBtn = new Button();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.Anchor = AnchorStyles.None;
            panelCard.BackColor = Color.White;
            panelCard.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Controls.Add(lblTitle);
            panelCard.Controls.Add(saveBtn);
            panelCard.Controls.Add(lblCurrent);
            panelCard.Controls.Add(txtCurrentPass);
            panelCard.Controls.Add(lblNew);
            panelCard.Controls.Add(txtNewPass);
            panelCard.Controls.Add(lblConfirm);
            panelCard.Controls.Add(txtConfirmPass);
            panelCard.Controls.Add(backBtn);
            panelCard.Location = new Point(251, 57);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(320, 380);
            panelCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 80);
            lblTitle.Location = new Point(55, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(196, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Change Password";
            // 
            // saveBtn
            // 
            saveBtn.BackColor = Color.FromArgb(18, 28, 58);
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.FlatStyle = FlatStyle.Flat;
            saveBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            saveBtn.ForeColor = Color.White;
            saveBtn.ImageAlign = ContentAlignment.MiddleRight;
            saveBtn.Location = new Point(215, 311);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(79, 36);
            saveBtn.TabIndex = 4;
            saveBtn.Text = "Save ";
            saveBtn.UseVisualStyleBackColor = false;
            saveBtn.Click += saveBtn_Click;
            // 
            // lblCurrent
            // 
            lblCurrent.AutoSize = true;
            lblCurrent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCurrent.ForeColor = Color.FromArgb(30, 30, 80);
            lblCurrent.Location = new Point(20, 75);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.Size = new Size(131, 19);
            lblCurrent.TabIndex = 1;
            lblCurrent.Text = "Current Password:";
            // 
            // txtCurrentPass
            // 
            txtCurrentPass.Font = new Font("Segoe UI", 10F);
            txtCurrentPass.Location = new Point(20, 100);
            txtCurrentPass.Name = "txtCurrentPass";
            txtCurrentPass.PasswordChar = '*';
            txtCurrentPass.PlaceholderText = "Enter current password";
            txtCurrentPass.Size = new Size(275, 25);
            txtCurrentPass.TabIndex = 1;
            txtCurrentPass.TextChanged += txtCurrentPass_TextChanged;
            // 
            // lblNew
            // 
            lblNew.AutoSize = true;
            lblNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNew.ForeColor = Color.FromArgb(30, 30, 80);
            lblNew.Location = new Point(20, 150);
            lblNew.Name = "lblNew";
            lblNew.Size = new Size(111, 19);
            lblNew.TabIndex = 2;
            lblNew.Text = "New Password:";
            // 
            // txtNewPass
            // 
            txtNewPass.Font = new Font("Segoe UI", 10F);
            txtNewPass.Location = new Point(20, 175);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.PasswordChar = '*';
            txtNewPass.PlaceholderText = "Enter new password";
            txtNewPass.Size = new Size(275, 25);
            txtNewPass.TabIndex = 2;
            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConfirm.ForeColor = Color.FromArgb(30, 30, 80);
            lblConfirm.Location = new Point(20, 225);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new Size(169, 19);
            lblConfirm.TabIndex = 3;
            lblConfirm.Text = "Confirm New Password:";
            // 
            // txtConfirmPass
            // 
            txtConfirmPass.Font = new Font("Segoe UI", 10F);
            txtConfirmPass.Location = new Point(20, 250);
            txtConfirmPass.Name = "txtConfirmPass";
            txtConfirmPass.PasswordChar = '*';
            txtConfirmPass.PlaceholderText = "Confirm new password";
            txtConfirmPass.Size = new Size(275, 25);
            txtConfirmPass.TabIndex = 3;
            // 
            // backBtn
            // 
            backBtn.BackColor = Color.FromArgb(18, 28, 58);
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.FlatStyle = FlatStyle.Flat;
            backBtn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backBtn.ForeColor = Color.White;
            backBtn.Location = new Point(27, 311);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(77, 36);
            backBtn.TabIndex = 5;
            backBtn.Text = "Back";
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // TechnicianChangePassword
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 449);
            Controls.Add(panelCard);
            DoubleBuffered = true;
            Name = "TechnicianChangePassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Change Password";
            WindowState = FormWindowState.Maximized;
            Load += TechnicianChangePassword_Load;
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCard;
        private Label lblTitle;
        private Label lblCurrent;
        private TextBox txtCurrentPass;
        private Label lblNew;
        private TextBox txtNewPass;
        private Label lblConfirm;
        private TextBox txtConfirmPass;
        private Button saveBtn;
        private Button backBtn;
    }
}


