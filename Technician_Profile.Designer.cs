namespace choseOPtion
{
    partial class Technician_Profile
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Technician_Profile));
            panel1 = new Panel();
            backbtn = new Button();
            logoutbtn = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            cngPass = new Button();
            profilePhoto = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtGender = new TextBox();
            txtAge = new TextBox();
            editBtn = new Button();
            profileButton = new Button();
            welcomeLabel = new Label();
            label1 = new Label();
            findClientbtn = new Button();
            label2 = new Label();
            historyBtn = new Button();
            toolTip1 = new ToolTip(components);
            toolTip2 = new ToolTip(components);
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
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
            backbtn.BackColor = Color.FromArgb(18, 28, 58);
            backbtn.FlatStyle = FlatStyle.Popup;
            backbtn.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            backbtn.ForeColor = Color.FromArgb(18, 28, 58);
            backbtn.Image = (Image)resources.GetObject("backbtn.Image");
            backbtn.ImageAlign = ContentAlignment.MiddleRight;
            backbtn.Location = new Point(211, 8);
            backbtn.Name = "backbtn";
            backbtn.Size = new Size(33, 27);
            backbtn.TabIndex = 8;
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
            logoutbtn.Location = new Point(143, 394);
            logoutbtn.Name = "logoutbtn";
            logoutbtn.Size = new Size(92, 34);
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
            tableLayoutPanel1.Controls.Add(cngPass, 0, 6);
            tableLayoutPanel1.Controls.Add(profilePhoto, 0, 0);
            tableLayoutPanel1.Controls.Add(txtName, 0, 1);
            tableLayoutPanel1.Controls.Add(txtEmail, 0, 2);
            tableLayoutPanel1.Controls.Add(txtPhone, 0, 3);
            tableLayoutPanel1.Controls.Add(txtGender, 0, 4);
            tableLayoutPanel1.Controls.Add(txtAge, 0, 5);
            tableLayoutPanel1.Location = new Point(37, 52);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(188, 318);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // cngPass
            // 
            cngPass.BackColor = Color.LightSkyBlue;
            cngPass.FlatStyle = FlatStyle.Popup;
            cngPass.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cngPass.Image = (Image)resources.GetObject("cngPass.Image");
            cngPass.ImageAlign = ContentAlignment.MiddleRight;
            cngPass.Location = new Point(3, 253);
            cngPass.Name = "cngPass";
            cngPass.Size = new Size(182, 40);
            cngPass.TabIndex = 9;
            cngPass.Text = "Change Password";
            cngPass.TextAlign = ContentAlignment.MiddleLeft;
            cngPass.UseVisualStyleBackColor = false;
            cngPass.Click += changePassBtn_Click;
            // 
            // profilePhoto
            // 
            profilePhoto.Dock = DockStyle.Fill;
            profilePhoto.Image = (Image)resources.GetObject("profilePhoto.Image");
            profilePhoto.Location = new Point(3, 0);
            profilePhoto.Name = "profilePhoto";
            profilePhoto.Size = new Size(182, 95);
            profilePhoto.TabIndex = 1;
            profilePhoto.Click += profilePhoto_Click;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Dock = DockStyle.Fill;
            txtName.Location = new Point(3, 98);
            txtName.Name = "txtName";
            txtName.PlaceholderText = " User Name";
            txtName.Size = new Size(182, 23);
            txtName.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Location = new Point(3, 129);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = " Email";
            txtEmail.Size = new Size(182, 23);
            txtEmail.TabIndex = 3;
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Location = new Point(3, 160);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = " Phone";
            txtPhone.Size = new Size(182, 23);
            txtPhone.TabIndex = 4;
            // 
            // txtGender
            // 
            txtGender.BorderStyle = BorderStyle.FixedSingle;
            txtGender.Dock = DockStyle.Fill;
            txtGender.Location = new Point(3, 191);
            txtGender.Name = "txtGender";
            txtGender.PlaceholderText = " Gender";
            txtGender.Size = new Size(182, 23);
            txtGender.TabIndex = 5;
            // 
            // txtAge
            // 
            txtAge.BorderStyle = BorderStyle.FixedSingle;
            txtAge.Dock = DockStyle.Fill;
            txtAge.Location = new Point(3, 222);
            txtAge.Name = "txtAge";
            txtAge.PlaceholderText = " Age";
            txtAge.Size = new Size(182, 23);
            txtAge.TabIndex = 6;
            // 
            // editBtn
            // 
            editBtn.BackColor = Color.LightSkyBlue;
            editBtn.FlatStyle = FlatStyle.Popup;
            editBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editBtn.Image = (Image)resources.GetObject("editBtn.Image");
            editBtn.ImageAlign = ContentAlignment.MiddleRight;
            editBtn.Location = new Point(22, 394);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(69, 34);
            editBtn.TabIndex = 7;
            editBtn.Text = "Edit";
            editBtn.TextAlign = ContentAlignment.MiddleLeft;
            editBtn.UseVisualStyleBackColor = false;
            editBtn.Click += editBtn_Click;
            // 
            // profileButton
            // 
            profileButton.BackColor = Color.Transparent;
            profileButton.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            profileButton.Image = (Image)resources.GetObject("profileButton.Image");
            profileButton.Location = new Point(4, 7);
            profileButton.Margin = new Padding(2);
            profileButton.Name = "profileButton";
            profileButton.Size = new Size(38, 38);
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
            welcomeLabel.Location = new Point(277, 38);
            welcomeLabel.Margin = new Padding(2, 0, 2, 0);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(316, 38);
            welcomeLabel.TabIndex = 2;
            welcomeLabel.Text = "Welcome, Othoi! 👋";
            welcomeLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Bookman Old Style", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(266, 98);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(258, 18);
            label1.TabIndex = 3;
            label1.Text = "We've got the right client for you!";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // findClientbtn
            // 
            findClientbtn.Anchor = AnchorStyles.None;
            findClientbtn.BackColor = Color.FromArgb(18, 28, 58);
            findClientbtn.Font = new Font("Segoe UI Symbol", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            findClientbtn.ForeColor = Color.WhiteSmoke;
            findClientbtn.Location = new Point(291, 190);
            findClientbtn.Margin = new Padding(2);
            findClientbtn.MaximumSize = new Size(271, 55);
            findClientbtn.Name = "findClientbtn";
            findClientbtn.Size = new Size(271, 55);
            findClientbtn.TabIndex = 4;
            findClientbtn.Text = "⚒️ Discover Clients 🛠️";
            findClientbtn.UseVisualStyleBackColor = false;
            findClientbtn.Click += findClientbtn_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Bell MT", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(230, 364);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(423, 63);
            label2.TabIndex = 5;
            label2.Text = "Every repair tells a story of skill and trust.";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // historyBtn
            // 
            historyBtn.Anchor = AnchorStyles.None;
            historyBtn.BackColor = Color.FromArgb(18, 28, 58);
            historyBtn.FlatStyle = FlatStyle.Popup;
            historyBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            historyBtn.ForeColor = Color.WhiteSmoke;
            historyBtn.Location = new Point(351, 289);
            historyBtn.MaximumSize = new Size(160, 30);
            historyBtn.Name = "historyBtn";
            historyBtn.Size = new Size(160, 30);
            historyBtn.TabIndex = 9;
            historyBtn.Text = "Service History 📋";
            historyBtn.UseVisualStyleBackColor = false;
            historyBtn.Click += historyBtn_Click;
            // 
            // Technician_Profile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RoyalBlue;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 449);
            Controls.Add(historyBtn);
            Controls.Add(findClientbtn);
            Controls.Add(label1);
            Controls.Add(welcomeLabel);
            Controls.Add(profileButton);
            Controls.Add(panel1);
            Controls.Add(label2);
            DoubleBuffered = true;
            Name = "Technician_Profile";
            Text = "Technician_Profile";
            WindowState = FormWindowState.Maximized;
            Load += Technician_Profile_Load;
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label profilePhoto;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtGender;
        private TextBox txtAge;
        private Button editBtn;
        private Button logoutbtn;
        private Button profileButton;
        private Button backbtn;
        private Button cngPass;
        private Label welcomeLabel;
        private Label label1;
        private Button findClientbtn;
        private Label label2;
        private Button historyBtn;
        private ToolTip toolTip2;
        private ToolTip toolTip1;
    }
}
