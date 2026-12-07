
using System;
using System.Windows.Forms;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using IT13_Room_Assignment_Monitoring_System.Models.User;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmLogin : Form
    {
        private readonly UserContext _userContext = new UserContext();
        public string SelectedRole { get; private set; } = "Admin";
        public string Username { get; private set; } = "";
        public User AuthenticatedUser { get; private set; }

        public frmLogin()
        {
            InitializeComponent();

            PasswordToggleHelper.Attach(txtPass, picTogglePass);
            DBStatusConnection.Attach(lblStatusDB, autoRefresh: true, intervalMs: 5000);

            if (cmbRole.Items.Count == 0)
            {
                cmbRole.Items.AddRange(new object[]
                {
                    "Admin",
                    "Registrar",
                    "Faculty"
                });
            }

            cmbRole.SelectedIndex = 0;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRole.Text == "Admin")
                txtUser.Text = "admin@school.edu";
            else if (cmbRole.Text == "Registrar")
                txtUser.Text = "registrar@school.edu";
            else if (cmbRole.Text == "Faculty")
                txtUser.Text = "msantos@school.edu";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usernameInput = txtUser.Text.Trim();
            string passwordInput = txtPass.Text;

            if (string.IsNullOrWhiteSpace(usernameInput) ||
                string.IsNullOrWhiteSpace(passwordInput))
            {
                MessageBox.Show(
                    "Please enter both your email/username and password.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            User user = _userContext.Authenticate(usernameInput, passwordInput);

            if (user == null)
            {
                MessageBox.Show(
                    "Invalid credentials or inactive account.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!string.Equals(user.Role, cmbRole.Text, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "This account is registered under the '" + user.Role +
                    "' role, not '" + cmbRole.Text + "'.",
                    "Role Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            AuthenticatedUser = user;
            SelectedRole = user.Role;
            Username = user.Username;

            SessionManager.Login(user);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Hide();

            try
            {
                using (var signUp = new frmSignup())
                {
                    signUp.StartPosition = FormStartPosition.CenterScreen;

                    if (signUp.ShowDialog() == DialogResult.OK)
                    {
                        cmbRole.SelectedItem = signUp.CreatedUser.Role;
                        txtUser.Text = signUp.CreatedUser.Username;
                        txtPass.Text = signUp.CreatedUser.Password;
                    }
                }
            }
            finally
            {
                Show();
                Activate();
            }
        }
    }
}
