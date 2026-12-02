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

            using (var login = new frmLogin())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new frmMain(login.SelectedRole, login.Username));
                }
            }
        }
    }
}
