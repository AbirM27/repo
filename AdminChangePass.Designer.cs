namespace choseOPtion
{
    partial class AdminChangePass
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
            card = new Panel();
            titleLbl = new Label();
            subLbl = new Label();
            divider = new Panel();
            lblPrevName = new Label();
            previousNameTxt = new TextBox();
            lblNewName = new Label();
            newNameTxt = new TextBox();
            lblPrevPass = new Label();
            previousPasswordTxt = new TextBox();
            lblNewPass = new Label();
            newPassTxt = new TextBox();
            cancelBtn = new Button();
            saveChangesBtn = new Button();
            card.SuspendLayout();
            SuspendLayout();
            // 
            // card
            // 
            card.Anchor = AnchorStyles.None;
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Controls.Add(titleLbl);
            card.Controls.Add(subLbl);
            card.Controls.Add(divider);
            card.Controls.Add(lblPrevName);
            card.Controls.Add(previousNameTxt);
            card.Controls.Add(lblNewName);
            card.Controls.Add(newNameTxt);
            card.Controls.Add(lblPrevPass);
            card.Controls.Add(previousPasswordTxt);
            card.Controls.Add(lblNewPass);
            card.Controls.Add(newPassTxt);
            card.Controls.Add(cancelBtn);
            card.Controls.Add(saveChangesBtn);
            card.Location = new Point(229, 47);
            card.MaximumSize = new Size(460, 410);
            card.Name = "card";
            card.Size = new Size(460, 410);
            card.TabIndex = 0;
            // 
            // titleLbl
            // 
            titleLbl.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            titleLbl.BackColor = Color.Transparent;
            titleLbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            titleLbl.ForeColor = Color.FromArgb(20, 30, 70);
            titleLbl.Location = new Point(20, 24);
            titleLbl.Name = "titleLbl";
            titleLbl.Size = new Size(418, 36);
            titleLbl.TabIndex = 0;
            titleLbl.Text = "Update Admin Credentials";
            titleLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // subLbl
            // 
            subLbl.BackColor = Color.Transparent;
            subLbl.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            subLbl.ForeColor = Color.FromArgb(140, 150, 180);
            subLbl.Location = new Point(20, 62);
            subLbl.Name = "subLbl";
            subLbl.Size = new Size(418, 20);
            subLbl.TabIndex = 1;
            subLbl.Text = "Both name and password must be changed";
            subLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // divider
            // 
            divider.BackColor = Color.FromArgb(220, 228, 245);
            divider.Location = new Point(20, 90);
            divider.Name = "divider";
            divider.Size = new Size(418, 1);
            divider.TabIndex = 2;
            // 
            // lblPrevName
            // 
            lblPrevName.AutoSize = true;
            lblPrevName.BackColor = Color.Transparent;
            lblPrevName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrevName.ForeColor = Color.FromArgb(60, 75, 110);
            lblPrevName.Location = new Point(28, 104);
            lblPrevName.Name = "lblPrevName";
            lblPrevName.Size = new Size(91, 15);
            lblPrevName.TabIndex = 3;
            lblPrevName.Text = "Previous Name";
            // 
            // previousNameTxt
            // 
            previousNameTxt.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            previousNameTxt.BackColor = Color.FromArgb(248, 250, 255);
            previousNameTxt.BorderStyle = BorderStyle.FixedSingle;
            previousNameTxt.Font = new Font("Segoe UI", 10F);
            previousNameTxt.ForeColor = Color.FromArgb(20, 30, 70);
            previousNameTxt.Location = new Point(28, 124);
            previousNameTxt.Name = "previousNameTxt";
            previousNameTxt.PasswordChar = '$';
            previousNameTxt.Size = new Size(402, 25);
            previousNameTxt.TabIndex = 4;
            // 
            // lblNewName
            // 
            lblNewName.AutoSize = true;
            lblNewName.BackColor = Color.Transparent;
            lblNewName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNewName.ForeColor = Color.FromArgb(60, 75, 110);
            lblNewName.Location = new Point(28, 162);
            lblNewName.Name = "lblNewName";
            lblNewName.Size = new Size(69, 15);
            lblNewName.TabIndex = 5;
            lblNewName.Text = "New Name";
            // 
            // newNameTxt
            // 
            newNameTxt.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            newNameTxt.BackColor = Color.FromArgb(248, 250, 255);
            newNameTxt.BorderStyle = BorderStyle.FixedSingle;
            newNameTxt.Font = new Font("Segoe UI", 10F);
            newNameTxt.ForeColor = Color.FromArgb(20, 30, 70);
            newNameTxt.Location = new Point(28, 182);
            newNameTxt.Name = "newNameTxt";
            newNameTxt.PasswordChar = '$';
            newNameTxt.Size = new Size(402, 25);
            newNameTxt.TabIndex = 6;
            // 
            // lblPrevPass
            // 
            lblPrevPass.AutoSize = true;
            lblPrevPass.BackColor = Color.Transparent;
            lblPrevPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrevPass.ForeColor = Color.FromArgb(60, 75, 110);
            lblPrevPass.Location = new Point(28, 220);
            lblPrevPass.Name = "lblPrevPass";
            lblPrevPass.Size = new Size(110, 15);
            lblPrevPass.TabIndex = 7;
            lblPrevPass.Text = "Previous Password";
            // 
            // previousPasswordTxt
            // 
            previousPasswordTxt.BackColor = Color.FromArgb(248, 250, 255);
            previousPasswordTxt.BorderStyle = BorderStyle.FixedSingle;
            previousPasswordTxt.Font = new Font("Segoe UI", 10F);
            previousPasswordTxt.ForeColor = Color.FromArgb(20, 30, 70);
            previousPasswordTxt.Location = new Point(28, 240);
            previousPasswordTxt.Name = "previousPasswordTxt";
            previousPasswordTxt.PasswordChar = '*';
            previousPasswordTxt.Size = new Size(402, 25);
            previousPasswordTxt.TabIndex = 8;
            previousPasswordTxt.UseSystemPasswordChar = true;
            // 
            // lblNewPass
            // 
            lblNewPass.AutoSize = true;
            lblNewPass.BackColor = Color.Transparent;
            lblNewPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNewPass.ForeColor = Color.FromArgb(60, 75, 110);
            lblNewPass.Location = new Point(28, 278);
            lblNewPass.Name = "lblNewPass";
            lblNewPass.Size = new Size(88, 15);
            lblNewPass.TabIndex = 9;
            lblNewPass.Text = "New Password";
            // 
            // newPassTxt
            // 
            newPassTxt.BackColor = Color.FromArgb(248, 250, 255);
            newPassTxt.BorderStyle = BorderStyle.FixedSingle;
            newPassTxt.Font = new Font("Segoe UI", 10F);
            newPassTxt.ForeColor = Color.FromArgb(20, 30, 70);
            newPassTxt.Location = new Point(28, 298);
            newPassTxt.Name = "newPassTxt";
            newPassTxt.PasswordChar = '*';
            newPassTxt.Size = new Size(402, 25);
            newPassTxt.TabIndex = 10;
            newPassTxt.UseSystemPasswordChar = true;
            // 
            // cancelBtn
            // 
            cancelBtn.BackColor = Color.FromArgb(230, 235, 245);
            cancelBtn.Cursor = Cursors.Hand;
            cancelBtn.FlatAppearance.BorderSize = 0;
            cancelBtn.FlatStyle = FlatStyle.Flat;
            cancelBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cancelBtn.ForeColor = Color.FromArgb(60, 75, 110);
            cancelBtn.Location = new Point(28, 348);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(190, 42);
            cancelBtn.TabIndex = 11;
            cancelBtn.Text = "Cancel";
            cancelBtn.UseVisualStyleBackColor = false;
            cancelBtn.Click += cancelBtn_Click;
            // 
            // saveChangesBtn
            // 
            saveChangesBtn.BackColor = Color.FromArgb(25, 50, 110);
            saveChangesBtn.Cursor = Cursors.Hand;
            saveChangesBtn.FlatAppearance.BorderSize = 0;
            saveChangesBtn.FlatStyle = FlatStyle.Flat;
            saveChangesBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            saveChangesBtn.ForeColor = Color.White;
            saveChangesBtn.Location = new Point(240, 348);
            saveChangesBtn.Name = "saveChangesBtn";
            saveChangesBtn.Size = new Size(190, 42);
            saveChangesBtn.TabIndex = 12;
            saveChangesBtn.Text = "Save Changes";
            saveChangesBtn.UseVisualStyleBackColor = false;
            saveChangesBtn.Click += saveChangesBtn_Click;
            // 
            // AdminChangePass
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 252);
            ClientSize = new Size(840, 490);
            Controls.Add(card);
            Name = "AdminChangePass";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin — Update Credentials";
            WindowState = FormWindowState.Maximized;
            card.ResumeLayout(false);
            card.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel card;
        private System.Windows.Forms.Label titleLbl;
        private System.Windows.Forms.Label subLbl;
        private System.Windows.Forms.Panel divider;
        private System.Windows.Forms.Label lblPrevName;
        private System.Windows.Forms.TextBox previousNameTxt;
        private System.Windows.Forms.Label lblNewName;
        private System.Windows.Forms.TextBox newNameTxt;
        private System.Windows.Forms.Label lblPrevPass;
        private System.Windows.Forms.TextBox previousPasswordTxt;
        private System.Windows.Forms.Label lblNewPass;
        private System.Windows.Forms.TextBox newPassTxt;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.Button saveChangesBtn;
    }
}