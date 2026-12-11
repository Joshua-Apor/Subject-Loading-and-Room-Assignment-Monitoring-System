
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

        public frmLogin()
        {
            InitializeComponent();

            picLogo.Image = Properties.Resources.Classify_Logo;
            PlaceholderHelper.Apply(txtEmail, "example@gmail.com");
            PlaceholderHelper.Apply(txtPass, "Enter your password");

            PasswordToggleHelper.Attach(txtPass, picTogglePass);

            if (cmbRole.Items.Count == 0)
            {
                cmbRole.Items.AddRange(new object[] {"Admin", "Registrar", "Faculty" });
            }

            cmbRole.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string emailInput = txtEmail.Text.Trim();
            string passwordInput = txtPass.Text;

            if (string.IsNullOrWhiteSpace(emailInput) || string.IsNullOrWhiteSpace(passwordInput))
            {
                MessageBox.Show("Please enter both your email/username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = _userContext.Authenticate(emailInput, passwordInput);

            if (user == null)
            {
                MessageBox.Show( "Invalid credentials or inactive account.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.Equals(user.Role, cmbRole.Text, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This account is registered under the '" + user.Role +"' role, not '" + cmbRole.Text + "'.", "Role Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }
            if (passwordInput.Length < 8)
            {
                MessageBox.Show("Password should be 8 characters or more.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SessionManager.Login(user);

            string welcomeName = string.IsNullOrWhiteSpace(user.Fname)
                ? user.Email
                : user.Fname.Trim();

            MessageBox.Show(
                "Welcome, " + welcomeName + "!\nYou have signed in as " + user.Role + ".",
                "Welcome",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }


        // Save the data from the signup to the login form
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

