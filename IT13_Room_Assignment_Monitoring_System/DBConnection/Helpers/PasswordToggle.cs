using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers
{
    public static class PasswordToggleHelper
    {
        public static void Attach(TextBox passwordBox, PictureBox eyeIcon)
        {
            passwordBox.UseSystemPasswordChar = true;
            eyeIcon.Image = Properties.Resources.Eye_Close;
            eyeIcon.SizeMode = PictureBoxSizeMode.Zoom;
            eyeIcon.Cursor = Cursors.Hand;

            eyeIcon.Click += (sender, e) =>
            {
                bool isCurrentlyHidden = passwordBox.UseSystemPasswordChar;
                passwordBox.UseSystemPasswordChar = !isCurrentlyHidden;

                eyeIcon.Image = isCurrentlyHidden
                    ? Properties.Resources.eye_open
                    : Properties.Resources.Eye_Close;

                passwordBox.Focus();
                passwordBox.SelectionStart = passwordBox.Text.Length;
            };
        }
    }
}
