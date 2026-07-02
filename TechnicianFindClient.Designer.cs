namespace choseOPtion
{
    partial class TechnicianFindClient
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
            titleLabel = new Label();
            subLabel = new Label();
            dataGridView1 = new DataGridView();
            confirmBtn = new Button();
            cancelBtn = new Button();
            backBtn = new Button();
            topPanel = new Panel();
            bottomPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            topPanel.SuspendLayout();
            bottomPanel.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 11);
            titleLabel.Margin = new Padding(2, 0, 2, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(312, 37);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "⚒️ Discover Clients 🛠️";
            // 
            // subLabel
            // 
            subLabel.AutoSize = true;
            subLabel.Font = new Font("Segoe UI", 10F);
            subLabel.ForeColor = Color.LightCyan;
            subLabel.Location = new Point(24, 51);
            subLabel.Margin = new Padding(2, 0, 2, 0);
            subLabel.Name = "subLabel";
            subLabel.Size = new Size(300, 19);
            subLabel.TabIndex = 1;
            subLabel.Text = "Select a row, then click Confirm or Cancel below";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.MintCream;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 84);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 5;
            dataGridView1.Size = new Size(967, 323);
            dataGridView1.TabIndex = 0;
            // 
            // confirmBtn
            // 
            confirmBtn.Anchor = AnchorStyles.None;
            confirmBtn.BackColor = Color.SeaGreen;
            confirmBtn.FlatAppearance.BorderSize = 0;
            confirmBtn.FlatStyle = FlatStyle.Flat;
            confirmBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            confirmBtn.ForeColor = Color.White;
            confirmBtn.Location = new Point(464, 7);
            confirmBtn.Margin = new Padding(2);
            confirmBtn.Name = "confirmBtn";
            confirmBtn.Size = new Size(124, 28);
            confirmBtn.TabIndex = 1;
            confirmBtn.Text = "✔  Confirm";
            confirmBtn.UseVisualStyleBackColor = false;
            confirmBtn.Click += confirmBtn_Click;
            // 
            // cancelBtn
            // 
            cancelBtn.Anchor = AnchorStyles.None;
            cancelBtn.BackColor = Color.Crimson;
            cancelBtn.FlatAppearance.BorderSize = 0;
            cancelBtn.FlatStyle = FlatStyle.Flat;
            cancelBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancelBtn.ForeColor = Color.White;
            cancelBtn.Location = new Point(608, 7);
            cancelBtn.Margin = new Padding(2);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(140, 28);
            cancelBtn.TabIndex = 2;
            cancelBtn.Text = "✖  Cancel";
            cancelBtn.UseVisualStyleBackColor = false;
            cancelBtn.Click += cancelBtn_Click;
            // 
            // backBtn
            // 
            backBtn.BackColor = Color.FromArgb(18, 28, 58);
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.FlatStyle = FlatStyle.Flat;
            backBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            backBtn.ForeColor = Color.White;
            backBtn.Location = new Point(18, 7);
            backBtn.Margin = new Padding(2);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(112, 28);
            backBtn.TabIndex = 0;
            backBtn.Text = "← Back";
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(18, 28, 58);
            topPanel.Controls.Add(titleLabel);
            topPanel.Controls.Add(subLabel);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Margin = new Padding(2);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(967, 84);
            topPanel.TabIndex = 0;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = Color.WhiteSmoke;
            bottomPanel.Controls.Add(backBtn);
            bottomPanel.Controls.Add(confirmBtn);
            bottomPanel.Controls.Add(cancelBtn);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(0, 407);
            bottomPanel.Margin = new Padding(2);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(967, 42);
            bottomPanel.TabIndex = 2;
            // 
            // TechnicianFindClient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(967, 449);
            Controls.Add(dataGridView1);
            Controls.Add(topPanel);
            Controls.Add(bottomPanel);
            DoubleBuffered = true;
            Margin = new Padding(2);
            Name = "TechnicianFindClient";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Discover Clients";
            WindowState = FormWindowState.Maximized;
            Load += TechnicianFindClient_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            bottomPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subLabel;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button confirmBtn;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.Button backBtn;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel bottomPanel;
    }
}