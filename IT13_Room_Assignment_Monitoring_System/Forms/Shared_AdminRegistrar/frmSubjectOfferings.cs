
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Facilities;
using IT13_Room_Assignment_Monitoring_System.Models.Subject;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSubjectOfferings : UserControl
    {
        private readonly SubjectOfferingContext offeringContext = new SubjectOfferingContext();
        private readonly SubjectContext subjectContext = new SubjectContext();
        private readonly FacilityContext facilityContext = new FacilityContext();

        public frmSubjectOfferings()
        {
            InitializeComponent();
            btnAddOffering.Click += btnAddOffering_Click;
            LoadOfferings();
        }

        private void LoadOfferings()
        {
            dgvOfferings.Rows.Clear();

            List<SubjectOfferingContext.AcademicSemester> semesters =
                offeringContext.GetAvailableSemesters();

            foreach (SubjectOfferingContext.AcademicSemester semester in semesters)
            {
                List<SubjectOfferingContext.SubjectOffering> offerings =
                    offeringContext.GetAllOfferings(semester.SemID);

                foreach (SubjectOfferingContext.SubjectOffering offering in offerings)
                {
                    dgvOfferings.Rows.Add(
                        offering.OfferID,
                        offering.SubjectCode,
                        offering.SubjectTitle,
                        offering.Room,
                        offering.Time
                    );
                }
            }
        }

        private void btnAddOffering_Click(object sender, EventArgs e)
        {
            List<SubjectOfferingContext.AcademicSemester> semesters = offeringContext.GetAvailableSemesters();
            if (semesters.Count == 0)
            {
                MessageBox.Show("Select or create an academic semester before adding offerings.",
                    "No Academic Semester", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SubjectOfferingContext.AcademicSemester semester = semesters[0];
            List<Subject> subjects = subjectContext.GetAllSubjects();
            List<int> offeredSubjectIDs = offeringContext.GetOfferedSubjectIDs(semester.SemID);
            subjects.RemoveAll(x => offeredSubjectIDs.Contains(x.SubjectID));
            List<Room> rooms = facilityContext.GetRooms();
            rooms.RemoveAll(x => !x.is_available);
            if (subjects.Count == 0 || rooms.Count == 0)
            {
                MessageBox.Show(subjects.Count == 0
                    ? "There are no subjects left to offer in this semester."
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
            }
        }

        private void btnRemoveOffering_Click(object sender, EventArgs e)
        {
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
            }
        }
    }
}
