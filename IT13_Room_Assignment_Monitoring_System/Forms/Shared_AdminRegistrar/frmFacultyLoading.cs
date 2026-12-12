
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmFacultyLoading : UserControl
    {
        private readonly FacultyLoadingContext _facultyContext =
            new FacultyLoadingContext();

        private readonly SubjectOfferingContext _offeringContext =
            new SubjectOfferingContext();

        private int _currentSemID;

        public frmFacultyLoading()
        {
            InitializeComponent();

            AddTeachingHoursColumn();
            AddMaximumUnitsButton();
            LoadFacultyLoading();
        }

        private void AddTeachingHoursColumn()
        {
            if (dgvFacultyLoad.Columns.Contains("colHours"))
                return;

            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();

            column.Name = "colHours";
            column.HeaderText = "Teaching Hours";
            column.Width = 110;
            column.ReadOnly = true;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;

            dgvFacultyLoad.Columns.Add(column);
        }

        private void AddMaximumUnitsButton()
        {
            if (pnlToolbar.Controls.ContainsKey("btnMaxUnits"))
                return;

            Button btnMaxUnits = new Button();

            btnMaxUnits.Name = "btnMaxUnits";
            btnMaxUnits.Text = "Set Max Units";
            btnMaxUnits.Size = new Size(125, btnAssign.Height);
            btnMaxUnits.Location = new Point(
                btnAssign.Left - 135,
                btnAssign.Top
            );

            btnMaxUnits.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaxUnits.Font = btnAssign.Font;
            btnMaxUnits.BackColor = btnAssign.BackColor;
            btnMaxUnits.ForeColor = btnAssign.ForeColor;
            btnMaxUnits.FlatStyle = btnAssign.FlatStyle;
            btnMaxUnits.Cursor = Cursors.Hand;

            btnMaxUnits.Click += btnMaxUnits_Click;

            pnlToolbar.Controls.Add(btnMaxUnits);
            btnMaxUnits.BringToFront();
        }

        private void LoadFacultyLoading()
        {
            List<SubjectOfferingContext.AcademicSemester> semesters =
                _offeringContext.GetAvailableSemesters();

            if (semesters.Count == 0)
            {
                _currentSemID = 0;
                dgvFacultyLoad.Rows.Clear();

                lblInfo.Text = "No available academic semester";

                MessageBox.Show(
                    "There is no available academic semester. Please configure an available academic semester first.",
                    "No Available Academic Semester",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            _currentSemID = semesters[0].SemID;
            lblInfo.Text = "Academic Semester: " + semesters[0].DisplayName;

            LoadFacultyLoads();
        }

        private void LoadFacultyLoads()
        {
            if (_currentSemID <= 0)
                return;

            dgvFacultyLoad.Rows.Clear();

            List<FacultyLoadingContext.FacultyLoadRecord> records =
                _facultyContext.GetFacultyLoads(_currentSemID);

            foreach (FacultyLoadingContext.FacultyLoadRecord record in records)
            {
                int rowIndex = dgvFacultyLoad.Rows.Add(
                    record.FacultyName,
                    record.DepartmentName,
                    record.MaxUnit,
                    record.AssignedUnit,
                    record.Subjects,
                    record.Status,
                    record.TeachingHours.ToString("0.##") + " hrs"
                );

                dgvFacultyLoad.Rows[rowIndex].Tag =
                    record.UserProfileID;
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (_currentSemID <= 0)
            {
                MessageBox.Show(
                    "Please configure an available academic semester first.",
                    "No Academic Semester",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            List<FacultyLoadingContext.FacultyOption> faculty =
                _facultyContext.GetFacultyMembers();

            List<FacultyLoadingContext.OfferingOption> offerings =
                _facultyContext.GetAvailableOfferings(_currentSemID);

            List<FacultyLoadingContext.SectionOption> sections =
                _facultyContext.GetSections();

            List<FacultyLoadingContext.RoomOption> rooms =
                _facultyContext.GetAvailableRooms();

            List<FacultyLoadingContext.TimeSlotOption> slots =
                _facultyContext.GetTimeSlots();

            if (faculty.Count == 0 ||
                offerings.Count == 0 ||
                sections.Count == 0 ||
                rooms.Count == 0 ||
                slots.Count == 0)
            {
                MessageBox.Show(
                    "Cannot create an assignment. Please make sure that faculty members, subject offerings, sections, available rooms, and time slots are configured.",
                    "Missing Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string[] facultyOptions =
                faculty.ConvertAll(x => x.DisplayName).ToArray();

            string[] subjectOptions =
                offerings.ConvertAll(x => x.DisplayName).ToArray();

            string[] sectionOptions =
                sections.ConvertAll(x => x.DisplayName).ToArray();

            string[] roomOptions =
                rooms.ConvertAll(x => x.DisplayName).ToArray();

            string[] slotOptions =
                slots.ConvertAll(x => x.DisplayName).ToArray();

            using (SampleEntryDialog dlg = new SampleEntryDialog(
                "Assign Subject to Faculty",
                new (string Label, string DefaultValue, string[] Options)[]
                {
                    ("Faculty Name", facultyOptions[0], facultyOptions),
                    ("Subject", subjectOptions[0], subjectOptions),
                    ("Section", sectionOptions[0], sectionOptions),
                    ("Room", roomOptions[0], roomOptions),
                    ("Time Slot", slotOptions[0], slotOptions),
                    ("Component Type", "Lecture",
                        new string[] { "Lecture", "Laboratory" })
                }))
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                FacultyLoadingContext.FacultyOption selectedFaculty =
                    faculty.Find(x =>
                        x.DisplayName == dlg.Values["Faculty Name"]);

                FacultyLoadingContext.OfferingOption selectedOffering =
                    offerings.Find(x =>
                        x.DisplayName == dlg.Values["Subject"]);

                FacultyLoadingContext.SectionOption selectedSection =
                    sections.Find(x =>
                        x.DisplayName == dlg.Values["Section"]);

                FacultyLoadingContext.RoomOption selectedRoom =
                    rooms.Find(x =>
                        x.DisplayName == dlg.Values["Room"]);

                FacultyLoadingContext.TimeSlotOption selectedSlot =
                    slots.Find(x =>
                        x.DisplayName == dlg.Values["Time Slot"]);

                string componentType =
                    dlg.Values["Component Type"];

                if (selectedFaculty == null ||
                    selectedOffering == null ||
                    selectedSection == null ||
                    selectedRoom == null ||
                    selectedSlot == null)
                {
                    MessageBox.Show(
                        "Please select valid assignment details.",
                        "Invalid Assignment",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    "Assign " + selectedOffering.SubjectCode +
                    " to " + selectedFaculty.FacultyName +
                    "?\n\nComponent: " + componentType +
                    "\nSection: " + selectedSection.DisplayName +
                    "\nRoom: " + selectedRoom.DisplayName +
                    "\nSchedule: " + selectedSlot.DisplayName,
                    "Confirm Faculty Assignment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmation != DialogResult.Yes)
                    return;

                bool success = _facultyContext.AssignFaculty(
                    selectedFaculty.UserProfileID,
                    selectedOffering.OfferID,
                    selectedSection.SectionID,
                    selectedRoom.RoomID,
                    selectedSlot.SlotID,
                    componentType
                );

                if (success)
                {
                    MessageBox.Show(
                        "Faculty subject assignment saved successfully.",
                        "Assignment Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadFacultyLoads();
                }
            }
        }

        private void btnMaxUnits_Click(object sender, EventArgs e)
        {
            if (dgvFacultyLoad.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a faculty member first.",
                    "Select Faculty",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            DataGridViewRow row =
                dgvFacultyLoad.SelectedRows[0];

            if (row.Tag == null)
                return;

            int userProfileID = Convert.ToInt32(row.Tag);
            int currentMax = Convert.ToInt32(row.Cells["colMax"].Value);

            using (SampleEntryDialog dlg = new SampleEntryDialog(
                "Configure Maximum Teaching Units",
                new (string Label, string DefaultValue, string[] Options)[]
                {
                    ("Maximum Teaching Units", currentMax.ToString(), null)
                }))
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                int newMax;

                if (!int.TryParse(
                    dlg.Values["Maximum Teaching Units"],
                    out newMax) || newMax <= 0)
                {
                    MessageBox.Show(
                        "Please enter a valid positive number.",
                        "Invalid Maximum Units",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (_facultyContext.UpdateMaximumUnits(
                    userProfileID, newMax))
                {
                    MessageBox.Show(
                        "Maximum teaching units updated successfully.",
                        "Update Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadFacultyLoads();
                }
            }
        }
    }
}
