using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public static class ScheduleCalendarDialog
    {
        public sealed class ScheduleSlotEntry
        {
            public string Day { get; set; }
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
            public string Details { get; set; }
        }

        private sealed class CalendarTimeSlot
        {
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
        }

        public static void ShowSchedule(IWin32Window owner, string windowTitle, string headerText, List<ScheduleSlotEntry> entries)
        {
            string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

            using (Form calendar = new Form
            {
                Text = windowTitle,
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(1120, 740),
                MinimumSize = new Size(900, 580),
                BackColor = Color.FromArgb(244, 247, 245),
                Font = new Font("Segoe UI", 9.5F)
            })
            {
                Label heading = new Label
                {
                    Dock = DockStyle.Top,
                    Height = 72,
                    Padding = new Padding(20, 12, 12, 8),
                    Text = headerText,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = Theme.TextPrimary,
                    BackColor = Color.White
                };

                DataGridView grid = new DataGridView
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

                grid.Columns.Add("time", "Time");
                grid.Columns[0].FillWeight = 65;
                foreach (string day in days)
                    grid.Columns.Add(day, day);

                List<CalendarTimeSlot> slots = new List<CalendarTimeSlot>();
                for (TimeSpan start = TimeSpan.FromHours(7); start < TimeSpan.FromHours(12); start += TimeSpan.FromMinutes(30))
                    slots.Add(new CalendarTimeSlot { Start = start, End = start.Add(TimeSpan.FromMinutes(30)) });
                for (TimeSpan start = TimeSpan.FromHours(12.5); start < TimeSpan.FromHours(21.5); start += TimeSpan.FromMinutes(30))
                    slots.Add(new CalendarTimeSlot { Start = start, End = start.Add(TimeSpan.FromMinutes(30)) });

                foreach (CalendarTimeSlot slot in slots)
                {
                    DateTime start = DateTime.Today.Add(slot.Start);
                    DateTime end = DateTime.Today.Add(slot.End);
                    int rowIndex = grid.Rows.Add(start.ToString("h:mm tt") + " – " + end.ToString("h:mm tt"));
                    grid.Rows[rowIndex].DefaultCellStyle.BackColor = rowIndex % 2 == 0 ? Color.White : Color.FromArgb(249, 252, 250);
                }

                foreach (ScheduleSlotEntry entry in entries)
                {
                    int dayIndex = Array.IndexOf(days, entry.Day);
                    if (dayIndex < 0) continue;
                    int columnIndex = dayIndex + 1;

                    for (int rowIndex = 0; rowIndex < slots.Count; rowIndex++)
                    {
                        CalendarTimeSlot slot = slots[rowIndex];
                        if (entry.Start < slot.End && entry.End > slot.Start)
                        {
                            string existing = Convert.ToString(grid.Rows[rowIndex].Cells[columnIndex].Value);
                            grid.Rows[rowIndex].Cells[columnIndex].Value = string.IsNullOrEmpty(existing)
                                ? entry.Details
                                : existing + "\n\n" + entry.Details;
                            grid.Rows[rowIndex].Cells[columnIndex].Style.BackColor = Color.FromArgb(220, 252, 231);
                            grid.Rows[rowIndex].Cells[columnIndex].Style.ForeColor = Color.FromArgb(16, 61, 44);
                        }
                    }
                }

                calendar.Controls.Add(grid);
                calendar.Controls.Add(heading);
                calendar.ShowDialog(owner);
            }
        }

        public static void ShowForOffering(IWin32Window owner, int offerID, string subjectCode, string subjectTitle, string facultyName)
        {
            const string sql = @"
                SELECT m.day_of_week, m.start_time, m.end_time, m.component_type,
                       r.room_number
                FROM offering_meeting m
                INNER JOIN room r ON r.roomID = m.roomID
                WHERE m.offerID = @offerID
                ORDER BY FIELD(m.day_of_week,'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'), m.start_time;";

            var entries = new List<ScheduleSlotEntry>();
            using (var conn = new MySqlConnection(MySQLConnection.GetConnectionString()))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@offerID", offerID);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        entries.Add(new ScheduleSlotEntry
                        {
                            Day = r["day_of_week"].ToString(),
                            Start = (TimeSpan)r["start_time"],
                            End = (TimeSpan)r["end_time"],
                            Details = $"{subjectCode} - {subjectTitle} ({r["component_type"]})\nRoom {r["room_number"]} · {facultyName}"
                        });
                    }
                }
            }

            ShowSchedule(
                owner,
                $"Offering Schedule — {subjectCode}",
                $"{subjectCode} - {subjectTitle}  ·  {facultyName}\nMonday to Saturday  ·  7:00 AM to 9:30 PM",
                entries);
        }

        /// <summary>Opens the teaching schedule calendar for the logged-in faculty member.</summary>
        public static void ShowForCurrentFaculty(IWin32Window owner)
        {
            var user = SessionManager.CurrentUser;
            if (user == null) return;

            var profile = new DBConnection.Context.UserContext().GetUserProfile(user.userID) ?? SessionManager.CurrentProfile;
            if (profile == null)
            {
                MessageBox.Show("Schedule view is only available for faculty accounts with an assigned profile.",
                    "Teaching Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dept = System.Linq.Enumerable.FirstOrDefault(
                new DBConnection.Context.AcademicContext().GetDepartments(),
                d => d.departmentID == profile.departmentID);
            string deptDisplay = dept != null
                ? dept.department_code + " \u2014 " + dept.department_name
                : "Department #" + profile.departmentID;

            ShowForFaculty(owner, profile.userProfileID, user.GetFullName(), deptDisplay);
        }

        public static void ShowForFaculty(IWin32Window owner, int userProfileID, string facultyName, string departmentName, int semID = 0)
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

            int effectiveSem = semID > 0 ? semID : SessionManager.SelectedSemID;
            var entries = new List<ScheduleSlotEntry>();
            using (var conn = new MySqlConnection(MySQLConnection.GetConnectionString()))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@profileID", userProfileID);
                cmd.Parameters.AddWithValue("@semID", effectiveSem);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        entries.Add(new ScheduleSlotEntry
                        {
                            Day = r["day_of_week"].ToString(),
                            Start = (TimeSpan)r["start_time"],
                            End = (TimeSpan)r["end_time"],
                            Details = $"{r["subject_name"]} ({r["component_type"]})\nRoom {r["room_number"]}"
                        });
                    }
                }
            }

            string deptPart = string.IsNullOrWhiteSpace(departmentName) ? "" : $"  ·  {departmentName}";
            ShowSchedule(
                owner,
                $"Teaching Schedule — {facultyName}",
                $"{facultyName}{deptPart}\nMonday to Saturday  ·  7:00 AM to 9:30 PM",
                entries);
        }
    }
}
