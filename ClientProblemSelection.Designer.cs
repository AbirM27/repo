namespace choseOPtion
{
    partial class ClientProblemSelection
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
            lblTitle = new Label();
            lblSubTitle = new Label();
            cardPanel = new Panel();
            lblProblemType = new Label();
            cmbProblemType = new ComboBox();
            lblOtherProblem = new Label();
            txtOtherProblem = new TextBox();
            label2 = new Label();
            BudgetTextBox = new TextBox();
            label1 = new Label();
            LocationTxtBox = new TextBox();
            btnBack = new Button();
            btnSubmit = new Button();
            topPanel.SuspendLayout();
            cardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(18, 28, 58);
            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblSubTitle);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(1200, 90);
            topPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(286, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔧 Submit a Request";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 10F);
            lblSubTitle.ForeColor = Color.LightCyan;
            lblSubTitle.Location = new Point(24, 55);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(339, 19);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Tell us your problem and we'll find the right technician";
            // 
            // cardPanel
            // 
            cardPanel.Anchor = AnchorStyles.None;
            cardPanel.BackColor = Color.White;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.Controls.Add(lblProblemType);
            cardPanel.Controls.Add(cmbProblemType);
            cardPanel.Controls.Add(lblOtherProblem);
            cardPanel.Controls.Add(txtOtherProblem);
            cardPanel.Controls.Add(label2);
            cardPanel.Controls.Add(BudgetTextBox);
            cardPanel.Controls.Add(label1);
            cardPanel.Controls.Add(LocationTxtBox);
            cardPanel.Controls.Add(btnBack);
            cardPanel.Controls.Add(btnSubmit);
            cardPanel.Location = new Point(180, 110);
            cardPanel.Name = "cardPanel";
            cardPanel.Size = new Size(840, 560);
            cardPanel.TabIndex = 0;
            // 
            // lblProblemType
            // 
            lblProblemType.AutoSize = true;
            lblProblemType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProblemType.ForeColor = Color.FromArgb(30, 30, 80);
            lblProblemType.Location = new Point(30, 40);
            lblProblemType.Name = "lblProblemType";
            lblProblemType.Size = new Size(107, 19);
            lblProblemType.TabIndex = 0;
            lblProblemType.Text = "Problem Type:";
            // 
            // cmbProblemType
            // 
            cmbProblemType.BackColor = Color.Gainsboro;
            cmbProblemType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProblemType.FlatStyle = FlatStyle.Flat;
            cmbProblemType.Font = new Font("Segoe UI", 10F);
            cmbProblemType.Location = new Point(200, 36);
            cmbProblemType.Name = "cmbProblemType";
            cmbProblemType.Size = new Size(220, 25);
            cmbProblemType.TabIndex = 1;
            cmbProblemType.SelectedIndexChanged += cmbProblemType_SelectedIndexChanged;
            // 
            // lblOtherProblem
            // 
            lblOtherProblem.AutoSize = true;
            lblOtherProblem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOtherProblem.ForeColor = Color.FromArgb(30, 30, 80);
            lblOtherProblem.Location = new Point(30, 100);
            lblOtherProblem.Name = "lblOtherProblem";
            lblOtherProblem.Size = new Size(168, 19);
            lblOtherProblem.TabIndex = 2;
            lblOtherProblem.Text = "Describe Your Problem:";
            // 
            // txtOtherProblem
            // 
            txtOtherProblem.BackColor = Color.Gainsboro;
            txtOtherProblem.BorderStyle = BorderStyle.FixedSingle;
            txtOtherProblem.Font = new Font("Segoe UI", 10F);
            txtOtherProblem.Location = new Point(30, 135);
            txtOtherProblem.Multiline = true;
            txtOtherProblem.Name = "txtOtherProblem";
            txtOtherProblem.PlaceholderText = "Describe the issue in detail...";
            txtOtherProblem.Size = new Size(780, 120);
            txtOtherProblem.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(30, 30, 80);
            label2.Location = new Point(30, 280);
            label2.Name = "label2";
            label2.Size = new Size(127, 19);
            label2.TabIndex = 3;
            label2.Text = "Your Budget (TK):";
            label2.Click += label2_Click;
            // 
            // BudgetTextBox
            // 
            BudgetTextBox.BackColor = Color.Gainsboro;
            BudgetTextBox.BorderStyle = BorderStyle.FixedSingle;
            BudgetTextBox.Font = new Font("Segoe UI", 10F);
            BudgetTextBox.Location = new Point(200, 276);
            BudgetTextBox.Name = "BudgetTextBox";
            BudgetTextBox.PlaceholderText = "e.g. 500";
            BudgetTextBox.Size = new Size(220, 25);
            BudgetTextBox.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(30, 30, 80);
            label1.Location = new Point(30, 340);
            label1.Name = "label1";
            label1.Size = new Size(70, 19);
            label1.TabIndex = 4;
            label1.Text = "Location:";
            // 
            // LocationTxtBox
            // 
            LocationTxtBox.BackColor = Color.Gainsboro;
            LocationTxtBox.BorderStyle = BorderStyle.FixedSingle;
            LocationTxtBox.Font = new Font("Segoe UI", 10F);
            LocationTxtBox.Location = new Point(30, 375);
            LocationTxtBox.Multiline = true;
            LocationTxtBox.Name = "LocationTxtBox";
            LocationTxtBox.PlaceholderText = "Enter your address...";
            LocationTxtBox.Size = new Size(780, 100);
            LocationTxtBox.TabIndex = 4;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(18, 28, 58);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(30, 495);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(130, 42);
            btnBack.TabIndex = 5;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(18, 28, 58);
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(680, 495);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(130, 42);
            btnSubmit.TabIndex = 6;
            btnSubmit.Text = "Submit ✔";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // ClientProblemSelection
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1200, 720);
            Controls.Add(topPanel);
            Controls.Add(cardPanel);
            DoubleBuffered = true;
            Name = "ClientProblemSelection";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Submit a Request";
            WindowState = FormWindowState.Maximized;
            Load += ProblemSelection_Load;
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            cardPanel.ResumeLayout(false);
            cardPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel topPanel;
        private Label lblTitle;
        private Label lblSubTitle;
        private Panel cardPanel;
        private Label lblProblemType;
        private ComboBox cmbProblemType;
        private Label lblOtherProblem;
        private TextBox txtOtherProblem;
        private Label label2;
        private TextBox BudgetTextBox;
        private Label label1;
        private TextBox LocationTxtBox;
        private Button btnBack;
        private Button btnSubmit;
    }
}
