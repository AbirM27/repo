namespace choseOPtion
{
    partial class ClientNotifications
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            flowPanel = new FlowLayoutPanel();
            headerPanel = new Panel();
            backBtn = new Button();
            titleLabel = new Label();
            subTitleLabel = new Label();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // flowPanel
            // 
            flowPanel.AutoScroll = true;
            flowPanel.BackColor = Color.FromArgb(245, 248, 255);
            flowPanel.Dock = DockStyle.Fill;
            flowPanel.FlowDirection = FlowDirection.TopDown;
            flowPanel.Location = new Point(0, 72);
            flowPanel.Margin = new Padding(2);
            flowPanel.Name = "flowPanel";
            flowPanel.Padding = new Padding(7, 6, 7, 6);
            flowPanel.Size = new Size(770, 348);
            flowPanel.TabIndex = 0;
            flowPanel.WrapContents = false;
            flowPanel.Paint += flowPanel_Paint;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(18, 28, 58);
            headerPanel.Controls.Add(backBtn);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subTitleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(2);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(770, 72);
            headerPanel.TabIndex = 1;
            // 
            // backBtn
            // 
            backBtn.BackColor = Color.DodgerBlue;
            backBtn.Cursor = Cursors.Hand;
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.FlatStyle = FlatStyle.Flat;
            backBtn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            backBtn.ForeColor = Color.White;
            backBtn.Location = new Point(27, 29);
            backBtn.Margin = new Padding(2);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(82, 27);
            backBtn.TabIndex = 0;
            backBtn.Text = "← Back";
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // titleLabel
            // 
            titleLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(279, 0);
            titleLabel.Margin = new Padding(2, 0, 2, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(236, 37);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "🔔  Notifications";
            // 
            // subTitleLabel
            // 
            subTitleLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            subTitleLabel.AutoSize = true;
            subTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            subTitleLabel.ForeColor = Color.FromArgb(180, 200, 240);
            subTitleLabel.Location = new Point(260, 37);
            subTitleLabel.Margin = new Padding(2, 0, 2, 0);
            subTitleLabel.Name = "subTitleLabel";
            subTitleLabel.Size = new Size(295, 19);
            subTitleLabel.TabIndex = 2;
            subTitleLabel.Text = "Stay in the loop — your job updates live here.";
            // 
            // ClientNotifications
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(770, 420);
            Controls.Add(flowPanel);
            Controls.Add(headerPanel);
            Margin = new Padding(2);
            Name = "ClientNotifications";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Notifications";
            WindowState = FormWindowState.Maximized;
            Load += ClientNotifications_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.FlowLayoutPanel flowPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button backBtn;
        private System.Windows.Forms.Label subTitleLabel;
    }
}
