using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers
{
    /// <summary>Shows gray hint text inside an empty TextBox (the Windows "cue banner").</summary>
    public static class PlaceholderHelper
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static void Apply(TextBox box, string placeholder)
        {
            // Re-applied every time the handle is created, because toggling the password
            // character recreates the native control and would otherwise drop the hint.
            EventHandler apply = (sender, e) =>
                SendMessage(box.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholder);

            box.HandleCreated += apply;
            if (box.IsHandleCreated) apply(box, EventArgs.Empty);
        }
    }
}
