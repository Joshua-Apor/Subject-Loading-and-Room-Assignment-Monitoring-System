using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmDashboard : UserControl
    {
        public frmDashboard()
        {
            InitializeComponent();
            dgvLiveSchedule.Rows.Add("08:00 - 10:00 AM", "IT 13 - OOP & Systems", "BSIT-2A", "Prof. M. Santos", "Lab 301", "Ongoing");
            dgvLiveSchedule.Rows.Add("08:00 - 10:00 AM", "CS 21 - Data Structures", "BSCS-2B", "Prof. R. Reyes", "Room 204", "Ongoing");
            dgvLiveSchedule.Rows.Add("09:00 - 10:30 AM", "IT 15 - Database Systems", "BSIT-3A", "Dr. A. Cruz", "Lab 302", "Ongoing");
            dgvLiveSchedule.Rows.Add("10:00 - 11:30 AM", "GE 04 - Purposive Comm", "BSIT-1C", "Prof. L. Garcia", "Room 105", "Up Next");
            dgvLiveSchedule.Rows.Add("10:30 - 12:00 PM", "IT 18 - Web Systems", "BSIT-3B", "Prof. J. Mendoza", "Lab 301", "Up Next");
            dgvLiveSchedule.Rows.Add("01:00 - 03:00 PM", "CS 32 - Software Eng", "BSCS-3A", "Dr. E. Bautista", "Room 202", "Scheduled");
        }
    }
}
