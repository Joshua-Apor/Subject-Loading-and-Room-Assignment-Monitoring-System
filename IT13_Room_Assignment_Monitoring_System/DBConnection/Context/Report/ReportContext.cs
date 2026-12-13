using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class ReportContext : BaseMySQLContext
    {
        public class ReportRow
        {
            public string Col1 { get; set; }
            public string Col2 { get; set; }
            public string Col3 { get; set; }
            public string Col4 { get; set; }
            public string Col5 { get; set; }
        }

        public class ReportResult
        {
            public int SemID { get; set; }
            public string SemesterLabel { get; set; } = "No Active Semester";
            public string[] Headers { get; set; } = new string[5];
            public List<ReportRow> Rows { get; set; } = new List<ReportRow>();
            public string Error { get; set; }
        }

        public ReportResult LoadReport(int reportIndex)
        {
            var result = new ReportResult();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    result.SemID = GetActiveSemester(conn, out string label);
                    result.SemesterLabel = label;

                    switch (reportIndex)
                    {
                        case 0:
                            result.Headers = new[] { "Faculty Member", "Department", "Assigned Units / Max", "Utilization %", "Remarks" };
                            if (result.SemID > 0) LoadFacultyLoading(conn, result);
                            break;
                        case 1:
                            result.Headers = new[] { "Room", "Type (Capacity)", "Scheduled Hours / Week", "Utilization %", "Remarks" };
                            if (result.SemID > 0) LoadRoomUtilization(conn, result);
                            break;
                        case 2:
                            result.Headers = new[] { "Subject", "Subject Code", "Faculty", "Room (Type)", "Day & Time" };
                            if (result.SemID > 0) LoadMasterSchedule(conn, result);
                            break;
                        case 3:
                            result.Headers = new[] { "Conflict Type", "Resource / Person", "Conflicting Classes", "Day & Time", "Severity" };
                            if (result.SemID > 0) LoadConflictAudit(conn, result);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Error = ex.Message;
            }

            return result;
        }

        private static int GetActiveSemester(MySqlConnection conn, out string label)
        {
            label = "No Active Semester";
            string sql = "SELECT semID, school_year, semester FROM acad_sem " +
                (SessionManager.SelectedSemID > 0
                    ? "WHERE semID = @semID LIMIT 1;"
                    : "WHERE is_available = 1 ORDER BY semID DESC LIMIT 1;");
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (SessionManager.SelectedSemID > 0)
                    cmd.Parameters.AddWithValue("@semID", SessionManager.SelectedSemID);

                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        label = $"AY {r.GetString("school_year")} \u2022 {r.GetString("semester")}";
                        return r.GetInt32("semID");
                    }
                }
            }
            return 0;
        }

        // 1. Faculty Loading Report
        private static void LoadFacultyLoading(MySqlConnection conn, ReportResult res)
        {
            const string sql = @"
                SELECT 
                    CONCAT(u.first_name, ' ', u.last_name) AS FacultyName,
                    COALESCE(d.department_code, 'Unassigned') AS Dept,
                    COALESCE(up.max_unit, 24) AS MaxUnits,
                    COALESCE(SUM(CASE WHEN so.offerID IS NULL THEN 0 ELSE fl.assigned_unit END), 0) AS AssignedUnits
                FROM `user` u
                INNER JOIN user_profile up ON u.userID = up.userID
                LEFT JOIN department d ON up.departmentID = d.departmentID
                LEFT JOIN faculty_load fl ON up.userProfileID = fl.userProfileID
                    AND fl.approval_status = 'Approved'
                LEFT JOIN subject_offer so ON fl.offerID = so.offerID AND so.semID = @semID
                WHERE u.role = 'Faculty' AND u.is_active = 1
                GROUP BY up.userProfileID, u.first_name, u.last_name, d.department_code, up.max_unit
                ORDER BY AssignedUnits DESC, FacultyName ASC;";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@semID", res.SemID);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int maxUnits = Math.Max(1, r.GetInt32("MaxUnits"));
                        int assigned = r.GetInt32("AssignedUnits");
                        int pct = (int)Math.Round((assigned * 100.0) / maxUnits);

                        string remark = assigned == 0 ? "No Teaching Load"
                                      : assigned > maxUnits ? $"Overload (+{assigned - maxUnits} units)"
                                      : "Regular Load";

                        res.Rows.Add(new ReportRow
                        {
                            Col1 = r.GetString("FacultyName"),
                            Col2 = r.GetString("Dept"),
                            Col3 = $"{assigned} / {maxUnits} Units",
                            Col4 = $"{pct}%",
                            Col5 = remark
                        });
                    }
                }
            }
        }

        // 2. Room Utilization Report
        private static void LoadRoomUtilization(MySqlConnection conn, ReportResult res)
        {
            const double WeeklyCapacityHours = 48.0;

            const string sql = @"
                SELECT 
                    rm.room_number AS RoomNumber,
                    CONCAT(rm.room_type, ' (Cap: ', rm.capacity, ')') AS RoomInfo,
                    COALESCE(SUM(CASE WHEN so.offerID IS NULL THEN 0 ELSE TIMESTAMPDIFF(MINUTE, m.start_time, m.end_time) END) / 60.0, 0) AS WeeklyHours
                FROM room rm
                LEFT JOIN offering_meeting m ON rm.roomID = m.roomID
                LEFT JOIN subject_offer so ON m.offerID = so.offerID AND so.semID = @semID
                GROUP BY rm.roomID, rm.room_number, rm.room_type, rm.capacity
                ORDER BY WeeklyHours DESC, rm.room_number ASC;";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@semID", res.SemID);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        double hrs = r.GetDouble("WeeklyHours");
                        int pct = (int)Math.Round((hrs / WeeklyCapacityHours) * 100.0);

                        string remark = hrs == 0 ? "Idle / Unused"
                                      : pct >= 80 ? "High Utilization"
                                      : pct >= 45 ? "Optimal"
                                      : "Underutilized";

                        res.Rows.Add(new ReportRow
                        {
                            Col1 = r.GetString("RoomNumber"),
                            Col2 = r.GetString("RoomInfo"),
                            Col3 = $"{hrs:0.#} Hrs / Week",
                            Col4 = $"{pct}%",
                            Col5 = remark
                        });
                    }
                }
            }
        }

        // 3. Master Class Schedule
        private static void LoadMasterSchedule(MySqlConnection conn, ReportResult res)
        {
            const string sql = @"
                SELECT 
                    s.title AS SubjectInfo,
                    so.subject_code AS OfferCodeInfo,
                    COALESCE(CONCAT(u.first_name, ' ', u.last_name), 'Faculty not assigned') AS FacultyName,
                    CONCAT(rm.room_number, ' (', m.component_type, ')') AS RoomInfo,
                    CONCAT(m.day_of_week, ' ', TIME_FORMAT(m.start_time, '%h:%i %p'), ' - ', TIME_FORMAT(m.end_time, '%h:%i %p')) AS Slot
                FROM offering_meeting m
                INNER JOIN subject_offer so ON m.offerID = so.offerID
                INNER JOIN subject s ON so.subjectID = s.subjectID
                LEFT JOIN faculty_load fl ON fl.offerID = m.offerID AND fl.approval_status = 'Approved'
                LEFT JOIN schedule sc ON sc.meetingID = m.meetingID AND sc.loadID = fl.loadID
                LEFT JOIN user_profile up ON fl.userProfileID = up.userProfileID
                LEFT JOIN `user` u ON up.userID = u.userID
                INNER JOIN room rm ON m.roomID = rm.roomID
                WHERE so.semID = @semID
                ORDER BY FIELD(m.day_of_week, 'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'), m.start_time;";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@semID", res.SemID);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        res.Rows.Add(new ReportRow
                        {
                            Col1 = r.GetString("SubjectInfo"),
                            Col2 = Convert.ToString(r["OfferCodeInfo"]),
                            Col3 = r.GetString("FacultyName"),
                            Col4 = r.GetString("RoomInfo"),
                            Col5 = r.GetString("Slot")
                        });
                    }
                }
            }
        }

        // 4. Schedule Conflict Audit
        private static void LoadConflictAudit(MySqlConnection conn, ReportResult res)
        {
            const string sql = @"
                SELECT 'Room Double-Booking' AS ConflictType, rm.room_number AS ResourceName,
                    CONCAT(so1.subject_code, ' vs ', so2.subject_code) AS Classes,
                    CONCAT(m1.day_of_week, ' ', TIME_FORMAT(m1.start_time, '%h:%i %p'), '-', TIME_FORMAT(m1.end_time, '%h:%i %p')) AS Slot
                FROM offering_meeting m1
                JOIN offering_meeting m2 ON m1.meetingID < m2.meetingID AND m1.roomID=m2.roomID
                    AND m1.day_of_week=m2.day_of_week AND m1.start_time<m2.end_time AND m1.end_time>m2.start_time
                JOIN subject_offer so1 ON so1.offerID=m1.offerID AND so1.semID=@semID
                JOIN subject_offer so2 ON so2.offerID=m2.offerID AND so2.semID=@semID
                JOIN room rm ON rm.roomID=m1.roomID
                UNION ALL
                SELECT 'Faculty Time Overlap', CONCAT(u.first_name, ' ', u.last_name),
                    CONCAT(so1.subject_code, ' vs ', so2.subject_code),
                    CONCAT(m1.day_of_week, ' ', TIME_FORMAT(m1.start_time, '%h:%i %p'), '-', TIME_FORMAT(m1.end_time, '%h:%i %p'))
                FROM schedule sc1 JOIN schedule sc2 ON sc1.scheduleID<sc2.scheduleID
                JOIN offering_meeting m1 ON m1.meetingID=sc1.meetingID
                JOIN offering_meeting m2 ON m2.meetingID=sc2.meetingID AND m1.day_of_week=m2.day_of_week
                    AND m1.start_time<m2.end_time AND m1.end_time>m2.start_time
                JOIN faculty_load fl1 ON fl1.loadID=sc1.loadID AND fl1.approval_status='Approved'
                JOIN faculty_load fl2 ON fl2.loadID=sc2.loadID AND fl1.userProfileID=fl2.userProfileID
                    AND fl2.approval_status='Approved'
                JOIN subject_offer so1 ON so1.offerID=m1.offerID AND so1.semID=@semID
                JOIN subject_offer so2 ON so2.offerID=m2.offerID AND so2.semID=@semID
                JOIN user_profile up ON up.userProfileID=fl1.userProfileID
                JOIN `user` u ON u.userID=up.userID
                UNION ALL
                SELECT 'Subject Offering Time Overlap', CAST(so1.subject_code AS CHAR),
                    CONCAT(so1.subject_code, ' vs ', so2.subject_code),
                    CONCAT(m1.day_of_week, ' ', TIME_FORMAT(m1.start_time, '%h:%i %p'), '-', TIME_FORMAT(m1.end_time, '%h:%i %p'))
                FROM offering_meeting m1 JOIN offering_meeting m2 ON m1.meetingID<m2.meetingID
                    AND m1.offerID=m2.offerID AND m1.day_of_week=m2.day_of_week
                    AND m1.start_time<m2.end_time AND m1.end_time>m2.start_time
                JOIN subject_offer so1 ON so1.offerID=m1.offerID AND so1.semID=@semID
                JOIN subject_offer so2 ON so2.offerID=m2.offerID AND so2.semID=@semID;";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@semID", res.SemID);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        res.Rows.Add(new ReportRow
                        {
                            Col1 = r.GetString("ConflictType"),
                            Col2 = r.GetString("ResourceName"),
                            Col3 = r.GetString("Classes"),
                            Col4 = r.GetString("Slot"),
                            Col5 = "Critical Conflict"
                        });
                    }
                }
            }
        }
    }
}
