using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.User;
using IT13_Room_Assignment_Monitoring_System.Models.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class ucUsers : UserControl
    {
        private readonly UserContext userContext = new UserContext();
        private readonly AcademicContext academicContext = new AcademicContext();

        public ucUsers()
        {
            InitializeComponent();

            if (!HasAdminAccess())
            {
                Enabled = false;
                return;
            }

            cmbRoleFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;

            LoadUsers();
        }

        private bool HasAdminAccess()
        {
            if (SessionManager.IsAdmin())
                return true;

            MessageBox.Show(
                "Access denied. Only Admin users can access User Management.",
                "Access Denied",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                string trimmed = email.Trim();
                var addr = new MailAddress(trimmed);
                return addr.Address == trimmed && addr.Host.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        private List<(int DepartmentID, string Display)> GetDepartmentOptions()
        {
            var options = new List<(int, string)>();
            try
            {
                var departments = academicContext.GetDepartments();
                if (departments != null && departments.Count > 0)
                {
                    foreach (var d in departments)
                    {
                        options.Add((d.departmentID, $"{d.departmentID} - {d.department_code} ({d.department_name})"));
                    }
                    return options;
                }
            }
            catch
            {
            }

            options.Add((5, "5 - CCE (College of Computing Education)"));
            return options;
        }

        private static int ParseSelectedDepartmentId(string selectedOption, int fallbackId = 5)
        {
            if (string.IsNullOrWhiteSpace(selectedOption))
                return fallbackId;

            int dashIndex = selectedOption.IndexOf(" - ", StringComparison.Ordinal);
            if (dashIndex > 0 && int.TryParse(selectedOption.Substring(0, dashIndex), out int deptId))
                return deptId;

            return fallbackId;
        }

        private void LoadUsers()
        {
            if (!HasAdminAccess())
                return;

            dgvUsers.Rows.Clear();

            var users = userContext.GetAllUsers();

            foreach (User user in users)
            {
                dgvUsers.Rows.Add(
                    user.userID,
                    user.GetFullName(),
                    user.Email,
                    user.Role,
                    user.is_active ? "Active" : "Inactive"
                );
            }

            ApplyUserFilters();
        }

        private void ApplyUserFilters()
        {
            if (dgvUsers == null || txtSearch == null ||
                cmbRoleFilter == null || cmbStatusFilter == null)
                return;

            string search = txtSearch.Text.Trim().ToLower();

            string selectedRole = cmbRoleFilter.SelectedItem?.ToString() ?? "All Roles";
            string selectedStatus = cmbStatusFilter.SelectedItem?.ToString() ?? "All Status";

            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string fullName = Convert.ToString(row.Cells["dataGridViewTextBoxColumn2"].Value).ToLower();
                string username = Convert.ToString(row.Cells["dataGridViewTextBoxColumn3"].Value).ToLower();
                string role = Convert.ToString(row.Cells["dataGridViewTextBoxColumn4"].Value);
                string status = Convert.ToString(row.Cells["dataGridViewTextBoxColumn5"].Value);

                bool matchesSearch =
                    fullName.Contains(search) || username.Contains(search);

                bool matchesRole =
                    selectedRole == "All Roles" ||
                    role.Equals(selectedRole, StringComparison.OrdinalIgnoreCase);

                bool matchesStatus =
                    selectedStatus == "All Status" ||
                    status.Equals(selectedStatus, StringComparison.OrdinalIgnoreCase);

                row.Visible = matchesSearch && matchesRole && matchesStatus;
            }
        }

        private int GetSelectedUserID()
        {
            if (dgvUsers.SelectedRows.Count == 0)
                return -1;

            return Convert.ToInt32(
                dgvUsers.SelectedRows[0].Cells["dataGridViewTextBoxColumn1"].Value);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyUserFilters();
        }

        private void cmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyUserFilters();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyUserFilters();
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            if (!HasAdminAccess())
                return;

            var deptOptions = GetDepartmentOptions();
            string[] deptLabels = deptOptions.Select(d => d.Display).ToArray();
            string defaultDept = deptLabels.FirstOrDefault(x => x.Contains("CCE")) ?? deptLabels[0];

            using (var dlg = new SampleEntryDialog(
                "Create User Account",
                new[]
                {
                    ("First Name", "", (string[])null),
                    ("Middle Name (Optional)", "", (string[])null),
                    ("Last Name", "", (string[])null),
                    ("Institutional Email", "", (string[])null),
                    ("Password (Min 8 chars)", "", (string[])null),
                    ("System Role", "Faculty", new[] { "Admin", "Registrar", "Faculty" }),
                    ("Department", defaultDept, deptLabels),
                    ("Employment Type", "Full-Time", new[] { "Full-Time", "Part-Time", "Staff" }),
                    ("Max Teaching Units", "24", (string[])null)
                }))
            {
                dlg.BindRoleDepartmentToggle("System Role", "Department");

                dlg.SetValidator(vals =>
                {
                    if (string.IsNullOrWhiteSpace(vals["First Name"]) ||
                        string.IsNullOrWhiteSpace(vals["Last Name"]) ||
                        string.IsNullOrWhiteSpace(vals["Institutional Email"]) ||
                        string.IsNullOrWhiteSpace(vals["Password (Min 8 chars)"]))
                        return "Please complete all required fields.";

                    if (!IsValidEmail(vals["Institutional Email"]))
                        return "Please enter a valid email address (e.g., name@umindanao.edu.ph).";

                    if (vals["Password (Min 8 chars)"].Length < 8)
                        return "Password must be at least 8 characters long.";

                    bool isFaculty = string.Equals(vals["System Role"], "Faculty", StringComparison.OrdinalIgnoreCase);
                    if (isFaculty && (!int.TryParse(vals["Max Teaching Units"], out int units) || units < 0 || units > 48))
                        return "Max Teaching Units must be a number between 0 and 48.";

                    return null;
                });

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                string role = dlg.Values["System Role"];
                bool isAdmin = role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
                bool isFacultyRole = role.Equals("Faculty", StringComparison.OrdinalIgnoreCase);

                string empType = isFacultyRole ? dlg.Values["Employment Type"] : "Staff";
                int maxUnits = isFacultyRole ? int.Parse(dlg.Values["Max Teaching Units"]) : 0;

                User newUser = new User
                {
                    Fname = dlg.Values["First Name"].Trim(),
                    Mname = dlg.Values["Middle Name (Optional)"].Trim(),
                    Lname = dlg.Values["Last Name"].Trim(),
                    Email = dlg.Values["Institutional Email"].Trim(),
                    Password = dlg.Values["Password (Min 8 chars)"],
                    Role = role,
                    is_active = true
                };

                UserProfile profile = isAdmin
                    ? null
                    : new UserProfile
                    {
                        departmentID = ParseSelectedDepartmentId(dlg.Values["Department"]),
                        employee_type = empType,
                        max_unit = maxUnits
                    };

                btnAddUser.Enabled = false;
                Cursor = Cursors.WaitCursor;
                int newUserID;
                try
                {
                    newUserID = await Task.Run(() => userContext.AddUserWithProfile(newUser, profile));
                }
                finally
                {
                    btnAddUser.Enabled = true;
                    Cursor = Cursors.Default;
                }

                if (newUserID <= 0)
                {
                    MessageBox.Show(
                        "Failed to create account. The email may already be registered.",
                        "Account Creation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(
                    $"Account created successfully for {newUser.GetFullName()} ({newUser.Role})!",
                    "User Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadUsers();
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (!HasAdminAccess())
                return;

            int userID = GetSelectedUserID();

            if (userID < 0)
            {
                MessageBox.Show("Please select a user account to edit.");
                return;
            }

            User selectedUser = userContext.GetAllUsers().FirstOrDefault(u => u.userID == userID);
            if (selectedUser == null)
            {
                MessageBox.Show("User account not found.");
                return;
            }

            UserProfile existingProfile = userContext.GetUserProfile(userID) ?? new UserProfile
            {
                userID = userID,
                departmentID = 5,
                employee_type = selectedUser.Role.Equals("Faculty", StringComparison.OrdinalIgnoreCase) ? "Full-Time" : "Staff",
                max_unit = selectedUser.Role.Equals("Faculty", StringComparison.OrdinalIgnoreCase) ? 24 : 0
            };

            var deptOptions = GetDepartmentOptions();
            string[] deptLabels = deptOptions.Select(d => d.Display).ToArray();
            string currentDept = deptLabels.FirstOrDefault(x => x.StartsWith(existingProfile.departmentID + " - ")) ?? deptLabels[0];

            using (var dlg = new SampleEntryDialog(
                "Edit User Account",
                new[]
                {
                    ("First Name", selectedUser.Fname, (string[])null),
                    ("Middle Name (Optional)", selectedUser.Mname, (string[])null),
                    ("Last Name", selectedUser.Lname, (string[])null),
                    ("Institutional Email", selectedUser.Email, (string[])null),
                    ("New Password (leave blank to keep current)", "", (string[])null),
                    ("System Role", selectedUser.Role, new[] { "Admin", "Registrar", "Faculty" }),
                    ("Department", currentDept, deptLabels),
                    ("Employment Type", existingProfile.employee_type, new[] { "Full-Time", "Part-Time", "Staff" }),
                    ("Max Teaching Units", existingProfile.max_unit.ToString(), (string[])null)
                }))
            {
                dlg.BindRoleDepartmentToggle("System Role", "Department");

                dlg.SetValidator(vals =>
                {
                    if (string.IsNullOrWhiteSpace(vals["First Name"]) ||
                        string.IsNullOrWhiteSpace(vals["Last Name"]) ||
                        string.IsNullOrWhiteSpace(vals["Institutional Email"]))
                        return "First name, last name, and email are required.";

                    if (!IsValidEmail(vals["Institutional Email"]))
                        return "Please enter a valid email address.";

                    string newPass = vals["New Password (leave blank to keep current)"];
                    if (!string.IsNullOrWhiteSpace(newPass) && newPass.Length < 8)
                        return "New password must be at least 8 characters long.";

                    bool isFaculty = string.Equals(vals["System Role"], "Faculty", StringComparison.OrdinalIgnoreCase);
                    if (isFaculty && (!int.TryParse(vals["Max Teaching Units"], out int units) || units < 0 || units > 48))
                        return "Max Teaching Units must be a number between 0 and 48.";

                    return null;
                });

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                string role = dlg.Values["System Role"];
                bool isAdmin = role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
                bool isFacultyRole = role.Equals("Faculty", StringComparison.OrdinalIgnoreCase);

                string empType = isFacultyRole ? dlg.Values["Employment Type"] : "Staff";
                int maxUnits = isFacultyRole ? int.Parse(dlg.Values["Max Teaching Units"]) : 0;

                selectedUser.Fname = dlg.Values["First Name"].Trim();
                selectedUser.Mname = dlg.Values["Middle Name (Optional)"].Trim();
                selectedUser.Lname = dlg.Values["Last Name"].Trim();
                selectedUser.Email = dlg.Values["Institutional Email"].Trim();
                selectedUser.Role = role;

                string passwordInput = dlg.Values["New Password (leave blank to keep current)"];
                bool updatePassword = !string.IsNullOrWhiteSpace(passwordInput);
                if (updatePassword)
                    selectedUser.Password = passwordInput;

                if (userContext.UpdateUser(selectedUser, updatePassword))
                {
                    bool profileSaved = true;
                    if (!isAdmin)
                    {
                        existingProfile.departmentID = ParseSelectedDepartmentId(dlg.Values["Department"], existingProfile.departmentID);
                        existingProfile.employee_type = empType;
                        existingProfile.max_unit = maxUnits;
                        profileSaved = userContext.SaveOrUpdateUserProfile(existingProfile);
                    }

                    MessageBox.Show(profileSaved
                            ? "User account updated successfully."
                            : "The user account details were updated, but the faculty profile could not be saved. Reopen the account and retry the profile update.",
                        profileSaved ? "Account Updated" : "Profile Update Incomplete",
                        MessageBoxButtons.OK,
                        profileSaved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                    LoadUsers();
                }
                else
                {
                    MessageBox.Show("The user account could not be updated. Check the entered details and try again.",
                        "Update User Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (!HasAdminAccess())
                return;

            int userID = GetSelectedUserID();

            if (userID < 0)
            {
                MessageBox.Show("Please select a user account to delete.");
                return;
            }

            string fullName = Convert.ToString(
                dgvUsers.SelectedRows[0].Cells["dataGridViewTextBoxColumn2"].Value);

            if (SessionManager.CurrentUser != null &&
                SessionManager.CurrentUser.userID == userID)
            {
                MessageBox.Show("You cannot delete your own account while logged in.");
                return;
            }

            if (MessageBox.Show(
                "Are you sure you want to delete this account?\n\nUser: " + fullName,
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (userContext.DeleteUser(userID))
            {
                MessageBox.Show("User account deleted successfully.");
                LoadUsers();
            }
            else
            {
                MessageBox.Show("The user account could not be deleted. It may be linked to existing records.",
                    "Delete User Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnToggleStatus_Click(object sender, EventArgs e)
        {
            if (!HasAdminAccess())
                return;

            int userID = GetSelectedUserID();

            if (userID < 0)
            {
                MessageBox.Show("Please select a user account.");
                return;
            }

            DataGridViewRow selectedRow = dgvUsers.SelectedRows[0];

            string fullName = Convert.ToString(
                selectedRow.Cells["dataGridViewTextBoxColumn2"].Value);

            string currentStatus = Convert.ToString(
                selectedRow.Cells["dataGridViewTextBoxColumn5"].Value);

            bool activate = currentStatus == "Inactive";

            if (!activate &&
                SessionManager.CurrentUser != null &&
                SessionManager.CurrentUser.userID == userID)
            {
                MessageBox.Show("You cannot deactivate your own account while logged in.");
                return;
            }

            string action = activate ? "activate" : "deactivate";

            if (MessageBox.Show(
                "Are you sure you want to " + action + " this account?\n\nUser: " + fullName,
                "Confirm Account Status",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (userContext.SetUserStatus(userID, activate))
            {
                MessageBox.Show("User account " + action + "d successfully.");
                LoadUsers();
            }
            else
            {
                MessageBox.Show("The account status could not be changed. Refresh the user list and try again.",
                    "Status Change Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
