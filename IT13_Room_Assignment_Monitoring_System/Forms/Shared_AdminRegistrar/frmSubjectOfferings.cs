
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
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

        private List<SubjectOfferingContext.AcademicTerm> terms =
            new List<SubjectOfferingContext.AcademicTerm>();

        private List<Subject> subjects = new List<Subject>();

        public frmSubjectOfferings()
        {
            InitializeComponent();
            LoadTerms();
            LoadSubjects();
        }

        private void LoadTerms()
        {
            terms = offeringContext.GetAvailableTerms();

            cmbTerm.Items.Clear();

            foreach (SubjectOfferingContext.AcademicTerm term in terms)
            {
                cmbTerm.Items.Add(term.DisplayName);
            }

            if (cmbTerm.Items.Count > 0)
            {
                cmbTerm.SelectedIndex = 0;
            }
            else
            {
                dgvOfferings.Rows.Clear();
            }
        }

        private void LoadSubjects()
        {
            subjects = subjectContext.GetAllSubjects();

            cmbSubject.Items.Clear();

            foreach (Subject subject in subjects)
            {
                cmbSubject.Items.Add(
                    string.IsNullOrWhiteSpace(subject.Description)
                        ? subject.Title
                        : subject.Title + " - " + subject.Description
                );
            }

            if (cmbSubject.Items.Count > 0)
            {
                cmbSubject.SelectedIndex = 0;
            }
        }

        private void LoadOfferings()
        {
            dgvOfferings.Rows.Clear();

            if (cmbTerm.SelectedIndex < 0)
                return;

            int termID = terms[cmbTerm.SelectedIndex].TermID;

            List<SubjectOfferingContext.SubjectOffering> offerings =
                offeringContext.GetAllOfferings(termID);

            foreach (SubjectOfferingContext.SubjectOffering offering in offerings)
            {
                dgvOfferings.Rows.Add(
                    offering.OfferID,
                    offering.SubjectCode,
                    offering.SubjectTitle,
                    offering.SchoolYear,
                    offering.Semester
                );
            }
        }

        private void cmbTerm_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOfferings();
        }

        private void btnAddOffering_Click(object sender, EventArgs e)
        {
            if (cmbTerm.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an academic term.");
                return;
            }

            if (cmbSubject.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }

            int termID = terms[cmbTerm.SelectedIndex].TermID;
            int subjectID = subjects[cmbSubject.SelectedIndex].SubjectID;

            if (offeringContext.AddOffering(subjectID, termID))
            {
                MessageBox.Show(
                    "Subject offering added successfully.",
                    "Subject Offerings",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadOfferings();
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
