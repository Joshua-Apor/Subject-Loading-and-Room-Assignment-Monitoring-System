using System;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmReports : UserControl
    {
        public frmReports()
        {
            InitializeComponent();
            cmbReport.SelectedIndex = 0;

            dgvReports.Rows.Add("Prof. Marco Santos", "IT Department", "21 Units / 25 Hrs", "116%", "Overload Approved");
            dgvReports.Rows.Add("Dr. Angela Cruz", "IT Department", "18 Units / 22 Hrs", "100%", "Regular Load");
            dgvReports.Rows.Add("Prof. Ryan Reyes", "CS Department", "15 Units / 18 Hrs", "83%", "Regular Load");
            dgvReports.Rows.Add("Lab 301 (Computer Lab)", "IT Building", "34 Hrs / Week", "85%", "High Utilization");
            dgvReports.Rows.Add("Room 105 (Lecture)", "Main Building", "24 Hrs / Week", "60%", "Optimal");
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"UI Preview: Exporting '{cmbReport.Text}' to PDF.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"UI Preview: Exporting '{cmbReport.Text}' to Excel (.xlsx).", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
