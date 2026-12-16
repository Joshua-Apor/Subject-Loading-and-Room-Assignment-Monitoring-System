
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.Forms.Shared_All
{
    public partial class ucFacultySchedule : UserControl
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

        private Label _heading;
        private ScheduleCalendarDialog.MergedCalendarGrid _grid;
        private readonly FacultyLoadingContext _facultyContext = new FacultyLoadingContext();

        private Button _pendingButton;
        private Button _exportButton;

        private int _facultyProfileID;
        private int _semesterID;
        private int _printRowIndex;

        public ucFacultySchedule()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                CreateDesignPreview();
                return;
            }

            Load += ucFacultySchedule_Load;
        }

        private void ucFacultySchedule_Load(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            CreateExportButton();
            if (SessionManager.IsFaculty()) CreatePendingButton();
            SizeChanged += (s, args) => PositionHeaderButtons();
            PositionHeaderButtons();
            LoadSchedule();
        }

        private void CreateDesignPreview()
        {
            _heading.Text = "Faculty Schedule  -  Department\r\nSemester  -  Monday to Saturday  -  7:00 AM to 9:30 PM";
            CreateExportButton();
            CreatePendingButton();
            SizeChanged += (s, args) => PositionHeaderButtons();
            PositionHeaderButtons();

            var slots = CreateTimeSlots();
            for (int i = 0; i < Math.Min(slots.Count, 8); i++)
            {
                TimeSlot slot = slots[i];
                int row = _grid.Rows.Add(DateTime.Today.Add(slot.Start).ToString("h:mm tt") + " - " +
                    DateTime.Today.Add(slot.End).ToString("h:mm tt"));
                _grid.Rows[row].Tag = new ScheduleCalendarDialog.CalendarTimeSlot
                {
                    Start = slot.Start,
                    End = slot.End
                };
                _grid.Rows[row].DefaultCellStyle.BackColor = row % 2 == 0
                    ? Color.White
                    : Color.FromArgb(249, 252, 250);
            }

            _grid.Rows[0].Cells[1].Value = "IT 101 - Introduction to Computing\r\nLecture\r\nRoom 204";
            _grid.Rows[0].Cells[1].Style.BackColor = Color.FromArgb(220, 252, 231);
            _grid.Rows[2].Cells[3].Value = "IT 203 - Database Systems\r\nLaboratory\r\nRoom 105";
            _grid.Rows[2].Cells[3].Style.BackColor = Color.FromArgb(220, 252, 231);
        }

        private void CreateExportButton()
        {
            _exportButton = new Button
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Theme.PrimaryDark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Name = "btnExportPDF",
                Text = "Export PDF",
                Size = new Size(140, 36),
                Location = new Point(20, 20)
            };

            _exportButton.FlatAppearance.BorderSize = 0;
            _exportButton.Click += (s, e) => ExportSchedulePDF();

            Controls.Add(_exportButton);
            _exportButton.BringToFront();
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
                Location = new Point(20, 20)
            };

            _pendingButton.FlatAppearance.BorderSize = 0;
            _pendingButton.Click += (s, e) => OpenPendingSchedules();

            Controls.Add(_pendingButton);
            _pendingButton.BringToFront();

            PositionHeaderButtons();
        }

        private void PositionHeaderButtons()
        {
            if (_pendingButton != null)
            {
                _pendingButton.Location = new Point(
                    Math.Max(20, ClientSize.Width - _pendingButton.Width - 20),
                    20);
            }

            if (_exportButton != null)
            {
                int rightPosition = _pendingButton != null
                    ? _pendingButton.Left - _exportButton.Width - 10
                    : ClientSize.Width - _exportButton.Width - 20;

                _exportButton.Location = new Point(
                    Math.Max(20, rightPosition),
                    20);
            }

            if (_exportButton != null)
                _exportButton.BringToFront();

            if (_pendingButton != null)
                _pendingButton.BringToFront();
        }

        private void RefreshPendingBadge()
        {
            if (_pendingButton == null) return;

            bool canRespond = _semesterID > 0 &&
                              _facultyProfileID > 0 &&
                              !SessionManager.IsViewingHistoricalSemester;

            int count = canRespond
                ? _facultyContext.GetPendingLoadCount(_facultyProfileID, _semesterID)
                : 0;

            _pendingButton.Text = count > 0
                ? "Pending Schedules (" + count + ")"
                : "Pending Schedules";

            _pendingButton.BackColor = !canRespond
                ? Color.FromArgb(229, 233, 231)
                : count > 0
                    ? Color.FromArgb(180, 83, 9)
                    : Color.FromArgb(37, 179, 121);

            _pendingButton.ForeColor = canRespond
                ? Color.White
                : Theme.TextSecondary;

            _pendingButton.Enabled = canRespond;
            _pendingButton.Cursor = canRespond ? Cursors.Hand : Cursors.Default;
        }

        private void OpenPendingSchedules()
        {
            if (SessionManager.IsViewingHistoricalSemester) return;

            if (_facultyProfileID <= 0)
            {
                MessageBox.Show(
                    "Pending schedules are only available for faculty accounts with an assigned profile.",
                    "Pending Schedules",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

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

            var profile = new UserContext().GetUserProfile(user.userID)
                          ?? SessionManager.CurrentProfile;

            if (profile == null)
            {
                _heading.Text = "A faculty profile must be assigned to view your teaching schedule.";
                RefreshPendingBadge();
                return;
            }

            _facultyProfileID = profile.userProfileID;

            var semesters = new SubjectOfferingContext().GetAvailableSemesters();
            _semesterID = semesters.Count == 0 ? 0 : semesters[0].SemID;

            var department = new AcademicContext().GetDepartments()
                .Find(d => d.departmentID == profile.departmentID);

            string departmentName = department == null
                ? "Department #" + profile.departmentID
                : department.department_code + " — " + department.department_name;

            string semester = string.IsNullOrWhiteSpace(SessionManager.SelectedSemesterLabel)
                ? "Current academic semester"
                : SessionManager.SelectedSemesterLabel;

            _heading.Text = user.GetFullName() + "  ·  " + departmentName +
                Environment.NewLine +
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

                int rowIndex = _grid.Rows.Add(
                    start.ToString("h:mm tt") + " – " + end.ToString("h:mm tt"));

                _grid.Rows[rowIndex].DefaultCellStyle.BackColor =
                    rowIndex % 2 == 0
                        ? Color.White
                        : Color.FromArgb(249, 252, 250);
            }

            for (int rowIndex = 0; rowIndex < slots.Count; rowIndex++)
            {
                _grid.Rows[rowIndex].Tag = new ScheduleCalendarDialog.CalendarTimeSlot
                {
                    Start = slots[rowIndex].Start,
                    End = slots[rowIndex].End
                };
            }

            foreach (ScheduleEntry entry in entries)
            {
                int dayIndex = Array.IndexOf(
                    new[]
                    {
                        "Monday", "Tuesday", "Wednesday",
                        "Thursday", "Friday", "Saturday"
                    },
                    entry.Day);

                if (dayIndex < 0) continue;

                for (int rowIndex = 0; rowIndex < slots.Count; rowIndex++)
                {
                    TimeSlot slot = slots[rowIndex];

                    if (entry.Start < slot.End && entry.End > slot.Start)
                    {
                        DataGridViewCell cell =
                            _grid.Rows[rowIndex].Cells[dayIndex + 1];

                        string existing = Convert.ToString(cell.Value);

                        cell.Value = string.IsNullOrEmpty(existing)
                            ? entry.Details
                            : existing + "\n\n" + entry.Details;

                        cell.Style.BackColor = Color.FromArgb(220, 252, 231);
                        cell.Style.ForeColor = Color.FromArgb(16, 61, 44);
                    }
                }
            }

            _grid.MergeEntries(entries.Select(entry => new ScheduleCalendarDialog.ScheduleSlotEntry
            {
                Day = entry.Day,
                Start = entry.Start,
                End = entry.End,
                Details = entry.Details
            }).ToList(), new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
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
                            Details = reader["subject_name"] + " (" +
                                      reader["component_type"] + ")\nRoom " +
                                      reader["room_number"]
                        });
                    }
                }
            }

            return entries;
        }

        private void ExportSchedulePDF()
        {
            if (_grid.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No schedule available to export.",
                    "No Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (var sfd = new SaveFileDialog
            {
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = "Faculty_Schedule_" +
                           DateTime.Now.ToString("yyyyMMdd") + ".pdf",
                Title = "Export Faculty Schedule to PDF",
                DefaultExt = "pdf",
                AddExtension = true
            })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    _printRowIndex = 0;

                    using (var doc = new PrintDocument())
                    {
                        doc.PrintController = new StandardPrintController();
                        doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                        doc.PrinterSettings.PrintToFile = true;
                        doc.PrinterSettings.PrintFileName = sfd.FileName;
                        doc.DefaultPageSettings.Landscape = true;
                        doc.DefaultPageSettings.Margins = new Margins(35, 35, 35, 35);

                        if (!doc.PrinterSettings.IsValid)
                        {
                            MessageBox.Show(
                                "Microsoft Print to PDF is not available on this computer.",
                                "Printer Not Available",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            return;
                        }

                        doc.PrintPage += PrintSchedulePage;
                        doc.Print();
                    }

                    if (File.Exists(sfd.FileName))
                    {
                        MessageBox.Show(
                            "Faculty schedule exported successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "The PDF file could not be created. Please check your printer settings.",
                            "Export Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Export was not successful:\n" + ex.Message,
                        "Export Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void PrintSchedulePage(object sender, PrintPageEventArgs e)
        {
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int width = e.MarginBounds.Width;
            int y = top;

            using (var titleFont = new Font("Segoe UI", 14F, FontStyle.Bold))
            using (var subFont = new Font("Segoe UI", 8.5F))
            using (var headerFont = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (var cellFont = new Font("Segoe UI", 7F))
            using (var headerBrush = new SolidBrush(Theme.PrimaryDark))
            using (var centerFormat = new StringFormat())
            {
                centerFormat.Alignment = StringAlignment.Center;
                centerFormat.LineAlignment = StringAlignment.Center;
                centerFormat.Trimming = StringTrimming.EllipsisWord;

                e.Graphics.DrawString(
                    "FACULTY TEACHING SCHEDULE",
                    titleFont,
                    Brushes.Black,
                    left,
                    y);

                y += 28;

                e.Graphics.DrawString(
                    _heading.Text.Replace(Environment.NewLine, " | "),
                    subFont,
                    Brushes.DimGray,
                    new RectangleF(left, y, width, 42));

                y += 48;

                int colCount = _grid.Columns.Count;
                int totalWeight = 0;

                foreach (DataGridViewColumn column in _grid.Columns)
                    totalWeight += (int)column.FillWeight;

                int[] columnWidths = new int[colCount];
                int usedWidth = 0;

                for (int c = 0; c < colCount; c++)
                {
                    columnWidths[c] = c == colCount - 1
                        ? width - usedWidth
                        : (int)(width * _grid.Columns[c].FillWeight / totalWeight);

                    usedWidth += columnWidths[c];
                }

                int rowHeight = 44;
                int headerHeight = 30;

                e.Graphics.FillRectangle(
                    headerBrush,
                    left,
                    y,
                    width,
                    headerHeight);

                int columnX = left;

                for (int c = 0; c < colCount; c++)
                {
                    RectangleF headerRect = new RectangleF(
                        columnX + 3,
                        y + 3,
                        columnWidths[c] - 6,
                        headerHeight - 6);

                    e.Graphics.DrawString(
                        _grid.Columns[c].HeaderText,
                        headerFont,
                        Brushes.White,
                        headerRect,
                        centerFormat);

                    columnX += columnWidths[c];
                }

                y += headerHeight;

                while (_printRowIndex < _grid.Rows.Count)
                {
                    if (y + rowHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    DataGridViewRow row = _grid.Rows[_printRowIndex];

                    columnX = left;

                    for (int c = 0; c < colCount; c++)
                    {
                        DataGridViewCell cell = row.Cells[c];

                        Color backgroundColor =
                            cell.Style.BackColor.IsEmpty
                                ? row.DefaultCellStyle.BackColor
                                : cell.Style.BackColor;

                        using (var cellBrush = new SolidBrush(
                            backgroundColor.IsEmpty ? Color.White : backgroundColor))
                        {
                            e.Graphics.FillRectangle(
                                cellBrush,
                                columnX,
                                y,
                                columnWidths[c],
                                rowHeight);
                        }

                        string value = Convert.ToString(cell.Value);

                        Color textColor = cell.Style.ForeColor.IsEmpty
                            ? Color.Black
                            : cell.Style.ForeColor;

                        using (var textBrush = new SolidBrush(textColor))
                        {
                            RectangleF cellRect = new RectangleF(
                                columnX + 3,
                                y + 3,
                                columnWidths[c] - 6,
                                rowHeight - 6);

                            e.Graphics.DrawString(
                                value,
                                cellFont,
                                textBrush,
                                cellRect,
                                centerFormat);
                        }

                        e.Graphics.DrawRectangle(
                            Pens.LightGray,
                            columnX,
                            y,
                            columnWidths[c],
                            rowHeight);

                        columnX += columnWidths[c];
                    }

                    y += rowHeight;
                    _printRowIndex++;
                }

                e.HasMorePages = false;
            }
        }

        private static List<TimeSlot> CreateTimeSlots()
        {
            var slots = new List<TimeSlot>();

            for (TimeSpan start = TimeSpan.FromHours(7);
                 start < TimeSpan.FromHours(12);
                 start += TimeSpan.FromMinutes(30))
            {
                slots.Add(new TimeSlot
                {
                    Start = start,
                    End = start.Add(TimeSpan.FromMinutes(30))
                });
            }

            for (TimeSpan start = TimeSpan.FromHours(12.5);
                 start < TimeSpan.FromHours(21.5);
                 start += TimeSpan.FromMinutes(30))
            {
                slots.Add(new TimeSlot
                {
                    Start = start,
                    End = start.Add(TimeSpan.FromMinutes(30))
                });
            }

            return slots;
        }

    }
}
