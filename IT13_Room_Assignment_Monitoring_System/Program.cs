using System;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK || !SessionManager.IsLoggedIn)
                        return;
                }

                bool returnToLogin;
                using (var main = new frmMain())
                {
                    Application.Run(main);
                    returnToLogin = main.ReturnToLogin;
                }

                if (!returnToLogin)
                    return;
            }
        }
    }
}
