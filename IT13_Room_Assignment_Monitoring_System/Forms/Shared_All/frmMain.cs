
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Forms.Shared_All;
using IT13_Room_Assignment_Monitoring_System.Forms.Shared_AdminRegistrar;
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

        internal bool ReturnToLogin { get; private set; }

        private static readonly NavTarget[] NavOrder =
        {
            NavTarget.Dashboard,
            NavTarget.Subjects,
            NavTarget.SubjectOfferings,
            NavTarget.FacultyLoading,
            NavTarget.Rooms,
            NavTarget.Schedules,
            NavTarget.AllSchedules,
            NavTarget.Reports,
            NavTarget.ScheduleRejections,
            NavTarget.SemHistory,
            NavTarget.Users,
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
            _username = GetCurrentUserFullName();

            SessionManager.AcademicSemesterChanged += AcademicSemesterChanged;

            FormClosed += (s, e) =>
                SessionManager.AcademicSemesterChanged -= AcademicSemesterChanged;

            UpdateSidebarUserInfo();

            lnkProfile.Visible = true;
            lnkProfile.BringToFront();

            ApplyRoleNavigation();
            NavigateTo(NavTarget.Dashboard);
        }

        private string GetCurrentUserFullName()
        {
            if (SessionManager.CurrentUser == null)
                return string.Empty;

            string firstName = SessionManager.CurrentUser.Fname ?? "";
            string lastName = SessionManager.CurrentUser.Lname ?? "";

            return (firstName + " " + lastName).Trim();
        }

        private void UpdateSidebarUserInfo()
        {
            if (SessionManager.CurrentUser == null)
                return;

            string fullName = GetCurrentUserFullName();
            string role = SessionManager.CurrentUser.Role ?? "";

            lblUserInfo.Text = fullName + "\n" + role;
        }

        private Button GetNavButton(NavTarget target)
        {
            switch (target)
            {
                case NavTarget.Dashboard:
                    return btnNavDashboard;

                case NavTarget.FacultySchedule:
                    return btnNavRooms;

                case NavTarget.Subjects:
                    return btnNavSubjects;

                case NavTarget.SubjectOfferings:
                    return btnNavSubjectOfferings;

                case NavTarget.FacultyLoading:
                    return btnNavFaculty;

                case NavTarget.Rooms:
                    return btnNavRooms;

                case NavTarget.Schedules:
                    return btnNavSchedules;

                case NavTarget.AllSchedules:
                    return btnNavAllSchedules;

                case NavTarget.Reports:
                    return btnNavReports;

                case NavTarget.ScheduleRejections:
                    return btnNavScheduleRejections;

                case NavTarget.SemHistory:
                    return btnNavSemesterHistory;

                case NavTarget.Users:
                    return btnNavUsers;

                default:
                    return null;
            }
        }



        private void ApplyRoleNavigation()
        {
            bool isAdmin = string.Equals(
                _role, "Admin", StringComparison.OrdinalIgnoreCase);

            bool isRegistrar = string.Equals(
                _role, "Registrar", StringComparison.OrdinalIgnoreCase);

            bool isFaculty = string.Equals(
                _role, "Faculty", StringComparison.OrdinalIgnoreCase);

            List<Button> visibleButtons = new List<Button>();

            // Hide all navigation buttons first.
            foreach (NavTarget target in NavOrder)
            {
                Button button = GetNavButton(target);

                if (button != null)
                    button.Visible = false;
            }

            // Dashboard: All roles.
            btnNavDashboard.Visible = true;
            visibleButtons.Add(btnNavDashboard);

            // Subjects: Admin only.
            if (isAdmin)
            {
                btnNavSubjects.Visible = true;
                visibleButtons.Add(btnNavSubjects);
            }

            // Subject Offerings: Admin and Registrar.
            if (isAdmin || isRegistrar)
            {
                btnNavSubjectOfferings.Visible = true;
                visibleButtons.Add(btnNavSubjectOfferings);
            }

            // Faculty Loading: Admin and Registrar.
            if (isAdmin || isRegistrar)
            {
                btnNavFaculty.Visible = true;
                visibleButtons.Add(btnNavFaculty);
            }

            // Rooms for admins/registrars; personal schedule for faculty.
            if (isAdmin || isRegistrar || isFaculty)
            {
                btnNavRooms.Text = isFaculty
                    ? "  My Schedule"
                    : "  Rooms and Availability";
                btnNavRooms.Visible = true;
                visibleButtons.Add(btnNavRooms);
            }

            // Class Schedules: All roles.
            btnNavSchedules.Visible = true;
            visibleButtons.Add(btnNavSchedules);

            // View All Schedules: All roles.
            btnNavAllSchedules.Visible = true;
            visibleButtons.Add(btnNavAllSchedules);

            // Reports: Admin and Registrar.
            if (isAdmin || isRegistrar)
            {
                btnNavReports.Visible = true;
                visibleButtons.Add(btnNavReports);
            }

            // Schedule Rejections: Admin and Registrar.
            if (isAdmin || isRegistrar)
            {
                btnNavScheduleRejections.Visible = true;
                visibleButtons.Add(btnNavScheduleRejections);
            }

            // Semester History: All roles.
            btnNavSemesterHistory.Visible = true;
            visibleButtons.Add(btnNavSemesterHistory);

            // User Accounts: Admin only.
            if (isAdmin)
            {
                btnNavUsers.Visible = true;
                visibleButtons.Add(btnNavUsers);
            }

            // Calculate available sidebar space.
            int startY = pnlBrandBox.Bottom + 18;

            int bottomY = pnlSidebar.ClientSize.Height
                          - pnlSidebarFooter.Height - 10;

            int availableHeight = bottomY - startY;

            int count = visibleButtons.Count;

            if (count == 0)
                return;

            int buttonHeight = 58;
            int gap = 12;

            // Reduce button spacing and height when necessary.
            while ((count * buttonHeight) +
                   ((count - 1) * gap) > availableHeight)
            {
                if (gap > 0)
                    gap--;
                else if (buttonHeight > 35)
                    buttonHeight--;
                else
                    break;
            }

            // Position all visible buttons.
            int y = startY;

            foreach (Button button in visibleButtons)
            {
                button.SetBounds(
                    18,
                    y,
                    pnlSidebar.ClientSize.Width - 36,
                    buttonHeight
                );

                button.BringToFront();

                y += buttonHeight + gap;
            }
        }




        public void NavigateTo(NavTarget target)
        {
            if (!SessionManager.IsLoggedIn)
                return;

            if (!SessionManager.CanAccess(target))
            {
                MessageBox.Show(
                    "Your account role (" + _role +
                    ") does not have access to this module.",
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
                    view = new ucSubjects();
                    break;

                case NavTarget.FacultySchedule:
                    title = "My Teaching Schedule";
                    subtitle = "Your assigned classes for the selected academic semester";
                    view = new ucFacultySchedule();
                    break;

                case NavTarget.SubjectOfferings:
                    title = "Subject Offerings";
                    subtitle = "Manage subjects offered for each academic term";
                    view = new ucSubjectOfferings();
                    break;

                case NavTarget.FacultyLoading:
                    title = "Faculty Loading";
                    subtitle = "Assign teaching loads, monitor units, and overload status";
                    view = new ucFacultyLoading();
                    break;

                case NavTarget.Rooms:
                    title = "Room Assignment";
                    subtitle = "Room inventory, capacity, and visual availability grid";
                    view = new ucRooms();
                    break;

                case NavTarget.Schedules:
                    title = "Schedule Management";
                    subtitle = "Master schedule builder and conflict check preview";
                    view = new ucSchedules();
                    break;

                case NavTarget.Reports:
                    title = "Reports & Export";
                    subtitle = "Generate faculty load, room utilization, and master schedules";
                    view = new ucReports();
                    break;

                case NavTarget.ScheduleRejections:
                    title = "Schedule Rejections";
                    subtitle = "View rejected faculty schedule submissions and rejection reasons";
                    view = new ucScheduleRejections();
                    break;

                case NavTarget.Users:
                    title = "User Management";
                    subtitle = "Manage Admin, Registrar, and Faculty system accounts";
                    view = new ucUsers();
                    break;

                case NavTarget.SemHistory:
                    title = "Academic Semester History";
                    subtitle = "Browse current and archived academic semesters";
                    view = new ucSemHistory();
                    break;

                case NavTarget.Profile:
                    title = "Account Profile";
                    subtitle = "View and manage your academic profile and credentials";

                    ucAccountProfile profileView = new ucAccountProfile();

                    profileView.ProfileUpdated += (s, args) =>
                    {
                        if (SessionManager.CurrentUser != null)
                            UpdateSidebarUserInfo();
                    };

                    view = profileView;
                    break;

                default:
                    title = "Dashboard";

                    subtitle = SessionManager.IsFaculty()
                        ? "Your teaching load, classes today, and notifications"
                        : "Live overview of active classes, room occupancy, and faculty load";

                    ucDashboard dashboard = new ucDashboard();
                    dashboard.NavigationRequested += NavigateTo;
                    view = dashboard;
                    break;
            }

            ShowView(GetNavButton(target), title, subtitle, view);
        }

        private void ShowView(
            Button activeBtn,
            string title,
            string subtitle,
            UserControl view)
        {
            foreach (NavTarget target in NavOrder)
            {
                Button button = GetNavButton(target);

                if (button != null)
                {
                    button.BackColor = Theme.PrimaryDark;
                    button.ForeColor = Theme.AccentSoft;
                }
            }

            if (activeBtn != null)
            {
                activeBtn.BackColor = Theme.Primary;
                activeBtn.ForeColor = Color.White;
            }

            lblPageTitle.Text = title;
            lblPageSub.Text = subtitle;

            UpdateTermBadge();

            List<Control> previous =
                pnlContentHost.Controls.Cast<Control>().ToList();

            pnlContentHost.Controls.Clear();

            foreach (Control control in previous)
                control.Dispose();

            view.Dock = DockStyle.Fill;
            Theme.ApplyGridSelection(view);
            pnlContentHost.Controls.Add(view);
        }

        private void UpdateTermBadge()
        {
            string label = _dashboardContext.GetActiveSemesterLabel();

            if (string.IsNullOrEmpty(label))
                label = "No active academic semester";

            int rightGap =
                lblTermBadge.Parent.ClientSize.Width - lblTermBadge.Right;

            lblTermBadge.Text = label;

            lblTermBadge.Left =
                lblTermBadge.Parent.ClientSize.Width -
                lblTermBadge.Width - rightGap;

            _historicalSemesterMessage.Visible =
                SessionManager.IsViewingHistoricalSemester;

            _historicalSemesterMessage.Left =
                lblTermBadge.Left -
                _historicalSemesterMessage.Width - 12;

            _historicalSemesterMessage.Top = lblTermBadge.Top;
        }

        private void AcademicSemesterChanged(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            BeginInvoke(new Action(() =>
            {
                if (IsDisposed)
                    return;

                UpdateTermBadge();
                NavigateTo(_currentTarget);
            }));
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.Dashboard);
        }

        private void btnNavSubjects_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.Subjects);
        }

        private void btnNavSubjectOfferings_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.SubjectOfferings);
        }

        private void btnNavFaculty_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.FacultyLoading);
        }

        private void btnNavRooms_Click(object sender, EventArgs e)
        {
            if (SessionManager.IsFaculty())
                NavigateTo(NavTarget.FacultySchedule);
            else
                NavigateTo(NavTarget.Rooms);
        }

        private void btnNavSchedules_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.Schedules);
        }

        // Opens a pop-up calendar, so the current page stays where it is.
        private void btnNavAllSchedules_Click(object sender, EventArgs e)
        {
            if (!SessionManager.CanAccess(NavTarget.AllSchedules))
                return;

            try
            {
                RoomScheduleDialog.Show(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The schedules could not be loaded.\n" + ex.Message,
                    "View All Schedules", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNavSemesterHistory_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.SemHistory);
        }

        private void btnNavReports_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.Reports);
        }

        private void btnNavScheduleRejections_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.ScheduleRejections);
        }

        private void btnNavUsers_Click(object sender, EventArgs e)
        {
            NavigateTo(NavTarget.Users);
        }

        private void lnkProfile_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            NavigateTo(NavTarget.Profile);
        }

        private void lnkSignOut_LinkClicked(
            object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            SessionManager.Logout();

            MessageBox.Show(
                "You have successfully logged out.",
                "Logged Out",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ReturnToLogin = true;
            Close();
        }

        private void lblUserInfo_Click(object sender, EventArgs e)
        {
        }
    }
}
