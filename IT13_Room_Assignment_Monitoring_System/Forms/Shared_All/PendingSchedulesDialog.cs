using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    /// <summary>
    /// Lists assignment invitations sent to the logged-in faculty member and lets them accept or reject each one.
    /// </summary>
    public sealed class PendingSchedulesDialog : Form
    {
        private readonly FacultyLoadingContext _context = new FacultyLoadingContext();
        private readonly int _userProfileID;
        private readonly int _semID;

        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _lblEmpty = new Label();
        private readonly Button _btnAccept = new Button();
        private readonly Button _btnReject = new Button();
        private readonly Button _btnClose = new Button();

        /// <summary>True when at least one schedule was accepted or rejected.</summary>
        public bool Changed { get; private set; }

        public PendingSchedulesDialog(int userProfileID, int semID)
        {
            _userProfileID = userProfileID;
            _semID = semID;

            Text = "Pending Schedules";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(920, 470);
            BackColor = Theme.Background;
            Font = new Font("Segoe UI", 9.5F);

            var title = new Label
            {
                Text = "Pending Schedules",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 14)
            };
            var subtitle = new Label
            {
                Text = "Assignment requests from the admin. Accept to add a schedule to your load, or reject to return it for reassignment.",
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(22, 46)
            };

            ConfigureGrid();

            _lblEmpty.Text = "No pending schedules.";
            _lblEmpty.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _lblEmpty.ForeColor = Theme.TextSecondary;
            _lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            _lblEmpty.BackColor = Theme.Surface;
            _lblEmpty.Bounds = _grid.Bounds;
            _lblEmpty.Visible = false;

            StyleButton(_btnAccept, "Accept", Theme.Primary, Color.White, new Point(20, 416), 130);
            StyleButton(_btnReject, "Reject", Color.FromArgb(185, 28, 28), Color.White, new Point(160, 416), 130);
            StyleButton(_btnClose, "Close", Color.FromArgb(229, 233, 231), Theme.TextPrimary, new Point(770, 416), 130);

            _btnAccept.Click += (s, e) => Respond(true);
            _btnReject.Click += (s, e) => Respond(false);
            _btnClose.Click += (s, e) => Close();
            CancelButton = _btnClose;

            Controls.AddRange(new Control[] { title, subtitle, _grid, _lblEmpty, _btnAccept, _btnReject, _btnClose });
            _lblEmpty.BringToFront();
            FormClosed += (s, e) => SessionManager.AcademicSemesterChanged -= AcademicSemesterChanged;
            SessionManager.AcademicSemesterChanged += AcademicSemesterChanged;

            LoadRows();
        }

        private void AcademicSemesterChanged(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(UpdateButtons));
        }

        private void ConfigureGrid()
        {
            _grid.Bounds = new Rectangle(20, 78, 880, 324);
            _grid.BackgroundColor = Theme.Surface;
            _grid.BorderStyle = BorderStyle.FixedSingle;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.RowHeadersVisible = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = 38;
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.PrimaryDark;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _grid.DefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
            _grid.DefaultCellStyle.SelectionBackColor = Theme.AccentSoft;
            _grid.DefaultCellStyle.SelectionForeColor = Theme.TextPrimary;
            _grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.RowAlt;
            _grid.GridColor = Theme.Border;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCode", HeaderText = "Subject Code", Width = 110 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTitle", HeaderText = "Subject", Width = 230 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUnits", HeaderText = "Units", Width = 80 });
            var schedule = new DataGridViewTextBoxColumn { Name = "colSchedule", HeaderText = "Schedule", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
            schedule.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _grid.Columns.Add(schedule);

            _grid.SelectionChanged += (s, e) => UpdateButtons();
        }

        private static void StyleButton(Button button, string text, Color back, Color fore, Point location, int width)
        {
            button.Text = text;
            button.BackColor = back;
            button.ForeColor = fore;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Location = location;
            button.Size = new Size(width, 40);
        }

        private void LoadRows()
        {
            List<FacultyLoadingContext.PendingLoad> loads = _context.GetPendingLoadsForFaculty(_userProfileID, _semID);

            _grid.Rows.Clear();
            foreach (var load in loads)
            {
                string units = load.Units + (load.IsOverload ? " (overload)" : "");
                string meetings = (load.Meetings ?? "").Replace(" || ", Environment.NewLine);
                int index = _grid.Rows.Add(load.SubjectCode, load.SubjectTitle, units, meetings);
                _grid.Rows[index].Tag = load;
            }

            _grid.ClearSelection();
            if (_grid.Rows.Count > 0) _grid.Rows[0].Selected = true;

            _lblEmpty.Visible = _grid.Rows.Count == 0;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool canRespond = _grid.SelectedRows.Count > 0 && !SessionManager.IsViewingHistoricalSemester;
            SetEnabled(_btnAccept, canRespond, Theme.Primary, Color.White);
            SetEnabled(_btnReject, canRespond, Color.FromArgb(185, 28, 28), Color.White);
        }

        private static void SetEnabled(Button button, bool enabled, Color back, Color fore)
        {
            button.Enabled = enabled;
            button.BackColor = enabled ? back : Color.FromArgb(229, 233, 231);
            button.ForeColor = enabled ? fore : Theme.TextSecondary;
            button.Cursor = enabled ? Cursors.Hand : Cursors.Default;
        }

        private void Respond(bool accept)
        {
            if (SessionManager.IsViewingHistoricalSemester) return;
            if (_grid.SelectedRows.Count == 0) return;
            var load = _grid.SelectedRows[0].Tag as FacultyLoadingContext.PendingLoad;
            if (load == null) return;

            string name = load.SubjectCode + " - " + load.SubjectTitle;
            string question = accept
                ? "Accept the schedule for " + name + "?"
                : "Reject the schedule for " + name + "?\n\nIt will be returned to the admin so it can be assigned again.";

            if (MessageBox.Show(this, question, accept ? "Accept Schedule" : "Reject Schedule",
                    MessageBoxButtons.YesNo, accept ? MessageBoxIcon.Question : MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (_context.RespondToPendingLoad(load.LoadID, _userProfileID, accept))
            {
                Changed = true;
                MessageBox.Show(this, accept ? "The schedule was accepted and added to your load." : "The schedule was rejected and returned for reassignment.",
                    accept ? "Schedule Accepted" : "Schedule Rejected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, "Your response could not be saved. Refresh the list and try again.",
                    "Response Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Reload either way so the list reflects the database (e.g. if it was already handled elsewhere).
            LoadRows();
        }
    }
}
