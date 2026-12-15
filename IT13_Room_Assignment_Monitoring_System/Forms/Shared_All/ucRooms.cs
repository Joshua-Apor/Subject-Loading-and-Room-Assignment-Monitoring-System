using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Facilities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucRooms : UserControl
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

        public ucRooms()
        {
            InitializeComponent();
            _edit = btnEditRoom;
            _delete = btnDeleteRoom;
            _viewSchedule = btnViewSchedule;

            _edit.Click += EditRoom;
            _delete.Click += DeleteRoom;
            _viewSchedule.Click += ViewRoomSchedule;
            dgvInventory.SelectionChanged += (s, e) => UpdateButtons();
            txtRoomSearch.TextChanged += (s, e) => ApplyRoomSearch();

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
                ApplyRoomSearch();
                UpdateButtons();
            }
            finally { _loading = false; }
        }

        private void ApplyRoomSearch()
        {
            string query = (txtRoomSearch.Text ?? string.Empty).Trim();
            dgvInventory.CurrentCell = null;
            dgvInventory.ClearSelection();
            foreach (DataGridViewRow row in dgvInventory.Rows)
            {
                Room room = row.Tag as Room;
                if (room == null) continue;
                string searchable = string.Join(" ", room.room_number, room.room_type,
                    room.capacity.ToString(), room.is_available ? "Yes Operational" : "No Not operational");
                row.Visible = query.Length == 0 || searchable.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }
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
                        c.Open();
                        int affectedRows = cmd.ExecuteNonQuery();
                        if (room != null && affectedRows == 0)
                        {
                            using (MySqlCommand check = new MySqlCommand("SELECT COUNT(*) FROM room WHERE roomID=@id", c))
                            {
                                check.Parameters.AddWithValue("@id", room.roomID);
                                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                                    throw new InvalidOperationException("This room no longer exists. Refresh the room list and try again.");
                            }
                        }
                    }
                    LoadData();
                    MessageBox.Show(room == null ? "Room added successfully." : "Room updated successfully.",
                        "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    MessageBox.Show("A room with that room number already exists. Enter a different room number.",
                        "Duplicate Room Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    cmd.Parameters.AddWithValue("@id", room.roomID);
                    c.Open();
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        using (MySqlCommand check = new MySqlCommand("SELECT COUNT(*) FROM room WHERE roomID=@id", c))
                        {
                            check.Parameters.AddWithValue("@id", room.roomID);
                            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("The room was not deleted. Refresh the room list and try again.");
                            else
                                throw new InvalidOperationException("This room no longer exists. Refresh the room list and try again.");
                        }
                    }
                }
                LoadData();
                MessageBox.Show("Room deleted successfully.", "Room Management",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the room. It may have scheduled classes.\n" + ex.Message,
                "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ViewRoomSchedule(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count == 0) return;
            Room room = dgvInventory.SelectedRows[0].Tag as Room;
            if (room == null) return;

            try
            {
                const string query = @"SELECT m.day_of_week, m.start_time, m.end_time,
                        CONCAT(so.subject_code, ' - ', s.title) AS subject_name,
                        COALESCE(CONCAT(u.first_name, ' ', u.last_name), 'Faculty not assigned') AS faculty_name,
                        m.component_type
                    FROM offering_meeting m
                    JOIN subject_offer so ON so.offerID=m.offerID
                    JOIN subject s ON s.subjectID=so.subjectID
                    LEFT JOIN faculty_load fl ON fl.offerID=m.offerID AND fl.approval_status='Approved'
                    LEFT JOIN schedule sc ON sc.meetingID=m.meetingID AND sc.loadID=fl.loadID
                    LEFT JOIN user_profile up ON up.userProfileID=fl.userProfileID
                    LEFT JOIN `user` u ON u.userID=up.userID
                    WHERE m.roomID=@roomID AND so.semID = COALESCE(NULLIF(@semID, 0),
                        (SELECT semID FROM acad_sem WHERE is_available=1
                         ORDER BY school_year DESC, semester LIMIT 1))
                    ORDER BY FIELD(m.day_of_week,'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'), m.start_time";

                var entries = new List<ScheduleCalendarDialog.ScheduleSlotEntry>();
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
                            entries.Add(new ScheduleCalendarDialog.ScheduleSlotEntry
                            {
                                Day = reader["day_of_week"].ToString(),
                                Start = (TimeSpan)reader["start_time"],
                                End = (TimeSpan)reader["end_time"],
                                Details = reader["subject_name"] + " (" + reader["component_type"] + ")\n" + reader["faculty_name"]
                            });
                        }
                    }
                }

                ScheduleCalendarDialog.ShowSchedule(
                    FindForm(),
                    "Room Schedule — " + room.room_number,
                    "Room " + room.room_number + "  ·  " + room.room_type + "\nMonday to Saturday  ·  7:00 AM to 9:30 PM",
                    entries);
            }
            catch (Exception ex) { ShowRoomError("load room schedule", ex); }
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
            button.BackColor = enabled ? Theme.Primary : System.Drawing.Color.FromArgb(229, 233, 231);
            button.ForeColor = enabled ? System.Drawing.Color.White : Theme.TextSecondary;
            button.Cursor = enabled ? Cursors.Hand : Cursors.Default;
        }

        private static void ShowRoomError(string action, Exception ex)
        {
            MessageBox.Show("Could not " + action + ":\n" + ex.Message,
                "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
