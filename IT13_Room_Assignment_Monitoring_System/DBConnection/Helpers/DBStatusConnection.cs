using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers
{
    public static class DBStatusConnection
    {
        private const string ConnectionString = "server=localhost;user id=root;password=;database=db_subject_loading;";

        public static void Attach(Label statusLabel, bool autoRefresh = true, int intervalMs = 5000)
        {
            statusLabel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            UpdateStatus(statusLabel);

            if (autoRefresh)
            {
                var timer = new Timer { Interval = intervalMs };
                timer.Tick += (sender, e) => UpdateStatus(statusLabel);
                timer.Start();

                if (statusLabel.FindForm() is Form parentForm)
                {
                    parentForm.FormClosed += (sender, e) =>
                    {
                        timer.Stop();
                        timer.Dispose();
                    };
                }
            }
        }

        public static bool UpdateStatus(Label statusLabel)
        {
            try
            {
                using (var conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    statusLabel.Text = "Database Connected.";
                    statusLabel.ForeColor = Color.SeaGreen;
                    return true;
                }
            }
            catch
            {
                statusLabel.Text = "Database Disconnected.";
                statusLabel.ForeColor = Color.Crimson;
                return false;
            }
        }
    }
}
