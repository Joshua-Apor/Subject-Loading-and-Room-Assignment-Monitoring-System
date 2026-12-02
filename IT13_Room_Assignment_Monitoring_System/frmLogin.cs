using System;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmLogin : Form
    {
        public string SelectedRole { get; private set; } = "Admin";
        public string Username { get; private set; } = "admin@school.edu";

        public frmLogin()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRole.Text == "Admin") txtUser.Text = "admin@school.edu";
            else if (cmbRole.Text == "Registrar") txtUser.Text = "registrar@school.edu";
            else txtUser.Text = "msantos@school.edu";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            SelectedRole = string.IsNullOrWhiteSpace(cmbRole.Text) ? "Admin" : cmbRole.Text;
            Username = string.IsNullOrWhiteSpace(txtUser.Text) ? "admin@school.edu" : txtUser.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var signUp = new frmSignup())
            {
                if (signUp.ShowDialog(this) == DialogResult.OK)
                {
                    cmbRole.SelectedItem = signUp.RegisteredRole;
                    txtUser.Text = signUp.RegisteredEmail;
                    txtPass.Text = signUp.RegisteredPassword;
                }
            }
        }
    }
}
