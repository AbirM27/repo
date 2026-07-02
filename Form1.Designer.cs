namespace choseOPtion
{
    partial class choseOp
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
            this.sidePanel = new System.Windows.Forms.Panel();
            this.appTitle = new System.Windows.Forms.Label();
            this.appSubtitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.AdminLogin = new System.Windows.Forms.Button();
            this.clientText = new System.Windows.Forms.Button();
            this.technicianText = new System.Windows.Forms.Button();
            this.divider1 = new System.Windows.Forms.Panel();
            this.btnexit = new System.Windows.Forms.Button();
            this.sidePanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();

            // ── sidePanel (left decorative band) ─────────────────────────────
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.sidePanel.Controls.Add(this.appTitle);
            this.sidePanel.Controls.Add(this.appSubtitle);
            this.sidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanel.Location = new System.Drawing.Point(0, 0);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(340, 700);
            this.sidePanel.TabIndex = 0;

            // ── App title on side ─────────────────────────────────────────────
            this.appTitle.AutoSize = false;
            this.appTitle.BackColor = System.Drawing.Color.Transparent;
            this.appTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.appTitle.ForeColor = System.Drawing.Color.White;
            this.appTitle.Location = new System.Drawing.Point(30, 200);
            this.appTitle.Name = "appTitle";
            this.appTitle.Size = new System.Drawing.Size(280, 80);
            this.appTitle.TabIndex = 0;
            this.appTitle.Text = "TechCoord";
            this.appTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ── App subtitle ──────────────────────────────────────────────────
            this.appSubtitle.AutoSize = false;
            this.appSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.appSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.appSubtitle.ForeColor = System.Drawing.Color.FromArgb(140, 165, 220);
            this.appSubtitle.Location = new System.Drawing.Point(30, 278);
            this.appSubtitle.Name = "appSubtitle";
            this.appSubtitle.Size = new System.Drawing.Size(280, 50);
            this.appSubtitle.TabIndex = 1;
            this.appSubtitle.Text = "Technician Coordination Platform";
            this.appSubtitle.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            // ── panel1 (login card) ───────────────────────────────────────────
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.AdminLogin);
            this.panel1.Controls.Add(this.clientText);
            this.panel1.Controls.Add(this.technicianText);
            this.panel1.Controls.Add(this.divider1);
            this.panel1.Controls.Add(this.btnexit);
            this.panel1.Location = new System.Drawing.Point(430, 160);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(340, 360);
            this.panel1.TabIndex = 4;

            // ── Welcome heading ───────────────────────────────────────────────
            this.label1.AutoSize = false;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.label1.Location = new System.Drawing.Point(20, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(298, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Welcome Back";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);

            // ── "Select your role" label ──────────────────────────────────────
            this.label2.AutoSize = false;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(130, 140, 170);
            this.label2.Location = new System.Drawing.Point(20, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(298, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Select your role to continue";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);

            // ── Divider ───────────────────────────────────────────────────────
            this.divider1.BackColor = System.Drawing.Color.FromArgb(220, 228, 245);
            this.divider1.Location = new System.Drawing.Point(20, 94);
            this.divider1.Name = "divider1";
            this.divider1.Size = new System.Drawing.Size(298, 1);
            this.divider1.TabIndex = 10;

            // ── AdminLogin button ─────────────────────────────────────────────
            this.AdminLogin.BackColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.AdminLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AdminLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminLogin.FlatAppearance.BorderSize = 0;
            this.AdminLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 50, 100);
            this.AdminLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.AdminLogin.ForeColor = System.Drawing.Color.White;
            this.AdminLogin.Location = new System.Drawing.Point(20, 114);
            this.AdminLogin.Name = "AdminLogin";
            this.AdminLogin.Size = new System.Drawing.Size(298, 46);
            this.AdminLogin.TabIndex = 0;
            this.AdminLogin.Text = "🛡   Log in as Admin";
            this.AdminLogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.AdminLogin.UseVisualStyleBackColor = false;
            this.AdminLogin.Click += new System.EventHandler(this.adminText_Click);

            // ── clientText button ─────────────────────────────────────────────
            this.clientText.BackColor = System.Drawing.Color.FromArgb(245, 247, 253);
            this.clientText.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clientText.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clientText.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(210, 218, 240);
            this.clientText.FlatAppearance.BorderSize = 1;
            this.clientText.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(230, 235, 250);
            this.clientText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.clientText.ForeColor = System.Drawing.Color.FromArgb(30, 45, 90);
            this.clientText.Location = new System.Drawing.Point(20, 174);
            this.clientText.Name = "clientText";
            this.clientText.Size = new System.Drawing.Size(298, 46);
            this.clientText.TabIndex = 2;
            this.clientText.Text = "👤   Log in as Client";
            this.clientText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.clientText.UseVisualStyleBackColor = false;
            this.clientText.Click += new System.EventHandler(this.clientText_Click);

            // ── technicianText button ─────────────────────────────────────────
            this.technicianText.BackColor = System.Drawing.Color.FromArgb(245, 247, 253);
            this.technicianText.Cursor = System.Windows.Forms.Cursors.Hand;
            this.technicianText.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.technicianText.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(210, 218, 240);
            this.technicianText.FlatAppearance.BorderSize = 1;
            this.technicianText.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(230, 235, 250);
            this.technicianText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.technicianText.ForeColor = System.Drawing.Color.FromArgb(30, 45, 90);
            this.technicianText.Location = new System.Drawing.Point(20, 232);
            this.technicianText.Name = "technicianText";
            this.technicianText.Size = new System.Drawing.Size(298, 46);
            this.technicianText.TabIndex = 1;
            this.technicianText.Text = "⚙   Log in as Technician";
            this.technicianText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.technicianText.UseVisualStyleBackColor = false;
            this.technicianText.Click += new System.EventHandler(this.technicianText_Click);

            // ── Exit button ───────────────────────────────────────────────────
            this.btnexit.BackColor = System.Drawing.Color.Transparent;
            this.btnexit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnexit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnexit.FlatAppearance.BorderSize = 0;
            this.btnexit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(245, 230, 230);
            this.btnexit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.btnexit.ForeColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.btnexit.Location = new System.Drawing.Point(110, 306);
            this.btnexit.Name = "btnexit";
            this.btnexit.Size = new System.Drawing.Size(118, 30);
            this.btnexit.TabIndex = 3;
            this.btnexit.Text = "✕  Exit Application";
            this.btnexit.UseVisualStyleBackColor = false;
            this.btnexit.Click += new System.EventHandler(this.btnexit_Click);

            // ── Form ──────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 238, 248);
            this.ClientSize = new System.Drawing.Size(860, 560);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.sidePanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "choseOp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TechCoord — Welcome";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.choseOp_Load);
            this.Resize += new System.EventHandler(this.choseOp_Resize);  // ← proper handler, no lambda
            this.sidePanel.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Label appTitle;
        private System.Windows.Forms.Label appSubtitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button AdminLogin;
        private System.Windows.Forms.Button clientText;
        private System.Windows.Forms.Button technicianText;
        private System.Windows.Forms.Panel divider1;
        private System.Windows.Forms.Button btnexit;
    }
}