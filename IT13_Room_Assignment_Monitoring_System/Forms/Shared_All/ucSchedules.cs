using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucSchedules : UserControl
    {
        private readonly SchedulingContext _schedules = new SchedulingContext();
        private readonly FacultyLoadingContext _faculty = new FacultyLoadingContext();
        private readonly SubjectOfferingContext _offerings = new SubjectOfferingContext();
        private readonly Timer _refreshTimer = new Timer();
        private readonly HashSet<string> _selectedDays = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private List<SchedulingContext.ScheduleViewRow> _rows = new List<SchedulingContext.ScheduleViewRow>();
        private int _semID;

        public ucSchedules()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            ConfigureToolbar();
            LoadActiveSemester();

            VisibleChanged += (s, e) => { if (Visible) LoadActiveSemester(); };

            _refreshTimer.Interval = 30000;
            _refreshTimer.Tick += (s, e) => LoadActiveSemester();
            _refreshTimer.Start();
            Disposed += (s, e) => _refreshTimer.Dispose();
        }

        private void SwitchToCurrentSemester()
        {
            var current = _schedules.GetCurrentActiveSemester();
            if (current == null) return;

            SessionManager.ViewAcademicSemester(current.SemID, current.DisplayName, true);
            LoadActiveSemester();
        }

        private void ConfigureToolbar()
        {
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            txtTime.TextChanged += (s, e) => ApplyFilters();
            ConfigureMeridiemFilter();
            cmbMeridiem.SelectedIndexChanged += (s, e) => ApplyFilters();
            ConfigureDayButtons();
            btnClearFilters.Click += (s, e) => ResetFiltersAndReload();
            btnSwitchCurrent.Click += (s, e) => SwitchToCurrentSemester();

            cmbSubjectCodeFilter.Items.Clear();
            cmbSubjectCodeFilter.Items.Add("All Subject Codes");
            cmbSubjectCodeFilter.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmbSubjectCodeFilter.SelectedIndex = 0;

            dgvSchedules.SelectionChanged += (s, e) => UpdateActionButtons();
        }

        private void ConfigureMeridiemFilter()
        {
            string current = cmbMeridiem.SelectedItem?.ToString();
            cmbMeridiem.Items.Clear();
            cmbMeridiem.Items.Add("All");
            cmbMeridiem.Items.Add("AM");
            cmbMeridiem.Items.Add("PM");
            cmbMeridiem.SelectedIndex = current == "AM" ? 1 : current == "PM" ? 2 : 0;
        }

        private void ConfigureDayButtons()
        {
            ConfigureDayButton(btnMonday, "Monday");
            ConfigureDayButton(btnTuesday, "Tuesday");
            ConfigureDayButton(btnWednesday, "Wednesday");
            ConfigureDayButton(btnThursday, "Thursday");
            ConfigureDayButton(btnFriday, "Friday");
            ConfigureDayButton(btnSaturday, "Saturday");
        }

        private void ConfigureDayButton(Button button, string day)
        {
            button.Tag = day;
            button.Click += DayButton_Click;
            UpdateDayButtonStyle(button);
        }

        private void DayButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button button) || !(button.Tag is string day) || string.IsNullOrEmpty(day)) return;
            if (!_selectedDays.Add(day)) _selectedDays.Remove(day);
            UpdateDayButtonStyles();
            ApplyFilters();
        }

        private void UpdateDayButtonStyles()
        {
            UpdateDayButtonStyle(btnMonday);
            UpdateDayButtonStyle(btnTuesday);
            UpdateDayButtonStyle(btnWednesday);
            UpdateDayButtonStyle(btnThursday);
            UpdateDayButtonStyle(btnFriday);
            UpdateDayButtonStyle(btnSaturday);
        }

        private void UpdateDayButtonStyle(Button button)
        {
            bool selected = _selectedDays.Contains(button.Tag as string);
            button.BackColor = selected ? Color.FromArgb(27, 94, 58) : Color.FromArgb(37, 179, 121);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void LoadActiveSemester()
        {
            if (SessionManager.IsViewingHistoricalSemester && SessionManager.SelectedSemID > 0)
            {
                _semID = SessionManager.SelectedSemID;
                string label = string.IsNullOrWhiteSpace(SessionManager.SelectedSemesterLabel)
                    ? "Archived Semester"
                    : SessionManager.SelectedSemesterLabel;

                lblScheduleSemester.Text = label;
                lblScheduleSemester.ForeColor = Color.FromArgb(180, 83, 9);
                lblArchiveBanner.Text = $"Viewing Old Semester ({label}) — Displaying historical class schedules.";
                pnlArchiveBannerHost.Visible = true;
                LoadScheduleRows();
                return;
            }

            pnlArchiveBannerHost.Visible = false;
            lblScheduleSemester.ForeColor = Color.FromArgb(20, 38, 30);

            var semesters = _offerings.GetAvailableSemesters();
            if (semesters.Count == 0)
            {
                _semID = 0;
                lblScheduleSemester.Text = "No active semester";
                btnNewSched.Text = "+ Create Semester";
                btnNewSched.Enabled = true;
                dgvSchedules.Rows.Clear();
                UpdateActionButtons();
                return;
            }

            _semID = semesters[0].SemID;
            lblScheduleSemester.Text = semesters[0].DisplayName;
            btnNewSched.Text = "+ Create Schedule";
            btnNewSched.Enabled = true;
            LoadScheduleRows();
        }

        private void LoadScheduleRows()
        {
            if (_semID <= 0) return;
            _rows = _schedules.GetScheduleRows(_semID);
            string selectedCode = cmbSubjectCodeFilter.SelectedItem as string;
            cmbSubjectCodeFilter.Items.Clear();
            cmbSubjectCodeFilter.Items.Add("All Subject Codes");
            foreach (string code in _rows.Select(x => x.SubjectCode).Distinct().OrderBy(x => x))
                cmbSubjectCodeFilter.Items.Add(code);
            cmbSubjectCodeFilter.SelectedItem = cmbSubjectCodeFilter.Items.Contains(selectedCode) ? selectedCode : "All Subject Codes";
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_semID <= 0 || cmbSubjectCodeFilter.SelectedItem == null) return;
            string subjectCode = cmbSubjectCodeFilter.SelectedItem.ToString();
            string search = txtSearch.Text.Trim();
            string timeSearch = txtTime.Text.Trim();
            string meridiem = cmbMeridiem.SelectedItem?.ToString() ?? "All";
            int? selectedMeetingID = dgvSchedules.SelectedRows.Count > 0
                ? (dgvSchedules.SelectedRows[0].Tag as SchedulingContext.ScheduleViewRow)?.MeetingID
                : (int?)null;

            dgvSchedules.Rows.Clear();
            foreach (var row in _rows)
            {
                if (_selectedDays.Count > 0 && !MatchesDays(row.Day)) continue;
                if (subjectCode != "All Subject Codes" && !string.Equals(subjectCode, row.SubjectCode, StringComparison.OrdinalIgnoreCase)) continue;
                if (timeSearch.Length > 0 && row.Time.IndexOf(timeSearch, StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (meridiem != "All" && row.Time.IndexOf(meridiem, StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (!MatchesSearch(row, search)) continue;

                string statusText = SessionManager.IsViewingHistoricalSemester
                    ? row.Component + " - Archived"
                    : row.Component + " - Clear";

                int index = dgvSchedules.Rows.Add(row.Day, row.Time, row.Subject, row.SubjectCode, row.Faculty, row.Room, statusText);
                dgvSchedules.Rows[index].Tag = row;
            }
            RestoreSelectedRow(selectedMeetingID);
            UpdateActionButtons();
        }

        private static bool MatchesSearch(SchedulingContext.ScheduleViewRow row, string search)
        {
            if (string.IsNullOrEmpty(search)) return true;
            string searchable = $"{row.Subject} {row.SubjectCode} {row.Faculty} {row.Room} {row.Day}";
            return searchable.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool MatchesDays(string scheduleDays) =>
            _selectedDays.Any(selectedDay => MatchesDay(scheduleDays, selectedDay));

        private static bool MatchesDay(string scheduleDays, string selectedDay)
        {
            if (string.IsNullOrWhiteSpace(scheduleDays) || string.IsNullOrWhiteSpace(selectedDay)) return false;
            string value = scheduleDays.Trim();
            if (value.IndexOf(selectedDay, StringComparison.OrdinalIgnoreCase) >= 0) return true;

            string compact = new string(value.Where(char.IsLetter).Select(char.ToUpperInvariant).ToArray());
            string[] tokens = value.ToUpperInvariant().Split(new[] { ' ', '/', ',', ';', '-', '|' }, StringSplitOptions.RemoveEmptyEntries);
            string dayCode = selectedDay.Substring(0, 1).ToUpperInvariant();

            switch (selectedDay.ToUpperInvariant())
            {
                case "MONDAY": return compact.Contains("M") || tokens.Contains("M");
                case "WEDNESDAY": return compact.Contains("W") || tokens.Contains("W");
                case "FRIDAY": return compact.Contains("F") || tokens.Contains("F");
                case "SATURDAY": return compact == "SAT" || compact == "S" || tokens.Contains("SAT");
                case "TUESDAY": return compact == "T" || compact.Contains("TTH") || tokens.Contains("T");
                case "THURSDAY": return compact == "TH" || compact.Contains("TTH") || tokens.Contains("TH");
                default: return compact.Contains(dayCode) || tokens.Contains(dayCode);
            }
        }

        private void RestoreSelectedRow(int? meetingID)
        {
            if (!meetingID.HasValue) return;
            foreach (DataGridViewRow gridRow in dgvSchedules.Rows)
            {
                if (gridRow.Tag is SchedulingContext.ScheduleViewRow row && row.MeetingID == meetingID.Value)
                {
                    gridRow.Selected = true;
                    dgvSchedules.CurrentCell = gridRow.Cells[0];
                    break;
                }
            }
        }

        private void btnNewSched_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsViewingHistoricalSemester)
            {
                MessageBox.Show("You are viewing an archived semester. Switch back to the current semester to create schedules.",
                    "Archived Semester", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_semID <= 0)
            {
                using (var semesterDialog = new SampleEntryDialog("Create Academic Semester", new[]
                {
                    ("School Year", "", (string[])null),
                    ("Semester", "1st Semester", new[] { "1st Semester", "2nd Semester", "Summer" })
                }))
                {
                    if (semesterDialog.ShowDialog(this) != DialogResult.OK) return;
                    if (_offerings.AddAcademicSemester(semesterDialog.Values["School Year"], semesterDialog.Values["Semester"]))
                    {
                        LoadActiveSemester();
                        ResetFiltersAndReload();
                    }
                }
                return;
            }

            var faculty = _faculty.GetFacultyMembers();
            var offerings = _faculty.GetAvailableOfferings(_semID);
            var rooms = _faculty.GetAvailableRooms();
            var slots = _faculty.GetOfferingMeetings();
            if (faculty.Count == 0 || offerings.Count == 0 || rooms.Count == 0 || slots.Count == 0)
            {
                MessageBox.Show("Configure faculty, subject offerings, available rooms, and time slots first.",
                    "Missing Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] facultyOptions = faculty.ConvertAll(x => x.DisplayName).ToArray();
            string[] offeringOptions = offerings.ConvertAll(x => x.DisplayName).ToArray();
            string[] roomOptions = rooms.ConvertAll(x => x.DisplayName).ToArray();
            string[] slotOptions = slots.ConvertAll(x => x.DisplayName).ToArray();

            using (var dlg = new SampleEntryDialog("Create Schedule for a Subject Offering", new[]
            {
                ("Faculty", facultyOptions[0], facultyOptions),
                ("Subject", offeringOptions[0], offeringOptions),
                ("Room", roomOptions[0], roomOptions),
                ("Day / Time", slotOptions[0], slotOptions),
                ("Component", "Lecture", new[] { "Lecture", "Laboratory" })
            }))
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var f = faculty.Find(x => x.DisplayName == dlg.Values["Faculty"]);
                var o = offerings.Find(x => x.DisplayName == dlg.Values["Subject"]);
                var room = rooms.Find(x => x.DisplayName == dlg.Values["Room"]);
                var slot = slots.Find(x => x.DisplayName == dlg.Values["Day / Time"]);
                if (f == null || o == null || room == null || slot == null)
                {
                    MessageBox.Show("Select valid schedule details.", "Invalid Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_faculty.AssignFaculty(f.UserProfileID, o.OfferID, room.RoomID, slot.MeetingID, dlg.Values["Component"]))
                {
                    ResetFiltersAndReload();
                    MessageBox.Show("Schedule created successfully.", "Schedule Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ResetFiltersAndReload()
        {
            if (cmbSubjectCodeFilter.Items.Count > 0) cmbSubjectCodeFilter.SelectedIndex = 0;
            txtSearch.Clear();
            txtTime.Clear();
            cmbMeridiem.SelectedIndex = 0;
            _selectedDays.Clear();
            UpdateDayButtonStyles();
            LoadScheduleRows();
        }

        private void UpdateActionButtons()
        {
            bool selected = dgvSchedules.SelectedRows.Count > 0 && _semID > 0 && !SessionManager.IsViewingHistoricalSemester;
            SetActionButtonState(btnAddSlots, selected);
            SetActionButtonState(btnEditSchedule, selected);
            SetActionButtonState(btnDeleteSchedule, selected);
        }

        private void SetActionButtonState(Button button, bool enabled)
        {
            button.Enabled = enabled;
            button.BackColor = enabled ? btnNewSched.BackColor : Color.FromArgb(229, 233, 231);
            button.ForeColor = enabled ? btnNewSched.ForeColor : Theme.TextSecondary;
            button.Cursor = enabled ? Cursors.Hand : Cursors.Default;
        }

        private void frmSchedules_Load(object sender, EventArgs e)
        {
            ConfigureMeridiemFilter();
        }
    }
}