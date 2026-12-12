using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucSemester_year : UserControl
    {
        private int _termId;
        private bool _isCurrent;
        private int _cornerRadius = 18;

        private Label lblStatus;
        private Label lblYear;
        private Label lblSemester;
        private Label lblTerm;
        private Label lblCurrent;
        private Button btnView;

        // Fires when the user clicks "View" on this card
        public event EventHandler<int> ViewClicked;

        public ucSemester_year()
        {
            InitializeComponent();
            BuildCardUI();
        }

        private void BuildCardUI()
        {
            this.Size = new Size(260, 195);
            this.Margin = new Padding(10);
            this.DoubleBuffered = true;
            this.ForeColor = Color.White;

            // Top-right: Status
            lblStatus = new Label
            {
                Text = "Status",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(195, 14),
                BackColor = Color.Transparent
            };

            // Center-top: Year
            lblYear = new Label
            {
                Text = "2026-2027",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(236, 28),
                Location = new Point(12, 34),
                BackColor = Color.Transparent
            };

            // Center-middle: Semester
            lblSemester = new Label
            {
                Text = "1st Semester",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(236, 24),
                Location = new Point(12, 72),
                BackColor = Color.Transparent
            };

            // Center-bottom: Term
            lblTerm = new Label
            {
                Text = "Term 1",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(236, 24),
                Location = new Point(12, 108),
                BackColor = Color.Transparent
            };

            // Bottom-left: "Current" indicator (shown only for active term)
            lblCurrent = new Label
            {
                Text = "Current",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(92, 156),
                BackColor = Color.Transparent,
                Visible = false
            };

            // Bottom-right: "View" button
            btnView = new Button
            {
                Text = "View",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(46, 133, 94),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(68, 28),
                Location = new Point(174, 150),
                Cursor = Cursors.Hand
            };
            btnView.FlatAppearance.BorderSize = 0;
            btnView.Click += (s, e) => ViewClicked?.Invoke(this, _termId);

            this.Controls.AddRange(new Control[]
            {
                lblStatus, lblYear, lblSemester, lblTerm, lblCurrent, btnView
            });

            ApplyCardTheme(false);
        }

        public void SetData(int termId, string year, string semester, string term, string status, bool isCurrent)
        {
            _termId = termId;
            _isCurrent = isCurrent;

            lblYear.Text = year;
            lblSemester.Text = semester;
            lblTerm.Text = term;
            lblStatus.Text = status;
            lblCurrent.Visible = isCurrent;

            ApplyCardTheme(isCurrent);
        }

        private void ApplyCardTheme(bool isCurrent)
        {
            // Darker slate-green for Current term; vibrant mint-green for archived terms
            this.BackColor = isCurrent
                ? Color.FromArgb(72, 117, 98)
                : Color.FromArgb(92, 184, 138);

            btnView.BackColor = isCurrent
                ? Color.FromArgb(46, 133, 94)
                : Color.FromArgb(46, 139, 97);

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = GetRoundedPath(new Rectangle(0, 0, Width - 1, Height - 1), _cornerRadius))
            {
                this.Region = new Region(path);
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}