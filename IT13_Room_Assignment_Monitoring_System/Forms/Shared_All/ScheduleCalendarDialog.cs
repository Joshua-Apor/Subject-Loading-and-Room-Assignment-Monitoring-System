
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

            // Assignment request the faculty member has not accepted yet.
            public bool IsPending { get; set; }
        }

        // Marks a grid cell as pending so that exports leave it out.
        private const string PendingTag = "Pending";

        public sealed class CalendarTimeSlot
        {
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
        }

        private sealed class OfferingMeetingRecord
        {
            public string Day { get; set; }
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
            public string Component { get; set; }
            public string Room { get; set; }
        }

        private sealed class CalendarBlock
        {
            public int DayIndex { get; set; }
            public int DayCount { get; set; }
            public int FirstRow { get; set; }
            public int LastRow { get; set; }
            public string Details { get; set; }
            public bool IsPending { get; set; }
        }

        public sealed class MergedCalendarGrid : DataGridView
        {
            private readonly List<CalendarBlock> _blocks = new List<CalendarBlock>();

            public void MergeEntries(IEnumerable<ScheduleSlotEntry> entries, string[] days)
            {
                _blocks.Clear();
                entries = entries ?? Enumerable.Empty<ScheduleSlotEntry>();

                foreach (DataGridViewRow row in Rows)
                {
                    if (row.Tag == null) continue;

                    for (int c = 1; c < row.Cells.Count; c++)
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(row.Cells[c].Value))) continue;
                        row.Cells[c].Style.ForeColor = PendingTag.Equals(row.Cells[c].Tag)
                            ? Color.FromArgb(120, 53, 15)
                            : Color.FromArgb(16, 61, 44);
                    }
                }

                var validEntries = entries
                    .Where(entry => Array.IndexOf(days, entry.Day) >= 0 && entry.End > entry.Start)
                    .ToList();

                foreach (var group in validEntries.GroupBy(entry => new
                {
                    entry.Details,
                    entry.Start,
                    entry.End,
                    entry.IsPending
                }))
                {
                    List<int> groupDays = group
                        .Select(entry => Array.IndexOf(days, entry.Day))
                        .Distinct()
                        .OrderBy(day => day)
                        .Where(day => !validEntries.Any(other =>
                            Array.IndexOf(days, other.Day) == day &&
                            !(other.Details == group.Key.Details &&
                              other.Start == group.Key.Start &&
                              other.End == group.Key.End &&
                              other.IsPending == group.Key.IsPending) &&
                            other.Start < group.Key.End && other.End > group.Key.Start))
                        .ToList();

                    if (groupDays.Count == 0) continue;

                    int firstDay = groupDays[0];
                    int lastDay = firstDay;

                    Action addBlock = () =>
                    {
                        List<int> rows = Rows.Cast<DataGridViewRow>()
                            .Where(row =>
                            {
                                var slot = row.Tag as CalendarTimeSlot;
                                return slot != null && group.Key.Start < slot.End && group.Key.End > slot.Start;
                            })
                            .Select(row => row.Index)
                            .ToList();

                        if (rows.Count == 0) return;

                        _blocks.Add(new CalendarBlock
                        {
                            DayIndex = firstDay,
                            DayCount = lastDay - firstDay + 1,
                            FirstRow = rows.First(),
                            LastRow = rows.Last(),
                            Details = group.Key.Details,
                            IsPending = group.Key.IsPending
                        });
                    };

                    for (int i = 1; i < groupDays.Count; i++)
                    {
                        if (groupDays[i] == lastDay + 1)
                        {
                            lastDay = groupDays[i];
                            continue;
                        }

                        addBlock();
                        firstDay = lastDay = groupDays[i];
                    }

                    addBlock();
                }

                foreach (CalendarBlock block in _blocks)
                {
                    for (int rowIndex = block.FirstRow; rowIndex <= block.LastRow; rowIndex++)
                    {
                        for (int dayOffset = 0; dayOffset < block.DayCount; dayOffset++)
                        {
                            DataGridViewCell cell = Rows[rowIndex].Cells[block.DayIndex + dayOffset + 1];
                            cell.Style.ForeColor = cell.Style.BackColor;
                        }
                    }
                }

                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                foreach (CalendarBlock block in _blocks)
                {
                    if (block.FirstRow < 0 || block.LastRow < block.FirstRow ||
                        block.FirstRow >= Rows.Count || block.LastRow >= Rows.Count)
                        continue;

                    Rectangle first = GetCellDisplayRectangle(block.DayIndex + 1, block.FirstRow, false);
                    Rectangle last = GetCellDisplayRectangle(block.DayIndex + block.DayCount, block.LastRow, false);
                    if (first.Width <= 0 || first.Height <= 0 || last.Width <= 0 || last.Height <= 0)
                        continue;

                    Rectangle bounds = Rectangle.FromLTRB(first.Left, first.Top, last.Right, last.Bottom);
                    Color fill = block.IsPending
                        ? Color.FromArgb(254, 243, 199)
                        : Color.FromArgb(220, 252, 231);

                    using (var brush = new SolidBrush(fill))
                        e.Graphics.FillRectangle(brush, bounds);
                    using (var pen = new Pen(Color.LightGray))
                        e.Graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);

                    using (var format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center,
                        Trimming = StringTrimming.EllipsisWord
                    })
                    using (var font = new Font("Segoe UI", 8F))
                    using (var brush = new SolidBrush(block.IsPending
                        ? Color.FromArgb(120, 53, 15)
                        : Color.FromArgb(16, 61, 44)))
                    {
                        e.Graphics.DrawString(block.Details ?? "", font, brush,
                            Rectangle.Inflate(bounds, -4, -3), format);
                    }
                }
            }
        }

        // ==========================================
        // SHOW SCHEDULE CALENDAR
        // ==========================================

        public static void ShowSchedule(
            IWin32Window owner,
            string windowTitle,
            string headerText,
            List<ScheduleSlotEntry> entries,
            Func<IWin32Window, string, TimeSpan, TimeSpan, bool> assignAtSlot = null,
            Func<List<ScheduleSlotEntry>> reloadEntries = null)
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

                MergedCalendarGrid grid = new MergedCalendarGrid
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

                    grid.Rows[rowIndex].Tag = slot;

                    grid.Rows[rowIndex]
                        .DefaultCellStyle.BackColor =
                        rowIndex % 2 == 0
                            ? Color.White
                            : Color.FromArgb(249, 252, 250);
                }

                // ==========================================
                // POPULATE FACULTY SCHEDULE
                // ==========================================

                PopulateEntries(grid, days, entries);

                // ==========================================
                // "ASSIGN SUBJECT" ON EMPTY SLOTS
                // ==========================================

                ContextMenuStrip slotMenu = null;

                if (assignAtSlot != null)
                {
                    slotMenu = new ContextMenuStrip();
                    int menuRow = -1;
                    int menuColumn = -1;

                    slotMenu.Items.Add("Assign Subject", null, (s, e) =>
                    {
                        var slot = (CalendarTimeSlot)grid.Rows[menuRow].Tag;

                        bool assigned = assignAtSlot(
                            calendar, days[menuColumn - 1],
                            slot.Start, slot.End);

                        if (assigned && reloadEntries != null)
                            PopulateEntries(grid, days, reloadEntries());
                    });

                    grid.CellMouseClick += (s, e) =>
                    {
                        // Skip the header row and the Time column.
                        if (e.RowIndex < 0 || e.ColumnIndex < 1)
                            return;

                        DataGridViewCell cell =
                            grid.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        grid.CurrentCell = cell;

                        if (!string.IsNullOrEmpty(Convert.ToString(cell.Value)))
                            return;

                        menuRow = e.RowIndex;
                        menuColumn = e.ColumnIndex;
                        slotMenu.Show(Cursor.Position);
                    };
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
                slotMenu?.Dispose();
            }
        }

        // ==========================================
        // FILL THE GRID WITH CLASSES
        // ==========================================

        private static void PopulateEntries(
            MergedCalendarGrid grid,
            string[] days,
            List<ScheduleSlotEntry> entries)
        {
            // Clear first so the grid can be refreshed after an assignment.
            foreach (DataGridViewRow row in grid.Rows)
            {
                for (int c = 1; c < row.Cells.Count; c++)
                {
                    row.Cells[c].Value = null;
                    row.Cells[c].Tag = null;
                    row.Cells[c].Style.BackColor = Color.Empty;
                    row.Cells[c].Style.ForeColor = Color.Empty;
                }
            }

            foreach (ScheduleSlotEntry entry in entries)
            {
                int dayIndex = Array.IndexOf(days, entry.Day);

                if (dayIndex < 0)
                    continue;

                foreach (DataGridViewRow row in grid.Rows)
                {
                    var slot = (CalendarTimeSlot)row.Tag;

                    if (entry.Start >= slot.End || entry.End <= slot.Start)
                        continue;

                    DataGridViewCell cell = row.Cells[dayIndex + 1];
                    string existing = Convert.ToString(cell.Value);

                    cell.Value = string.IsNullOrEmpty(existing)
                        ? entry.Details
                        : existing + "\n\n" + entry.Details;

                    cell.Tag = entry.IsPending ? PendingTag : null;

                    cell.Style.BackColor = entry.IsPending
                        ? Color.FromArgb(254, 243, 199)
                        : Color.FromArgb(220, 252, 231);

                    // Keep the source text in the grid for exports and empty-slot
                    // checks, but draw each class once as a merged time/day block.
                    cell.Style.ForeColor = cell.Style.BackColor;
                }
            }

            grid.MergeEntries(entries, days);
        }

        private static string ExportText(DataGridViewCell cell)
        {
            return PendingTag.Equals(cell.Tag)
                ? ""
                : Convert.ToString(cell.Value) ?? "";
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
                                .Select(c => CsvEscape(ExportText(c)))));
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

                                int rowsTop = y;

                                // TABLE ROWS
                                while (currentRow < grid.Rows.Count)
                                {
                                    DataGridViewRow row =
                                        grid.Rows[currentRow];

                                    // Tall enough for the busiest cell.
                                    float tallest = rowHeight;

                                    for (int c = 1;
                                        c < grid.Columns.Count;
                                        c++)
                                    {
                                        tallest = Math.Max(tallest,
                                            g.MeasureString(
                                                ExportText(row.Cells[c]),
                                                cellFont,
                                                dayWidth - 4).Height + 6);
                                    }

                                    int height = Math.Min(
                                        (int)Math.Ceiling(tallest),
                                        bottom - rowsTop);

                                    if (y + height > bottom)
                                        break;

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
                                                colWidth, height);

                                        Color cellColor =
                                            row.Cells[c]
                                                .InheritedStyle.BackColor;

                                        if (cellColor.IsEmpty ||
                                            PendingTag.Equals(row.Cells[c].Tag))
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
                                            ExportText(row.Cells[c]);

                                        RectangleF textRect =
                                            new RectangleF(
                                                x + 2,
                                                y + 1,
                                                colWidth - 4,
                                                height - 2);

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

                                    y += height;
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

            var meetings = new List<OfferingMeetingRecord>();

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
                        meetings.Add(new OfferingMeetingRecord
                        {
                            Day = r["day_of_week"].ToString(),
                            Start = (TimeSpan)r["start_time"],
                            End = (TimeSpan)r["end_time"],
                            Component = r["component_type"].ToString(),
                            Room = r["room_number"].ToString()
                        });
                    }
                }
            }

            using (var form = new Form
            {
                Text = $"Subject Offering {offerID}",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(860, 560),
                MinimumSize = new Size(720, 460),
                BackColor = Color.FromArgb(244, 247, 245),
                Font = new Font("Segoe UI", 9F)
            })
            {
                var heading = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 116,
                    Padding = new Padding(20, 14, 20, 10),
                    BackColor = Color.White
                };
                heading.Controls.Add(new Label
                {
                    Text = $"{subjectCode} — {subjectTitle}",
                    Dock = DockStyle.Top,
                    Height = 38,
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = Theme.TextPrimary,
                    TextAlign = ContentAlignment.MiddleLeft
                });
                heading.Controls.Add(new Label
                {
                    Text = $"Offering ID: {offerID}    ·    Faculty: {facultyName}",
                    Dock = DockStyle.Top,
                    Height = 28,
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Theme.TextSecondary,
                    TextAlign = ContentAlignment.MiddleLeft
                });
                heading.Controls.Add(new Label
                {
                    Text = "Meeting times for this offering",
                    Dock = DockStyle.Bottom,
                    Height = 24,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Theme.TextPrimary,
                    TextAlign = ContentAlignment.MiddleLeft
                });

                var grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                    ColumnHeadersHeight = 40,
                    RowTemplate = { Height = 38 },
                    RowHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    DefaultCellStyle =
                    {
                        Alignment = DataGridViewContentAlignment.MiddleLeft,
                        Padding = new Padding(10, 0, 4, 0),
                        Font = new Font("Segoe UI", 9F)
                    },
                    ColumnHeadersDefaultCellStyle =
                    {
                        BackColor = Theme.PrimaryDark,
                        SelectionBackColor = Theme.PrimaryDark,
                        ForeColor = Color.White,
                        SelectionForeColor = Color.White,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        Alignment = DataGridViewContentAlignment.MiddleLeft,
                        Padding = new Padding(10, 0, 4, 0)
                    },
                    EnableHeadersVisualStyles = false
                };
                grid.Columns.Add("day", "Day");
                grid.Columns.Add("time", "Time");
                grid.Columns.Add("component", "Component");
                grid.Columns.Add("room", "Room");

                foreach (OfferingMeetingRecord meeting in meetings)
                {
                    grid.Rows.Add(
                        meeting.Day,
                        $"{DateTime.Today.Add(meeting.Start):h:mm tt} – {DateTime.Today.Add(meeting.End):h:mm tt}",
                        meeting.Component,
                        meeting.Room);
                }

                var emptyLabel = new Label
                {
                    Text = "No meeting times have been added to this offering.",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Theme.TextSecondary,
                    Font = new Font("Segoe UI", 10F)
                };

                var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
                content.Controls.Add(meetings.Count > 0 ? (Control)grid : emptyLabel);

                var footer = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 58,
                    Padding = new Padding(12, 8, 16, 8),
                    BackColor = Color.White
                };
                var close = new Button
                {
                    Text = "Close",
                    Dock = DockStyle.Right,
                    Width = 104,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Theme.PrimaryDark,
                    ForeColor = Color.White,
                    Cursor = Cursors.Hand
                };
                close.FlatAppearance.BorderSize = 0;
                close.Click += (s, e) => form.Close();
                footer.Controls.Add(close);

                form.Controls.Add(content);
                form.Controls.Add(footer);
                form.Controls.Add(heading);
                form.Shown += (s, e) =>
                {
                    grid.ClearSelection();
                    grid.CurrentCell = null;
                };
                form.ShowDialog(owner);
            }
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
            int semID = 0,
            Func<IWin32Window, string, TimeSpan, TimeSpan, bool> assignAtSlot = null)
        {
            int effectiveSem = semID > 0
                ? semID
                : SessionManager.SelectedSemID;

            List<ScheduleSlotEntry> entries =
                LoadFacultyEntries(userProfileID, effectiveSem);

            // Pending requests are shown only to whoever can assign,
            // so those slots don't look empty.
            Func<List<ScheduleSlotEntry>> reloadEntries = null;

            if (assignAtSlot != null)
            {
                reloadEntries = () =>
                {
                    var all = LoadFacultyEntries(userProfileID, effectiveSem);
                    all.AddRange(LoadPendingEntries(userProfileID, effectiveSem));
                    return all;
                };

                entries = reloadEntries();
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
                entries,
                assignAtSlot,
                reloadEntries);
        }

        private static List<ScheduleSlotEntry> LoadFacultyEntries(
            int userProfileID,
            int semID)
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

            var entries = new List<ScheduleSlotEntry>();

            using (var conn = new MySqlConnection(
                MySQLConnection.GetConnectionString()))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@profileID", userProfileID);

                cmd.Parameters.AddWithValue(
                    "@semID", semID);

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

            return entries;
        }

        private static List<ScheduleSlotEntry> LoadPendingEntries(
            int userProfileID,
            int semID)
        {
            const string sql = @"
                SELECT m.day_of_week, m.start_time, m.end_time,
                       m.component_type, so.subject_code, s.title,
                       r.room_number
                FROM faculty_load fl
                INNER JOIN subject_offer so ON so.offerID = fl.offerID
                INNER JOIN subject s ON s.subjectID = so.subjectID
                INNER JOIN offering_meeting m ON m.offerID = so.offerID
                INNER JOIN room r ON r.roomID = m.roomID
                WHERE fl.userProfileID = @profileID
                  AND fl.approval_status = 'Pending'
                  AND so.semID = @semID;";

            var entries = new List<ScheduleSlotEntry>();

            using (var conn = new MySqlConnection(
                MySQLConnection.GetConnectionString()))
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@profileID", userProfileID);
                cmd.Parameters.AddWithValue("@semID", semID);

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
                                $"{r["subject_code"]} - {r["title"]} " +
                                $"({r["component_type"]})\n" +
                                $"Room {r["room_number"]} · Pending",
                            IsPending = true
                        });
                    }
                }
            }

            return entries;
        }
    }
}
