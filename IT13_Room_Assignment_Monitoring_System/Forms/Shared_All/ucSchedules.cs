using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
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
        private readonly SubjectOfferingContext _offerings = new SubjectOfferingContext();
        private readonly Timer _refreshTimer = new Timer();
        private readonly HashSet<string> _selectedDays = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private List<SchedulingContext.ScheduleViewRow> _rows = new List<SchedulingContext.ScheduleViewRow>();
        private int _semID;
        private bool _formattingTimeFilter;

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
            PlaceholderHelper.Apply(txtSearch, "Search subject, code, faculty, room, or day");
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            txtTime.TextChanged += TimeFilter_TextChanged;
            ConfigureMeridiemFilter();
            cmbMeridiem.SelectedIndexChanged += (s, e) => ApplyFilters();
            ConfigureDayButtons();
            btnClearFilters.Click += (s, e) => ResetFiltersAndReload();
            btnSwitchCurrent.Click += (s, e) => SwitchToCurrentSemester();

            dgvSchedules.SelectionChanged += (s, e) => UpdateActionButtons();

        }

        private void TimeFilter_TextChanged(object sender, EventArgs e)
        {
            if (_formattingTimeFilter) return;

            string currentText = txtTime.Text;
            int digitsBeforeCaret = currentText.Substring(0,
                Math.Min(txtTime.SelectionStart, currentText.Length)).Count(char.IsDigit);
            string digits = new string(currentText.Where(char.IsDigit).Take(4).ToArray());
            string formatted = digits;

            if (digits.Length == 3)
                formatted = digits[0] == '0'
                    ? digits.Substring(0, 2) + ":" + digits.Substring(2)
                    : digits.Substring(0, 1) + ":" + digits.Substring(1);
            else if (digits.Length == 4)
                formatted = digits.Substring(0, 2) + ":" + digits.Substring(2);

            if (!string.Equals(currentText, formatted, StringComparison.Ordinal))
            {
                _formattingTimeFilter = true;
                txtTime.Text = formatted;

                int colonIndex = formatted.IndexOf(':');
                int caretPosition = digitsBeforeCaret + (colonIndex >= 0 && digitsBeforeCaret >= colonIndex ? 1 : 0);
                txtTime.SelectionStart = Math.Min(caretPosition, txtTime.TextLength);
                _formattingTimeFilter = false;
            }

            ApplyFilters();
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

                lblArchiveBanner.Text = $"Viewing Old Semester ({label}) - Displaying historical class schedules.";
                pnlArchiveBannerHost.Visible = true;
                LoadScheduleRows();
                return;
            }

            pnlArchiveBannerHost.Visible = false;

            var semesters = _offerings.GetAvailableSemesters();
            if (semesters.Count == 0)
            {
                _semID = 0;
                dgvSchedules.Rows.Clear();
                UpdateActionButtons();
                return;
            }

            _semID = semesters[0].SemID;
            LoadScheduleRows();
        }

        private void LoadScheduleRows()
        {
            if (_semID <= 0) return;
            _rows = _schedules.GetScheduleRows(_semID);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_semID <= 0) return;
            string search = txtSearch.Text.Trim();
            string timeSearch = NormalizeTimeFilter(txtTime.Text.Trim());
            string meridiem = cmbMeridiem.SelectedItem?.ToString() ?? "All";
            int? selectedMeetingID = dgvSchedules.SelectedRows.Count > 0
                ? (dgvSchedules.SelectedRows[0].Tag as SchedulingContext.ScheduleViewRow)?.MeetingID
                : (int?)null;

            dgvSchedules.Rows.Clear();
            foreach (var row in _rows)
            {
                if (_selectedDays.Count > 0 && !MatchesDays(row.Day)) continue;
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

        private static string NormalizeTimeFilter(string timeSearch)
        {
            int colonIndex = timeSearch.IndexOf(':');
            if (colonIndex <= 0) return timeSearch;

            string hourText = timeSearch.Substring(0, colonIndex);
            int hour;
            if (!int.TryParse(hourText, out hour)) return timeSearch;
            return hour.ToString("D2") + timeSearch.Substring(colonIndex);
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
        private void ResetFiltersAndReload()
        {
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
            SetActionButtonState(btnEditSchedule, selected);
            SetActionButtonState(btnDeleteSchedule, selected);
        }

        private void SetActionButtonState(Button button, bool enabled)
        {
            button.Enabled = enabled;
            button.BackColor = enabled ? Theme.Primary : Color.FromArgb(229, 233, 231);
            button.ForeColor = enabled ? Color.White : Theme.TextSecondary;
            button.Cursor = enabled ? Cursors.Hand : Cursors.Default;
        }

        private void frmSchedules_Load(object sender, EventArgs e)
        {
            ConfigureMeridiemFilter();
        }
    }
}
