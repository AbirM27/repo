namespace choseOPtion
{
    partial class Client_Profile
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Client_Profile));
            panel1 = new Panel();
            backbtn = new Button();
            logoutbtn = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            profilePhoto = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            cngPass = new Button();
            editBtn = new Button();
            notificationbtn = new Button();
            profileButton = new Button();
            welcomeLabel = new Label();
            label1 = new Label();
            findTechbtn = new Button();
            label2 = new Label();
            pendingbtn = new Button();
            toolTip1 = new ToolTip(components);
            toolTip2 = new ToolTip(components);
            panel2 = new Panel();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(18, 28, 58);
            panel1.Controls.Add(backbtn);
            panel1.Controls.Add(logoutbtn);
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Controls.Add(editBtn);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(251, 449);
            panel1.TabIndex = 0;
            panel1.Visible = false;
            panel1.Paint += panel1_Paint;
            // 
            // backbtn
            // 
            backbtn.BackColor = Color.Transparent;
            backbtn.FlatStyle = FlatStyle.Popup;
            backbtn.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backbtn.Image = (Image)resources.GetObject("backbtn.Image");
            backbtn.Location = new Point(217, 3);
            backbtn.Name = "backbtn";
            backbtn.Size = new Size(34, 36);
            backbtn.TabIndex = 8;
            backbtn.TextAlign = ContentAlignment.MiddleLeft;
            backbtn.UseVisualStyleBackColor = false;
            backbtn.Click += backbtn_Click;
            // 
            // logoutbtn
            // 
            logoutbtn.BackColor = Color.LightSkyBlue;
            logoutbtn.FlatStyle = FlatStyle.Popup;
            logoutbtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logoutbtn.Image = (Image)resources.GetObject("logoutbtn.Image");
            logoutbtn.ImageAlign = ContentAlignment.MiddleRight;
            logoutbtn.Location = new Point(143, 404);
            logoutbtn.Name = "logoutbtn";
            logoutbtn.Size = new Size(92, 33);
            logoutbtn.TabIndex = 1;
            logoutbtn.Text = "Log Out";
            logoutbtn.TextAlign = ContentAlignment.MiddleLeft;
            logoutbtn.UseVisualStyleBackColor = false;
            logoutbtn.Click += logoutbtn_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(profilePhoto, 0, 0);
            tableLayoutPanel1.Controls.Add(txtName, 0, 1);
            tableLayoutPanel1.Controls.Add(txtEmail, 0, 2);
            tableLayoutPanel1.Controls.Add(txtPhone, 0, 3);
            tableLayoutPanel1.Controls.Add(txtAddress, 0, 4);
            tableLayoutPanel1.Controls.Add(cngPass, 0, 5);
            tableLayoutPanel1.Location = new Point(48, 62);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 36.04574F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.7908516F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.7908516F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.7908516F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.7908516F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.7908516F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(165, 294);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // profilePhoto
            // 
            profilePhoto.Dock = DockStyle.Fill;
            profilePhoto.Image = (Image)resources.GetObject("profilePhoto.Image");
            profilePhoto.Location = new Point(3, 0);
            profilePhoto.Name = "profilePhoto";
            profilePhoto.Size = new Size(159, 105);
            profilePhoto.TabIndex = 1;
            profilePhoto.Click += profilePhoto_Click;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Location = new Point(3, 112);
            txtName.Name = "txtName";
            txtName.PlaceholderText = " User Name";
            txtName.Size = new Size(159, 23);
            txtName.TabIndex = 2;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(3, 149);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(159, 23);
            txtEmail.TabIndex = 3;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Location = new Point(3, 186);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(159, 23);
            txtPhone.TabIndex = 4;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Location = new Point(3, 223);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(159, 23);
            txtAddress.TabIndex = 5;
            // 
            // cngPass
            // 
            cngPass.Anchor = AnchorStyles.None;
            cngPass.BackColor = Color.LightSkyBlue;
            cngPass.FlatStyle = FlatStyle.Popup;
            cngPass.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cngPass.Image = (Image)resources.GetObject("cngPass.Image");
            cngPass.ImageAlign = ContentAlignment.MiddleRight;
            cngPass.Location = new Point(3, 258);
            cngPass.Name = "cngPass";
            cngPass.Size = new Size(159, 31);
            cngPass.TabIndex = 9;
            cngPass.Text = "Change Password \r\n\r\n\r\n\r\n";
            cngPass.TextAlign = ContentAlignment.MiddleLeft;
            cngPass.UseVisualStyleBackColor = false;
            cngPass.Click += changePassBtn_Click;
            // 
            // editBtn
            // 
            editBtn.BackColor = Color.LightSkyBlue;
            editBtn.FlatStyle = FlatStyle.Popup;
            editBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editBtn.Image = (Image)resources.GetObject("editBtn.Image");
            editBtn.ImageAlign = ContentAlignment.MiddleRight;
            editBtn.Location = new Point(22, 404);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(64, 33);
            editBtn.TabIndex = 7;
            editBtn.Text = "Edit";
            editBtn.TextAlign = ContentAlignment.MiddleLeft;
            editBtn.UseVisualStyleBackColor = false;
            editBtn.Click += editBtn_Click;
            // 
            // notificationbtn
            // 
            notificationbtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            notificationbtn.BackColor = Color.WhiteSmoke;
            notificationbtn.FlatStyle = FlatStyle.Popup;
            notificationbtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            notificationbtn.ForeColor = SystemColors.ControlText;
            notificationbtn.Image = (Image)resources.GetObject("notificationbtn.Image");
            notificationbtn.ImageAlign = ContentAlignment.MiddleRight;
            notificationbtn.Location = new Point(499, 8);
            notificationbtn.Name = "notificationbtn";
            notificationbtn.Size = new Size(38, 40);
            notificationbtn.TabIndex = 10;
            notificationbtn.TextAlign = ContentAlignment.MiddleLeft;
            toolTip1.SetToolTip(notificationbtn, "Notifications");
            notificationbtn.UseVisualStyleBackColor = false;
            notificationbtn.Click += notificationbtn_Click;
            // 
            // profileButton
            // 
            profileButton.BackColor = Color.Transparent;
            profileButton.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            profileButton.Image = (Image)resources.GetObject("profileButton.Image");
            profileButton.Location = new Point(2, 0);
            profileButton.Margin = new Padding(2);
            profileButton.Name = "profileButton";
            profileButton.Size = new Size(41, 39);
            profileButton.TabIndex = 1;
            toolTip2.SetToolTip(profileButton, "Profile Details");
            profileButton.UseVisualStyleBackColor = false;
            profileButton.Click += profileButton_Click;
            // 
            // welcomeLabel
            // 
            welcomeLabel.Anchor = AnchorStyles.None;
            welcomeLabel.AutoSize = true;
            welcomeLabel.BackColor = Color.Transparent;
            welcomeLabel.Font = new Font("Britannic Bold", 26F, FontStyle.Italic, GraphicsUnit.Point, 0);
            welcomeLabel.ImageAlign = ContentAlignment.TopCenter;
            welcomeLabel.Location = new Point(121, 83);
            welcomeLabel.Margin = new Padding(2, 0, 2, 0);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(256, 38);
            welcomeLabel.TabIndex = 2;
            welcomeLabel.Text = "Welcome, User!";
            welcomeLabel.TextAlign = ContentAlignment.TopCenter;
            welcomeLabel.Click += label1_Click_1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Bookman Old Style", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(107, 136);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(297, 18);
            label1.TabIndex = 3;
            label1.Text = "We've got the right technician for you!";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // findTechbtn
            // 
            findTechbtn.Anchor = AnchorStyles.None;
            findTechbtn.BackColor = Color.FromArgb(18, 28, 58);
            findTechbtn.Font = new Font("Segoe UI Symbol", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            findTechbtn.ForeColor = Color.WhiteSmoke;
            findTechbtn.Location = new Point(141, 189);
            findTechbtn.Margin = new Padding(2);
            findTechbtn.Name = "findTechbtn";
            findTechbtn.Size = new Size(228, 48);
            findTechbtn.TabIndex = 4;
            findTechbtn.Text = "🔧 Find a Technician";
            findTechbtn.UseVisualStyleBackColor = false;
            findTechbtn.Click += findTechbtn_Click;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Dock = DockStyle.Bottom;
            label2.Font = new Font("Bell MT", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 386);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(549, 63);
            label2.TabIndex = 5;
            label2.Text = "Connecting you to the right technician, every time. ⚡Because every problem deserves the perfect fix.";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pendingbtn
            // 
            pendingbtn.Anchor = AnchorStyles.None;
            pendingbtn.BackColor = Color.FromArgb(18, 28, 58);
            pendingbtn.FlatStyle = FlatStyle.Popup;
            pendingbtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pendingbtn.ForeColor = Color.WhiteSmoke;
            pendingbtn.Image = (Image)resources.GetObject("pendingbtn.Image");
            pendingbtn.ImageAlign = ContentAlignment.MiddleRight;
            pendingbtn.Location = new Point(188, 280);
            pendingbtn.Name = "pendingbtn";
            pendingbtn.Size = new Size(141, 30);
            pendingbtn.TabIndex = 9;
            pendingbtn.Text = "Request Desk";
            pendingbtn.TextAlign = ContentAlignment.MiddleLeft;
            pendingbtn.UseVisualStyleBackColor = false;
            pendingbtn.Click += pendingReqBtn_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PaleTurquoise;
            panel2.Controls.Add(notificationbtn);
            panel2.Controls.Add(pendingbtn);
            panel2.Controls.Add(welcomeLabel);
            panel2.Controls.Add(findTechbtn);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(profileButton);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(251, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(549, 449);
            panel2.TabIndex = 11;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // Client_Profile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 449);
            Controls.Add(panel2);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Name = "Client_Profile";
            Text = "Client_Profile";
            WindowState = FormWindowState.Maximized;
            Load += Client_Profile_Load;
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label profilePhoto;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Button editBtn;
        private Button logoutbtn;
        private Button profileButton;
        private Button backbtn;
        private Button cngPass;
        private Label welcomeLabel;
        private Label label1;
        private Button findTechbtn;
        private Label label2;
        private Button pendingbtn;
        private Button notificationbtn;
        private ToolTip toolTip2;
        private ToolTip toolTip1;
        private Panel panel2;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
    }
}