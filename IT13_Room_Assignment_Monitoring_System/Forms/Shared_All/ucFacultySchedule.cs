using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.Forms.Shared_All
{
    public sealed class ucFacultySchedule : UserControl
    {
        private sealed class ScheduleEntry
        {
            public string Day;
            public TimeSpan Start;
            public TimeSpan End;
            public string Details;
        }

        private sealed class TimeSlot
        {
            public TimeSpan Start;
            public TimeSpan End;
        }

        private readonly Label _heading;
        private readonly DataGridView _grid;
        private readonly FacultyLoadingContext _facultyContext = new FacultyLoadingContext();
        private Button _pendingButton;
        private int _facultyProfileID;
        private int _semesterID;

        public ucFacultySchedule()
        {
            BackColor = Color.FromArgb(244, 247, 245);
            Font = new Font("Segoe UI", 9.5F);

            _heading = new Label
            {
                Dock = DockStyle.Top,
                Height = 76,
                Padding = new Padding(20, 12, 230, 8),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                BackColor = Color.White
            };

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.Single,
                ColumnHeadersHeight = 42,
                RowTemplate = { Height = 32 },
                DefaultCellStyle =
                {
                    WrapMode = DataGridViewTriState.True,
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Padding = new Padding(2),
                    Font = new Font("Segoe UI", 8F)
                },
                ColumnHeadersDefaultCellStyle =
                {
                    BackColor = Theme.PrimaryDark,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                EnableHeadersVisualStyles = false
            };

            _grid.Columns.Add("time", "Time");
            _grid.Columns[0].FillWeight = 65;
            foreach (string day in new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" })
                _grid.Columns.Add(day, day);

            Controls.Add(_grid);
            Controls.Add(_heading);
            if (SessionManager.IsFaculty())
                CreatePendingButton();
            LoadSchedule();
        }

        private void CreatePendingButton()
        {
            _pendingButton = new Button
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(37, 179, 121),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Name = "btnPendingSchedules",
                Text = "Pending Schedules",
                Size = new Size(200, 36),
                Location = new Point(Math.Max(20, ClientSize.Width - 220), 20)
            };
            _pendingButton.FlatAppearance.BorderSize = 0;
            _pendingButton.Click += (s, e) => OpenPendingSchedules();
            Controls.Add(_pendingButton);
            _pendingButton.BringToFront();
            SizeChanged += (s, e) =>
            {
                if (_pendingButton != null)
                    _pendingButton.Left = Math.Max(20, ClientSize.Width - _pendingButton.Width - 20);
            };
        }

        private void RefreshPendingBadge()
        {
            if (_pendingButton == null) return;

            bool canRespond = _semesterID > 0 && _facultyProfileID > 0 && !SessionManager.IsViewingHistoricalSemester;
            int count = canRespond ? _facultyContext.GetPendingLoadCount(_facultyProfileID, _semesterID) : 0;
            _pendingButton.Text = count > 0 ? "Pending Schedules (" + count + ")" : "Pending Schedules";
            _pendingButton.BackColor = !canRespond
                ? Color.FromArgb(229, 233, 231)
                : count > 0 ? Color.FromArgb(180, 83, 9) : Color.FromArgb(37, 179, 121);
            _pendingButton.ForeColor = canRespond ? Color.White : Theme.TextSecondary;
            _pendingButton.Enabled = canRespond;
            _pendingButton.Cursor = canRespond ? Cursors.Hand : Cursors.Default;
        }

        private void OpenPendingSchedules()
        {
            if (_facultyProfileID <= 0)
            {
                MessageBox.Show("Pending schedules are only available for faculty accounts with an assigned profile.",
                    "Pending Schedules", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new PendingSchedulesDialog(_facultyProfileID, _semesterID))
            {
                dialog.ShowDialog(FindForm());
                if (dialog.Changed)
                    LoadSchedule();
                else
                    RefreshPendingBadge();
            }
        }

        private void LoadSchedule()
        {
            _grid.Rows.Clear();

            var user = SessionManager.CurrentUser;
            _facultyProfileID = 0;
            _semesterID = 0;
            if (user == null)
            {
                _heading.Text = "Please sign in to view your teaching schedule.";
                RefreshPendingBadge();
                return;
            }

            var profile = new UserContext().GetUserProfile(user.userID) ?? SessionManager.CurrentProfile;
            if (profile == null)
            {
                _heading.Text = "A faculty profile must be assigned to view your teaching schedule.";
                RefreshPendingBadge();
                return;
            }

            _facultyProfileID = profile.userProfileID;
            var semesters = new SubjectOfferingContext().GetAvailableSemesters();
            _semesterID = semesters.Count == 0 ? 0 : semesters[0].SemID;

            var department = new AcademicContext().GetDepartments().Find(d => d.departmentID == profile.departmentID);
            string departmentName = department == null
                ? "Department #" + profile.departmentID
                : department.department_code + " — " + department.department_name;
            string semester = string.IsNullOrWhiteSpace(SessionManager.SelectedSemesterLabel)
                ? "Current academic semester"
                : SessionManager.SelectedSemesterLabel;
            _heading.Text = user.GetFullName() + "  ·  " + departmentName + Environment.NewLine +
                semester + "  ·  Monday to Saturday  ·  7:00 AM to 9:30 PM";

            var entries = ReadEntries(profile.userProfileID);
            RefreshPendingBadge();
            if (entries.Count == 0)
                _heading.Text += Environment.NewLine + "No classes are scheduled for this semester.";
            var slots = CreateTimeSlots();
            foreach (TimeSlot slot in slots)
            {
                DateTime start = DateTime.Today.Add(slot.Start);
                DateTime end = DateTime.Today.Add(slot.End);
                int rowIndex = _grid.Rows.Add(start.ToString("h:mm tt") + " – " + end.ToString("h:mm tt"));
                _grid.Rows[rowIndex].DefaultCellStyle.BackColor = rowIndex % 2 == 0
                    ? Color.White
                    : Color.FromArgb(249, 252, 250);
            }

            foreach (ScheduleEntry entry in entries)
            {
                int dayIndex = Array.IndexOf(new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" }, entry.Day);
                if (dayIndex < 0) continue;

                for (int rowIndex = 0; rowIndex < slots.Count; rowIndex++)
                {
                    TimeSlot slot = slots[rowIndex];
                    if (entry.Start < slot.End && entry.End > slot.Start)
                    {
                        DataGridViewCell cell = _grid.Rows[rowIndex].Cells[dayIndex + 1];
                        string existing = Convert.ToString(cell.Value);
                        cell.Value = string.IsNullOrEmpty(existing) ? entry.Details : existing + "\n\n" + entry.Details;
                        cell.Style.BackColor = Color.FromArgb(220, 252, 231);
                        cell.Style.ForeColor = Color.FromArgb(16, 61, 44);
                    }
                }
            }
        }

        private List<ScheduleEntry> ReadEntries(int profileID)
        {
            const string sql = @"
                SELECT m.day_of_week, m.start_time, m.end_time, m.component_type,
                       CONCAT(so.subject_code, ' - ', s.title) AS subject_name,
                       r.room_number
                FROM faculty_load fl
                INNER JOIN subject_offer so ON so.offerID = fl.offerID
                INNER JOIN subject s ON s.subjectID = so.subjectID
                INNER JOIN schedule sc ON sc.loadID = fl.loadID
                INNER JOIN offering_meeting m ON m.meetingID = sc.meetingID
                INNER JOIN room r ON r.roomID = m.roomID
                WHERE fl.userProfileID = @profileID
                  AND fl.approval_status = 'Approved'
                  AND so.semID = COALESCE(NULLIF(@semID, 0),
                      (SELECT semID FROM acad_sem WHERE is_available = 1 ORDER BY semID DESC LIMIT 1))
                ORDER BY FIELD(m.day_of_week,'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'), m.start_time;";

            var entries = new List<ScheduleEntry>();
            using (var conn = new MySqlConnection(MySQLConnection.GetConnectionString()))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@profileID", profileID);
                cmd.Parameters.AddWithValue("@semID", _semesterID);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        entries.Add(new ScheduleEntry
                        {
                            Day = reader["day_of_week"].ToString(),
                            Start = (TimeSpan)reader["start_time"],
                            End = (TimeSpan)reader["end_time"],
                            Details = reader["subject_name"] + " (" + reader["component_type"] + ")\nRoom " + reader["room_number"]
                        });
                    }
                }
            }

            return entries;
        }

        private static List<TimeSlot> CreateTimeSlots()
        {
            var slots = new List<TimeSlot>();
            for (TimeSpan start = TimeSpan.FromHours(7); start < TimeSpan.FromHours(12); start += TimeSpan.FromMinutes(30))
                slots.Add(new TimeSlot { Start = start, End = start.Add(TimeSpan.FromMinutes(30)) });
            for (TimeSpan start = TimeSpan.FromHours(12.5); start < TimeSpan.FromHours(21.5); start += TimeSpan.FromMinutes(30))
                slots.Add(new TimeSlot { Start = start, End = start.Add(TimeSpan.FromMinutes(30)) });
            return slots;
        }
    }
}
