
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;

namespace IT13_Room_Assignment_Monitoring_System.Forms.Shared_AdminRegistrar
{
    public class ucScheduleRejections : UserControl
    {
        private readonly FacultyLoadingContext _context =
            new FacultyLoadingContext();

        private Panel cardMain;
        private Panel pnlToolbar;
        private Label lblType;
        private Button btnRefresh;
        private DataGridView dgvRejections;

        public ucScheduleRejections()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            LoadRejections();

            VisibleChanged += (s, e) =>
            {
                if (Visible)
                    LoadRejections();
            };
        }

        private void InitializeComponent()
        {
            cardMain = new Panel();
            pnlToolbar = new Panel();
            lblType = new Label();
            btnRefresh = new Button();
            dgvRejections = new DataGridView();

            SuspendLayout();

            // Main card: same design as Reports.
            cardMain.BackColor = Color.White;
            cardMain.BorderStyle = BorderStyle.FixedSingle;
            cardMain.Dock = DockStyle.Fill;
            cardMain.Padding = new Padding(18);

            // Toolbar.
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 52;

            lblType.AutoSize = true;
            lblType.Font = new Font(
                "Segoe UI", 9.5F, FontStyle.Bold);
            lblType.ForeColor = Color.FromArgb(20, 38, 30);
            lblType.Location = new Point(0, 11);
            lblType.Text = "Rejected Schedule Records:";

            btnRefresh.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(22, 101, 69);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Font = new Font(
                "Segoe UI", 9.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Size = new Size(115, 34);
            btnRefresh.Location = new Point(0, 5);
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;

            pnlToolbar.Controls.Add(lblType);
            pnlToolbar.Controls.Add(btnRefresh);

            // Rejection table.
            dgvRejections.AllowUserToAddRows = false;
            dgvRejections.AllowUserToDeleteRows = false;
            dgvRejections.AllowUserToResizeRows = false;
            dgvRejections.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvRejections.BackgroundColor = Color.White;
            dgvRejections.BorderStyle = BorderStyle.None;
            dgvRejections.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRejections.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;
            dgvRejections.ColumnHeadersHeight = 40;
            dgvRejections.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRejections.Dock = DockStyle.Fill;
            dgvRejections.EnableHeadersVisualStyles = false;
            dgvRejections.GridColor = Color.FromArgb(222, 231, 226);
            dgvRejections.MultiSelect = false;
            dgvRejections.ReadOnly = true;
            dgvRejections.RowHeadersVisible = false;
            dgvRejections.RowTemplate.Height = 42;
            dgvRejections.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvRejections.AutoGenerateColumns = false;

            dgvRejections.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(249, 252, 250);

            dgvRejections.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvRejections.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(16, 61, 44);
            dgvRejections.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvRejections.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dgvRejections.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 8, 10, 8);

            dgvRejections.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvRejections.DefaultCellStyle.BackColor =
                Color.White;
            dgvRejections.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);
            dgvRejections.DefaultCellStyle.ForeColor =
                Color.FromArgb(20, 38, 30);
            dgvRejections.DefaultCellStyle.Padding =
                new Padding(10, 6, 10, 6);
            dgvRejections.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(209, 250, 229);
            dgvRejections.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(16, 61, 44);
            dgvRejections.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvRejections.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            // Columns.
            dgvRejections.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FacultyName",
                HeaderText = "Faculty Name",
                DataPropertyName = "FacultyName",
                FillWeight = 20,
                MinimumWidth = 130,
                ReadOnly = true
            });

            dgvRejections.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SubjectCode",
                HeaderText = "Subject Code",
                DataPropertyName = "SubjectCode",
                FillWeight = 14,
                MinimumWidth = 100,
                ReadOnly = true
            });

            dgvRejections.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SubjectTitle",
                HeaderText = "Subject Title",
                DataPropertyName = "SubjectTitle",
                FillWeight = 20,
                MinimumWidth = 130,
                ReadOnly = true
            });

            dgvRejections.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Reason",
                HeaderText = "Rejection Reason",
                DataPropertyName = "Reason",
                FillWeight = 31,
                MinimumWidth = 180,
                ReadOnly = true
            });

            dgvRejections.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RejectedAt",
                HeaderText = "Date Rejected",
                DataPropertyName = "RejectedAt",
                FillWeight = 15,
                MinimumWidth = 145,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "MMM dd, yyyy hh:mm tt"
                }
            });

            // Add controls.
            cardMain.Controls.Add(dgvRejections);
            cardMain.Controls.Add(pnlToolbar);

            Controls.Add(cardMain);

            BackColor = Color.FromArgb(244, 247, 245);
            Padding = new Padding(24);
            Dock = DockStyle.Fill;
            Name = "ucScheduleRejections";

            ResumeLayout(false);

            Resize += (s, e) =>
            {
                PositionRefreshButton();
            };

            PositionRefreshButton();
        }

        private void PositionRefreshButton()
        {
            if (pnlToolbar == null || btnRefresh == null)
                return;

            btnRefresh.Location = new Point(
                pnlToolbar.ClientSize.Width - btnRefresh.Width,
                5);
        }

        private void LoadRejections()
        {
            try
            {
                var records = _context.GetScheduleRejections();

                dgvRejections.DataSource = null;
                dgvRejections.DataSource = records;

                dgvRejections.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load schedule rejection records.\n\n" +
                    ex.Message,
                    "Schedule Rejections",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRejections();
        }
    }
}
