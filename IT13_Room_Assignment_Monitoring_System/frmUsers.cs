using System;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmUsers : UserControl
    {
        public frmUsers()
        {
            InitializeComponent();
            dgvUsers.Rows.Add("USR-001", "System Administrator", "admin@school.edu", "Admin", "Active");
            dgvUsers.Rows.Add("USR-002", "Maria Clara Reyes", "registrar@school.edu", "Registrar", "Active");
            dgvUsers.Rows.Add("USR-003", "Prof. Marco Santos", "msantos@school.edu", "Faculty", "Active");
            dgvUsers.Rows.Add("USR-004", "Dr. Angela Cruz", "acruz@school.edu", "Faculty", "Active");
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var dlg = new SampleEntryDialog("Create User Account", new[]
            {
                ("Full Name", "Prof. Carlo Dizon", (string[])null),
                ("Email / Username", "cdizon@school.edu", null),
                ("System Role", "Faculty", new[] { "Admin", "Registrar", "Faculty" })
            }))
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    dgvUsers.Rows.Add($"USR-00{dgvUsers.Rows.Count + 1}", dlg.Values["Full Name"], dlg.Values["Email / Username"], dlg.Values["System Role"], "Active");
                }
            }
        }
    }
}
