using System;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    public partial class frmSignup : Form
    {
        public string RegisteredName { get; private set; }
        public string RegisteredEmail { get; private set; }
        public string RegisteredRole { get; private set; }
        public string RegisteredDepartment { get; private set; }
        public string RegisteredPassword { get; private set; }

        public frmSignup()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 2;
            cmbDepartment.SelectedIndex = 0;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter your full name and email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RegisteredName = txtFullName.Text.Trim();
            RegisteredEmail = txtEmail.Text.Trim();
            RegisteredRole = cmbRole.Text;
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
