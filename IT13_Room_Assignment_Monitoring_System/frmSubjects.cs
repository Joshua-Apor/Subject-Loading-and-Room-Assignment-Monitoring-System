using System;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSubjects : UserControl
    {
        public frmSubjects()
        {
            InitializeComponent();
            cmbDept.SelectedIndex = 0;

            dgvSubjects.Rows.Add("IT 13", "Object-Oriented Programming", "3", "2 Lec / 1 Lab", "BSIT", "IT Department");
            dgvSubjects.Rows.Add("IT 15", "Database Management Systems", "3", "2 Lec / 1 Lab", "BSIT", "IT Department");
            dgvSubjects.Rows.Add("IT 18", "Web Systems & Technologies", "3", "2 Lec / 1 Lab", "BSIT", "IT Department");
            dgvSubjects.Rows.Add("CS 21", "Data Structures & Algorithms", "3", "3 Lec / 0 Lab", "BSCS", "CS Department");
            dgvSubjects.Rows.Add("CS 32", "Software Engineering", "3", "3 Lec / 0 Lab", "BSCS", "CS Department");
            dgvSubjects.Rows.Add("GE 04", "Purposive Communication", "3", "3 Lec / 0 Lab", "All", "General Education");
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search code or title...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Theme.TextPrimary;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search code or title...";
                txtSearch.ForeColor = Theme.TextSecondary;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string q = txtSearch.Text == "Search code or title..." ? "" : txtSearch.Text.ToLower();
            foreach (DataGridViewRow row in dgvSubjects.Rows)
            {
                row.Visible = string.IsNullOrEmpty(q)
                    || row.Cells[0].Value.ToString().ToLower().Contains(q)
                    || row.Cells[1].Value.ToString().ToLower().Contains(q);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dlg = new SampleEntryDialog("Add New Subject", new[]
            {
                ("Subject Code", "IT 22", (string[])null),
                ("Course Title", "Information Assurance & Security", null),
                ("Total Units", "3", new[] { "1", "2", "3", "4", "5" }),
                ("Lec / Lab", "2 Lec / 1 Lab", new[] { "3 Lec / 0 Lab", "2 Lec / 1 Lab", "0 Lec / 3 Lab" }),
                ("Program", "BSIT", new[] { "BSIT", "BSCS", "BSIS", "All" }),
                ("Department", "IT Department", new[] { "IT Department", "CS Department", "General Education" })
            }))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    dgvSubjects.Rows.Add(
                        dlg.Values["Subject Code"],
                        dlg.Values["Course Title"],
                        dlg.Values["Total Units"],
                        dlg.Values["Lec / Lab"],
                        dlg.Values["Program"],
                        dlg.Values["Department"]);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.SelectedRows.Count > 0)
                dgvSubjects.Rows.RemoveAt(dgvSubjects.SelectedRows[0].Index);
        }
    }
}
