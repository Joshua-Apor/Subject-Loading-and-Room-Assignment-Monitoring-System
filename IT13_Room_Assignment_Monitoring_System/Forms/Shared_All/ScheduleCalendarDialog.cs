
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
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

        // ==========================================
        // SHOW SCHEDULE CALENDAR
        // ==========================================

        public static void ShowSchedule(
            IWin32Window owner,
            string windowTitle,
            string headerText,
            List<ScheduleSlotEntry> entries)
        {
            string[] days =
            {
                "Monday", "Tuesday", "Wednesday",
                "Thursday", "Friday", "Saturday"
            };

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
                // ==========================================
                // HEADING
                // ==========================================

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

                // ==========================================
                // SCHEDULE GRID
                // ==========================================

                DataGridView grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    MultiSelect = false,
                    RowHeadersVisible = false,
                    AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    CellBorderStyle =
                        DataGridViewCellBorderStyle.Single,
                    ColumnHeadersHeight = 42,
                    RowTemplate = { Height = 32 },
                    DefaultCellStyle =
                    {
                        WrapMode = DataGridViewTriState.True,
                        Alignment =
                            DataGridViewContentAlignment.MiddleCenter,
                        Padding = new Padding(2),
                        Font = new Font("Segoe UI", 8F)
                    },
                    ColumnHeadersDefaultCellStyle =
                    {
                        BackColor = Theme.PrimaryDark,
                        ForeColor = Color.White,
                        Font = new Font(
                            "Segoe UI", 9F, FontStyle.Bold),
                        Alignment =
                            DataGridViewContentAlignment.MiddleCenter
                    },
                    EnableHeadersVisualStyles = false
                };

                grid.Columns.Add("time", "Time");
                grid.Columns[0].FillWeight = 65;

                foreach (string day in days)
                {
                    grid.Columns.Add(day, day);
                }

                // ==========================================
                // CREATE TIME SLOTS
                // ==========================================

                List<CalendarTimeSlot> slots =
                    new List<CalendarTimeSlot>();

                for (TimeSpan start = TimeSpan.FromHours(7);
                    start < TimeSpan.FromHours(12);
                    start += TimeSpan.FromMinutes(30))
                {
                    slots.Add(new CalendarTimeSlot
                    {
                        Start = start,
                        End = start.Add(TimeSpan.FromMinutes(30))
                    });
                }

                for (TimeSpan start = TimeSpan.FromHours(12.5);
                    start < TimeSpan.FromHours(21.5);
                    start += TimeSpan.FromMinutes(30))
                {
                    slots.Add(new CalendarTimeSlot
                    {
                        Start = start,
                        End = start.Add(TimeSpan.FromMinutes(30))
                    });
                }

                // ==========================================
                // POPULATE TIME GRID
                // ==========================================

                foreach (CalendarTimeSlot slot in slots)
                {
                    DateTime start =
                        DateTime.Today.Add(slot.Start);

                    DateTime end =
                        DateTime.Today.Add(slot.End);

                    int rowIndex = grid.Rows.Add(
                        start.ToString("h:mm tt") +
                        " – " +
                        end.ToString("h:mm tt"));

                    grid.Rows[rowIndex]
                        .DefaultCellStyle.BackColor =
                        rowIndex % 2 == 0
                            ? Color.White
                            : Color.FromArgb(249, 252, 250);
                }

                // ==========================================
                // POPULATE FACULTY SCHEDULE
                // ==========================================

                foreach (ScheduleSlotEntry entry in entries)
                {
                    int dayIndex = Array.IndexOf(days, entry.Day);

                    if (dayIndex < 0)
                        continue;

                    int columnIndex = dayIndex + 1;

                    for (int rowIndex = 0;
                        rowIndex < slots.Count;
                        rowIndex++)
                    {
                        CalendarTimeSlot slot = slots[rowIndex];

                        if (entry.Start < slot.End &&
                            entry.End > slot.Start)
                        {
                            string existing = Convert.ToString(
                                grid.Rows[rowIndex]
                                    .Cells[columnIndex].Value);

                            grid.Rows[rowIndex]
                                .Cells[columnIndex].Value =
                                string.IsNullOrEmpty(existing)
                                    ? entry.Details
                                    : existing + "\n\n" + entry.Details;

                            grid.Rows[rowIndex]
                                .Cells[columnIndex].Style.BackColor =
                                Color.FromArgb(220, 252, 231);

                            grid.Rows[rowIndex]
                                .Cells[columnIndex].Style.ForeColor =
                                Color.FromArgb(16, 61, 44);
                        }
                    }
                }

                // ==========================================
                // EXPORT TOOLBAR - MATCH REPORTS DESIGN
                // ==========================================

                Panel exportPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 58,
                    BackColor = Color.White,
                    Padding = new Padding(10, 5, 10, 5)
                };

                FlowLayoutPanel buttonPanel =
                    new FlowLayoutPanel
                    {
                        Dock = DockStyle.Right,
                        Width = 355,
                        Height = 48,
                        FlowDirection = FlowDirection.LeftToRight,
                        WrapContents = false,
                        BackColor = Color.White,
                        Padding = new Padding(0),
                        Margin = new Padding(0)
                    };

                // EXPORT PDF BUTTON
                Button btnPdf = new Button
                {
                    Text = "Export PDF",
                    Size = new Size(165, 44),
                    BackColor = Color.FromArgb(22, 107, 75),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font(
                        "Segoe UI", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false,
                    Margin = new Padding(0, 0, 12, 0)
                };

                btnPdf.FlatAppearance.BorderSize = 0;

                // EXPORT EXCEL BUTTON
                Button btnExcel = new Button
                {
                    Text = "Export Excel",
                    Size = new Size(165, 44),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(22, 107, 75),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font(
                        "Segoe UI", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false,
                    Margin = new Padding(0)
                };

                btnExcel.FlatAppearance.BorderSize = 1;
                btnExcel.FlatAppearance.BorderColor =
                    Color.FromArgb(220, 230, 225);

                // PDF EXPORT CLICK
                btnPdf.Click += (s, e) =>
                {
                    ExportScheduleToPdf(
                        calendar,
                        windowTitle,
                        headerText,
                        grid);
                };

                // EXCEL EXPORT CLICK
                btnExcel.Click += (s, e) =>
                {
                    ExportScheduleToExcel(
                        calendar,
                        windowTitle,
                        headerText,
                        grid);
                };

                buttonPanel.Controls.Add(btnPdf);
                buttonPanel.Controls.Add(btnExcel);

                exportPanel.Controls.Add(buttonPanel);

                // ==========================================
                // ADD CONTROLS
                // ==========================================

                calendar.Controls.Add(grid);
                calendar.Controls.Add(exportPanel);
                calendar.Controls.Add(heading);

                calendar.ShowDialog(owner);
            }
        }

        // ==========================================
        // EXPORT TO EXCEL
        // ==========================================

        private static void ExportScheduleToExcel(
            IWin32Window owner,
            string windowTitle,
            string headerText,
            DataGridView grid)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show(
                    owner,
                    "No schedule available to export.",
                    "No Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel CSV File (*.csv)|*.csv",
                FileName = SanitizeFileName(windowTitle) +
                    "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv",
                Title = "Export Teaching Schedule to Excel"
            })
            {
                if (sfd.ShowDialog(owner) != DialogResult.OK)
                    return;

                try
                {
                    StringBuilder sb = new StringBuilder();

                    sb.AppendLine(CsvEscape("TEACHING SCHEDULE"));
                    sb.AppendLine(CsvEscape(windowTitle));
                    sb.AppendLine(CsvEscape(
                        headerText.Replace("\n", " | ")));

                    sb.AppendLine(CsvEscape(
                        "Generated: " +
                        DateTime.Now.ToString(
                            "MMMM dd, yyyy hh:mm tt")));

                    sb.AppendLine();

                    // COLUMN HEADERS
                    sb.AppendLine(string.Join(",",
                        grid.Columns
                            .Cast<DataGridViewColumn>()
                            .Select(c => CsvEscape(c.HeaderText))));

                    // SCHEDULE RECORDS
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        sb.AppendLine(string.Join(",",
                            row.Cells
                                .Cast<DataGridViewCell>()
                                .Select(c => CsvEscape(
                                    c.Value?.ToString() ?? ""))));
                    }

                    File.WriteAllText(
                        sfd.FileName,
                        sb.ToString(),
                        new UTF8Encoding(true));

                    MessageBox.Show(
                        owner,
                        "Teaching schedule exported to Excel successfully.",
                        "Export Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        owner,
                        "Excel export failed:\n" + ex.Message,
                        "Export Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // EXPORT TO PDF
        // ==========================================

        private static void ExportScheduleToPdf(
            IWin32Window owner,
            string windowTitle,
            string headerText,
            DataGridView grid)
        {
            if (grid.Rows.Count == 0)
            {
                MessageBox.Show(
                    owner,
                    "No schedule available to export.",
                    "No Record",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = SanitizeFileName(windowTitle) +
                    "_" + DateTime.Now.ToString("yyyyMMdd") + ".pdf",
                Title = "Export Teaching Schedule to PDF"
            })
            {
                if (sfd.ShowDialog(owner) != DialogResult.OK)
                    return;

                try
                {
                    using (PrintDocument doc = new PrintDocument())
                    {
                        doc.PrintController =
                            new StandardPrintController();

                        doc.PrinterSettings.PrinterName =
                            "Microsoft Print to PDF";

                        if (!doc.PrinterSettings.IsValid)
                        {
                            MessageBox.Show(
                                owner,
                                "Microsoft Print to PDF is not available. " +
                                "Please enable it in Windows Features.",
                                "Printer Not Available",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        doc.PrinterSettings.PrintToFile = true;
                        doc.PrinterSettings.PrintFileName =
                            sfd.FileName;

                        doc.DefaultPageSettings.Landscape = true;
                        doc.DefaultPageSettings.Margins =
                            new Margins(35, 35, 35, 35);

                        int currentRow = 0;

                        doc.PrintPage += (sender, e) =>
                        {
                            Graphics g = e.Graphics;

                            int left = e.MarginBounds.Left;
                            int y = e.MarginBounds.Top;
                            int width = e.MarginBounds.Width;
                            int bottom = e.MarginBounds.Bottom;

                            using (Font titleFont =
                                new Font(
                                    "Segoe UI", 15F, FontStyle.Bold))
                            using (Font subFont =
                                new Font("Segoe UI", 8F))
                            using (Font headerFont =
                                new Font(
                                    "Segoe UI", 8F, FontStyle.Bold))
                            using (Font cellFont =
                                new Font("Segoe UI", 7F))
                            using (SolidBrush greenBrush =
                                new SolidBrush(
                                    Color.FromArgb(16, 61, 44)))
                            using (StringFormat format =
                                new StringFormat())
                            {
                                format.Alignment =
                                    StringAlignment.Center;

                                format.LineAlignment =
                                    StringAlignment.Center;

                                format.Trimming =
                                    StringTrimming.EllipsisWord;

                                format.FormatFlags =
                                    StringFormatFlags.LineLimit;

                                // REPORT TITLE
                                g.DrawString(
                                    "TEACHING SCHEDULE",
                                    titleFont,
                                    Brushes.Black,
                                    left,
                                    y);

                                y += 28;

                                // FACULTY INFORMATION
                                g.DrawString(
                                    headerText,
                                    subFont,
                                    Brushes.Black,
                                    new RectangleF(
                                        left, y, width, 38));

                                y += 42;

                                // GENERATION DATE
                                g.DrawString(
                                    "Generated: " +
                                    DateTime.Now.ToString(
                                        "MMMM dd, yyyy hh:mm tt"),
                                    subFont,
                                    Brushes.DimGray,
                                    left,
                                    y);

                                y += 22;

                                // TABLE DIMENSIONS
                                int timeWidth = 90;
                                int dayWidth =
                                    (width - timeWidth) / 6;

                                int headerHeight = 27;
                                int rowHeight = 30;

                                // TABLE HEADER
                                g.FillRectangle(
                                    greenBrush,
                                    left,
                                    y,
                                    width,
                                    headerHeight);

                                int x = left;

                                for (int c = 0;
                                    c < grid.Columns.Count;
                                    c++)
                                {
                                    int colWidth =
                                        c == 0 ? timeWidth : dayWidth;

                                    RectangleF rect =
                                        new RectangleF(
                                            x + 2,
                                            y + 2,
                                            colWidth - 4,
                                            headerHeight - 4);

                                    g.DrawString(
                                        grid.Columns[c].HeaderText,
                                        headerFont,
                                        Brushes.White,
                                        rect,
                                        format);

                                    x += colWidth;
                                }

                                y += headerHeight;

                                // TABLE ROWS
                                while (currentRow < grid.Rows.Count)
                                {
                                    if (y + rowHeight > bottom)
                                        break;

                                    DataGridViewRow row =
                                        grid.Rows[currentRow];

                                    x = left;

                                    for (int c = 0;
                                        c < grid.Columns.Count;
                                        c++)
                                    {
                                        int colWidth =
                                            c == 0 ? timeWidth : dayWidth;

                                        Rectangle rect =
                                            new Rectangle(
                                                x, y,
                                                colWidth, rowHeight);

                                        Color cellColor =
                                            row.Cells[c]
                                                .InheritedStyle.BackColor;

                                        if (cellColor.IsEmpty)
                                        {
                                            cellColor =
                                                currentRow % 2 == 0
                                                    ? Color.White
                                                    : Color.FromArgb(
                                                        249, 252, 250);
                                        }

                                        using (SolidBrush cellBrush =
                                            new SolidBrush(cellColor))
                                        {
                                            g.FillRectangle(
                                                cellBrush, rect);
                                        }

                                        string value =
                                            Convert.ToString(
                                                row.Cells[c].Value) ?? "";

                                        RectangleF textRect =
                                            new RectangleF(
                                                x + 2,
                                                y + 1,
                                                colWidth - 4,
                                                rowHeight - 2);

                                        g.DrawString(
                                            value,
                                            cellFont,
                                            Brushes.Black,
                                            textRect,
                                            format);

                                        g.DrawRectangle(
                                            Pens.LightGray,
                                            rect);

                                        x += colWidth;
                                    }

                                    y += rowHeight;
                                    currentRow++;
                                }

                                // MULTIPLE PAGE SUPPORT
                                e.HasMorePages =
                                    currentRow < grid.Rows.Count;
                            }
                        };

                        doc.Print();
                    }

                    MessageBox.Show(
                        owner,
                        "Teaching schedule exported to PDF successfully.",
                        "Export Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        owner,
                        "PDF export failed:\n" + ex.Message,
                        "Export Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // ==========================================
        // EXPORT HELPERS
        // ==========================================

        private static string CsvEscape(string value)
        {
            value = value ?? "";

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private static string SanitizeFileName(string name)
        {
            return string.Concat(
                (name ?? "Teaching_Schedule")
                    .Split(Path.GetInvalidFileNameChars()))
                .Replace(" ", "_");
        }

        // ==========================================
        // SUBJECT OFFERING SCHEDULE
        // ==========================================

        public static void ShowForOffering(
            IWin32Window owner,
            int offerID,
            string subjectCode,
            string subjectTitle,
            string facultyName)
        {
            const string sql = @"
                SELECT m.day_of_week, m.start_time, m.end_time,
                       m.component_type, r.room_number
                FROM offering_meeting m
                INNER JOIN room r ON r.roomID = m.roomID
                WHERE m.offerID = @offerID
                ORDER BY FIELD(m.day_of_week,
                    'Monday','Tuesday','Wednesday',
                    'Thursday','Friday','Saturday'),
                    m.start_time;";

            var entries = new List<ScheduleSlotEntry>();

            using (var conn = new MySqlConnection(
                MySQLConnection.GetConnectionString()))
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
                            Details =
                                $"{subjectCode} - {subjectTitle} " +
                                $"({r["component_type"]})\n" +
                                $"Room {r["room_number"]} · {facultyName}"
                        });
                    }
                }
            }

            ShowSchedule(
                owner,
                $"Offering Schedule — {subjectCode}",
                $"{subjectCode} - {subjectTitle}  ·  {facultyName}\n" +
                "Monday to Saturday  ·  7:00 AM to 9:30 PM",
                entries);
        }

        // ==========================================
        // CURRENT FACULTY SCHEDULE
        // ==========================================

        /// <summary>
        /// Opens the teaching schedule calendar
        /// for the logged-in faculty member.
        /// </summary>

        public static void ShowForCurrentFaculty(
            IWin32Window owner)
        {
            var user = SessionManager.CurrentUser;

            if (user == null)
                return;

            var profile =
                new DBConnection.Context.UserContext()
                    .GetUserProfile(user.userID)
                ?? SessionManager.CurrentProfile;

            if (profile == null)
            {
                MessageBox.Show(
                    "Schedule view is only available for faculty " +
                    "accounts with an assigned profile.",
                    "Teaching Schedule",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            var dept = System.Linq.Enumerable.FirstOrDefault(
                new DBConnection.Context.AcademicContext()
                    .GetDepartments(),
                d => d.departmentID == profile.departmentID);

            string deptDisplay = dept != null
                ? dept.department_code + " — " +
                  dept.department_name
                : "Department #" + profile.departmentID;

            ShowForFaculty(
                owner,
                profile.userProfileID,
                user.GetFullName(),
                deptDisplay);
        }

        // ==========================================
        // FACULTY TEACHING SCHEDULE
        // ==========================================

        public static void ShowForFaculty(
            IWin32Window owner,
            int userProfileID,
            string facultyName,
            string departmentName,
            int semID = 0)
        {
            const string sql = @"
                SELECT m.day_of_week, m.start_time, m.end_time,
                       m.component_type,
                       CONCAT(so.subject_code, ' - ', s.title)
                           AS subject_name,
                       r.room_number
                FROM faculty_load fl
                INNER JOIN subject_offer so
                    ON so.offerID = fl.offerID
                INNER JOIN subject s
                    ON s.subjectID = so.subjectID
                INNER JOIN schedule sc
                    ON sc.loadID = fl.loadID
                INNER JOIN offering_meeting m
                    ON m.meetingID = sc.meetingID
                INNER JOIN room r
                    ON r.roomID = m.roomID
                WHERE fl.userProfileID = @profileID
                  AND fl.approval_status = 'Approved'
                  AND so.semID = COALESCE(
                      NULLIF(@semID, 0),
                      (SELECT semID
                       FROM acad_sem
                       WHERE is_available = 1
                       ORDER BY semID DESC
                       LIMIT 1))
                ORDER BY FIELD(m.day_of_week,
                    'Monday','Tuesday','Wednesday',
                    'Thursday','Friday','Saturday'),
                    m.start_time;";

            int effectiveSem = semID > 0
                ? semID
                : SessionManager.SelectedSemID;

            var entries = new List<ScheduleSlotEntry>();

            using (var conn = new MySqlConnection(
                MySQLConnection.GetConnectionString()))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@profileID", userProfileID);

                cmd.Parameters.AddWithValue(
                    "@semID", effectiveSem);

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
                            Details =
                                $"{r["subject_name"]} " +
                                $"({r["component_type"]})\n" +
                                $"Room {r["room_number"]}"
                        });
                    }
                }
            }

            string deptPart =
                string.IsNullOrWhiteSpace(departmentName)
                    ? ""
                    : $"  ·  {departmentName}";

            ShowSchedule(
                owner,
                $"Teaching Schedule — {facultyName}",
                $"{facultyName}{deptPart}\n" +
                "Monday to Saturday  ·  7:00 AM to 9:30 PM",
                entries);
        }
    }
}
