using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.User;
using IT13_Room_Assignment_Monitoring_System.Models.Users;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSignup : Form
    {
        private readonly UserContext _userContext = new UserContext();

        private readonly AcademicContext _academicContext = new AcademicContext();

        public string RegisteredName { get; private set; }
        public string RegisteredEmail { get; private set; }
        public string RegisteredRole { get; private set; }
        public string RegisteredDepartment { get; private set; }
        public string RegisteredPassword { get; private set; }

        public frmSignup()
        {
            InitializeComponent();
            LoadRoles();
            LoadDepartments();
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
            {
                
            }

            if (cmbDepartment.Items.Count == 0)
            {
                cmbDepartment.Items.AddRange(new object[]
                {
                    "CCS - College of Computing Studies",
                    "CEA - College of Engineering and Architecture",
                    "CBA - College of Business Administration",
                    "CAS - College of Arts and Sciences",
                    "CED - College of Education"
                });
            }
            cmbDepartment.SelectedIndex = 0;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter your full name and email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            string[] nameParts = txtFullName.Text.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string fname = nameParts[0];
            string lname = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : nameParts[0];

            string selectedRole = string.IsNullOrWhiteSpace(cmbRole.Text) ? "Faculty" : cmbRole.Text;
            int deptId = cmbDepartment.SelectedValue != null && int.TryParse(cmbDepartment.SelectedValue.ToString(), out int parsedDeptId)
                ? parsedDeptId
                : cmbDepartment.SelectedIndex + 1;

            var newUser = new User
            {
                Username = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                Fname = fname,
                Mname = "",
                Lname = lname,
                Role = selectedRole,
                is_active = true
            };

            int newUserId = _userContext.AddUser(newUser);
            if (newUserId <= 0)
            {
                MessageBox.Show("Registration failed. The email/username may already be taken or the database is unreachable.",
                    "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var profile = new UserProfile
            {
                userID = newUserId,
                departmentID = deptId,
                employee_type = selectedRole.Equals("Faculty", StringComparison.OrdinalIgnoreCase) ? "Full-Time" : "Staff",
                max_unit = selectedRole.Equals("Faculty", StringComparison.OrdinalIgnoreCase) ? 24 : 0
            };

            _userContext.SaveUserProfile(profile);

            RegisteredName = txtFullName.Text.Trim();
            RegisteredEmail = txtEmail.Text.Trim();
            RegisteredRole = selectedRole;
            RegisteredDepartment = cmbDepartment.Text;
            RegisteredPassword = txtPassword.Text;

            MessageBox.Show($"Account created for {RegisteredName} ({RegisteredRole})!\nYou can now sign in.",
                "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void lnkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void lblSub_Click(object sender, EventArgs e)
        {
        }
    }
}