
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmMain : Form
    {
        private readonly string _role;
        private readonly string _username;
        private readonly DashboardContext _dashboardContext = new DashboardContext();
        private readonly Label _historicalSemesterMessage;
        private NavTarget _currentTarget = NavTarget.Dashboard;

        // Sidebar order. Visible buttons are stacked in this order.
        private static readonly NavTarget[] NavOrder =
        {
            NavTarget.Dashboard,
            NavTarget.Subjects,
            NavTarget.SubjectOfferings,
            NavTarget.FacultyLoading,
            NavTarget.Rooms,
            NavTarget.Schedules,
            NavTarget.Reports,
            NavTarget.Users
        };

        public frmMain()
        {
            InitializeComponent();

            _historicalSemesterMessage = new Label
            {
                AutoSize = true,
                Text = "You're viewing old semester",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 83, 9),
                BackColor = Color.FromArgb(255, 247, 237),
                Padding = new Padding(10, 6, 10, 6),
                Visible = false
            };
            pnlTopBar.Controls.Add(_historicalSemesterMessage);

            picLogo.Image = Properties.Resources.Classify_Logo;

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
            _username = SessionManager.CurrentUser.Email;
            SessionManager.AcademicSemesterChanged += AcademicSemesterChanged;
            FormClosed += (s, e) => SessionManager.AcademicSemesterChanged -= AcademicSemesterChanged;

            lblUserInfo.Text = _username + "\nRole: " + _role;

            ApplyRoleNavigation();

            NavigateTo(NavTarget.Dashboard);
        }

        public frmMain(string role, string username) : this()
        {
        }

        // ---------------------------------------------------------------
        //  Role-based sidebar
        // ---------------------------------------------------------------

        private Button GetNavButton(NavTarget target)
        {
            switch (target)
            {
                case NavTarget.Dashboard: return btnNavDashboard;
                case NavTarget.Subjects: return btnNavSubjects;
                case NavTarget.SubjectOfferings: return btnNavSubjectOfferings;
                case NavTarget.FacultyLoading: return btnNavFaculty;
                case NavTarget.Rooms: return btnNavRooms;
                case NavTarget.Schedules: return btnNavSchedules;
                case NavTarget.Reports: return btnNavReports;
                case NavTarget.SemHistory: return btnNavSemesterHistory;
                default: return btnNavUsers;
            }
        }

        // Shows only the modules the current role may open and closes the gaps.
        private void ApplyRoleNavigation()
        {
            int y = btnNavDashboard.Top;
            int step = btnNavSubjects.Top - btnNavDashboard.Top;

            foreach (NavTarget target in NavOrder)
            {
                Button button = GetNavButton(target);
                bool allowed = SessionManager.CanAccess(target);

                button.Visible = allowed;

                if (allowed)
                {
                    button.Top = y;
                    y += step;
                }
            }
        }

        // ---------------------------------------------------------------
        //  Navigation
        // ---------------------------------------------------------------

        /// <summary>
        /// Single entry point used by the sidebar and by the dashboard.
        /// Always builds a fresh view, so whatever was saved in the database
        /// by another module is what the user sees.
        /// </summary>
        public void NavigateTo(NavTarget target)
        {
            if (!SessionManager.IsLoggedIn)
                return;

            if (!SessionManager.CanAccess(target))
            {
                MessageBox.Show(
                    "Your account role (" + _role + ") does not have access to this module.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            _currentTarget = target;

            string title;
            string subtitle;
            UserControl view;

            switch (target)
            {
                case NavTarget.Subjects:
                    title = "Subject Management";
                    subtitle = "Manage course catalog, units, and lec/lab components";
                    view = new frmSubjects();
                    break;

                case NavTarget.SubjectOfferings:
                    title = "Subject Offerings";
                    subtitle = "Manage subjects offered for each academic term";
                    view = new frmSubjectOfferings();
                    break;

                case NavTarget.FacultyLoading:
                    title = "Faculty Loading";
                    subtitle = "Assign teaching loads, monitor units, and overload status";
                    view = new frmFacultyLoading();
                    break;

                case NavTarget.Rooms:
                    title = "Room Assignment";
                    subtitle = "Room inventory, capacity, and visual availability grid";
                    view = new frmRooms();
                    break;

                case NavTarget.Schedules:
                    title = "Schedule Management";
                    subtitle = "Master schedule builder and conflict check preview";
                    view = new frmSchedules();
                    break;

                case NavTarget.Reports:
                    title = "Reports & Export";
                    subtitle = "Generate faculty load, room utilization, and master schedules";
                    view = new frmReports();
                    break;

                case NavTarget.Users:
                    title = "User Management";
                    subtitle = "Manage Admin, Registrar, and Faculty system accounts";
                    view = new frmUsers();
                    break;

                case NavTarget.SemHistory:
                    title = "Academic Semester History";
                    subtitle = "Browse current and archived academic semesters";
                    view = new frmSemHistory();
                    break;

                default:
                    title = "Dashboard";
                    subtitle = SessionManager.IsFaculty()
                        ? "Your teaching load, classes today, and notifications"
                        : "Live overview of active classes, room occupancy, and faculty load";

                    frmDashboard dashboard = new frmDashboard();
                    dashboard.NavigationRequested += NavigateTo;
                    view = dashboard;
                    break;
            }

            ShowView(GetNavButton(target), title, subtitle, view);
        }

        private void ShowView(Button activeBtn, string title, string subtitle, UserControl view)
        {
            foreach (NavTarget target in NavOrder)
            {
                Button button = GetNavButton(target);
                button.BackColor = Theme.PrimaryDark;
                button.ForeColor = Theme.AccentSoft;
            }

            activeBtn.BackColor = Theme.Primary;
            activeBtn.ForeColor = Color.White;

            lblPageTitle.Text = title;
            lblPageSub.Text = subtitle;

            UpdateTermBadge();

            // Dispose the previous view so its timers stop running in the background.
            List<Control> previous = pnlContentHost.Controls.Cast<Control>().ToList();
            pnlContentHost.Controls.Clear();
            foreach (Control control in previous)
                control.Dispose();

            view.Dock = DockStyle.Fill;
            pnlContentHost.Controls.Add(view);
        }

        private void UpdateTermBadge()
        {
            string label = _dashboardContext.GetActiveSemesterLabel();
            if (string.IsNullOrEmpty(label))
                label = "No active academic semester";

            // The badge is auto-sized and right-anchored; keep its right edge in place.
            int rightGap = lblTermBadge.Parent.ClientSize.Width - lblTermBadge.Right;
            lblTermBadge.Text = label;
            lblTermBadge.Left = lblTermBadge.Parent.ClientSize.Width - lblTermBadge.Width - rightGap;
            _historicalSemesterMessage.Visible = SessionManager.IsViewingHistoricalSemester;
            _historicalSemesterMessage.Left = lblTermBadge.Left - _historicalSemesterMessage.Width - 12;
            _historicalSemesterMessage.Top = lblTermBadge.Top;
        }

        private void AcademicSemesterChanged(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed) return;
                UpdateTermBadge();
                NavigateTo(_currentTarget);
            }));
        }

        private void btnNavDashboard_Click(object sender, EventArgs e) { NavigateTo(NavTarget.Dashboard); }
        private void btnNavSubjects_Click(object sender, EventArgs e) { NavigateTo(NavTarget.Subjects); }
        private void btnNavSubjectOfferings_Click(object sender, EventArgs e) { NavigateTo(NavTarget.SubjectOfferings); }
        private void btnNavFaculty_Click(object sender, EventArgs e) { NavigateTo(NavTarget.FacultyLoading); }
        private void btnNavRooms_Click(object sender, EventArgs e) { NavigateTo(NavTarget.Rooms); }
        private void btnNavSchedules_Click(object sender, EventArgs e) { NavigateTo(NavTarget.Schedules); }
        private void btnNavSemesterHistory_Click(object sender, EventArgs e) { NavigateTo(NavTarget.SemHistory); }
        private void btnNavReports_Click(object sender, EventArgs e) { NavigateTo(NavTarget.Reports); }
        private void btnNavUsers_Click(object sender, EventArgs e) { NavigateTo(NavTarget.Users); }


        private void lnkSignOut_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SessionManager.Logout();
            Application.Restart();
        }

        
    }
}
