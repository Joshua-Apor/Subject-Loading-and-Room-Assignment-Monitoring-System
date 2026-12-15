using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static IT13_Room_Assignment_Monitoring_System.DBConnection.Context.AcademicContext;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucSemHistory : UserControl
    {
        private const int Columns = 3;
        private const int CardGap = 20;
        private const int CardHeight = 224;

        private readonly AcademicContext _academicContext = new AcademicContext();
        private readonly List<SemesterHistoryItem> _allSemesters = new List<SemesterHistoryItem>();

        public ucSemHistory()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            cmbStatusFilter.SelectedIndex = 0;
            btnAddAcadSem.Visible = SessionManager.IsAdmin();

            VisibleChanged += (s, e) => { if (Visible) LoadSemestersFromDatabase(); };
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbSems.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmbStatusFilter.SelectedIndexChanged += (s, e) => ApplyFilters();
            btnAddAcadSem.Click += btnAddAcadSem_Click;
            btnReturnCurrent.Click += (s, e) => ReturnToCurrentSemester();
            flowCards.SizeChanged += (s, e) => ResizeCards();

            LoadSemestersFromDatabase();
        }

        private int CalculateCardWidth()
        {
            int available = flowCards.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;
            return Math.Max(220, (available - (CardGap * (Columns - 1))) / Columns);
        }

        private void ResizeCards()
        {
            int w = CalculateCardWidth();
            foreach (Panel card in flowCards.Controls.OfType<Panel>())
                card.Width = w;
        }

        public void LoadSemestersFromDatabase()
        {
            _allSemesters.Clear();
            _allSemesters.AddRange(_academicContext.GetSemesterHistory());
            _allSemesters.Sort(CompareSemesterDates);

            string prev = cmbSems.SelectedItem?.ToString();
            cmbSems.Items.Clear();
            cmbSems.Items.Add("All Semesters");
            cmbSems.Items.AddRange(_allSemesters.Select(t => t.Semester).Distinct().ToArray());
            cmbSems.SelectedItem = prev != null && cmbSems.Items.Contains(prev) ? prev : "All Semesters";

            UpdateViewingBanner();
            ApplyFilters();
        }

        private void UpdateViewingBanner()
        {
            btnAddAcadSem.Enabled = !SessionManager.IsViewingHistoricalSemester;
            var currentActive = _allSemesters.FirstOrDefault(s => s.IsAvailable);
            int viewedSemId = SessionManager.SelectedSemID > 0 ? SessionManager.SelectedSemID : (currentActive?.SemID ?? 0);
            var viewedItem = _allSemesters.FirstOrDefault(s => s.SemID == viewedSemId) ?? currentActive;

            if (SessionManager.IsViewingHistoricalSemester && viewedItem != null)
            {
                pnlViewingBanner.BackColor = Color.FromArgb(255, 251, 235);
                lblBannerTitle.Text = $"Viewing Old Semester: AY {viewedItem.SchoolYear} • {viewedItem.Semester}";
                lblBannerTitle.ForeColor = Color.FromArgb(146, 64, 14);
                lblBannerSub.Text = "Class Schedules, Subject Offerings, and Faculty Loading are currently showing archived data.";
                lblBannerSub.ForeColor = Color.FromArgb(180, 83, 9);
                btnReturnCurrent.Visible = currentActive != null;
            }
            else if (viewedItem != null)
            {
                pnlViewingBanner.BackColor = Color.FromArgb(236, 253, 245);
                lblBannerTitle.Text = $"Active Current Semester: AY {viewedItem.SchoolYear} • {viewedItem.Semester}";
                lblBannerTitle.ForeColor = Color.FromArgb(16, 61, 44);
                lblBannerSub.Text = "All schedules, offerings, and faculty loads reflect the live current academic term.";
                lblBannerSub.ForeColor = Color.FromArgb(22, 101, 69);
                btnReturnCurrent.Visible = false;
            }
            else
            {
                pnlViewingBanner.BackColor = Color.FromArgb(241, 245, 249);
                lblBannerTitle.Text = "No Active Academic Semester Configured";
                lblBannerTitle.ForeColor = Color.FromArgb(51, 65, 85);
                lblBannerSub.Text = "Add or activate an academic semester to begin scheduling classes.";
                lblBannerSub.ForeColor = Color.FromArgb(100, 116, 139);
                btnReturnCurrent.Visible = false;
            }
        }

        private void ReturnToCurrentSemester()
        {
            var currentActive = _allSemesters.FirstOrDefault(s => s.IsAvailable);
            if (currentActive != null) ViewSemester(currentActive);
        }

        private static int CompareSemesterDates(SemesterHistoryItem left, SemesterHistoryItem right)
        {
            GetSemesterDate(left, out int leftYear, out int leftOrder);
            GetSemesterDate(right, out int rightYear, out int rightOrder);
            int result = leftYear.CompareTo(rightYear);
            if (result == 0) result = leftOrder.CompareTo(rightOrder);
            if (result == 0) result = left.SemID.CompareTo(right.SemID);
            return -result;
        }

        private static void GetSemesterDate(SemesterHistoryItem item, out int year, out int order)
        {
            string sem = (item.Semester ?? string.Empty).Trim().ToLowerInvariant();
            int firstYear = ExtractYear(item.SchoolYear, false);
            int secondYear = ExtractYear(item.SchoolYear, true);

            if (sem.Contains("2nd") || sem.Contains("second")) { year = secondYear > 0 ? secondYear : firstYear; order = 0; }
            else if (sem.Contains("summer")) { year = firstYear; order = 1; }
            else { year = firstYear; order = 2; }

            if (year <= 0) year = item.SemID;
        }

        private static int ExtractYear(string value, bool last)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;
            var matches = Regex.Matches(value, @"\d{4}");
            if (matches.Count == 0) return 0;
            return int.TryParse(matches[last ? matches.Count - 1 : 0].Value, out int year) ? year : 0;
        }

        private void ApplyFilters()
        {
            string q = txtSearch.Text.Trim().ToLowerInvariant();
            string sem = cmbSems.SelectedItem?.ToString() ?? "All Semesters";
            string status = cmbStatusFilter.SelectedItem?.ToString() ?? "All Statuses";

            var filtered = _allSemesters.Where(t =>
                (string.IsNullOrEmpty(q) || t.SchoolYear.ToLowerInvariant().Contains(q) || t.Semester.ToLowerInvariant().Contains(q)) &&
                (sem == "All Semesters" || t.Semester == sem) &&
                (status == "All Statuses" || (status == "Active (Current)" && t.IsAvailable) || (status == "Archived" && !t.IsAvailable))).ToList();

            flowCards.SuspendLayout();
            foreach (Control c in flowCards.Controls) c.Dispose();
            flowCards.Controls.Clear();

            lblEmptyState.Visible = filtered.Count == 0;
            if (lblEmptyState.Visible) lblEmptyState.BringToFront();

            int w = CalculateCardWidth();
            int activeViewedId = SessionManager.SelectedSemID > 0
                ? SessionManager.SelectedSemID
                : (_allSemesters.FirstOrDefault(s => s.IsAvailable)?.SemID ?? 0);

            for (int i = 0; i < filtered.Count; i++)
            {
                bool isEndOfRow = (i + 1) % Columns == 0;
                Panel card = BuildSemesterCard(filtered[i], w, isEndOfRow ? 0 : CardGap, filtered[i].SemID == activeViewedId);
                flowCards.Controls.Add(card);
                if (isEndOfRow) flowCards.SetFlowBreak(card, true);
            }

            flowCards.ResumeLayout();
        }

        private Panel BuildSemesterCard(SemesterHistoryItem semester, int width, int rightMargin, bool isCurrentlySelected)
        {
            bool isViewedArchive = isCurrentlySelected && !semester.IsAvailable;
            Color accentColor = semester.IsAvailable ? Color.FromArgb(22, 101, 69) : (isViewedArchive ? Color.FromArgb(217, 119, 6) : Color.FromArgb(148, 163, 184));

            var card = new Panel
            {
                Size = new Size(width, CardHeight),
                Margin = new Padding(0, 0, rightMargin, CardGap),
                BackColor = isViewedArchive ? Color.FromArgb(255, 253, 245) : Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            card.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 6, BackColor = accentColor });
            card.Controls.Add(new Label
            {
                Text = "AY " + semester.SchoolYear,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(95, 118, 107),
                Location = new Point(20, 18),
                AutoSize = true
            });

            card.Controls.Add(new Label
            {
                Text = semester.IsAvailable ? "CURRENT" : (isViewedArchive ? "VIEWING OLD" : "ARCHIVED"),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                BackColor = semester.IsAvailable ? Color.FromArgb(209, 250, 229) : (isViewedArchive ? Color.FromArgb(254, 243, 199) : Color.FromArgb(241, 245, 249)),
                ForeColor = semester.IsAvailable ? Color.FromArgb(22, 101, 69) : (isViewedArchive ? Color.FromArgb(180, 83, 9) : Color.FromArgb(71, 85, 105)),
                Size = new Size(102, 24),
                Location = new Point(width - 122, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter
            });

            card.Controls.Add(new Label
            {
                Text = semester.Semester,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 38, 30),
                Location = new Point(18, 46),
                Size = new Size(width - 36, 36),
                AutoEllipsis = true
            });

            card.Controls.Add(new Label
            {
                Text = $"{semester.OfferingCount} Subject Offerings   •   {semester.ScheduleCount} Scheduled Classes",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 98, 87),
                Location = new Point(20, 92),
                Size = new Size(width - 40, 22),
                AutoEllipsis = true
            });

            card.Controls.Add(new Panel
            {
                BackColor = Color.FromArgb(230, 237, 233),
                Location = new Point(20, 124),
                Size = new Size(width - 40, 1),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            });

            var btnViewTerm = new Button
            {
                Text = "View",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = isCurrentlySelected
                    ? (semester.IsAvailable ? Color.FromArgb(16, 61, 44) : Color.FromArgb(180, 83, 9))
                    : Color.FromArgb(37, 179, 121),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(108, 36),
                Location = new Point(width - 128, 140),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnViewTerm.FlatAppearance.BorderSize = 0;
            btnViewTerm.Click += (s, e) => ViewSemester(semester);
            card.Controls.Add(btnViewTerm);

            if (SessionManager.IsAdmin() && !semester.IsAvailable)
            {
                var btnSetCurrent = new Button
                {
                    Text = "Set as Current",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(22, 101, 69),
                    BackColor = Color.FromArgb(220, 240, 225),
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(118, 36),
                    Location = new Point(20, 140),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left,
                    Cursor = Cursors.Hand
                };
                btnSetCurrent.FlatAppearance.BorderSize = 0;
                btnSetCurrent.Click += (s, e) => SetAsCurrent(semester);
                btnSetCurrent.Enabled = !SessionManager.IsViewingHistoricalSemester;
                card.Controls.Add(btnSetCurrent);
            }

            card.Controls.Add(new Label
            {
                Text = semester.IsAvailable ? "Live semester • Schedules & edits enabled" : "Historical record • Click 'View' to inspect schedules",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(120, 138, 129),
                Location = new Point(20, 188),
                Size = new Size(width - 40, 20),
                AutoEllipsis = true
            });

            return card;
        }

        private void ViewSemester(SemesterHistoryItem semester)
        {
            SessionManager.ViewAcademicSemester(semester.SemID, "AY " + semester.SchoolYear + " • " + semester.Semester, semester.IsAvailable);
            UpdateViewingBanner();
            ApplyFilters();
        }

        private void SetAsCurrent(SemesterHistoryItem semester)
        {
            if (!SessionManager.IsAdmin() || SessionManager.IsViewingHistoricalSemester) return;
            if (MessageBox.Show($"Set AY {semester.SchoolYear} ({semester.Semester}) as the Current Active Semester?",
                "Confirm Active Semester Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (_academicContext.SetCurrentSemester(semester.SemID))
            {
                semester.IsAvailable = true;
                ViewSemester(semester);
                LoadSemestersFromDatabase();
                MessageBox.Show(this, "The active academic semester was updated.", "Semester Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, "The semester could not be set as current. Refresh the list and try again.",
                    "Semester Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddAcadSem_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin() || SessionManager.IsViewingHistoricalSemester) return;

            using (var dlg = new SampleEntryDialog("Add Academic Semester", new (string, string, string[])[]
            {
                ("School Year", "", null),
                ("Semester", "1st Semester", new[] { "1st Semester", "2nd Semester", "Summer" }),
                ("Set as Current Active Semester?", "Yes", new[] { "Yes", "No" })
            }))
            {
                dlg.SetPlaceholder("School Year", "e.g. 2026-2027");
                dlg.SetValidator(v => Regex.IsMatch((v["School Year"] ?? string.Empty).Trim(), @"^\d{4}-\d{4}$")
                    ? null
                    : "Enter the school year in YYYY-YYYY format (e.g. 2026-2027).");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                bool makeActive = dlg.Values["Set as Current Active Semester?"] == "Yes";
                string schoolYear = dlg.Values["School Year"].Trim();
                string semester = dlg.Values["Semester"].Trim();

                int newSemId = _academicContext.AddAcademicSemester(schoolYear, semester, makeActive, out string validationError);
                if (!string.IsNullOrEmpty(validationError))
                {
                    MessageBox.Show(validationError, "Duplicate Academic Semester", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (newSemId > 0)
                {
                    if (makeActive)
                        SessionManager.ViewAcademicSemester(newSemId, "AY " + schoolYear + " • " + semester, true);
                    LoadSemestersFromDatabase();
                    MessageBox.Show(this, "Academic semester added successfully.", "Semester Added",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(this, "The academic semester could not be added. Please try again.",
                        "Add Semester Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
