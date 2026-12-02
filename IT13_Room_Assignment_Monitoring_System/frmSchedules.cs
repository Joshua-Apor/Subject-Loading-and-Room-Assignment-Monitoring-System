using System;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSchedules : UserControl
    {
        public frmSchedules()
        {
            InitializeComponent();
            cmbDay.SelectedIndex = 0;

            dgvSchedules.Rows.Add("MWF", "08:00 - 09:00 AM", "IT 13 - OOP", "BSIT-2A", "Prof. M. Santos", "Lab 301", "Clear");
            dgvSchedules.Rows.Add("MWF", "09:00 - 10:00 AM", "IT 15 - Database", "BSIT-3A", "Dr. A. Cruz", "Lab 302", "Clear");
            dgvSchedules.Rows.Add("TTh", "10:00 - 11:30 AM", "CS 21 - Data Struct", "BSCS-2B", "Prof. R. Reyes", "Room 204", "Clear");
            dgvSchedules.Rows.Add("TTh", "01:00 - 02:30 PM", "CS 32 - Software Eng", "BSCS-3A", "Dr. E. Bautista", "Room 202", "Clear");
            dgvSchedules.Rows.Add("Wednesday", "10:00 - 11:30 AM", "GE 04 - Purposive Comm", "BSIT-1C", "Prof. L. Garcia", "Room 105", "Clear");
        }

        private void btnNewSched_Click(object sender, EventArgs e)
        {
            using (var dlg = new SampleEntryDialog("Create Class Schedule", new[]
            {
                ("Day(s)", "MWF", new[] { "MWF", "TTh", "Wednesday", "Saturday" }),
                ("Time Slot", "01:00 - 02:00 PM", null),
                ("Subject", "IT 18 - Web Systems", null),
                ("Block / Section", "BSIT-3B", null),
                ("Instructor", "Prof. J. Mendoza", null),
                ("Assigned Room", "Lab 301", new[] { "Lab 301", "Lab 302", "Room 105", "Room 204" })
            }))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    dgvSchedules.Rows.Add(
                        dlg.Values["Day(s)"],
                        dlg.Values["Time Slot"],
                        dlg.Values["Subject"],
                        dlg.Values["Block / Section"],
                        dlg.Values["Instructor"],
                        dlg.Values["Assigned Room"],
                        "Clear");
                }
            }
        }
    }
}
