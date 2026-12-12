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
        private readonly Button _assign;
        private readonly FacultyLoadingContext _facultyContext = new FacultyLoadingContext();
        private readonly SubjectOfferingContext _offeringContext = new SubjectOfferingContext();
        private readonly DateTimePicker _date;
        private readonly Label _utilization;
        private bool _loading;
        private static readonly string[] RoomTypes = {
            "Lecture Room", "Computer Laboratory", "Networking Lab",
            "Science Laboratory", "Auditorium", "Conference Room", "Other"
        };

        private sealed class Booking
        {
            public int RoomID { get; set; }
            public int SlotID { get; set; }
            public string Section { get; set; }
        }

        public frmRooms()
        {
            InitializeComponent();
            _edit = btnEditRoom;
            _delete = btnDeleteRoom;
            _assign = btnAssignClass;
            _date = dtpAvailabilityDate;
            _utilization = lblUtilization;

            _edit.Click += EditRoom;
            _delete.Click += DeleteRoom;
            dgvInventory.SelectionChanged += (s, e) => UpdateButtons();
            _date.ValueChanged += (s, e) => LoadData();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            dgvAvailability.Columns.Clear();
            dgvAvailability.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "room", HeaderText = "Room", ReadOnly = true
            });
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
                string day = _date.Value.DayOfWeek.ToString();
                List<TimeSlot> slots = _context.GetTimeSlots()
                    .FindAll(x => string.Equals(x.dayOfweek, day, StringComparison.OrdinalIgnoreCase));
                List<Booking> bookings = GetBookings(day);
                while (dgvAvailability.Columns.Count > 1) dgvAvailability.Columns.RemoveAt(1);
                foreach (TimeSlot slot in slots)
                    dgvAvailability.Columns.Add(new DataGridViewTextBoxColumn {
                        Name = "slot" + slot.slotID,
                        HeaderText = slot.start_time.ToString(@"hh\:mm") + " - " + slot.end_time.ToString(@"hh\:mm"),
                        ReadOnly = true
                    });
                dgvAvailability.Rows.Clear();
                dgvInventory.Rows.Clear();
                int occupied = 0, total = rooms.FindAll(r => r.is_available).Count * slots.Count;
                foreach (Room room in rooms)
                {
                    object[] cells = new object[slots.Count + 1];
                    cells[0] = room.room_number;
                    for (int i = 0; i < slots.Count; i++)
                    {
                        Booking booking = bookings.Find(b => b.RoomID == room.roomID && b.SlotID == slots[i].slotID);
                        cells[i + 1] = !room.is_available ? "Unavailable" :
                            booking == null ? "Available" : booking.Section;
                        if (room.is_available && booking != null) occupied++;
                    }
                    dgvAvailability.Rows.Add(cells);
                    int used = bookings.FindAll(b => b.RoomID == room.roomID).Count;
                    int row = dgvInventory.Rows.Add(room.room_number, room.room_type, room.capacity,
                        room.is_available ? "Yes" : "No",
                        room.is_available ? Math.Max(0, slots.Count - used) + " free / " + used + " booked" : "Unavailable");
                    dgvInventory.Rows[row].Tag = room;
                }
                int percent = total == 0 ? 0 : (int)Math.Round(100.0 * occupied / total);
                _utilization.Text = "Booked slots: " + occupied + " / " + total + " (" + percent + "%)";
                lblCalTitle.Text = "Room Availability - " + day;
                UpdateButtons();
            }
            finally { _loading = false; }
        }

        private List<Booking> GetBookings(string day)
        {
            List<Booking> result = new List<Booking>();
            const string sql = @"SELECT sc.roomID, sc.slotID,
                CONCAT(s.program, ' ', s.year_level, '-', s.section_name) section_name
                FROM schedule sc JOIN section s ON s.sectionID=sc.sectionID
                JOIN time_slot ts ON ts.slotID=sc.slotID
                JOIN faculty_load fl ON fl.loadID=sc.loadID
                JOIN subject_offer so ON so.offerID=fl.offerID
                WHERE ts.day_of_week=@day AND so.semID = COALESCE(NULLIF(@semID, 0), (
                    SELECT semID FROM acad_sem WHERE is_available=1
                    ORDER BY school_year DESC, semester LIMIT 1))";
            try
            {
                using (MySqlConnection c = new MySqlConnection(ConnString))
                using (MySqlCommand cmd = new MySqlCommand(sql, c))
                {
                    cmd.Parameters.AddWithValue("@day", day);
                    cmd.Parameters.AddWithValue("@semID", SessionManager.SelectedSemID);
                    c.Open();
                    using (MySqlDataReader r = cmd.ExecuteReader())
                        while (r.Read()) result.Add(new Booking {
                            RoomID = Convert.ToInt32(r["roomID"]),
                            SlotID = Convert.ToInt32(r["slotID"]),
                            Section = r["section_name"].ToString()
                        });
                }
            }
            catch (Exception ex) { ShowRoomError("load room availability", ex); }
            return result;
        }

        private void btnAddRoom_Click(object sender, EventArgs e) { EditDialog(null); }
        private void EditRoom(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count > 0)
                EditDialog(dgvInventory.SelectedRows[0].Tag as Room);
        }

        private void EditDialog(Room room)
        {
            using (SampleEntryDialog dlg = new SampleEntryDialog(room == null ? "Add Room" : "Edit Room", new[] {
                ("Room Number", room == null ? "" : room.room_number, (string[])null),
                ("Room Type", room == null ? RoomTypes[0] : room.room_type, RoomTypes),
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

        private void UpdateButtons()
        {
            Room room = dgvInventory.SelectedRows.Count == 0 ? null : dgvInventory.SelectedRows[0].Tag as Room;
            SetRoomActionState(_edit, room != null);
            SetRoomActionState(_delete, room != null);
            SetRoomActionState(_assign, room != null && room.is_available);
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

        private void dgvAvailability_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 0 || e.Value == null) return;
            string value = e.Value.ToString();
            e.CellStyle.BackColor = value == "Available" ? Theme.AccentSoft :
                value == "Unavailable" ? Color.Gainsboro : Theme.WarningBg;
            e.CellStyle.ForeColor = value == "Available" ? Theme.PrimaryDark :
                value == "Unavailable" ? Color.DimGray : Theme.WarningText;
        }

        private void btnAssignClass_Click(object sender, EventArgs e)   
        {
            Room room = dgvInventory.SelectedRows.Count == 0 ? null : dgvInventory.SelectedRows[0].Tag as Room;
            if (room == null || !room.is_available) return;
            var semesters = _offeringContext.GetAvailableSemesters();
            if (semesters.Count == 0)
            {
                MessageBox.Show("Configure an available academic semester before assigning a class.",
                    "No Available Semester", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            int semID = semesters[0].SemID;
            var faculty = _facultyContext.GetFacultyMembers();
            var offerings = _facultyContext.GetAvailableOfferings(semID);
            var sections = _facultyContext.GetSections();
            var slots = _facultyContext.GetTimeSlots();
            if (faculty.Count == 0 || offerings.Count == 0 || sections.Count == 0 || slots.Count == 0)
            {
                MessageBox.Show("Configure faculty, subject offerings, sections, and time slots first.",
                    "Missing Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string[] facultyNames = faculty.ConvertAll(x => x.DisplayName).ToArray();
            string[] offeringNames = offerings.ConvertAll(x => x.DisplayName).ToArray();
            string[] sectionNames = sections.ConvertAll(x => x.DisplayName).ToArray();
            string[] slotNames = slots.ConvertAll(x => x.DisplayName).ToArray();
            using (SampleEntryDialog dlg = new SampleEntryDialog("Assign Class to " + room.room_number, new[]
            {
                ("Faculty", facultyNames[0], facultyNames),
                ("Subject", offeringNames[0], offeringNames),
                ("Section", sectionNames[0], sectionNames),
                ("Time Slot", slotNames[0], slotNames),
                ("Component", "Lecture", new[] { "Lecture", "Laboratory" })
            }))
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var selectedFaculty = faculty.Find(x => x.DisplayName == dlg.Values["Faculty"]);
                var selectedOffering = offerings.Find(x => x.DisplayName == dlg.Values["Subject"]);
                var selectedSection = sections.Find(x => x.DisplayName == dlg.Values["Section"]);
                var selectedSlot = slots.Find(x => x.DisplayName == dlg.Values["Time Slot"]);
                if (selectedFaculty == null || selectedOffering == null || selectedSection == null || selectedSlot == null)
                {
                    MessageBox.Show("Select valid assignment details.", "Invalid Assignment",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_facultyContext.AssignFaculty(selectedFaculty.UserProfileID, selectedOffering.OfferID,
                    selectedSection.SectionID, room.roomID, selectedSlot.SlotID, dlg.Values["Component"]))
                {
                    MessageBox.Show("Class assigned to " + room.room_number + ".", "Assignment Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
        }
    }
}
