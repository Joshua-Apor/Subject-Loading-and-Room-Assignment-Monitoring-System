
using System;
using System.Windows.Forms;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.User;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmUsers : UserControl
    {
        private readonly UserContext userContext = new UserContext();

        public frmUsers()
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
                    user.Username,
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

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (!HasAdminAccess())
                return;

            using (var dlg = new SampleEntryDialog(
                "Create User Account",
                new[]
                {
                    ("First Name", "", (string[])null),
                    ("Middle Name", "", (string[])null),
                    ("Last Name", "", (string[])null),
                    ("Username / Email", "", (string[])null),
                    ("Password", "", (string[])null),
                    ("System Role", "Faculty", new[] { "Admin", "Registrar", "Faculty" })
                }))
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                if (string.IsNullOrWhiteSpace(dlg.Values["First Name"]) ||
                    string.IsNullOrWhiteSpace(dlg.Values["Last Name"]) ||
                    string.IsNullOrWhiteSpace(dlg.Values["Username / Email"]) ||
                    string.IsNullOrWhiteSpace(dlg.Values["Password"]))
                {
                    MessageBox.Show("Please complete all required fields.");
                    return;
                }

                User newUser = new User
                {
                    Fname = dlg.Values["First Name"],
                    Mname = dlg.Values["Middle Name"],
                    Lname = dlg.Values["Last Name"],
                    Username = dlg.Values["Username / Email"],
                    Password = dlg.Values["Password"],
                    Role = dlg.Values["System Role"],
                    is_active = true
                };

                int newUserID = userContext.AddUser(newUser);

                if (newUserID > 0)
                {
                    MessageBox.Show("User account created successfully!");
                    LoadUsers();
                }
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

            User selectedUser = null;

            foreach (User user in userContext.GetAllUsers())
            {
                if (user.userID == userID)
                {
                    selectedUser = user;
                    break;
                }
            }

            if (selectedUser == null)
            {
                MessageBox.Show("User account not found.");
                return;
            }

            using (var dlg = new SampleEntryDialog(
                "Edit User Account",
                new[]
                {
                    ("First Name", selectedUser.Fname, (string[])null),
                    ("Middle Name", selectedUser.Mname, (string[])null),
                    ("Last Name", selectedUser.Lname, (string[])null),
                    ("Username / Email", selectedUser.Username, (string[])null),
                    ("New Password (leave blank to keep current)", "", (string[])null),
                    ("System Role", selectedUser.Role, new[] { "Admin", "Registrar", "Faculty" })
                }))
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                if (string.IsNullOrWhiteSpace(dlg.Values["First Name"]) ||
                    string.IsNullOrWhiteSpace(dlg.Values["Last Name"]) ||
                    string.IsNullOrWhiteSpace(dlg.Values["Username / Email"]))
                {
                    MessageBox.Show("First name, last name, and username are required.");
                    return;
                }

                selectedUser.Fname = dlg.Values["First Name"];
                selectedUser.Mname = dlg.Values["Middle Name"];
                selectedUser.Lname = dlg.Values["Last Name"];
                selectedUser.Username = dlg.Values["Username / Email"];
                selectedUser.Role = dlg.Values["System Role"];

                bool updatePassword = !string.IsNullOrWhiteSpace(
                    dlg.Values["New Password (leave blank to keep current)"]);

                if (updatePassword)
                {
                    selectedUser.Password =
                        dlg.Values["New Password (leave blank to keep current)"];
                }

                if (userContext.UpdateUser(selectedUser, updatePassword))
                {
                    MessageBox.Show("User account updated successfully!");
                    LoadUsers();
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
        }
    }
}
