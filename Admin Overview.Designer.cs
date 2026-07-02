namespace choseOPtion
{
    partial class Admin_Overview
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.technicianBtn = new System.Windows.Forms.Button();
            this.clientsBtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.searchBtn = new System.Windows.Forms.Button();
            this.changePassBtn = new System.Windows.Forms.Button();
            this.logoutBtn = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.totalclients = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.totalTech = new System.Windows.Forms.Label();
            this.totalCl = new System.Windows.Forms.Label();
            this.totalRec = new System.Windows.Forms.Label();
            this.dataView = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.panelMenu.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dataView).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();

            // ── panelMenu (dark sidebar) ──────────────────────────────────────
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.panelMenu.Controls.Add(this.label1);
            this.panelMenu.Controls.Add(this.technicianBtn);
            this.panelMenu.Controls.Add(this.clientsBtn);
            this.panelMenu.Controls.Add(this.label5);
            this.panelMenu.Controls.Add(this.txtSearch);
            this.panelMenu.Controls.Add(this.searchBtn);
            this.panelMenu.Controls.Add(this.changePassBtn);
            this.panelMenu.Controls.Add(this.logoutBtn);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(220, 700);
            this.panelMenu.TabIndex = 0;

            // ── MENU label ────────────────────────────────────────────────────
            this.label1.AutoSize = false;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(100, 130, 200);
            this.label1.Location = new System.Drawing.Point(0, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "ADMIN PANEL";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── Sidebar divider line ──────────────────────────────────────────
            // (painted via panelMenu.Paint in Admin_Overview.cs)

            // ── technicianBtn ─────────────────────────────────────────────────
            this.technicianBtn.BackColor = System.Drawing.Color.FromArgb(30, 45, 90);
            this.technicianBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.technicianBtn.FlatAppearance.BorderSize = 0;
            this.technicianBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(45, 65, 120);
            this.technicianBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.technicianBtn.ForeColor = System.Drawing.Color.FromArgb(210, 220, 245);
            this.technicianBtn.Location = new System.Drawing.Point(14, 72);
            this.technicianBtn.Name = "technicianBtn";
            this.technicianBtn.Size = new System.Drawing.Size(192, 38);
            this.technicianBtn.TabIndex = 1;
            this.technicianBtn.Text = "⚙  Technician";
            this.technicianBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.technicianBtn.UseVisualStyleBackColor = false;
            this.technicianBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.technicianBtn.Click += technicianBtn_Click_1;

            // ── clientsBtn ────────────────────────────────────────────────────
            this.clientsBtn.BackColor = System.Drawing.Color.FromArgb(30, 45, 90);
            this.clientsBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clientsBtn.FlatAppearance.BorderSize = 0;
            this.clientsBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(45, 65, 120);
            this.clientsBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.clientsBtn.ForeColor = System.Drawing.Color.FromArgb(210, 220, 245);
            this.clientsBtn.Location = new System.Drawing.Point(14, 118);
            this.clientsBtn.Name = "clientsBtn";
            this.clientsBtn.Size = new System.Drawing.Size(192, 38);
            this.clientsBtn.TabIndex = 2;
            this.clientsBtn.Text = "👤  Clients";
            this.clientsBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.clientsBtn.UseVisualStyleBackColor = false;
            this.clientsBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.clientsBtn.Click += clientsBtn_Click;

            // ── Search label ──────────────────────────────────────────────────
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(100, 130, 200);
            this.label5.Location = new System.Drawing.Point(14, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(192, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "SEARCH BY NAME OR EMAIL";

            // ── txtSearch ─────────────────────────────────────────────────────
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(30, 45, 90);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.Location = new System.Drawing.Point(14, 200);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(192, 24);
            this.txtSearch.TabIndex = 5;

            // ── searchBtn ─────────────────────────────────────────────────────
            this.searchBtn.BackColor = System.Drawing.Color.FromArgb(40, 100, 200);
            this.searchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchBtn.FlatAppearance.BorderSize = 0;
            this.searchBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(55, 120, 220);
            this.searchBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.searchBtn.ForeColor = System.Drawing.Color.White;
            this.searchBtn.Location = new System.Drawing.Point(14, 232);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(192, 32);
            this.searchBtn.TabIndex = 6;
            this.searchBtn.Text = "🔍  Search";
            this.searchBtn.UseVisualStyleBackColor = false;
            this.searchBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchBtn.Click += searchBtn_Click;

            // ── changePassBtn ─────────────────────────────────────────────────
            this.changePassBtn.BackColor = System.Drawing.Color.FromArgb(30, 45, 90);
            this.changePassBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.changePassBtn.FlatAppearance.BorderSize = 0;
            this.changePassBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(45, 65, 120);
            this.changePassBtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.changePassBtn.ForeColor = System.Drawing.Color.FromArgb(180, 195, 230);
            this.changePassBtn.Location = new System.Drawing.Point(14, 282);
            this.changePassBtn.Name = "changePassBtn";
            this.changePassBtn.Size = new System.Drawing.Size(192, 36);
            this.changePassBtn.TabIndex = 7;
            this.changePassBtn.Text = "🔒  Change Credentials";
            this.changePassBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.changePassBtn.UseVisualStyleBackColor = false;
            this.changePassBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.changePassBtn.Click += changePassBtn_Click;

            // ── logoutBtn ─────────────────────────────────────────────────────
            this.logoutBtn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.logoutBtn.BackColor = System.Drawing.Color.FromArgb(160, 40, 40);
            this.logoutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutBtn.FlatAppearance.BorderSize = 0;
            this.logoutBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(190, 55, 55);
            this.logoutBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.logoutBtn.ForeColor = System.Drawing.Color.White;
            this.logoutBtn.Location = new System.Drawing.Point(14, 630);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.Size = new System.Drawing.Size(192, 38);
            this.logoutBtn.TabIndex = 3;
            this.logoutBtn.Text = "⏻  Log Out";
            this.logoutBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.logoutBtn.UseVisualStyleBackColor = false;
            this.logoutBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logoutBtn.Click += logoutBtn_Click;

            // ── panelTop (header stats bar) ───────────────────────────────────
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.tableLayoutPanel1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(220, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(800, 160);
            this.panelTop.TabIndex = 1;

            // ── Dashboard title ───────────────────────────────────────────────
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(800, 55);
            this.label2.TabIndex = 1;
            this.label2.Text = "Admin Dashboard Overview";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── Stats tableLayoutPanel ────────────────────────────────────────
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.totalclients, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label4, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.totalTech, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.totalCl, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.totalRec, 2, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 65);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 95);
            this.tableLayoutPanel1.TabIndex = 0;

            // ── Stat header labels ────────────────────────────────────────────
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(100, 130, 200);
            this.label3.Location = new System.Drawing.Point(3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(260, 42);
            this.label3.TabIndex = 1;
            this.label3.Text = "TOTAL TECHNICIANS";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label3.Click += label3_Click;

            this.totalclients.BackColor = System.Drawing.Color.Transparent;
            this.totalclients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.totalclients.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.totalclients.ForeColor = System.Drawing.Color.FromArgb(100, 130, 200);
            this.totalclients.Location = new System.Drawing.Point(269, 0);
            this.totalclients.Name = "totalclients";
            this.totalclients.Size = new System.Drawing.Size(260, 42);
            this.totalclients.TabIndex = 3;
            this.totalclients.Text = "TOTAL CLIENTS";
            this.totalclients.TextAlign = System.Drawing.ContentAlignment.BottomCenter;

            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(100, 130, 200);
            this.label4.Location = new System.Drawing.Point(535, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(260, 42);
            this.label4.TabIndex = 2;
            this.label4.Text = "TOTAL RECORDS";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label4.Click += label4_Click;

            // ── Stat value labels ─────────────────────────────────────────────
            this.totalTech.BackColor = System.Drawing.Color.Transparent;
            this.totalTech.Dock = System.Windows.Forms.DockStyle.Fill;
            this.totalTech.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.totalTech.ForeColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.totalTech.Location = new System.Drawing.Point(3, 42);
            this.totalTech.Name = "totalTech";
            this.totalTech.Size = new System.Drawing.Size(260, 53);
            this.totalTech.TabIndex = 4;
            this.totalTech.Text = "0";
            this.totalTech.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            this.totalCl.BackColor = System.Drawing.Color.Transparent;
            this.totalCl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.totalCl.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.totalCl.ForeColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.totalCl.Location = new System.Drawing.Point(269, 42);
            this.totalCl.Name = "totalCl";
            this.totalCl.Size = new System.Drawing.Size(260, 53);
            this.totalCl.TabIndex = 5;
            this.totalCl.Text = "0";
            this.totalCl.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            this.totalRec.BackColor = System.Drawing.Color.Transparent;
            this.totalRec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.totalRec.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.totalRec.ForeColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.totalRec.Location = new System.Drawing.Point(535, 42);
            this.totalRec.Name = "totalRec";
            this.totalRec.Size = new System.Drawing.Size(260, 53);
            this.totalRec.TabIndex = 6;
            this.totalRec.Text = "0";
            this.totalRec.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            // ── dataView ──────────────────────────────────────────────────────
            this.dataView.AllowUserToAddRows = false;
            this.dataView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataView.BackgroundColor = System.Drawing.Color.White;
            this.dataView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataView.GridColor = System.Drawing.Color.FromArgb(230, 234, 245);
            this.dataView.Location = new System.Drawing.Point(220, 160);
            this.dataView.Name = "dataView";
            this.dataView.RowHeadersWidth = 30;
            this.dataView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataView.Size = new System.Drawing.Size(800, 460);
            this.dataView.TabIndex = 2;
            this.dataView.CellContentClick += dataView_CellContentClick;

            // Style the DataGridView header and rows
            this.dataView.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.dataView.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(180, 200, 240);
            this.dataView.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dataView.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(18, 28, 58);
            this.dataView.EnableHeadersVisualStyles = false;

            this.dataView.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dataView.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 40, 70);
            this.dataView.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dataView.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 220, 245);
            this.dataView.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(18, 28, 58);

            this.dataView.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 247, 253);
            this.dataView.AlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 40, 70);
            this.dataView.AlternatingRowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(210, 220, 245);
            this.dataView.AlternatingRowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(18, 28, 58);

            // ── panel1 (bottom bar) ───────────────────────────────────────────
            this.panel1.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(220, 560);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 60);
            this.panel1.TabIndex = 3;

            // ── btnDelete ─────────────────────────────────────────────────────
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDelete.AutoSize = false;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(180, 40, 40);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(205, 55, 55);
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(290, 12);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(220, 36);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "🗑  Delete Selected Row";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Click += btnDelete_Click;

            // ── Form ──────────────────────────────────────────────────────────
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.ClientSize = new System.Drawing.Size(1020, 700);
            this.Controls.Add(this.dataView);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelMenu);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "Admin_Overview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += Admin_Overview_Load;

            this.panelMenu.ResumeLayout(false);
            this.panelMenu.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.dataView).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button clientsBtn;
        private System.Windows.Forms.Button technicianBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button logoutBtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label totalclients;
        private System.Windows.Forms.DataGridView dataView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label totalTech;
        private System.Windows.Forms.Label totalCl;
        private System.Windows.Forms.Label totalRec;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button changePassBtn;
    }
}