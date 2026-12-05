using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    /// <summary>
    /// Read-only queries that feed the dashboard. Everything is computed from
    /// the live tables, so any change made in another module shows up on the
    /// next refresh.
    /// </summary>
    public class DashboardContext : BaseMySQLContext
    {
        public class NotificationItem
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public bool IsWarning { get; set; }
            public NavTarget Target { get; set; }
        }

        public class LiveClassRow
        {
            public string Time { get; set; }
            public string Subject { get; set; }
            public string Section { get; set; }
            public string Faculty { get; set; }
            public string Room { get; set; }
            public string Status { get; set; }
        }

        public class DashboardSnapshot
        {
            public string Error { get; set; }

            public int TermID { get; set; }
            public string TermLabel { get; set; }

            public int TotalSubjects { get; set; }
            public int SubjectsOffered { get; set; }
            public int TotalFaculty { get; set; }
            public int FacultyWithLoad { get; set; }
            public int TotalRooms { get; set; }
            public int AvailableRooms { get; set; }
            public int ScheduledClasses { get; set; }
            public int ClassesInSession { get; set; }

            // Faculty role only.
            public int MyAssignedUnits { get; set; }
            public int MyMaxUnits { get; set; }

            public List<NotificationItem> Notifications { get; } = new List<NotificationItem>();
            public List<LiveClassRow> TodayClasses { get; } = new List<LiveClassRow>();

            public int NotificationCount => Notifications.Count;
        }

        /// <summary>Latest available academic term (same rule the Schedules form uses).</summary>
        public string GetActiveTermLabel()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    int termID;
                    return ReadActiveTerm(conn, out termID);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <param name="facultyOnly">True for the Faculty role: every figure is limited to that user's own load.</param>
        /// <param name="userID">The logged-in user's userID (only used when facultyOnly).</param>
        public DashboardSnapshot Load(bool facultyOnly, int userID)
        {
            DashboardSnapshot snap = new DashboardSnapshot();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    int termID;
                    snap.TermLabel = ReadActiveTerm(conn, out termID) ?? "No available academic term";
                    snap.TermID = termID;

                    int profileID = 0;
                    if (facultyOnly)
                    {
                        using (MySqlCommand cmd = Cmd(conn,
                            "SELECT userProfileID, max_unit FROM user_profile WHERE userID = @u LIMIT 1;",
                            0, 0, null, userID))
                        using (MySqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                profileID = Convert.ToInt32(r["userProfileID"]);
                                snap.MyMaxUnits = Convert.ToInt32(r["max_unit"]);
                            }
                        }
                    }

                    string flFilter = facultyOnly ? " AND fl.userProfileID = @p" : "";

                    // Rooms are not term-bound.
                    using (MySqlCommand cmd = Cmd(conn,
                        "SELECT COUNT(*) AS total, " +
                        "COALESCE(SUM(CASE WHEN is_available = 1 THEN 1 ELSE 0 END), 0) AS available " +
                        "FROM room;", 0, 0, null, 0))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            snap.TotalRooms = Convert.ToInt32(r["total"]);
                            snap.AvailableRooms = Convert.ToInt32(r["available"]);
                        }
                    }

                    if (facultyOnly)
                    {
                        if (termID > 0 && profileID > 0)
                        {
                            snap.TotalSubjects = ScalarInt(conn,
                                "SELECT COUNT(DISTINCT fl.offerID) FROM faculty_load fl " +
                                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                                "WHERE so.termID = @t" + flFilter + ";", termID, profileID);

                            snap.MyAssignedUnits = ScalarInt(conn,
                                "SELECT COALESCE(SUM(fl.assigned_unit), 0) FROM faculty_load fl " +
                                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                                "WHERE so.termID = @t" + flFilter + ";", termID, profileID);
                        }
                    }
                    else
                    {
                        snap.TotalSubjects = ScalarInt(conn, "SELECT COUNT(*) FROM subject;", 0, 0);
                        snap.TotalFaculty = ScalarInt(conn,
                            "SELECT COUNT(*) FROM `user` WHERE role = 'Faculty' AND is_active = 1;", 0, 0);

                        if (termID > 0)
                        {
                            snap.SubjectsOffered = ScalarInt(conn,
                                "SELECT COUNT(*) FROM subject_offer WHERE termID = @t;", termID, 0);

                            snap.FacultyWithLoad = ScalarInt(conn,
                                "SELECT COUNT(DISTINCT fl.userProfileID) FROM faculty_load fl " +
                                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                                "WHERE so.termID = @t;", termID, 0);
                        }
                    }

                    if (termID > 0 && (!facultyOnly || profileID > 0))
                    {
                        snap.ScheduledClasses = ScalarInt(conn,
                            "SELECT COUNT(*) FROM schedule sc " +
                            "INNER JOIN faculty_load fl ON fl.loadID = sc.loadID " +
                            "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                            "WHERE so.termID = @t" + flFilter + ";", termID, profileID);

                        LoadTodayClasses(conn, snap, termID, profileID, flFilter);
                        LoadNotifications(conn, snap, termID, profileID, facultyOnly, flFilter);
                    }
                }
            }
            catch (Exception ex)
            {
                snap.Error = ex.Message;
            }

            return snap;
        }

        private static string ReadActiveTerm(MySqlConnection conn, out int termID)
        {
            termID = 0;

            using (MySqlCommand cmd = new MySqlCommand(
                "SELECT termID, school_year, semester FROM acad_term " +
                "WHERE is_available = 1 ORDER BY termID DESC LIMIT 1;", conn))
            using (MySqlDataReader r = cmd.ExecuteReader())
            {
                if (!r.Read())
                    return null;

                termID = Convert.ToInt32(r["termID"]);
                return "AY " + r["school_year"] + " \u2022 " + r["semester"];
            }
        }

        private void LoadTodayClasses(MySqlConnection conn, DashboardSnapshot snap,
            int termID, int profileID, string flFilter)
        {
            string query =
                "SELECT ts.start_time, ts.end_time, " +
                "       CONCAT(s.subject_code, ' - ', s.title) AS subject_name, " +
                "       CONCAT(sec.program, ' - Year ', sec.year_level, ' - ', sec.section_name) AS section_name, " +
                "       CONCAT(u.first_name, ' ', u.last_name) AS faculty_name, " +
                "       r.room_number " +
                "FROM schedule sc " +
                "INNER JOIN time_slot ts ON ts.slotID = sc.slotID " +
                "INNER JOIN section sec ON sec.sectionID = sc.sectionID " +
                "INNER JOIN room r ON r.roomID = sc.roomID " +
                "INNER JOIN faculty_load fl ON fl.loadID = sc.loadID " +
                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                "INNER JOIN subject s ON s.subjectID = so.subjectID " +
                "INNER JOIN user_profile up ON up.userProfileID = fl.userProfileID " +
                "INNER JOIN `user` u ON u.userID = up.userID " +
                "WHERE so.termID = @t AND ts.day_of_week = @day" + flFilter + " " +
                "ORDER BY ts.start_time, r.room_number;";

            string today = DateTime.Now.DayOfWeek.ToString();
            TimeSpan now = DateTime.Now.TimeOfDay;

            List<TimeSpan> starts = new List<TimeSpan>();
            List<TimeSpan> ends = new List<TimeSpan>();

            using (MySqlCommand cmd = Cmd(conn, query, termID, profileID, today, 0))
            using (MySqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    TimeSpan start = (TimeSpan)r["start_time"];
                    TimeSpan end = (TimeSpan)r["end_time"];

                    starts.Add(start);
                    ends.Add(end);

                    snap.TodayClasses.Add(new LiveClassRow
                    {
                        Time = FormatTime(start) + " - " + FormatTime(end),
                        Subject = r["subject_name"].ToString(),
                        Section = r["section_name"].ToString(),
                        Faculty = r["faculty_name"].ToString(),
                        Room = r["room_number"].ToString()
                    });
                }
            }

            // Work out the next start time that has not begun yet.
            bool hasNext = false;
            TimeSpan nextStart = TimeSpan.Zero;
            for (int i = 0; i < starts.Count; i++)
            {
                if (starts[i] > now && (!hasNext || starts[i] < nextStart))
                {
                    hasNext = true;
                    nextStart = starts[i];
                }
            }

            for (int i = 0; i < snap.TodayClasses.Count; i++)
            {
                string status;
                if (now >= ends[i]) status = "Completed";
                else if (now >= starts[i]) { status = "Ongoing"; snap.ClassesInSession++; }
                else if (hasNext && starts[i] == nextStart) status = "Up Next";
                else status = "Scheduled";

                snap.TodayClasses[i].Status = status;
            }
        }

        private void LoadNotifications(MySqlConnection conn, DashboardSnapshot snap,
            int termID, int profileID, bool facultyOnly, string flFilter)
        {
            // 1) Faculty loads waiting for approval.
            string pendingQuery =
                "SELECT CONCAT(u.first_name, ' ', u.last_name) AS faculty_name, " +
                "       s.subject_code, fl.assigned_unit, fl.is_overload " +
                "FROM faculty_load fl " +
                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                "INNER JOIN subject s ON s.subjectID = so.subjectID " +
                "INNER JOIN user_profile up ON up.userProfileID = fl.userProfileID " +
                "INNER JOIN `user` u ON u.userID = up.userID " +
                "WHERE fl.approval_status = 'Pending' AND so.termID = @t" + flFilter + " " +
                "ORDER BY fl.loadID DESC;";

            using (MySqlCommand cmd = Cmd(conn, pendingQuery, termID, profileID, null, 0))
            using (MySqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    bool overload = Convert.ToBoolean(r["is_overload"]);

                    snap.Notifications.Add(new NotificationItem
                    {
                        Title = overload ? "Overload Request" : "Load Approval Pending",
                        Description = r["faculty_name"] + " \u2022 " + r["subject_code"] +
                                      " (" + r["assigned_unit"] + " units) awaiting approval",
                        IsWarning = true,
                        Target = NavTarget.FacultyLoading
                    });
                }
            }

            // 2) Faculty whose assigned units exceed their maximum for the term.
            string overloadQuery =
                "SELECT CONCAT(u.first_name, ' ', u.last_name) AS faculty_name, " +
                "       up.max_unit, SUM(fl.assigned_unit) AS total_units " +
                "FROM faculty_load fl " +
                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                "INNER JOIN user_profile up ON up.userProfileID = fl.userProfileID " +
                "INNER JOIN `user` u ON u.userID = up.userID " +
                "WHERE so.termID = @t AND u.is_active = 1" + flFilter + " " +
                "GROUP BY up.userProfileID, u.first_name, u.last_name, up.max_unit " +
                "HAVING SUM(fl.assigned_unit) > up.max_unit " +
                "ORDER BY u.last_name, u.first_name;";

            using (MySqlCommand cmd = Cmd(conn, overloadQuery, termID, profileID, null, 0))
            using (MySqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    snap.Notifications.Add(new NotificationItem
                    {
                        Title = "Overload Alert",
                        Description = r["faculty_name"] + " is at " + r["total_units"] +
                                      " / " + r["max_unit"] + " units",
                        IsWarning = true,
                        Target = NavTarget.FacultyLoading
                    });
                }
            }

            // 3) Offered subjects nobody teaches yet (staff only).
            if (facultyOnly)
                return;

            string unassignedQuery =
                "SELECT s.subject_code, s.title FROM subject_offer so " +
                "INNER JOIN subject s ON s.subjectID = so.subjectID " +
                "WHERE so.termID = @t " +
                "AND NOT EXISTS (SELECT 1 FROM faculty_load fl WHERE fl.offerID = so.offerID) " +
                "ORDER BY s.subject_code;";

            using (MySqlCommand cmd = Cmd(conn, unassignedQuery, termID, 0, null, 0))
            using (MySqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    snap.Notifications.Add(new NotificationItem
                    {
                        Title = "Unassigned Subject",
                        Description = r["subject_code"] + " - " + r["title"] + " has no faculty yet",
                        IsWarning = false,
                        Target = NavTarget.FacultyLoading
                    });
                }
            }
        }

        // ---- helpers -------------------------------------------------------

        private static string FormatTime(TimeSpan t)
        {
            return DateTime.Today.Add(t).ToString("hh:mm tt", CultureInfo.InvariantCulture);
        }

        // Parameters are only added when the query actually uses them
        // (@t = term, @p = user profile, @day = weekday name, @u = user id).
        private static MySqlCommand Cmd(MySqlConnection conn, string sql,
            int termID, int profileID, string day, int userID)
        {
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            if (sql.Contains("@t")) cmd.Parameters.AddWithValue("@t", termID);
            if (sql.Contains("@p")) cmd.Parameters.AddWithValue("@p", profileID);
            if (sql.Contains("@day")) cmd.Parameters.AddWithValue("@day", day);
            if (sql.Contains("@u")) cmd.Parameters.AddWithValue("@u", userID);

            return cmd;
        }

        private static int ScalarInt(MySqlConnection conn, string sql, int termID, int profileID)
        {
            using (MySqlCommand cmd = Cmd(conn, sql, termID, profileID, null, 0))
            {
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
            }
        }
    }
}
