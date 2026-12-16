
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

        public string SelectedRole { get; private set; } = string.Empty;
        public string Username { get; private set; } = string.Empty;
        public User AuthenticatedUser { get; private set; }

        public frmLogin()
        {
            InitializeComponent();

            picLogo.Image = Properties.Resources.Classify_Logo;
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;

            PlaceholderHelper.Apply(txtUser, "example@gmail.com");

            PlaceholderHelper.Apply(txtPass, "Enter your password");

            PasswordToggleHelper.Attach(txtPass, picTogglePass);

            this.AcceptButton = btnLogin;

            txtUser.TabIndex = 0;
            txtPass.TabIndex = 1;
            btnLogin.TabIndex = 2;

            txtUser.Clear();
            txtPass.Clear();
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

            User user = _userContext.Authenticate(
                usernameInput,
                passwordInput);

            if (user == null)
            {
                MessageBox.Show(
                    "Invalid credentials or inactive account.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (string.IsNullOrWhiteSpace(user.Role) ||
                !(user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                  user.Role.Equals("Faculty", StringComparison.OrdinalIgnoreCase) ||
                  user.Role.Equals("Registrar", StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    "This account has an invalid role. Please contact the system administrator.",
                    "Account Role Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            AuthenticatedUser = user;
            SelectedRole = user.Role;
            Username = user.Email;

            SessionManager.Login(user);

            MessageBox.Show(
                "You have successfully logged in.",
                "Login Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
