using System;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmFacultyLoading : UserControl
    {
        public frmFacultyLoading()
        {
            InitializeComponent();
            dgvFacultyLoad.Rows.Add("Prof. Marco Santos", "IT Department", "18", "21", "IT 13 (2), IT 18 (2), IT 11 (3)", "Overload (+3) - Pending");
            dgvFacultyLoad.Rows.Add("Dr. Angela Cruz", "IT Department", "18", "18", "IT 15 (3), IT 24 (3)", "Full Load");
            dgvFacultyLoad.Rows.Add("Prof. Ryan Reyes", "CS Department", "18", "15", "CS 21 (3), CS 14 (2)", "Normal");
            dgvFacultyLoad.Rows.Add("Dr. Elena Bautista", "CS Department", "18", "18", "CS 32 (3), CS 35 (3)", "Full Load");
            dgvFacultyLoad.Rows.Add("Prof. Leah Garcia", "General Education", "21", "18", "GE 04 (6)", "Normal");
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            using (var dlg = new SampleEntryDialog("Assign Subject to Faculty", new[]
            {
                ("Faculty Name", "Prof. Ryan Reyes", new[] { "Prof. Marco Santos", "Dr. Angela Cruz", "Prof. Ryan Reyes", "Dr. Elena Bautista" }),
                ("Subject", "CS 25 - Operating Systems (3 units)", null),
                ("Section", "BSCS-3B", null),
                ("Load Type", "Regular Load", new[] { "Regular Load", "Overload (Requires Approval)" })
            }))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show($"UI Preview: Assigned {dlg.Values["Subject"]} ({dlg.Values["Section"]}) to {dlg.Values["Faculty Name"]}.",
                        "Faculty Load Assigned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
