
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using IT13_Room_Assignment_Monitoring_System.Models.Facilities;
using IT13_Room_Assignment_Monitoring_System.Models.Subject;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucSubjectOfferings : UserControl
    {
        private const string SearchPlaceholder = "Search title, faculty, or room...";

        private readonly SubjectOfferingContext offeringContext = new SubjectOfferingContext();
        private readonly SubjectContext subjectContext = new SubjectContext();
        private readonly FacilityContext facilityContext = new FacilityContext();
        private readonly FacultyLoadingContext facultyContext = new FacultyLoadingContext();

        private readonly List<OfferingRowItem> _allOfferings = new List<OfferingRowItem>();

        private sealed class OfferingRowItem
        {
            public int OfferID { get; set; }
            public int SemID { get; set; }
            public string SemesterDisplay { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public string Room { get; set; }
            public string Time { get; set; }
            public string LectureTime { get; set; }
            public string LectureRoom { get; set; }
            public string LectureDays { get; set; }
            public string LaboratoryTime { get; set; }
            public string LaboratoryRoom { get; set; }
            public string LaboratoryDays { get; set; }
            public string Faculty { get; set; }
            public string FacultyAssignmentStatus { get; set; }
            public string Description { get; set; }
            public string Department { get; set; }
            public string Category { get; set; }
            public string Program { get; set; }
            public int LectureUnit { get; set; }
            public int LabUnit { get; set; }
        }

        public ucSubjectOfferings()
        {
            InitializeComponent();

            btnAddOffering.Click += btnAddOffering_Click;
            btnView.Click += btnView_Click;
            btnEdit.Click += btnEdit_Click;
            btnAssignFaculty.Click += btnAssignFaculty_Click;
            cmbAssignmentStatus.Items.AddRange(new object[] { "All Offerings", "Unassigned", "Pending Acceptance", "Assigned" });
            cmbAssignmentStatus.SelectedIndex = 0;
            cmbAssignmentStatus.SelectedIndexChanged += (s, e) => ApplySearchFilter();
            dgvOfferings.SelectionChanged += (s, e) => UpdateActionButtonState();
            VisibleChanged += (s, e) => { if (Visible) LoadOfferings(); };

            SetupSearchBox();
            LoadOfferings();
        }

        private void SetupSearchBox()
        {
            txtSearch.Text = SearchPlaceholder;
            txtSearch.ForeColor = Color.FromArgb(95, 118, 107);

            txtSearch.Enter += (s, e) =>
            {
                if (txtSearch.Text == SearchPlaceholder)
                {
                    txtSearch.Text = string.Empty;
                    txtSearch.ForeColor = Color.FromArgb(20, 38, 30);
                }
            };

            txtSearch.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = SearchPlaceholder;
                    txtSearch.ForeColor = Color.FromArgb(95, 118, 107);
                }
            };

            txtSearch.TextChanged += (s, e) => ApplySearchFilter();
        }

        private void LoadOfferings()
        {
            _allOfferings.Clear();

            List<SubjectOfferingContext.AcademicSemester> semesters =
                offeringContext.GetAvailableSemesters();

            foreach (SubjectOfferingContext.AcademicSemester semester in semesters)
            {
                List<SubjectOfferingContext.SubjectOffering> offerings =
                    offeringContext.GetAllOfferings(semester.SemID);

                foreach (SubjectOfferingContext.SubjectOffering offering in offerings)
                {
                    _allOfferings.Add(new OfferingRowItem
                    {
                        OfferID = offering.OfferID,
                        SemID = semester.SemID,
                        SemesterDisplay = semester.DisplayName,
                        SubjectCode = offering.SubjectCode.ToString(),
                        SubjectTitle = offering.SubjectTitle ?? string.Empty,
                        Room = offering.Room ?? string.Empty,
                        Time = offering.Time ?? string.Empty,
                        LectureTime = offering.LectureTime ?? string.Empty,
                        LectureRoom = offering.LectureRoom ?? string.Empty,
                        LectureDays = offering.LectureDays ?? string.Empty,
                        LaboratoryTime = offering.LaboratoryTime ?? string.Empty,
                        LaboratoryRoom = offering.LaboratoryRoom ?? string.Empty,
                        LaboratoryDays = offering.LaboratoryDays ?? string.Empty,
                        Faculty = string.IsNullOrWhiteSpace(offering.Faculty) ? "Unassigned" : offering.Faculty,
                        FacultyAssignmentStatus = offering.FacultyAssignmentStatus,
                        Description = offering.Description ?? string.Empty,
                        Department = offering.Department ?? string.Empty,
                        Category = offering.Category ?? string.Empty,
                        Program = offering.Program ?? string.Empty,
                        LectureUnit = offering.LectureUnit,
                        LabUnit = offering.LabUnit
                    });
                }
            }

            ApplySearchFilter();
        }

        private void ApplySearchFilter()
        {
            string query = txtSearch.Text.Trim();
            bool hasFilter = !string.IsNullOrEmpty(query) &&
                             !query.Equals(SearchPlaceholder, StringComparison.OrdinalIgnoreCase);

            IEnumerable<OfferingRowItem> filtered = _allOfferings;

            string assignmentStatus = cmbAssignmentStatus.SelectedItem as string;
            if (assignmentStatus == "Unassigned")
                filtered = filtered.Where(o => o.FacultyAssignmentStatus == "Unassigned");
            else if (assignmentStatus == "Pending Acceptance")
                filtered = filtered.Where(o => o.FacultyAssignmentStatus == "Pending");
            else if (assignmentStatus == "Assigned")
                filtered = filtered.Where(o => o.FacultyAssignmentStatus == "Approved");

            if (hasFilter)
            {
                string term = query.ToLowerInvariant();
                filtered = filtered.Where(o =>
                    (o.SubjectCode != null && o.SubjectCode.ToLowerInvariant().Contains(term)) ||
                    (o.SubjectTitle != null && o.SubjectTitle.ToLowerInvariant().Contains(term)) ||
                    (o.Room != null && o.Room.ToLowerInvariant().Contains(term)) ||
                    (o.Faculty != null && o.Faculty.ToLowerInvariant().Contains(term)));
            }

            dgvOfferings.Rows.Clear();
            foreach (OfferingRowItem item in filtered)
            {
                dgvOfferings.Rows.Add(
                    item.OfferID,
                    item.SubjectCode,
                    item.SubjectTitle,
                    item.Room,
                    item.FacultyAssignmentStatus == "Pending"
                        ? "Pending acceptance: " + item.Faculty
                        : item.Faculty
                );
            }
            UpdateActionButtonState();
        }

        private void UpdateActionButtonState()
        {
            bool isReadOnly = SessionManager.IsViewingHistoricalSemester;
            bool hasSelection = dgvOfferings.SelectedRows.Count > 0;
            OfferingRowItem item = hasSelection
                ? _allOfferings.FirstOrDefault(x => x.OfferID ==
                    Convert.ToInt32(dgvOfferings.SelectedRows[0].Cells["offerID"].Value))
                : null;

            btnAddOffering.Enabled = !isReadOnly;
            btnView.Enabled = hasSelection;
            btnEdit.Enabled = hasSelection && !isReadOnly;
            btnRemoveOffering.Enabled = hasSelection && !isReadOnly;
            btnAssignFaculty.Enabled = item != null &&
                item.FacultyAssignmentStatus == "Unassigned" && !isReadOnly;
        }

        private void btnAssignFaculty_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsViewingHistoricalSemester) return;
            if (dgvOfferings.SelectedRows.Count == 0) return;

            int offerID = Convert.ToInt32(dgvOfferings.SelectedRows[0].Cells["offerID"].Value);
            OfferingRowItem offering = _allOfferings.FirstOrDefault(x => x.OfferID == offerID);
            if (offering == null || offering.FacultyAssignmentStatus != "Unassigned")
                return;

            List<FacultyLoadingContext.FacultyOption> faculty = facultyContext.GetFacultyMembers();
            if (faculty.Count == 0)
            {
                MessageBox.Show("Add an active faculty member before assigning an offering.",
                    "No Faculty Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FacultyLoadingContext.FacultyOption selectedFaculty;
            using (var picker = new ucFacultyLoading.SearchableOptionDialog<FacultyLoadingContext.FacultyOption>(
                "Select Faculty Member", faculty, x => x.DisplayName, x => x.DepartmentName,
                facultyContext.GetDepartmentNames(),
                "Subject: " + offering.SubjectTitle + " (" + offering.SubjectCode + ")\r\nDepartment: " +
                (string.IsNullOrWhiteSpace(offering.Department) ? "Not specified" : offering.Department) +
                " | Category: " + (string.IsNullOrWhiteSpace(offering.Category) ? "Not specified" : offering.Category)))
            {
                if (picker.ShowDialog(this) != DialogResult.OK) return;
                selectedFaculty = picker.SelectedOption;
            }

            DialogResult confirmation = MessageBox.Show(this,
                "Send an assignment request for " + offering.SubjectCode + " - " + offering.SubjectTitle + " to " +
                selectedFaculty.FacultyName + " for " + (offering.LectureUnit + offering.LabUnit) + " units?" +
                "\nDepartment: " + (string.IsNullOrWhiteSpace(offering.Department) ? "Not specified" : offering.Department) +
                "\nCategory: " + (string.IsNullOrWhiteSpace(offering.Category) ? "Not specified" : offering.Category) +
                "\n\nThe assignment becomes active only after the faculty member accepts it.",
                "Send Faculty Assignment Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation != DialogResult.Yes) return;

            if (facultyContext.AssignFacultyToOffering(selectedFaculty.UserProfileID, offerID))
            {
                LoadOfferings();
                MessageBox.Show(this, "The assignment request was sent. The offering will be assigned after the faculty member accepts.",
                    "Request Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(this, "The assignment request could not be sent. Refresh the offerings and try again.",
                    "Request Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddOffering_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsViewingHistoricalSemester) return;

            List<SubjectOfferingContext.AcademicSemester> semesters = offeringContext.GetAvailableSemesters();
            if (semesters.Count == 0)
            {
                MessageBox.Show("Select or create an academic semester before adding offerings.",
                    "No Academic Semester", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SubjectOfferingContext.AcademicSemester semester = semesters[0];
            List<Subject> subjects = subjectContext.GetAllSubjects();

            List<Room> rooms = facilityContext.GetRooms();
            rooms.RemoveAll(x => !x.is_available);

            if (subjects.Count == 0 || rooms.Count == 0)
            {
                MessageBox.Show(subjects.Count == 0
                    ? "There are no subjects available to add."
                    : "Add operational rooms before creating an offering.",
                    "Missing Offering Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SubjectOfferingMeetingDialog dlg = new SubjectOfferingMeetingDialog(semester.DisplayName, subjects, rooms))
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                Subject subject = dlg.SelectedSubject;
                if (subject == null) return;

                List<SubjectOfferingContext.OfferingRequest> requests = new List<SubjectOfferingContext.OfferingRequest>
                {
                    new SubjectOfferingContext.OfferingRequest
                    {
                        SubjectID = subject.SubjectID,
                        HasLecture = subject.LectureUnit > 0,
                        HasLaboratory = subject.LabUnit > 0,
                        AutoSelectDays = dlg.AutoSelectDays,
                        LectureRoomType = dlg.LectureRoomType,
                        LaboratoryRoomType = dlg.LaboratoryRoomType,
                        LecturePattern = dlg.LecturePattern,
                        LaboratoryPattern = dlg.LaboratoryPattern
                    }
                };

                if (offeringContext.AddOfferings(semester.SemID, requests))
                {
                    LoadOfferings();
                    MessageBox.Show("Subject offering added successfully.", "Subject Offerings",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(this, "The subject offering could not be created. Check the selected subject, rooms, and schedule, then try again.",
                        "Add Offering Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvOfferings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an offering to view.", "View Offering",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int offerID = Convert.ToInt32(dgvOfferings.SelectedRows[0].Cells["offerID"].Value);
            OfferingRowItem item = _allOfferings.FirstOrDefault(x => x.OfferID == offerID);
            if (item == null) return;

            ScheduleCalendarDialog.ShowForOffering(
                FindForm(),
                item.OfferID,
                item.SubjectCode,
                item.SubjectTitle,
                item.Faculty);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsViewingHistoricalSemester) return;

            if (dgvOfferings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an offering to edit.", "Edit Offering",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int offerID = Convert.ToInt32(
                dgvOfferings.SelectedRows[0].Cells["offerID"].Value);

            OfferingRowItem currentItem =
                _allOfferings.FirstOrDefault(x => x.OfferID == offerID);

            if (currentItem == null)
                return;

            List<MeetingEditRow> meetings = LoadOfferingMeetings(offerID);

            if (meetings.Count == 0)
            {
                MessageBox.Show("No meeting schedule rows were found for this offering.",
                    "Edit Offering", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] dayOptions =
            {
                "Monday", "Tuesday", "Wednesday",
                "Thursday", "Friday", "Saturday"
            };

            var fields = new List<(string Label, string DefaultValue, string[] Options)>();

            for (int i = 0; i < meetings.Count; i++)
            {
                MeetingEditRow m = meetings[i];

                string prefix = meetings.Count > 1
                    ? $"{m.ComponentType} "
                    : string.Empty;

                fields.Add(($"{prefix}Day", m.DayOfWeek, dayOptions));

                fields.Add((
                    $"{prefix}Start Time (HH:mm)",
                    m.StartTime.ToString(@"hh\:mm"),
                    null));

                fields.Add((
                    $"{prefix}End Time (HH:mm)",
                    m.EndTime.ToString(@"hh\:mm"),
                    null));
            }

            using (var dlg = new SampleEntryDialog(
                $"Edit Offering ({currentItem.SubjectCode} - {currentItem.SubjectTitle})",
                fields.ToArray()))
            {
                dlg.SetValidator(vals =>
                {
                    for (int i = 0; i < meetings.Count; i++)
                    {
                        string prefix = meetings.Count > 1
                            ? $"{meetings[i].ComponentType} "
                            : string.Empty;

                        if (!TimeSpan.TryParse(
                                vals[$"{prefix}Start Time (HH:mm)"],
                                out TimeSpan start) ||
                            !TimeSpan.TryParse(
                                vals[$"{prefix}End Time (HH:mm)"],
                                out TimeSpan end))
                        {
                            return $"Invalid time format for {prefix}meeting. Use HH:mm (e.g., 08:00).";
                        }

                        if (end <= start)
                        {
                            return $"{prefix}End Time must be later than Start Time.";
                        }
                    }

                    return null;
                });

                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                for (int i = 0; i < meetings.Count; i++)
                {
                    string prefix = meetings.Count > 1
                        ? $"{meetings[i].ComponentType} "
                        : string.Empty;

                    meetings[i].DayOfWeek = dlg.Values[$"{prefix}Day"];

                    meetings[i].StartTime =
                        TimeSpan.Parse(dlg.Values[$"{prefix}Start Time (HH:mm)"]);

                    meetings[i].EndTime =
                        TimeSpan.Parse(dlg.Values[$"{prefix}End Time (HH:mm)"]);
                }

                if (SaveOfferingMeetings(meetings))
                {
                    LoadOfferings();

                    MessageBox.Show(
                        "Subject offering schedule updated successfully. The assigned rooms were preserved.",
                        "Subject Offerings",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private sealed class MeetingEditRow
        {
            public int MeetingID { get; set; }
            public string ComponentType { get; set; }
            public string DayOfWeek { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
            public int RoomID { get; set; }
        }

        private static List<MeetingEditRow> LoadOfferingMeetings(int offerID)
        {
            var list = new List<MeetingEditRow>();

            using (var conn = new MySqlConnection(MySQLConnection.GetConnectionString()))
            {
                conn.Open();

                const string sql = @"
                    SELECT meetingID, component_type, day_of_week, start_time, end_time, roomID
                    FROM offering_meeting
                    WHERE offerID = @oid
                    ORDER BY FIELD(component_type, 'Lecture', 'Laboratory'), meetingID;";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@oid", offerID);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new MeetingEditRow
                            {
                                MeetingID = r.GetInt32("meetingID"),
                                ComponentType = r.GetString("component_type"),
                                DayOfWeek = r.GetString("day_of_week"),
                                StartTime = r.GetTimeSpan("start_time"),
                                EndTime = r.GetTimeSpan("end_time"),
                                RoomID = r.GetInt32("roomID")
                            });
                        }
                    }
                }
            }

            return list;
        }

        private static bool SaveOfferingMeetings(List<MeetingEditRow> meetings)
        {
            try
            {
                using (var conn = new MySqlConnection(MySQLConnection.GetConnectionString()))
                {
                    conn.Open();

                    using (var tx = conn.BeginTransaction())
                    {
                        foreach (var m in meetings)
                        {
                            const string conflictSql = @"
                                SELECT COUNT(*)
                                FROM offering_meeting
                                WHERE roomID = @rid
                                  AND day_of_week = @day
                                  AND meetingID <> @mid
                                  AND start_time < @end
                                  AND end_time > @start;";

                            using (var chk = new MySqlCommand(conflictSql, conn, tx))
                            {
                                chk.Parameters.AddWithValue("@rid", m.RoomID);
                                chk.Parameters.AddWithValue("@day", m.DayOfWeek);
                                chk.Parameters.AddWithValue("@mid", m.MeetingID);
                                chk.Parameters.AddWithValue("@start", m.StartTime);
                                chk.Parameters.AddWithValue("@end", m.EndTime);

                                if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                                {
                                    tx.Rollback();

                                    MessageBox.Show(
                                        $"Room conflict detected for {m.ComponentType} on {m.DayOfWeek} ({m.StartTime:hh\\:mm} - {m.EndTime:hh\\:mm}). Choose another day or time.",
                                        "Schedule Conflict",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                                    return false;
                                }
                            }

                            const string updateSql = @"
                                UPDATE offering_meeting
                                SET day_of_week = @day,
                                    start_time = @start,
                                    end_time = @end
                                WHERE meetingID = @mid;";

                            using (var upd = new MySqlCommand(updateSql, conn, tx))
                            {
                                upd.Parameters.AddWithValue("@day", m.DayOfWeek);
                                upd.Parameters.AddWithValue("@start", m.StartTime);
                                upd.Parameters.AddWithValue("@end", m.EndTime);
                                upd.Parameters.AddWithValue("@mid", m.MeetingID);

                                upd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to update offering schedule:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private void btnRemoveOffering_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsViewingHistoricalSemester) return;

            if (dgvOfferings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an offering to remove.");
                return;
            }

            int offerID = Convert.ToInt32(
                dgvOfferings.SelectedRows[0].Cells["offerID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this subject offering?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (offeringContext.RemoveOffering(offerID))
                {
                    MessageBox.Show(
                        "Subject offering removed successfully.",
                        "Subject Offerings",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadOfferings();
                }
                else
                {
                    MessageBox.Show(this, "The subject offering could not be removed. Refresh the list and try again.",
                        "Remove Offering Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
