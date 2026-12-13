using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.User;
using IT13_Room_Assignment_Monitoring_System.Models.Users;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.Forms.Shared_All
{
    public partial class ucAccountProfile : UserControl
    {
        private readonly UserContext _userContext = new UserContext();
        private readonly AcademicContext _academicContext = new AcademicContext();

        private User _user;
        private UserProfile _profile;

        public event EventHandler ProfileUpdated;

        public ucAccountProfile()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            VisibleChanged += (s, e) => { if (Visible) LoadProfileData(); };

            LoadProfileData();
        }

        private void LoadProfileData()
        {
            if (!SessionManager.IsLoggedIn) return;

            int uid = SessionManager.CurrentUser.userID;
            _user = _userContext.GetAllUsers().FirstOrDefault(u => u.userID == uid) ?? SessionManager.CurrentUser;
            _profile = _userContext.GetUserProfile(uid) ?? SessionManager.CurrentProfile;
            SessionManager.Login(_user, _profile);

            lblUserIdBadge.Text = $"ACCOUNT ID #{_user.userID}";
            lblFullName.Text = _user.GetFullName();
            lblEmailSub.Text = _user.Email;
            lblRolePill.Text = _user.Role;

            lblStatusPill.Text = _user.is_active ? "Active Account" : "Inactive";
            lblStatusPill.BackColor = _user.is_active ? Color.FromArgb(209, 250, 229) : Color.FromArgb(254, 226, 226);
            lblStatusPill.ForeColor = _user.is_active ? Color.FromArgb(22, 101, 69) : Color.FromArgb(185, 28, 28);

            lblFirstNameVal.Text = string.IsNullOrWhiteSpace(_user.Fname) ? "-" : _user.Fname;
            lblMiddleNameVal.Text = string.IsNullOrWhiteSpace(_user.Mname) ? "—" : _user.Mname;
            lblLastNameVal.Text = string.IsNullOrWhiteSpace(_user.Lname) ? "-" : _user.Lname;
            lblEmailVal.Text = _user.Email;
            lblRoleVal.Text = _user.Role;
            lblJoinedVal.Text = _user.is_active ? "Active" : "Inactive";

            var dept = _profile == null
                ? null
                : _academicContext.GetDepartments().FirstOrDefault(d => d.departmentID == _profile.departmentID);

            string deptDisplay = dept != null
                ? $"{dept.department_code} — {dept.department_name}"
                : (_profile != null ? $"Department #{_profile.departmentID}" : "Not Assigned");
            string deptShort = dept != null ? dept.department_code : (_profile != null ? deptDisplay : "No Department");

            lblDeptVal.Text = deptDisplay;

            bool isFaculty = _user.Role.Equals("Faculty", StringComparison.OrdinalIgnoreCase);
            lblEmpTypeVal.Text = _profile != null && !string.IsNullOrWhiteSpace(_profile.employee_type)
                ? _profile.employee_type
                : (isFaculty ? "Full-Time" : "Staff");

            btnViewSchedule.Visible = isFaculty;

            lblCapacityCaption.Visible = lblCapacityVal.Visible =
            lblAssignedCaption.Visible = lblAssignedVal.Visible =
            pnlLoadTrack.Visible = lblLoadSubtext.Visible = isFaculty;

            if (isFaculty)
            {
                int maxUnits = _profile != null && _profile.max_unit > 0 ? _profile.max_unit : 24;
                int assignedUnits = _profile != null ? _userContext.GetCurrentAssignedUnits(_profile.userProfileID) : 0;
                int pct = maxUnits > 0 ? (int)Math.Round((assignedUnits * 100.0) / maxUnits) : 0;
                bool overloaded = assignedUnits > maxUnits;
                Color statusColor = overloaded ? Color.FromArgb(185, 28, 28) : Color.FromArgb(22, 101, 69);

                lblQuickStatTitle.Text = "TEACHING LOAD SUMMARY";
                lblQuickStatValue.Text = $"{assignedUnits} / {maxUnits} Units ({pct}%)";
                lblQuickStatValue.ForeColor = statusColor;
                lblQuickStatSub.Text = $"Department: {deptShort} • {lblEmpTypeVal.Text}";

                lblCapacityVal.Text = $"{maxUnits} Units Maximum";
                lblAssignedVal.Text = $"{assignedUnits} / {maxUnits} Units ({pct}%)";
                lblLoadSubtext.Text = overloaded
                    ? $"{assignedUnits} Units Assigned • Overloaded by {assignedUnits - maxUnits} unit(s)"
                    : $"{assignedUnits} Units Assigned • {Math.Max(0, maxUnits - assignedUnits)} Units Available";

                pnlLoadFill.Width = maxUnits > 0
                    ? Math.Min(pnlLoadTrack.Width, (int)(pnlLoadTrack.Width * (assignedUnits / (double)maxUnits)))
                    : 0;
                pnlLoadFill.BackColor = statusColor;
            }
            else
            {
                lblQuickStatTitle.Text = "ACCESS & DEPARTMENT";
                lblQuickStatValue.Text = $"{_user.Role} Portal";
                lblQuickStatValue.ForeColor = Color.FromArgb(22, 101, 69);
                lblQuickStatSub.Text = $"Department: {deptShort} • {lblEmpTypeVal.Text}";
            }
        }

        private void BtnViewSchedule_Click(object sender, EventArgs e)
        {
            if (_user == null || _profile == null)
            {
                MessageBox.Show("Schedule view is only available for faculty accounts with an assigned profile.",
                    "Teaching Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ScheduleCalendarDialog.ShowForFaculty(
                FindForm(),
                _profile.userProfileID,
                _user.GetFullName(),
                lblDeptVal.Text);
        }

        private void BtnEditProfile_Click(object sender, EventArgs e)
        {
            if (_user == null) return;

            using (var dlg = new SampleEntryDialog("Edit Profile Details", new[]
            {
                ("First Name", _user.Fname, (string[])null),
                ("Middle Name", _user.Mname ?? "", (string[])null),
                ("Last Name", _user.Lname, (string[])null),
                ("Institutional Email", _user.Email, (string[])null)
            }))
            {
                dlg.SetValidator(vals =>
                {
                    if (string.IsNullOrWhiteSpace(vals["First Name"]) ||
                        string.IsNullOrWhiteSpace(vals["Last Name"]) ||
                        string.IsNullOrWhiteSpace(vals["Institutional Email"]))
                        return "First name, last name, and email are required.";

                    try
                    {
                        string email = vals["Institutional Email"].Trim();
                        var addr = new MailAddress(email);
                        if (addr.Address != email || !addr.Host.Contains("."))
                            return "Please enter a valid email address.";
                    }
                    catch { return "Please enter a valid email address."; }
                    return null;
                });

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                _user.Fname = dlg.Values["First Name"].Trim();
                _user.Mname = dlg.Values["Middle Name"].Trim();
                _user.Lname = dlg.Values["Last Name"].Trim();
                _user.Email = dlg.Values["Institutional Email"].Trim();

                if (_userContext.UpdateUser(_user, updatePassword: false))
                {
                    SessionManager.Login(_user, _profile);
                    LoadProfileData();
                    ProfileUpdated?.Invoke(this, EventArgs.Empty);
                    MessageBox.Show("Profile details updated successfully.", "Account Profile",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            if (_user == null) return;

            using (var dlg = new SampleEntryDialog("Change Password", new[]
            {
                ("Current Password", "", (string[])null),
                ("New Password (Min 8 chars)", "", (string[])null),
                ("Confirm New Password", "", (string[])null)
            }))
            {
                dlg.SetValidator(vals =>
                {
                    if (string.IsNullOrWhiteSpace(vals["Current Password"]) ||
                        string.IsNullOrWhiteSpace(vals["New Password (Min 8 chars)"]) ||
                        string.IsNullOrWhiteSpace(vals["Confirm New Password"]))
                        return "Please fill in all password fields.";

                    if (vals["New Password (Min 8 chars)"].Length < 8)
                        return "New password must be at least 8 characters long.";

                    if (vals["New Password (Min 8 chars)"] != vals["Confirm New Password"])
                        return "New password and confirmation do not match.";

                    if (_userContext.Authenticate(_user.Email, vals["Current Password"]) == null)
                        return "Current password is incorrect.";

                    return null;
                });

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                _user.Password = dlg.Values["New Password (Min 8 chars)"];
                if (_userContext.UpdateUser(_user, updatePassword: true))
                {
                    MessageBox.Show("Password changed successfully.", "Security",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}