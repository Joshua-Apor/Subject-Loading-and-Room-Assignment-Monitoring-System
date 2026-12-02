using System;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmMain : Form
    {
        private readonly string _role;
        private readonly string _username;

        public frmMain() : this("Admin", "admin@school.edu")
        {
        }

        public frmMain(string role, string username)
        {
            _role = role;
            _username = username;
            InitializeComponent();

            lblUserInfo.Text = $"{_username}\nRole: {_role}";
            btnNavUsers.Visible = (_role == "Admin");

            ShowView(btnNavDashboard, "Dashboard", "Live overview of active classes, room occupancy, and faculty load", new frmDashboard());
        }

        private void ShowView(Button activeBtn, string title, string subtitle, UserControl view)
        {
            Button[] navButtons = { btnNavDashboard, btnNavSubjects, btnNavFaculty, btnNavRooms, btnNavSchedules, btnNavReports, btnNavUsers };
            foreach (var b in navButtons)
            {
                b.BackColor = Theme.PrimaryDark;
                b.ForeColor = Theme.AccentSoft;
            }

            activeBtn.BackColor = Theme.Primary;
            activeBtn.ForeColor = Color.White;

            lblPageTitle.Text = title;
            lblPageSub.Text = subtitle;

            pnlContentHost.Controls.Clear();
            view.Dock = DockStyle.Fill;
            pnlContentHost.Controls.Add(view);
        }

        private void btnNavDashboard_Click(object sender, EventArgs e) =>
            ShowView(btnNavDashboard, "Dashboard", "Live overview of active classes, room occupancy, and faculty load", new frmDashboard());

        private void btnNavSubjects_Click(object sender, EventArgs e) =>
            ShowView(btnNavSubjects, "Subject Management", "Manage course catalog, units, and lec/lab components", new frmSubjects());

        private void btnNavFaculty_Click(object sender, EventArgs e) =>
            ShowView(btnNavFaculty, "Faculty Loading", "Assign teaching loads, monitor units, and overload status", new frmFacultyLoading());

        private void btnNavRooms_Click(object sender, EventArgs e) =>
            ShowView(btnNavRooms, "Room Assignment", "Room inventory, capacity, and visual availability grid", new frmRooms());

        private void btnNavSchedules_Click(object sender, EventArgs e) =>
            ShowView(btnNavSchedules, "Schedule Management", "Master schedule builder and conflict check preview", new frmSchedules());

        private void btnNavReports_Click(object sender, EventArgs e) =>
            ShowView(btnNavReports, "Reports & Export", "Generate faculty load, room utilization, and master schedules", new frmReports());

        private void btnNavUsers_Click(object sender, EventArgs e) =>
            ShowView(btnNavUsers, "User Management", "Manage Admin, Registrar, and Faculty system accounts", new frmUsers());

        private void lnkSignOut_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Restart();
        }
    }
}
