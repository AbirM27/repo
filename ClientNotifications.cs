using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class ClientNotifications : Form
    {
        private readonly string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Technician;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public int clientId;

        // Color palette
        private readonly Color BgColor = Color.FromArgb(245, 247, 252);
        private readonly Color HeaderBg = Color.FromArgb(25, 50, 110);
        private readonly Color CardBg = Color.White;
        private readonly Color CardBorder = Color.FromArgb(220, 228, 245);
        private readonly Color AccentBlue = Color.FromArgb(30, 100, 230);
        private readonly Color AccentGreen = Color.FromArgb(34, 160, 90);
        private readonly Color TextDark = Color.FromArgb(20, 30, 60);
        private readonly Color TextMid = Color.FromArgb(80, 95, 130);
        private readonly Color TextLight = Color.FromArgb(150, 160, 185);
        private readonly Color UnreadBadge = Color.FromArgb(220, 235, 255);

        public ClientNotifications()
        {
            InitializeComponent();
            ApplyFormStyle();
        }

        public ClientNotifications(int id)
        {
            clientId = id;
            InitializeComponent();
            ApplyFormStyle();
        }

        private void ApplyFormStyle()
        {
            this.BackColor = BgColor;
            this.Font = new Font("Segoe UI", 9.5F);
        }

        private void ClientNotifications_Load(object sender, EventArgs e)
        {
            this.Resize += (s, ev) => LoadNotifications();
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            flowPanel.Controls.Clear();
            flowPanel.BackColor = BgColor;
            flowPanel.Padding = new Padding(16, 10, 16, 16);

            string query = @"
                SELECT n.Id, n.Message, n.CreatedAt, n.IsRead,
                       t.Username AS TechName, t.Email AS TechEmail, t.Phone AS TechPhone,
                       cr.ProblemType, cr.ScheduledTime
                FROM ClientNotifications n
                INNER JOIN ClientRequest cr ON n.RequestId = cr.Id
                INNER JOIN Technician t ON n.TechnicianId = t.Id
                WHERE n.ClientId = @clientId
                ORDER BY n.CreatedAt DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@clientId", clientId);
                SqlDataReader dr = cmd.ExecuteReader();

                bool hasAny = false;
                while (dr.Read())
                {
                    hasAny = true;
                    int notifId = Convert.ToInt32(dr["Id"]);
                    bool isRead = Convert.ToBoolean(dr["IsRead"]);
                    string techName = dr["TechName"].ToString();
                    string techEmail = dr["TechEmail"].ToString();
                    string techPhone = dr["TechPhone"].ToString();
                    string problemType = dr["ProblemType"].ToString();
                    string createdAt = Convert.ToDateTime(dr["CreatedAt"]).ToString("MMM dd, yyyy  h:mm tt");
                    string scheduledTime = dr["ScheduledTime"] != DBNull.Value
                        ? Convert.ToDateTime(dr["ScheduledTime"]).ToString("MMM dd, yyyy  h:mm tt")
                        : "Not scheduled yet";

                    Panel card = BuildNotificationCard(notifId, isRead, techName, techEmail,
                                                       techPhone, problemType, createdAt, scheduledTime);
                    flowPanel.Controls.Add(card);
                }

                if (!hasAny)
                {
                    Panel emptyPanel = new Panel
                    {
                        Width = flowPanel.ClientSize.Width - 40,
                        Height = 180,
                        BackColor = Color.White,
                        Margin = new Padding(0, 30, 0, 0)
                    };
                    emptyPanel.Paint += (s, ev) =>
                    {
                        ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        using (var pen = new Pen(CardBorder, 1.5f))
                        {
                            var rect = new Rectangle(0, 0, emptyPanel.Width - 1, emptyPanel.Height - 1);
                            int r = 12;
                            DrawRoundedRect(ev.Graphics, pen, rect, r);
                        }
                    };

                    Label emptyIcon = new Label
                    {
                        Text = "🔔",
                        Font = new Font("Segoe UI Emoji", 30F),
                        TextAlign = ContentAlignment.MiddleCenter,
                        AutoSize = false,
                        Size = new Size(emptyPanel.Width, 70),
                        Location = new Point(0, 24),
                        BackColor = Color.Transparent
                    };
                    Label emptyText = new Label
                    {
                        Text = "No notifications yet",
                        Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                        ForeColor = TextDark,
                        TextAlign = ContentAlignment.MiddleCenter,
                        AutoSize = false,
                        Size = new Size(emptyPanel.Width, 30),
                        Location = new Point(0, 96),
                        BackColor = Color.Transparent
                    };
                    Label emptySubText = new Label
                    {
                        Text = "You'll be notified once a technician confirms your request.",
                        Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                        ForeColor = TextLight,
                        TextAlign = ContentAlignment.MiddleCenter,
                        AutoSize = false,
                        Size = new Size(emptyPanel.Width, 24),
                        Location = new Point(0, 130),
                        BackColor = Color.Transparent
                    };
                    emptyPanel.Controls.Add(emptyIcon);
                    emptyPanel.Controls.Add(emptyText);
                    emptyPanel.Controls.Add(emptySubText);
                    flowPanel.Controls.Add(emptyPanel);
                }
            }

            // Mark all as read
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand mark = new SqlCommand(
                    "UPDATE ClientNotifications SET IsRead = 1 WHERE ClientId = @clientId AND IsRead = 0", conn);
                mark.Parameters.AddWithValue("@clientId", clientId);
                mark.ExecuteNonQuery();
            }
        }

        private Panel BuildNotificationCard(int notifId, bool isRead, string techName,
            string techEmail, string techPhone, string problemType, string createdAt, string scheduledTime)
        {
            int cardWidth = flowPanel.ClientSize.Width - 40;

            Panel card = new Panel
            {
                Width = cardWidth,
                Height = 190,
                Margin = new Padding(0, 0, 0, 14),
                BackColor = isRead ? CardBg : UnreadBadge,
                Cursor = Cursors.Default
            };

            // Rounded border + shadow effect via Paint
            card.Paint += (s, ev) =>
            {
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // Shadow
                using (var shadowBrush = new SolidBrush(Color.FromArgb(18, 0, 0, 0)))
                    ev.Graphics.FillRectangle(shadowBrush, new Rectangle(3, 4, card.Width - 3, card.Height - 3));
                // Card fill
                using (var fillBrush = new SolidBrush(card.BackColor))
                {
                    var rect = new Rectangle(0, 0, card.Width - 4, card.Height - 4);
                    FillRoundedRect(ev.Graphics, fillBrush, rect, 12);
                }
                // Border
                using (var pen = new Pen(CardBorder, 1.2f))
                {
                    var rect = new Rectangle(0, 0, card.Width - 5, card.Height - 5);
                    DrawRoundedRect(ev.Graphics, pen, rect, 12);
                }
                // Left accent bar
                using (var accentBrush = new SolidBrush(isRead ? Color.FromArgb(150, 180, 220) : AccentBlue))
                {
                    var barRect = new RectangleF(0, 0, 5, card.Height - 4);
                    ev.Graphics.FillRectangle(accentBrush, barRect);
                }
            };

            int leftX = 22;

            // ── Row 1: Bell + Headline + Unread dot ──────────────────────────
            Label bell = new Label
            {
                Text = "🔔",
                Font = new Font("Segoe UI Emoji", 18F),
                Location = new Point(leftX, 14),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            card.Controls.Add(bell);

            Label headline = new Label
            {
                Text = $"{techName} confirmed your request!",
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = TextDark,
                Location = new Point(leftX + 46, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            card.Controls.Add(headline);

            if (!isRead)
            {
                Panel dot = new Panel
                {
                    Size = new Size(10, 10),
                    BackColor = AccentBlue,
                    Location = new Point(card.Width - 26, 20)
                };
                dot.Paint += (s, ev) =>
                {
                    ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var b = new SolidBrush(AccentBlue))
                        ev.Graphics.FillEllipse(b, 0, 0, 9, 9);
                };
                card.Controls.Add(dot);
            }

            // ── Row 2: Problem type pill ──────────────────────────────────────
            Label problemPill = new Label
            {
                Text = $"  🛠  {problemType}  ",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = AccentBlue,
                BackColor = Color.FromArgb(225, 235, 255),
                Location = new Point(leftX + 38, 46),
                AutoSize = true,
                Padding = new Padding(4, 2, 4, 2)
            };
            card.Controls.Add(problemPill);

            // ── Thin divider ──────────────────────────────────────────────────
            Panel divider = new Panel
            {
                Height = 1,
                Width = card.Width - leftX - 20,
                BackColor = CardBorder,
                Location = new Point(leftX, 78)
            };
            card.Controls.Add(divider);

            // ── Row 3: Tech info ──────────────────────────────────────────────
            Label techInfo = new Label
            {
                Text = $"👤  {techName}     📧  {techEmail}     📞  {techPhone}",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = TextMid,
                Location = new Point(leftX, 90),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            card.Controls.Add(techInfo);

            

            // ── Contact button ────────────────────────────────────────────────
            Button contactBtn = new Button
            {
                Text = "📞  Contact Technician",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = AccentGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(leftX, 146),
                Size = new Size(180, 34),
                Cursor = Cursors.Hand,
                Tag = techPhone
            };
            contactBtn.FlatAppearance.BorderSize = 0;
            contactBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 140, 78);
            contactBtn.Click += ContactBtn_Click;
            card.Controls.Add(contactBtn);

            // ── Timestamp (bottom right) ──────────────────────────────────────
            Label timeLabel = new Label
            {
                Text = $"🕐  {createdAt}",
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = TextLight,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            // Position after card is laid out
            card.Controls.Add(timeLabel);
            timeLabel.Location = new Point(card.Width - timeLabel.PreferredWidth - 20, 158);

            return card;
        }

        // ── Rounded rectangle helpers ─────────────────────────────────────────
        private void DrawRoundedRect(Graphics g, Pen pen, Rectangle rect, int radius)
        {
            using (var path = GetRoundedPath(rect, radius))
                g.DrawPath(pen, path);
        }

        private void FillRoundedRect(Graphics g, Brush brush, Rectangle rect, int radius)
        {
            using (var path = GetRoundedPath(rect, radius))
                g.FillPath(brush, path);
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ── Event handlers ────────────────────────────────────────────────────
        private void ContactBtn_Click(object sender, EventArgs e)
        {
            string phone = ((Button)sender).Tag?.ToString() ?? "N/A";
            MessageBox.Show(
                $"📞  Technician's contact number:\n\n{phone}\n\nGive them a call to coordinate details!",
                "Contact Technician", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Client_Profile frm = new Client_Profile();
            frm.clientId = clientId;
            frm.Show();
            this.Close();
        }

        private void flowPanel_Paint(object sender, PaintEventArgs e) { }
    }
}