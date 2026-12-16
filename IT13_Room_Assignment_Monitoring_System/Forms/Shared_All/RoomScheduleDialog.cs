using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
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
    // "View All Schedules": time on the left, rooms on top, Mon-Sat under each room.
    public static class RoomScheduleDialog
    {
        public sealed class Block
        {
            public string Room, Text;
            public int Day, Days = 1, Lane, Lanes = 1;
            public TimeSpan Start, End;
        }

        private const int RoomsPerBand = 3;
        private const float TimeW = 100, DayW = 60, RoomH = 22, DayH = 20, HalfH = 18;
        private const float SheetW = TimeW + RoomsPerBand * 6 * DayW + 1;
        private const float BandH = RoomH + DayH + RowCount * HalfH + 12;
        private static readonly string[] Days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

        // 30-minute rows: 7:00-12:00, then 12:30-9:30 PM (lunch gap 12:00-12:30).
        private const int RowCount = 28;
        private static readonly TimeSpan[] Starts = Enumerable.Range(0, RowCount)
            .Select(i => TimeSpan.FromHours(i < 10 ? 7 + i * 0.5 : 12.5 + (i - 10) * 0.5)).ToArray();

        private static TimeSpan Length(int row) => TimeSpan.FromMinutes(30);

        private static float RowHeight(int row) => HalfH;

        private static string TimeLabel(int row)
        {
            DateTime from = DateTime.Today.Add(Starts[row]);
            return from.ToString("hh:mm") + "-" + from.Add(Length(row)).ToString("hh:mm");
        }

        private sealed class Sheet : Panel
        {
            public List<string> Rooms;
            public List<Block> Blocks;

            public Sheet()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
                AutoScroll = true;
                BackColor = Color.White;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                float scale = Math.Max(0.8F, (ClientSize.Width - 24) / SheetW);
                int bands = (Rooms.Count + RoomsPerBand - 1) / RoomsPerBand;
                var size = new Size((int)(SheetW * scale) + 16, (int)(bands * BandH * scale) + 16);
                if (AutoScrollMinSize != size) AutoScrollMinSize = size;

                e.Graphics.TranslateTransform(AutoScrollPosition.X + 8, AutoScrollPosition.Y + 8);
                e.Graphics.ScaleTransform(scale, scale);

                for (int b = 0; b < bands; b++)
                    DrawBand(e.Graphics, b * BandH, Rooms.Skip(b * RoomsPerBand).Take(RoomsPerBand).ToList(), Blocks);
            }

            protected override void OnScroll(ScrollEventArgs se)
            {
                base.OnScroll(se);
                Invalidate();
            }

            protected override void OnMouseWheel(MouseEventArgs e)
            {
                base.OnMouseWheel(e);
                Invalidate();
            }
        }

        // Distance of a time from the top of the grid body.
        private static float Y(TimeSpan time)
        {
            float y = 0;

            for (int i = 0; i < Starts.Length; i++)
            {
                double part = (time - Starts[i]).TotalMinutes / Length(i).TotalMinutes;
                y += (float)Math.Max(0, Math.Min(1, part)) * RowHeight(i);
            }

            return y;
        }

        private static void Cell(Graphics g, RectangleF r, string text, Color fill, float fontSize, bool bold)
        {
            using (var brush = new SolidBrush(fill))
                g.FillRectangle(brush, r);
            g.DrawRectangle(Pens.Gray, r.X, r.Y, r.Width, r.Height);
            if (string.IsNullOrEmpty(text)) return;

            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                var style = bold ? FontStyle.Bold : FontStyle.Regular;
                Font font = new Font("Segoe UI", fontSize, style, GraphicsUnit.World);

                // Shrink long entries until they fit their box.
                while (fontSize > 5 && g.MeasureString(text, font, (int)r.Width, format).Height > r.Height)
                {
                    font.Dispose();
                    font = new Font("Segoe UI", --fontSize, style, GraphicsUnit.World);
                }

                g.DrawString(text, font, Brushes.Black, r, format);
                font.Dispose();
            }
        }

        public static void DrawBand(Graphics g, float top, List<string> rooms, List<Block> blocks)
        {
            Color head = Color.FromArgb(232, 240, 236);
            float body = top + RoomH + DayH;

            Cell(g, new RectangleF(0, top, TimeW, RoomH), "TIME", head, 11, true);
            Cell(g, new RectangleF(0, top + RoomH, TimeW, DayH), "DAY SCHEDULE", head, 10, true);

            for (int i = 0; i < Starts.Length; i++)
                Cell(g, new RectangleF(0, body + Y(Starts[i]), TimeW, RowHeight(i)),
                    TimeLabel(i), Color.White, 11, false);

            for (int r = 0; r < rooms.Count; r++)
            {
                float left = TimeW + r * 6 * DayW;
                Cell(g, new RectangleF(left, top, 6 * DayW, RoomH), rooms[r], head, 12, true);

                for (int d = 0; d < 6; d++)
                {
                    Cell(g, new RectangleF(left + d * DayW, top + RoomH, DayW, DayH), Days[d].Substring(0, 3), head, 11, false);
                    for (int i = 0; i < Starts.Length; i++)
                        Cell(g, new RectangleF(left + d * DayW, body + Y(Starts[i]), DayW, RowHeight(i)), null, Color.White, 9, false);
                }

                foreach (Block b in blocks.Where(x => x.Room == rooms[r]))
                {
                    float width = b.Days * DayW / b.Lanes;
                    var box = new RectangleF(left + b.Day * DayW + b.Lane * width, body + Y(b.Start),
                        width, Y(b.End) - Y(b.Start));
                    Cell(g, box, b.Text, Color.FromArgb(220, 252, 231), 10, false);
                }
            }
        }

        // Same class on neighbouring days becomes one wide box, like the printed sheet.
        public static List<Block> Arrange(List<Block> source)
        {
            var result = new List<Block>();

            foreach (var day in source.GroupBy(b => new { b.Room, b.Day }))
            {
                // Put overlapping classes side by side instead of on top of each other.
                foreach (Block b in day)
                {
                    var clash = day.Where(o => o.Start < b.End && o.End > b.Start).ToList();
                    b.Lanes = clash.Count;
                    b.Lane = clash.IndexOf(b);
                }
            }

            foreach (Block b in source.OrderBy(x => x.Day))
            {
                Block previous = b.Lanes > 1 ? null : result.FirstOrDefault(p =>
                    p.Lanes == 1 && p.Room == b.Room && p.Text == b.Text &&
                    p.Start == b.Start && p.End == b.End && p.Day + p.Days == b.Day);

                if (previous != null) previous.Days++;
                else result.Add(b);
            }

            return result;
        }

        public static void Show(IWin32Window owner)
        {
            const string roomSql = @"
                SELECT room_number FROM room WHERE is_available = 1
                ORDER BY room_number;";

            const string sql = @"
                SELECT m.day_of_week, m.start_time, m.end_time, m.component_type,
                       so.subject_code, s.title, r.room_number, u.last_name
                FROM faculty_load fl
                INNER JOIN user_profile up ON up.userProfileID = fl.userProfileID
                INNER JOIN `user` u ON u.userID = up.userID
                INNER JOIN subject_offer so ON so.offerID = fl.offerID
                INNER JOIN subject s ON s.subjectID = so.subjectID
                INNER JOIN schedule sc ON sc.loadID = fl.loadID
                INNER JOIN offering_meeting m ON m.meetingID = sc.meetingID
                INNER JOIN room r ON r.roomID = m.roomID
                WHERE fl.approval_status = 'Approved'
                  AND so.semID = COALESCE(NULLIF(@semID, 0),
                      (SELECT semID FROM acad_sem WHERE is_available = 1
                       ORDER BY semID DESC LIMIT 1))
                ORDER BY m.start_time, u.last_name;";

            var rooms = new List<string>();
            var source = new List<Block>();

            using (var conn = new MySqlConnection(MySQLConnection.GetConnectionString()))
            {
                conn.Open();

                using (var cmd = new MySqlCommand(roomSql, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        rooms.Add(r["room_number"].ToString());

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@semID", SessionManager.SelectedSemID);

                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            string part = r["component_type"].ToString() == "Laboratory" ? "Lab" : "Lec";
                            source.Add(new Block
                            {
                                Room = r["room_number"].ToString(),
                                Day = Array.IndexOf(Days, r["day_of_week"].ToString()),
                                Start = (TimeSpan)r["start_time"],
                                End = (TimeSpan)r["end_time"],
                                Text = $"{r["subject_code"]} {r["title"]} ({part}) " +
                                       r["last_name"].ToString().ToUpper()
                            });
                        }
                }
            }

            // Keep rooms that have classes even if they are now marked unavailable.
            rooms = rooms.Union(source.Select(b => b.Room)).OrderBy(x => x).ToList();
            List<Block> blocks = Arrange(source.Where(b => b.Day >= 0).ToList());
            string term = new DashboardContext().GetActiveSemesterLabel();

            using (var form = new Form
            {
                Text = "All Assigned Schedules",
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(1200, 760),
                WindowState = FormWindowState.Maximized,
                BackColor = Color.White
            })
            {
                var sheet = new Sheet { Dock = DockStyle.Fill, Rooms = rooms, Blocks = blocks };
                var top = new FlowLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 54,
                    Padding = new Padding(12, 8, 12, 4)
                };

                top.Controls.Add(new Label
                {
                    Text = "ROOM ASSIGNMENT  ·  " + term,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    AutoSize = true,
                    Margin = new Padding(0, 8, 24, 0)
                });

                top.Controls.Add(ExportButton("Export PDF", () => ExportPdf(form, term, rooms, blocks)));
                top.Controls.Add(ExportButton("Export Excel", () => ExportCsv(form, term, rooms, source)));

                form.Controls.Add(sheet);
                form.Controls.Add(top);
                form.ShowDialog(owner);
            }
        }

        private static Button ExportButton(string text, Action action)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(22, 107, 75),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.Click += (s, e) =>
            {
                try { action(); }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed:\n" + ex.Message, "Export Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            return button;
        }

        private static void ExportPdf(IWin32Window owner, string term, List<string> rooms, List<Block> blocks)
        {
            using (var save = new SaveFileDialog { Filter = "PDF Document (*.pdf)|*.pdf", FileName = "Room_Assignment.pdf" })
            using (var doc = new PrintDocument())
            {
                if (save.ShowDialog(owner) != DialogResult.OK) return;

                doc.PrintController = new StandardPrintController();
                doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!doc.PrinterSettings.IsValid)
                    throw new InvalidOperationException("Microsoft Print to PDF is not available.");

                doc.PrinterSettings.PrintToFile = true;
                doc.PrinterSettings.PrintFileName = save.FileName;
                doc.DefaultPageSettings.Landscape = true;
                doc.DefaultPageSettings.Margins = new Margins(35, 35, 35, 35);

                int next = 0;
                doc.PrintPage += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    float scale = e.MarginBounds.Width / SheetW;
                    g.TranslateTransform(e.MarginBounds.Left, e.MarginBounds.Top);
                    g.ScaleTransform(scale, scale);

                    Cell(g, new RectangleF(0, 0, SheetW - 1, 30), "ROOM ASSIGNMENT  ·  " + term, Color.White, 16, true);
                    float y = 40;

                    do
                    {
                        DrawBand(g, y, rooms.Skip(next).Take(RoomsPerBand).ToList(), blocks);
                        next += RoomsPerBand;
                        y += BandH;
                    }
                    while (next < rooms.Count && (y + BandH) * scale <= e.MarginBounds.Height);

                    e.HasMorePages = next < rooms.Count;
                };
                doc.Print();
                MessageBox.Show(owner, "Exported to PDF successfully.", "Export Successful");
            }
        }

        private static void ExportCsv(IWin32Window owner, string term, List<string> rooms, List<Block> source)
        {
            using (var save = new SaveFileDialog { Filter = "Excel CSV File (*.csv)|*.csv", FileName = "Room_Assignment.csv" })
            {
                if (save.ShowDialog(owner) != DialogResult.OK) return;

                Func<IEnumerable<string>, string> line = cells =>
                    string.Join(",", cells.Select(c => "\"" + (c ?? "").Replace("\"", "\"\"") + "\""));
                var sb = new StringBuilder();
                sb.AppendLine(line(new[] { "ROOM ASSIGNMENT", term }));

                for (int first = 0; first < rooms.Count; first += RoomsPerBand)
                {
                    var band = rooms.Skip(first).Take(RoomsPerBand).ToList();
                    sb.AppendLine();
                    sb.AppendLine(line(new[] { "TIME" }.Concat(band.SelectMany(n => Days.Select((d, i) => i == 0 ? n : "")))));
                    sb.AppendLine(line(new[] { "DAY SCHEDULE" }.Concat(band.SelectMany(n => Days.Select(d => d.Substring(0, 3))))));

                    for (int row = 0; row < Starts.Length; row++)
                    {
                        TimeSpan start = Starts[row];
                        TimeSpan end = start + Length(row);
                        sb.AppendLine(line(new[] { TimeLabel(row) }
                            .Concat(band.SelectMany(n => Enumerable.Range(0, 6).Select(d => string.Join(" / ",
                                source.Where(b => b.Room == n && b.Day <= d && d < b.Day + b.Days &&
                                                  b.Start < end && b.End > start)
                                      .Select(b => b.Text)))))));
                    }
                }

                File.WriteAllText(save.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show(owner, "Exported to Excel successfully.", "Export Successful");
            }
        }
    }
}
