using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using IT13_Room_Assignment_Monitoring_System.Models.User;
using IT13_Room_Assignment_Monitoring_System.Models.Users;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSignup : Form
    {
        private readonly UserContext _userContext = new UserContext();

        private readonly AcademicContext _academicContext = new AcademicContext();

        public User CreatedUser { get; private set; }

        public frmSignup()
        {
            InitializeComponent();
            picLogo.Image = Properties.Resources.Classify_Logo;
            PlaceholderHelper.Apply(txtFirstName, "Juan");
            PlaceholderHelper.Apply(txtMiddleName, "Santos (optional)");
            PlaceholderHelper.Apply(txtLastName, "Dela Cruz");
            PlaceholderHelper.Apply(txtEmail, "example@gmail.com");
            PlaceholderHelper.Apply(txtPassword, "At least 8 characters");
            PlaceholderHelper.Apply(txtConfirmPassword, "Re-enter your password");
            LoadRoles();
            LoadDepartments();
            PasswordToggleHelper.Attach(txtPassword, picTogglePass);
            PasswordToggleHelper.Attach(txtConfirmPassword, picToggleConfirmPass);
            DBStatusConnection.Attach(lblStatusDB, autoRefresh: true, intervalMs: 5000);
        }

        private void LoadRoles()
        {
            if (cmbRole.Items.Count == 0)
            {
                cmbRole.Items.AddRange(new object[] { "Admin", "Registrar", "Faculty" });
            }
            cmbRole.SelectedIndex = cmbRole.Items.Count > 2 ? 2 : 0;

        }

        private void LoadDepartments()
        {
            try
            {
                var departments = _academicContext.GetDepartments();
                if (departments != null && departments.Count > 0)
                {
                    cmbDepartment.DataSource = departments;
                    cmbDepartment.DisplayMember = "department_code";
                    cmbDepartment.ValueMember = "departmentID";
                    return;
                }
            }
            catch
            {}

            // If no departments this populate the combo box

            if (cmbDepartment.Items.Count == 0)
            {
                cmbDepartment.Items.AddRange(new object[]
                {
                    "CAE – College of Accounting Education",
                    "CAFAE – College of Architecture and Fine Arts Education",
                    "CASE – College of Arts and Sciences Education",
                    "CBAE – College of Business Administration Education",
                    "CCE – College of Computing Education",
                    "CCJE – College of Criminal Justice Education",
                    "CEE – College of Engineering Education",
                    "CHE – College of Hospitality Education",
                    "CHSE – College of Health Sciences Education",
                    "CTE – College of Teacher Education",
                    "CLE – College of Legal Education",
                    "PS – Professional Schools (Graduate School)",
                    "BED – Basic Education Department",
                });
            }
            cmbDepartment.SelectedIndex = 0;
        }

        // Email & Input validation
        private bool isValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                string trimmed = email.Trim();
                var addr = new System.Net.Mail.MailAddress(trimmed);
                return addr.Address == trimmed && addr.Host.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter your first name, last name, or email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!isValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address (e.g., name@umindanao.edu.ph).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (txtPassword.Text.Length < 8)
            {
                MessageBox.Show("Password should be 8 characters or more.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // For adding to Users table

            string selectedRole = string.IsNullOrWhiteSpace(cmbRole.Text) ? "Faculty" : cmbRole.Text;
            int deptId = cmbDepartment.SelectedValue != null && int.TryParse(cmbDepartment.SelectedValue.ToString(), out int parsedDeptId)
                ? parsedDeptId
                : cmbDepartment.SelectedIndex + 1;

            var newUser = new User
            {
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                Fname = txtFirstName.Text.Trim(),
                Mname = string.IsNullOrWhiteSpace(txtMiddleName.Text) ? "" : txtMiddleName.Text.Trim(),
                Lname = txtLastName.Text.Trim(),
                Role = selectedRole,
                is_active = true
            };

            int newUserId = _userContext.AddUser(newUser);
            if (newUserId <= 0)
            {
                MessageBox.Show("Registration failed. The email/username may already be taken or the database is unreachable.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // For adding to UserProfile table

            var profile = new UserProfile
            {
                userID = newUserId,
                departmentID = deptId,
                employee_type = selectedRole.Equals("Faculty", StringComparison.OrdinalIgnoreCase) ? "Full-Time" : "Staff",
                max_unit = selectedRole.Equals("Faculty", StringComparison.OrdinalIgnoreCase) ? 24 : 0
            };

            _userContext.SaveUserProfile(profile);
            CreatedUser = newUser;

            MessageBox.Show($"Account created for {newUser.Lname} ({newUser.Role})!\nYou can now sign in.", "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}