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
            public string SubjectCode { get; set; }
            public string Faculty { get; set; }
            public string Room { get; set; }
            public string Status { get; set; }
        }

        public class DashboardSnapshot
        {
            public string Error { get; set; }

            public int SemID { get; set; }
            public string SemesterLabel { get; set; }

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

        /// <summary>Latest available academic semester (same rule the Schedules form uses).</summary>
        public string GetActiveSemesterLabel()
        {
            if (SessionManager.SelectedSemID > 0 && !string.IsNullOrEmpty(SessionManager.SelectedSemesterLabel))
                return SessionManager.SelectedSemesterLabel;

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    int semID;
                    return ReadActiveTerm(conn, out semID);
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

                    int semID;
                    snap.SemesterLabel = ReadActiveTerm(conn, out semID) ?? "No available academic semester";
                    if (SessionManager.SelectedSemID > 0)
                    {
                        semID = SessionManager.SelectedSemID;
                        snap.SemesterLabel = SessionManager.SelectedSemesterLabel;
                    }
                    snap.SemID = semID;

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
                        if (semID > 0 && profileID > 0)
                        {
                            snap.TotalSubjects = ScalarInt(conn,
                                "SELECT COUNT(DISTINCT fl.offerID) FROM faculty_load fl " +
                                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                                "WHERE so.semID = @t AND fl.approval_status = 'Approved'" + flFilter + ";", semID, profileID);

                            snap.MyAssignedUnits = ScalarInt(conn,
                                "SELECT COALESCE(SUM(fl.assigned_unit), 0) FROM faculty_load fl " +
                                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                                "WHERE so.semID = @t AND fl.approval_status = 'Approved'" + flFilter + ";", semID, profileID);
                        }
                    }
                    else
                    {
                        snap.TotalSubjects = ScalarInt(conn, "SELECT COUNT(*) FROM subject;", 0, 0);
                        snap.TotalFaculty = ScalarInt(conn,
                            "SELECT COUNT(*) FROM `user` WHERE role = 'Faculty' AND is_active = 1;", 0, 0);

                        if (semID > 0)
                        {
                            snap.SubjectsOffered = ScalarInt(conn,
                                "SELECT COUNT(*) FROM subject_offer WHERE semID = @t;", semID, 0);

                            snap.FacultyWithLoad = ScalarInt(conn,
                                "SELECT COUNT(DISTINCT fl.userProfileID) FROM faculty_load fl " +
                                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                                "WHERE so.semID = @t AND fl.approval_status = 'Approved';", semID, 0);
                        }
                    }

                    if (semID > 0 && (!facultyOnly || profileID > 0))
                    {
                        snap.ScheduledClasses = ScalarInt(conn,
                            "SELECT COUNT(*) FROM schedule sc " +
                            "INNER JOIN faculty_load fl ON fl.loadID = sc.loadID " +
                            "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                            "WHERE so.semID = @t AND fl.approval_status = 'Approved'" + flFilter + ";", semID, profileID);

                        LoadTodayClasses(conn, snap, semID, profileID, flFilter);
                        LoadNotifications(conn, snap, semID, profileID, facultyOnly, flFilter);
                    }
                }
            }
            catch (Exception ex)
            {
                snap.Error = ex.Message;
            }

            return snap;
        }

        private static string ReadActiveTerm(MySqlConnection conn, out int semID)
        {
            semID = 0;

            string query = "SELECT semID, school_year, semester FROM acad_sem " +
                (SessionManager.SelectedSemID > 0
                    ? "WHERE semID = @semID LIMIT 1;"
                    : "WHERE is_available = 1 ORDER BY semID DESC LIMIT 1;");
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                if (SessionManager.SelectedSemID > 0)
                    cmd.Parameters.AddWithValue("@semID", SessionManager.SelectedSemID);
            using (MySqlDataReader r = cmd.ExecuteReader())
            {
                if (!r.Read())
                    return null;

                semID = Convert.ToInt32(r["semID"]);
                return "AY " + r["school_year"] + " \u2022 " + r["semester"];
            }
            }
        }

        private void LoadTodayClasses(MySqlConnection conn, DashboardSnapshot snap,
            int semID, int profileID, string flFilter)
        {
            string query =
                "SELECT m.start_time, m.end_time, " +
                "       s.title AS subject_name, so.subject_code AS subject_code, " +
                "       COALESCE(CONCAT(u.first_name, ' ', u.last_name), 'Faculty not assigned') AS faculty_name, " +
                "       r.room_number " +
                "FROM offering_meeting m " +
                "INNER JOIN subject_offer so ON so.offerID = m.offerID " +
                "INNER JOIN subject s ON s.subjectID = so.subjectID " +
                "INNER JOIN room r ON r.roomID = m.roomID " +
                "LEFT JOIN faculty_load fl ON fl.offerID = m.offerID AND fl.approval_status = 'Approved' " +
                "LEFT JOIN schedule sc ON sc.meetingID = m.meetingID AND sc.loadID = fl.loadID " +
                "LEFT JOIN user_profile up ON up.userProfileID = fl.userProfileID " +
                "LEFT JOIN `user` u ON u.userID = up.userID " +
                "WHERE so.semID = @t AND m.day_of_week = @day" + flFilter + " " +
                "ORDER BY m.start_time, r.room_number;";

            string today = DateTime.Now.DayOfWeek.ToString();
            TimeSpan now = DateTime.Now.TimeOfDay;

            List<TimeSpan> starts = new List<TimeSpan>();
            List<TimeSpan> ends = new List<TimeSpan>();

            using (MySqlCommand cmd = Cmd(conn, query, semID, profileID, today, 0))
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
                        SubjectCode = r["subject_code"].ToString(),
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
            int semID, int profileID, bool facultyOnly, string flFilter)
        {
            // 1) Faculty loads waiting for approval.
            string pendingQuery =
                "SELECT CONCAT(u.first_name, ' ', u.last_name) AS faculty_name, " +
                "       so.subject_code, fl.assigned_unit, fl.is_overload " +
                "FROM faculty_load fl " +
                "INNER JOIN subject_offer so ON so.offerID = fl.offerID " +
                "INNER JOIN subject s ON s.subjectID = so.subjectID " +
                "INNER JOIN user_profile up ON up.userProfileID = fl.userProfileID " +
                "INNER JOIN `user` u ON u.userID = up.userID " +
                "WHERE fl.approval_status = 'Pending' AND so.semID = @t" + flFilter + " " +
                "ORDER BY fl.loadID DESC;";

            using (MySqlCommand cmd = Cmd(conn, pendingQuery, semID, profileID, null, 0))
            using (MySqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    bool overload = Convert.ToBoolean(r["is_overload"]);

                    snap.Notifications.Add(new NotificationItem
                    {
                        Title = facultyOnly ? "Schedule Invitation" : overload ? "Overload Request" : "Faculty Response Pending",
                        Description = facultyOnly
                            ? r["subject_code"] + " (" + r["assigned_unit"] + " units) is awaiting your response"
                            : r["faculty_name"] + " \u2022 " + r["subject_code"] +
                              " (" + r["assigned_unit"] + " units) is awaiting a response",
                        IsWarning = true,
                        Target = facultyOnly ? NavTarget.FacultySchedule : NavTarget.FacultyLoading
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
                "WHERE so.semID = @t AND u.is_active = 1 AND fl.approval_status = 'Approved'" + flFilter + " " +
                "GROUP BY up.userProfileID, u.first_name, u.last_name, up.max_unit " +
                "HAVING SUM(fl.assigned_unit) > up.max_unit " +
                "ORDER BY u.last_name, u.first_name;";

            using (MySqlCommand cmd = Cmd(conn, overloadQuery, semID, profileID, null, 0))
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

            // 3a) Schedules a faculty member rejected that have not been reassigned yet (staff only).
            //     Disappears on its own once the offering is assigned to someone again.
            string rejectedQuery =
                "SELECT CONCAT(u.first_name, ' ', u.last_name) AS faculty_name, " +
                "       so.subject_code, s.title " +
                "FROM schedule_rejection rj " +
                "INNER JOIN subject_offer so ON so.offerID = rj.offerID " +
                "INNER JOIN subject s ON s.subjectID = so.subjectID " +
                "INNER JOIN user_profile up ON up.userProfileID = rj.userProfileID " +
                "INNER JOIN `user` u ON u.userID = up.userID " +
                "WHERE so.semID = @t " +
                "AND rj.rejectionID = (SELECT MAX(r2.rejectionID) FROM schedule_rejection r2 WHERE r2.offerID = rj.offerID) " +
                "AND NOT EXISTS (SELECT 1 FROM faculty_load fl WHERE fl.offerID = rj.offerID) " +
                "ORDER BY rj.rejected_at DESC;";

            try
            {
                using (MySqlCommand cmd = Cmd(conn, rejectedQuery, semID, 0, null, 0))
                using (MySqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        snap.Notifications.Add(new NotificationItem
                        {
                            Title = "Schedule Rejected",
                            Description = r["faculty_name"] + " rejected " + r["subject_code"] + " - " + r["title"] +
                                          " \u2022 needs reassignment",
                            IsWarning = true,
                            Target = NavTarget.FacultyLoading
                        });
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1146)
            {
                // schedule_rejection is created the first time a faculty member rejects a schedule.
            }

            string unassignedQuery =
                "SELECT so.subject_code, s.title FROM subject_offer so " +
                "INNER JOIN subject s ON s.subjectID = so.subjectID " +
                "WHERE so.semID = @t " +
                "AND NOT EXISTS (SELECT 1 FROM faculty_load fl WHERE fl.offerID = so.offerID) " +
                "ORDER BY so.subject_code;";

            using (MySqlCommand cmd = Cmd(conn, unassignedQuery, semID, 0, null, 0))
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

        private static MySqlCommand Cmd(MySqlConnection conn, string sql,
            int semID, int profileID, string day, int userID)
        {
            MySqlCommand cmd = new MySqlCommand(sql, conn);

            if (sql.Contains("@t")) cmd.Parameters.AddWithValue("@t", semID);
            if (sql.Contains("@p")) cmd.Parameters.AddWithValue("@p", profileID);
            if (sql.Contains("@day")) cmd.Parameters.AddWithValue("@day", day);
            if (sql.Contains("@u")) cmd.Parameters.AddWithValue("@u", userID);

            return cmd;
        }

        private static int ScalarInt(MySqlConnection conn, string sql, int semID, int profileID)
        {
            using (MySqlCommand cmd = Cmd(conn, sql, semID, profileID, null, 0))
            {
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
            }
        }
    }
}
