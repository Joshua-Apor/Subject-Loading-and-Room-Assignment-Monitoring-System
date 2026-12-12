using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Facilities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmRooms : UserControl
    {
        private readonly FacilityContext _context = new FacilityContext();
        private readonly Button _edit;
        private readonly Button _delete;
        private readonly Button _viewSchedule;
        private bool _loading;
        private static readonly string[] RoomTypes = {
            "Lecture Room",
            "Computer Laboratory",
            "Engineering Laboratory",
            "Science Laboratory",
            "Architecture / Design Studio",
            "Hospitality Kitchen Laboratory",
            "Nursing Skills Laboratory",
            "Tourism Laboratory",
            "Physical Education / Sports Facility"
        };

        public frmRooms()
        {
            InitializeComponent();
            _edit = btnEditRoom;
            _delete = btnDeleteRoom;
            _viewSchedule = btnViewSchedule;

            _edit.Click += EditRoom;
            _delete.Click += DeleteRoom;
            _viewSchedule.Click += ViewRoomSchedule;
            dgvInventory.SelectionChanged += (s, e) => UpdateButtons();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            LoadData();
        }

        private string ConnString { get { return DBConnection.Helpers.MySQLConnection.GetConnectionString(); } }

        private void LoadData()
        {
            if (_loading) return;
            _loading = true;
            try
            {
                List<Room> rooms = _context.GetRooms();
                dgvInventory.Rows.Clear();
                foreach (Room room in rooms)
                {
                    int row = dgvInventory.Rows.Add(room.room_number, room.room_type, room.capacity,
                        room.is_available ? "Yes" : "No");
                    dgvInventory.Rows[row].Tag = room;
                }
                UpdateButtons();
            }
            finally { _loading = false; }
        }
        private void btnAddRoom_Click(object sender, EventArgs e) { EditDialog(null); }
        private void EditRoom(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count > 0)
                EditDialog(dgvInventory.SelectedRows[0].Tag as Room);
        }

        private void EditDialog(Room room)
        {
            string[] roomTypeOptions = RoomTypes;
            if (room != null && Array.IndexOf(RoomTypes, room.room_type) < 0)
            {
                List<string> options = new List<string>(RoomTypes);
                options.Add(room.room_type);
                roomTypeOptions = options.ToArray();
            }

            using (SampleEntryDialog dlg = new SampleEntryDialog(room == null ? "Add Room" : "Edit Room", new[] {
                ("Room Number", room == null ? "" : room.room_number, (string[])null),
                ("Room Type", room == null ? RoomTypes[0] : room.room_type, roomTypeOptions),
                ("Capacity", room == null ? "40" : room.capacity.ToString(), (string[])null),
                ("Operational", room == null || room.is_available ? "Yes" : "No", new[] { "Yes", "No" })
            }))
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                int capacity;
                if (string.IsNullOrWhiteSpace(dlg.Values["Room Number"]) ||
                    !int.TryParse(dlg.Values["Capacity"], out capacity) || capacity <= 0)
                {
                    MessageBox.Show("Enter a room number and a positive capacity.", "Invalid Room",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                }
                if (room != null)
                {
                    const string capacityCheck = @"SELECT COUNT(*) FROM schedule sc
                        JOIN section s ON s.sectionID=sc.sectionID
                        JOIN faculty_load fl ON fl.loadID=sc.loadID
                        JOIN subject_offer so ON so.offerID=fl.offerID
                        WHERE sc.roomID=@id AND s.student_count>@capacity
                        AND so.semID = COALESCE(NULLIF(@semID, 0), (SELECT semID FROM acad_sem WHERE is_available=1
                            ORDER BY school_year DESC, semester LIMIT 1))";
                    try
                    {
                        using (MySqlConnection checkConn = new MySqlConnection(ConnString))
                        using (MySqlCommand checkCmd = new MySqlCommand(capacityCheck, checkConn))
                        {
                            checkCmd.Parameters.AddWithValue("@id", room.roomID);
                            checkCmd.Parameters.AddWithValue("@capacity", capacity);
                            checkCmd.Parameters.AddWithValue("@semID", SessionManager.SelectedSemID);
                            checkConn.Open();
                            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("Capacity cannot be reduced below the enrollment of a section already assigned to this room.",
                                    "Capacity In Use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }
                    catch (Exception ex) { ShowRoomError("validate room capacity", ex); return; }
                }

                string sql = room == null
                    ? "INSERT INTO room (room_number,room_type,capacity,is_available) VALUES (@n,@t,@c,@a)"
                    : "UPDATE room SET room_number=@n,room_type=@t,capacity=@c,is_available=@a WHERE roomID=@id";
                try
                {
                    using (MySqlConnection c = new MySqlConnection(ConnString))
                    using (MySqlCommand cmd = new MySqlCommand(sql, c))
                    {
                        cmd.Parameters.AddWithValue("@n", dlg.Values["Room Number"].Trim());
                        cmd.Parameters.AddWithValue("@t", dlg.Values["Room Type"]);
                        cmd.Parameters.AddWithValue("@c", capacity);
                        cmd.Parameters.AddWithValue("@a", dlg.Values["Operational"] == "Yes");
                        if (room != null) cmd.Parameters.AddWithValue("@id", room.roomID);
                        c.Open(); cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }
                catch (Exception ex) { ShowRoomError("save room", ex); }
            }
        }

        private void DeleteRoom(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count == 0) return;
            Room room = dgvInventory.SelectedRows[0].Tag as Room;
            if (room == null || MessageBox.Show("Delete room " + room.room_number + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using (MySqlConnection c = new MySqlConnection(ConnString))
                using (MySqlCommand cmd = new MySqlCommand("DELETE FROM room WHERE roomID=@id", c))
                {
                    cmd.Parameters.AddWithValue("@id", room.roomID); c.Open(); cmd.ExecuteNonQuery();
                }
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Could not delete the room. It may have scheduled classes.\n" + ex.Message,
                "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void ViewRoomSchedule(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count == 0) return;
            Room room = dgvInventory.SelectedRows[0].Tag as Room;
            if (room == null) return;

            try
            {
                const string query = @"SELECT ts.day_of_week, ts.start_time, ts.end_time,
                        CONCAT(so.subject_code, ' - ', s.title) AS subject_name,
                        CONCAT(sec.program, ' - Year ', sec.year_level, ' - ', sec.section_name) AS section_name,
                        CONCAT(u.first_name, ' ', u.last_name) AS faculty_name,
                        sc.component_type
                    FROM schedule sc
                    JOIN time_slot ts ON ts.slotID=sc.slotID
                    JOIN section sec ON sec.sectionID=sc.sectionID
                    JOIN faculty_load fl ON fl.loadID=sc.loadID
                    JOIN subject_offer so ON so.offerID=fl.offerID
                    JOIN subject s ON s.subjectID=so.subjectID
                    JOIN user_profile up ON up.userProfileID=fl.userProfileID
                    JOIN `user` u ON u.userID=up.userID
                    WHERE sc.roomID=@roomID AND so.semID = COALESCE(NULLIF(@semID, 0),
                        (SELECT semID FROM acad_sem WHERE is_available=1
                         ORDER BY school_year DESC, semester LIMIT 1))
                    ORDER BY FIELD(ts.day_of_week,'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'), ts.start_time";

                List<RoomScheduleEntry> entries = new List<RoomScheduleEntry>();
                using (MySqlConnection connection = new MySqlConnection(ConnString))
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@roomID", room.roomID);
                    command.Parameters.AddWithValue("@semID", SessionManager.SelectedSemID);
                    connection.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            entries.Add(new RoomScheduleEntry
                            {
                                Day = reader["day_of_week"].ToString(),
                                Start = (TimeSpan)reader["start_time"],
                                End = (TimeSpan)reader["end_time"],
                                Details = reader["subject_name"] + "\n" + reader["section_name"] +
                                    "\n" + reader["faculty_name"] + " · " + reader["component_type"]
                            });
                        }
                    }
                }

                ShowRoomCalendar(room, entries);
            }
            catch (Exception ex) { ShowRoomError("load room schedule", ex); }
        }

        private void ShowRoomCalendar(Room room, List<RoomScheduleEntry> entries)
        {
            string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
            Form calendar = new Form
            {
                Text = "Room Schedule — " + room.room_number,
                StartPosition = FormStartPosition.CenterParent,
                Size = new Size(1250, 780),
                MinimumSize = new Size(950, 620),
                BackColor = Color.FromArgb(244, 247, 245),
                Font = new Font("Segoe UI", 9.5F)
            };

            Label heading = new Label
            {
                Dock = DockStyle.Top,
                Height = 72,
                Padding = new Padding(20, 12, 12, 8),
                Text = "Room " + room.room_number + "  ·  " + room.room_type + "\nMonday to Saturday  ·  7:00 AM to 9:30 PM",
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
                RowTemplate = { Height = 62 },
                DefaultCellStyle = { WrapMode = DataGridViewTriState.True, Alignment = DataGridViewContentAlignment.MiddleCenter, Padding = new Padding(5) },
                ColumnHeadersDefaultCellStyle = { BackColor = Theme.PrimaryDark, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleCenter },
                EnableHeadersVisualStyles = false
            };
            grid.Columns.Add("time", "Time");
            grid.Columns[0].FillWeight = 65;
            foreach (string day in days) grid.Columns.Add(day, day);

            List<RoomCalendarSlot> slots = new List<RoomCalendarSlot>();
            for (TimeSpan start = TimeSpan.FromHours(7); start < TimeSpan.FromHours(12); start += TimeSpan.FromHours(1))
            {
                slots.Add(new RoomCalendarSlot { Start = start, End = start.Add(TimeSpan.FromHours(1)) });
            }
            slots.Add(new RoomCalendarSlot { Start = TimeSpan.FromHours(12), End = TimeSpan.FromHours(12.5) });
            for (TimeSpan start = TimeSpan.FromHours(12.5); start < TimeSpan.FromHours(21.5); start += TimeSpan.FromHours(1))
            {
                slots.Add(new RoomCalendarSlot { Start = start, End = start.Add(TimeSpan.FromHours(1)) });
            }

            foreach (RoomCalendarSlot slot in slots)
            {
                DateTime start = DateTime.Today.Add(slot.Start);
                DateTime end = DateTime.Today.Add(slot.End);
                int rowIndex = grid.Rows.Add(start.ToString("h:mm tt") + " – " + end.ToString("h:mm tt"));
                grid.Rows[rowIndex].DefaultCellStyle.BackColor = rowIndex % 2 == 0 ? Color.White : Color.FromArgb(249, 252, 250);
            }

            foreach (RoomScheduleEntry entry in entries)
            {
                int dayIndex = Array.IndexOf(days, entry.Day);
                if (dayIndex < 0) continue;
                int columnIndex = dayIndex + 1;
                for (int rowIndex = 0; rowIndex < slots.Count; rowIndex++)
                {
                    RoomCalendarSlot slot = slots[rowIndex];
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
            calendar.ShowDialog(FindForm());
        }

        private sealed class RoomScheduleEntry
        {
            public string Day { get; set; }
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
            public string Details { get; set; }
        }

        private sealed class RoomCalendarSlot
        {
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
        }

        private void UpdateButtons()
        {
            Room room = dgvInventory.SelectedRows.Count == 0 ? null : dgvInventory.SelectedRows[0].Tag as Room;
            SetRoomActionState(_edit, room != null);
            SetRoomActionState(_delete, room != null);
            SetRoomActionState(_viewSchedule, room != null);
        }

        private void SetRoomActionState(Button button, bool enabled)
        {
            button.Enabled = enabled;
            button.BackColor = enabled ? Theme.Primary : Color.FromArgb(229, 233, 231);
            button.ForeColor = enabled ? Color.White : Theme.TextSecondary;
            button.Cursor = enabled ? Cursors.Hand : Cursors.Default;
        }

        private static void ShowRoomError(string action, Exception ex)
        {
            MessageBox.Show("Could not " + action + ":\n" + ex.Message,
                "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


    }
}
