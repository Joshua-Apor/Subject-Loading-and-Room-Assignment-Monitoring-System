
using System;
using System.Drawing;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmMain : Form
    {
        private readonly string _role;
        private readonly string _username;

        public frmMain()
        {
            InitializeComponent();

            if (!SessionManager.IsLoggedIn)
            {
                MessageBox.Show(
                    "You must log in before accessing the system.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                BeginInvoke(new Action(Close));
                return;
            }

            _role = SessionManager.CurrentUser.Role;
            _username = SessionManager.CurrentUser.Username;

            lblUserInfo.Text = _username + "\nRole: " + _role;

            btnNavUsers.Visible = SessionManager.IsAdmin();

            ShowView(
                btnNavDashboard,
                "Dashboard",
                "Live overview of active classes, room occupancy, and faculty load",
                new frmDashboard());
        }

        public frmMain(string role, string username) : this()
        {
        }

        private void ShowView(Button activeBtn, string title, string subtitle, UserControl view)
        {
            if (!SessionManager.IsLoggedIn)
                return;

            if (view is frmUsers && !SessionManager.IsAdmin())
            {
                MessageBox.Show(
                    "Only Admin users can access User Management.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Button[] navButtons =
            {
                btnNavDashboard,
                btnNavSubjects,
                btnNavFaculty,
                btnNavRooms,
                btnNavSchedules,
                btnNavReports,
                btnNavUsers
            };

            foreach (var button in navButtons)
            {
                button.BackColor = Theme.PrimaryDark;
                button.ForeColor = Theme.AccentSoft;
            }

            activeBtn.BackColor = Theme.Primary;
            activeBtn.ForeColor = Color.White;

            lblPageTitle.Text = title;
            lblPageSub.Text = subtitle;

            pnlContentHost.Controls.Clear();

            view.Dock = DockStyle.Fill;
            pnlContentHost.Controls.Add(view);
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            ShowView(
                btnNavDashboard,
                "Dashboard",
                "Live overview of active classes, room occupancy, and faculty load",
                new frmDashboard());
        }

        private void btnNavSubjects_Click(object sender, EventArgs e)
        {
            ShowView(
                btnNavSubjects,
                "Subject Management",
                "Manage course catalog, units, and lec/lab components",
                new frmSubjects());
        }

        private void btnNavFaculty_Click(object sender, EventArgs e)
        {
            ShowView(
                btnNavFaculty,
                "Faculty Loading",
                "Assign teaching loads, monitor units, and overload status",
                new frmFacultyLoading());
        }

        private void btnNavRooms_Click(object sender, EventArgs e)
        {
            ShowView(
                btnNavRooms,
                "Room Assignment",
                "Room inventory, capacity, and visual availability grid",
                new frmRooms());
        }

        private void btnNavSchedules_Click(object sender, EventArgs e)
        {
            ShowView(
                btnNavSchedules,
                "Schedule Management",
                "Master schedule builder and conflict check preview",
                new frmSchedules());
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            ShowView(
                btnNavReports,
                "Reports & Export",
                "Generate faculty load, room utilization, and master schedules",
                new frmReports());
        }

        private void btnNavUsers_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin())
            {
                MessageBox.Show(
                    "Only Admin users can access User Management.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            ShowView(
                btnNavUsers,
                "User Management",
                "Manage Admin, Registrar, and Faculty system accounts",
                new frmUsers());
        }

        private void lnkSignOut_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SessionManager.Logout();
            Application.Restart();
        }
    }
}
