using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Facilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSchedules : UserControl
    {
        private readonly SchedulingContext _schedules = new SchedulingContext();
        private readonly FacultyLoadingContext _faculty = new FacultyLoadingContext();
        private readonly SubjectOfferingContext _offerings = new SubjectOfferingContext();
        private readonly FacilityContext _facilities = new FacilityContext();
        private readonly TextBox _search;
        private readonly TextBox _scheduleSearch;
        private readonly ComboBox _blockFilter;
        private readonly Button _editButton;
        private readonly Button _deleteButton;
        private readonly Button _addBlockSlotsButton;
        private readonly Label _semesterLabel;
        private readonly Timer _refreshTimer = new Timer();
        private readonly HashSet<string> _selectedDays =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool _syncingDayFilter;
        private List<SchedulingContext.ScheduleViewRow> _rows =
            new List<SchedulingContext.ScheduleViewRow>();
        private int _semID;

        public frmSchedules()
        {
            InitializeComponent();
            _search = txtSearch;
            _scheduleSearch = txtScheduleSearch;
            _blockFilter = cmbBlockFilter;
            _editButton = btnEditSchedule;
            _deleteButton = btnDeleteSchedule;
            _addBlockSlotsButton = btnAddBlockSlots;
            _semesterLabel = lblScheduleSemester;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            ConfigureToolbar();
            LoadActiveSemester();
            _refreshTimer.Interval = 30000;
            _refreshTimer.Tick += (s, e) => RefreshSchedules();
            _refreshTimer.Start();
            Disposed += (s, e) => _refreshTimer.Dispose();

        }

        private void ConfigureToolbar()
        {
            cmbDay.Items.Clear();
            cmbDay.Items.Add("All Days");
            foreach (string day in _facilities.GetTimeSlots().Select(x => x.dayOfweek).Distinct())
                cmbDay.Items.Add(day);
            cmbDay.SelectedIndexChanged += DayFilterSelectionChanged;
            if (cmbDay.Items.Count > 0) cmbDay.SelectedIndex = 0;

            _search.TextChanged += (s, e) => ApplyFilters();
            _scheduleSearch.TextChanged += (s, e) => ApplyFilters();
            txtTime.TextChanged += (s, e) => ApplyFilters();
            ConfigureMeridiemFilter();
            cmbMeridiem.SelectedIndexChanged += (s, e) => ApplyFilters();
            ConfigureDayButtons();
            _blockFilter.Items.Clear();
            _blockFilter.Items.Add("All Blocks");
            foreach (var section in _faculty.GetSections())
                _blockFilter.Items.Add(section.DisplayName);
            _blockFilter.SelectedIndexChanged += (s, e) => ApplyFilters();
            _blockFilter.SelectedIndex = 0;

            _addBlockSlotsButton.Click += AddBlockSlotsToSelected;
            _editButton.Click += EditSelectedSchedule;
            _deleteButton.Click += DeleteSelectedSchedule;
            dgvSchedules.SelectionChanged += (s, e) => UpdateActionButtons();
            dgvSchedules.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelectedSchedule(s, e); };
        }

        private void ConfigureMeridiemFilter()
        {
            string current = cmbMeridiem.SelectedItem == null
                ? null
                : cmbMeridiem.SelectedItem.ToString();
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
            Button button = sender as Button;
            string day = button == null ? null : button.Tag as string;
            if (string.IsNullOrEmpty(day)) return;

            if (!_selectedDays.Add(day)) _selectedDays.Remove(day);
            _syncingDayFilter = true;
            if (cmbDay.Items.Count > 0) cmbDay.SelectedIndex = 0;
            _syncingDayFilter = false;
            UpdateDayButtonStyles();
            ApplyFilters();
        }

        private void DayFilterSelectionChanged(object sender, EventArgs e)
        {
            if (!_syncingDayFilter &&
                string.Equals(cmbDay.SelectedItem as string, "All Days", StringComparison.OrdinalIgnoreCase))
            {
                _selectedDays.Clear();
                UpdateDayButtonStyles();
            }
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
            button.BackColor = selected
                ? Color.FromArgb(27, 94, 58)
                : Color.FromArgb(37, 179, 121);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9.5F,
                selected ? FontStyle.Bold : FontStyle.Bold);
        }

        private void LoadActiveSemester()
        {
            List<SubjectOfferingContext.AcademicSemester> semesters = _offerings.GetAvailableSemesters();
            if (semesters.Count == 0)
            {
                _semID = 0;
                _semesterLabel.Text = "No available academic semester";
                btnNewSched.Text = "+ Create Semester";
                btnNewSched.Enabled = true;
                dgvSchedules.Rows.Clear();
                UpdateActionButtons();
                return;
            }
            _semID = semesters[0].SemID;
            _semesterLabel.Text = "Semester: " + semesters[0].DisplayName;
            btnNewSched.Text = "+ Create Schedule";
            btnNewSched.Enabled = true;
            LoadScheduleRows();
        }

        private void RefreshSchedules()
        {
            LoadActiveSemester();
        }

        private void LoadScheduleRows()
        {
            if (_semID <= 0) return;
            _rows = _schedules.GetScheduleRows(_semID);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_semID <= 0 || cmbDay.SelectedItem == null || _blockFilter.SelectedItem == null) return;
            string day = cmbDay.SelectedItem.ToString();
            string block = _blockFilter.SelectedItem.ToString();
            string search = _search.Text.Trim();
            string scheduleSearch = _scheduleSearch.Text.Trim();
            string timeSearch = txtTime.Text.Trim();
            string meridiem = cmbMeridiem.SelectedItem == null
                ? "All"
                : cmbMeridiem.SelectedItem.ToString();
            int? selectedScheduleID = dgvSchedules.SelectedRows.Count > 0
                ? (dgvSchedules.SelectedRows[0].Tag as SchedulingContext.ScheduleViewRow)?.ScheduleID
                : (int?)null;
            dgvSchedules.Rows.Clear();

            foreach (SchedulingContext.ScheduleViewRow row in _rows)
            {
                if (_selectedDays.Count > 0 && !MatchesDays(row.Day))
                    continue;
                if (_selectedDays.Count == 0 && day != "All Days" && !MatchesDay(row.Day, day))
                    continue;
                if (block != "All Blocks" && !string.Equals(block, row.Section, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (timeSearch.Length > 0 &&
                    row.Time.IndexOf(timeSearch, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                if (meridiem != "All" &&
                    row.Time.IndexOf(meridiem, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                if (!MatchesSearch(row, search) || !MatchesSearch(row, scheduleSearch))
                    continue;

                int index = dgvSchedules.Rows.Add(row.Day, row.Time, row.Subject,
                    row.Section, row.Faculty, row.Room, row.Component + " - Clear");
                dgvSchedules.Rows[index].Tag = row;
            }
            RestoreSelectedRow(selectedScheduleID);
            UpdateActionButtons();
        }

        private bool MatchesSearch(SchedulingContext.ScheduleViewRow row, string search)
        {
            if (string.IsNullOrEmpty(search)) return true;
            string searchable = row.Subject + " " + row.Section + " " + row.Faculty + " " +
                row.Room + " " + row.Day;
            return searchable.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool MatchesDays(string scheduleDays)
        {
            foreach (string selectedDay in _selectedDays)
            {
                if (MatchesDay(scheduleDays, selectedDay)) return true;
            }
            return false;
        }

        private bool MatchesDay(string scheduleDays, string selectedDay)
        {
            if (string.IsNullOrWhiteSpace(scheduleDays) || string.IsNullOrWhiteSpace(selectedDay))
                return false;

            string value = scheduleDays.Trim();
            if (value.IndexOf(selectedDay, StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            string compact = new string(value
                .Where(char.IsLetter)
                .Select(char.ToUpperInvariant)
                .ToArray());
            string[] tokens = value.ToUpperInvariant().Split(
                new[] { ' ', '/', ',', ';', '-', '|' }, StringSplitOptions.RemoveEmptyEntries);
            string dayCode = selectedDay.Substring(0, 1).ToUpperInvariant();

            switch (selectedDay.ToUpperInvariant())
            {
                case "MONDAY": return compact.Contains("M") || tokens.Contains("M");
                case "WEDNESDAY": return compact.Contains("W") || tokens.Contains("W");
                case "FRIDAY": return compact.Contains("F") || tokens.Contains("F");
                case "SATURDAY": return compact == "SAT" || compact == "S" || tokens.Contains("SAT");
                case "TUESDAY":
                    return compact == "T" || compact.Contains("TTH") || tokens.Contains("T");
                case "THURSDAY":
                    return compact == "TH" || compact.Contains("TTH") || tokens.Contains("TH");
                default: return compact.Contains(dayCode) || tokens.Contains(dayCode);
            }
        }

        private void RestoreSelectedRow(int? scheduleID)
        {
            if (!scheduleID.HasValue) return;
            foreach (DataGridViewRow gridRow in dgvSchedules.Rows)
            {
                SchedulingContext.ScheduleViewRow row =
                    gridRow.Tag as SchedulingContext.ScheduleViewRow;
                if (row != null && row.ScheduleID == scheduleID.Value)
                {
                    gridRow.Selected = true;
                    dgvSchedules.CurrentCell = gridRow.Cells[0];
                    break;
                }
            }
        }

        private void btnNewSched_Click(object sender, EventArgs e)
        {
            if (_semID <= 0)
            {
                using (SampleEntryDialog semesterDialog = new SampleEntryDialog("Create Academic Semester", new[]
                {
                    ("School Year", "", (string[])null),
                    ("Semester", "1st Semester", new[] { "1st Semester", "2nd Semester", "Summer" })
                }))
                {
                    if (semesterDialog.ShowDialog(this) != DialogResult.OK) return;
                    if (_offerings.AddAcademicSemester(semesterDialog.Values["School Year"], semesterDialog.Values["Semester"]))
                    {
                        LoadActiveSemester();
                        ResetFiltersAndReload();
                    }
                }
                return;
            }
            var faculty = _faculty.GetFacultyMembers();
            var offerings = _faculty.GetAvailableOfferings(_semID);
            var sections = _faculty.GetSections();
            var rooms = _faculty.GetAvailableRooms();
            var slots = _faculty.GetTimeSlots();
            if (faculty.Count == 0 || offerings.Count == 0 || sections.Count == 0 ||
                rooms.Count == 0 || slots.Count == 0)
            {
                MessageBox.Show("Configure faculty, subject offerings, blocks/sections, available rooms, and time slots first.",
                    "Missing Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] facultyOptions = faculty.ConvertAll(x => x.DisplayName).ToArray();
            string[] offeringOptions = offerings.ConvertAll(x => x.DisplayName).ToArray();
            string[] sectionOptions = sections.ConvertAll(x => x.DisplayName).ToArray();
            string[] roomOptions = rooms.ConvertAll(x => x.DisplayName).ToArray();
            string[] slotOptions = slots.ConvertAll(x => x.DisplayName).ToArray();
            using (SampleEntryDialog dlg = new SampleEntryDialog("Create Schedule for a Block / Section", new[]
            {
                ("Faculty", facultyOptions[0], facultyOptions),
                ("Subject", offeringOptions[0], offeringOptions),
                ("Block / Section", sectionOptions[0], sectionOptions),
                ("Room", roomOptions[0], roomOptions),
                ("Day / Time Slot", slotOptions[0], slotOptions),
                ("Component", "Lecture", new[] { "Lecture", "Laboratory" })
            }))
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var f = faculty.Find(x => x.DisplayName == dlg.Values["Faculty"]);
                var o = offerings.Find(x => x.DisplayName == dlg.Values["Subject"]);
                var sec = sections.Find(x => x.DisplayName == dlg.Values["Block / Section"]);
                var room = rooms.Find(x => x.DisplayName == dlg.Values["Room"]);
                var slot = slots.Find(x => x.DisplayName == dlg.Values["Day / Time Slot"]);
                if (f == null || o == null || sec == null || room == null || slot == null)
                {
                    MessageBox.Show("Select valid schedule details.", "Invalid Schedule",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_faculty.AssignFaculty(f.UserProfileID, o.OfferID, sec.SectionID,
                    room.RoomID, slot.SlotID, dlg.Values["Component"]))
                {
                    ResetFiltersAndReload();
                    MessageBox.Show("Schedule created successfully.", "Schedule Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void AddBlockSlotsToSelected(object sender, EventArgs e)
        {
            if (dgvSchedules.SelectedRows.Count == 0) return;
            SchedulingContext.ScheduleViewRow row =
                dgvSchedules.SelectedRows[0].Tag as SchedulingContext.ScheduleViewRow;
            if (row == null) return;

            var existing = _schedules.GetSchedules().FindAll(x => x.loadID == row.LoadID)
                .ConvertAll(x => x.slotID);
            var slots = _faculty.GetTimeSlots();
            var candidates = slots.FindAll(x => !existing.Contains(x.SlotID));
            if (candidates.Count == 0)
            {
                MessageBox.Show("This block already uses every configured time slot for the selected class.",
                    "No Additional Slots", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (Form dialog = new Form())
            using (CheckedListBox list = new CheckedListBox())
            using (Button save = new Button())
            using (Button cancel = new Button())
            {
                dialog.Text = "Add Time Slots to Block";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(440, 430);
                Label heading = new Label {
                    Text = row.Subject + " - " + row.Section + Environment.NewLine +
                        "Select additional class meetings:",
                    Dock = DockStyle.Top, Height = 48, Padding = new Padding(10),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                list.Dock = DockStyle.Fill;
                list.CheckOnClick = true;
                list.Font = new Font("Segoe UI", 9F);
                foreach (var slot in candidates) list.Items.Add(slot.DisplayName);

                FlowLayoutPanel buttons = new FlowLayoutPanel {
                    Dock = DockStyle.Bottom, Height = 48, FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(5)
                };
                save.Text = "Add Slots";
                save.DialogResult = DialogResult.OK;
                save.Width = 95;
                cancel.Text = "Cancel";
                cancel.DialogResult = DialogResult.Cancel;
                cancel.Width = 85;
                buttons.Controls.Add(save);
                buttons.Controls.Add(cancel);
                dialog.Controls.Add(list);
                dialog.Controls.Add(buttons);
                dialog.Controls.Add(heading);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;

                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                List<int> slotIDs = new List<int>();
                foreach (object item in list.CheckedItems)
                {
                    var slot = candidates.Find(x => x.DisplayName == item.ToString());
                    if (slot != null) slotIDs.Add(slot.SlotID);
                }
                if (_schedules.AddBlockSlots(row.LoadID, row.RoomID, row.SectionID,
                    row.Component, slotIDs))
                    ResetFiltersAndReload();
            }
        }

        private void EditSelectedSchedule(object sender, EventArgs e)
        {
            if (dgvSchedules.SelectedRows.Count == 0) return;
            SchedulingContext.ScheduleViewRow row =
                dgvSchedules.SelectedRows[0].Tag as SchedulingContext.ScheduleViewRow;
            if (row == null) return;

            List<Room> rooms = _facilities.GetRooms();
            var faculty = _faculty.GetFacultyMembers();
            var offerings = _faculty.GetAvailableOfferings(_semID);
            var sections = _faculty.GetSections();
            var slots = _faculty.GetTimeSlots();
            if (rooms.Count == 0 || faculty.Count == 0 || offerings.Count == 0 ||
                sections.Count == 0 || slots.Count == 0) return;

            string[] roomOptions = rooms.ConvertAll(x => x.room_number + " - " + x.room_type).ToArray();
            string[] facultyOptions = faculty.ConvertAll(x => x.DisplayName).ToArray();
            string[] offerOptions = offerings.ConvertAll(x => x.DisplayName).ToArray();
            string[] sectionOptions = sections.ConvertAll(x => x.DisplayName).ToArray();
            string[] slotOptions = slots.ConvertAll(x => x.DisplayName).ToArray();
            Room oldRoom = rooms.Find(x => x.roomID == row.RoomID);
            var oldFaculty = faculty.Find(x => x.UserProfileID == row.UserProfileID);
            var oldOffer = offerings.Find(x => x.OfferID == row.OfferID);
            var oldSection = sections.Find(x => x.SectionID == row.SectionID);
            var oldSlot = slots.Find(x => x.SlotID == row.SlotID);
            string roomDefault = oldRoom == null ? roomOptions[0] : oldRoom.room_number + " - " + oldRoom.room_type;
            string sectionDefault = oldSection == null ? sectionOptions[0] : oldSection.DisplayName;
            string slotDefault = oldSlot == null ? slotOptions[0] : oldSlot.DisplayName;
            string facultyDefault = oldFaculty == null ? facultyOptions[0] : oldFaculty.DisplayName;
            string offerDefault = oldOffer == null ? offerOptions[0] : oldOffer.DisplayName;

            bool isBlockSchedule = _schedules.GetSchedules().FindAll(x => x.loadID == row.LoadID).Count > 1;
            if (isBlockSchedule)
            {
                using (SampleEntryDialog dlg = new SampleEntryDialog("Edit Block Meeting", new[]
                {
                    ("Room", roomDefault, roomOptions),
                    ("Block / Section", sectionDefault, sectionOptions),
                    ("Day / Time Slot", slotDefault, slotOptions),
                    ("Component", row.Component, new[] { "Lecture", "Laboratory" })
                }))
                {
                    if (dlg.ShowDialog() != DialogResult.OK) return;
                    Room room = rooms.Find(x => x.room_number + " - " + x.room_type == dlg.Values["Room"]);
                    var section = sections.Find(x => x.DisplayName == dlg.Values["Block / Section"]);
                    var slot = slots.Find(x => x.DisplayName == dlg.Values["Day / Time Slot"]);
                    if (room != null && section != null && slot != null &&
                        _schedules.UpdateSchedule(row.ScheduleID, row.UserProfileID, row.OfferID,
                            room.roomID, section.SectionID, slot.SlotID, dlg.Values["Component"]))
                        ResetFiltersAndReload();
                }
                return;
            }

            using (SampleEntryDialog dlg = new SampleEntryDialog("Edit Schedule", new[]
            {
                ("Faculty", facultyDefault, facultyOptions),
                ("Subject", offerDefault, offerOptions),
                ("Room", roomDefault, roomOptions),
                ("Block / Section", sectionDefault, sectionOptions),
                ("Day / Time Slot", slotDefault, slotOptions),
                ("Component", row.Component, new[] { "Lecture", "Laboratory" })
            }))
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var selectedFaculty = faculty.Find(x => x.DisplayName == dlg.Values["Faculty"]);
                var selectedOffer = offerings.Find(x => x.DisplayName == dlg.Values["Subject"]);
                Room room = rooms.Find(x => x.room_number + " - " + x.room_type == dlg.Values["Room"]);
                var section = sections.Find(x => x.DisplayName == dlg.Values["Block / Section"]);
                var slot = slots.Find(x => x.DisplayName == dlg.Values["Day / Time Slot"]);
                if (selectedFaculty == null || selectedOffer == null || room == null || section == null || slot == null)
                    return;
                if (_schedules.UpdateSchedule(row.ScheduleID, selectedFaculty.UserProfileID,
                    selectedOffer.OfferID, room.roomID, section.SectionID, slot.SlotID,
                    dlg.Values["Component"]))
                    ResetFiltersAndReload();
            }
        }
        private void DeleteSelectedSchedule(object sender, EventArgs e)
        {
            if (dgvSchedules.SelectedRows.Count == 0) return;
            SchedulingContext.ScheduleViewRow row =
                dgvSchedules.SelectedRows[0].Tag as SchedulingContext.ScheduleViewRow;
            if (row == null) return;
            if (MessageBox.Show("Delete " + row.Subject + " for " + row.Section + "?",
                "Confirm Schedule Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            if (_schedules.DeleteSchedule(row.ScheduleID)) ResetFiltersAndReload();
        }

        private void ResetFiltersAndReload()
        {
            if (cmbDay.Items.Count > 0) cmbDay.SelectedIndex = 0;
            if (_blockFilter.Items.Count > 0) _blockFilter.SelectedIndex = 0;
            _search.Clear();
            _scheduleSearch.Clear();
            txtTime.Clear();
            cmbMeridiem.SelectedIndex = 0;
            _selectedDays.Clear();
            UpdateDayButtonStyles();
            LoadScheduleRows();
        }

        private void UpdateActionButtons()
        {
            bool selected = dgvSchedules.SelectedRows.Count > 0 && _semID > 0;
            SetActionButtonState(_addBlockSlotsButton, selected);
            SetActionButtonState(_editButton, selected);
            SetActionButtonState(_deleteButton, selected);
        }

        private void SetActionButtonState(Button button, bool enabled)
        {
            button.Enabled = enabled;
            button.BackColor = enabled ? btnNewSched.BackColor : Color.FromArgb(229, 233, 231);
            button.ForeColor = enabled ? btnNewSched.ForeColor : Theme.TextSecondary;
            button.Cursor = enabled ? Cursors.Hand : Cursors.Default;
        }

        private void frmSchedules_Load(object sender, EventArgs e)
        {
            ConfigureMeridiemFilter();
        }
    }
}
