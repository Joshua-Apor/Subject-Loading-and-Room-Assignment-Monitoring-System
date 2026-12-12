
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSubjectOfferings : UserControl
    {
        private readonly SubjectOfferingContext offeringContext = new SubjectOfferingContext();

        public frmSubjectOfferings()
        {
            InitializeComponent();
            btnAddOffering.Enabled = false;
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
                        offering.SchoolYear,
                        offering.Semester
                    );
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
