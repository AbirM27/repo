namespace choseOPtion
{
    partial class TechnicianHistory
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
            backBtn = new Button();
            topPanel = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            topPanel.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 12);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(258, 37);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Service History 📋";
            // 
            // subLabel
            // 
            subLabel.AutoSize = true;
            subLabel.Font = new Font("Segoe UI", 10F);
            subLabel.ForeColor = Color.LightCyan;
            subLabel.Location = new Point(24, 55);
            subLabel.Name = "subLabel";
            subLabel.Size = new Size(246, 19);
            subLabel.TabIndex = 1;
            subLabel.Text = "All jobs have confirmed and completed";
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.MintCream;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeight = 34;
            dataGridView1.Location = new Point(44, 110);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(870, 278);
            dataGridView1.TabIndex = 0;
            // 
            // backBtn
            // 
            backBtn.BackColor = Color.FromArgb(30, 80, 160);
            backBtn.Cursor = Cursors.Hand;
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.FlatStyle = FlatStyle.Flat;
            backBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            backBtn.ForeColor = Color.White;
            backBtn.Location = new Point(780, 34);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(91, 30);
            backBtn.TabIndex = 1;
            backBtn.Text = "← Back";
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(18, 28, 58);
            topPanel.Controls.Add(titleLabel);
            topPanel.Controls.Add(subLabel);
            topPanel.Controls.Add(backBtn);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(959, 90);
            topPanel.TabIndex = 0;
            topPanel.Paint += topPanel_Paint;
            // 
            // TechnicianHistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(959, 449);
            Controls.Add(topPanel);
            Controls.Add(dataGridView1);
            DoubleBuffered = true;
            Name = "TechnicianHistory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Service History";
            WindowState = FormWindowState.Maximized;
            Load += TechnicianHistory_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label titleLabel;
        private Label subLabel;
        private DataGridView dataGridView1;
        private Button backBtn;
        private Panel topPanel;
    }
}
