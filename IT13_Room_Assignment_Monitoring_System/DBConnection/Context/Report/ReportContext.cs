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
                            result.Headers = new[] { "Subject", "Section", "Faculty", "Room (Type)", "Day & Time" };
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
                    COALESCE(SUM(fl.assigned_unit), 0) AS AssignedUnits
                FROM `user` u
                INNER JOIN user_profile up ON u.userID = up.userID
                LEFT JOIN department d ON up.departmentID = d.departmentID
                LEFT JOIN faculty_load fl ON up.userProfileID = fl.userProfileID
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
                    COALESCE(SUM(TIMESTAMPDIFF(MINUTE, ts.start_time, ts.end_time)) / 60.0, 0) AS WeeklyHours
                FROM room rm
                LEFT JOIN schedule sc ON rm.roomID = sc.roomID
                LEFT JOIN time_slot ts ON sc.slotID = ts.slotID
                LEFT JOIN faculty_load fl ON sc.loadID = fl.loadID
                LEFT JOIN subject_offer so ON fl.offerID = so.offerID AND so.semID = @semID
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
                    CONCAT(so.subject_code, ' - ', s.title) AS SubjectInfo,
                    CONCAT(sec.program, ' ', sec.year_level, '-', sec.section_name) AS SectionInfo,
                    CONCAT(u.first_name, ' ', u.last_name) AS FacultyName,
                    CONCAT(rm.room_number, ' (', sc.component_type, ')') AS RoomInfo,
                    CONCAT(ts.day_of_week, ' ', TIME_FORMAT(ts.start_time, '%h:%i %p'), ' - ', TIME_FORMAT(ts.end_time, '%h:%i %p')) AS Slot
                FROM schedule sc
                INNER JOIN faculty_load fl ON sc.loadID = fl.loadID
                INNER JOIN subject_offer so ON fl.offerID = so.offerID
                INNER JOIN subject s ON so.subjectID = s.subjectID
                INNER JOIN user_profile up ON fl.userProfileID = up.userProfileID
                INNER JOIN `user` u ON up.userID = u.userID
                INNER JOIN section sec ON sc.sectionID = sec.sectionID
                INNER JOIN room rm ON sc.roomID = rm.roomID
                INNER JOIN time_slot ts ON sc.slotID = ts.slotID
                WHERE so.semID = @semID
                ORDER BY FIELD(ts.day_of_week, 'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'), ts.start_time;";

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
                            Col2 = r.GetString("SectionInfo"),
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
                SELECT 
                    'Room Double-Booking' AS ConflictType,
                    rm.room_number AS ResourceName,
                    CONCAT(so1.subject_code, ' (', sec1.section_name, ') vs ', so2.subject_code, ' (', sec2.section_name, ')') AS Classes,
                    CONCAT(ts1.day_of_week, ' ', TIME_FORMAT(ts1.start_time, '%h:%i %p'), '-', TIME_FORMAT(ts1.end_time, '%h:%i %p')) AS Slot
                FROM schedule sc1
                INNER JOIN schedule sc2 ON sc1.scheduleID < sc2.scheduleID AND sc1.roomID = sc2.roomID
                INNER JOIN time_slot ts1 ON sc1.slotID = ts1.slotID
                INNER JOIN time_slot ts2 ON sc2.slotID = ts2.slotID
                    AND ts1.day_of_week = ts2.day_of_week
                    AND ts1.start_time < ts2.end_time
                    AND ts1.end_time > ts2.start_time
                INNER JOIN faculty_load fl1 ON sc1.loadID = fl1.loadID
                INNER JOIN faculty_load fl2 ON sc2.loadID = fl2.loadID
                INNER JOIN subject_offer so1 ON fl1.offerID = so1.offerID AND so1.semID = @semID
                INNER JOIN subject_offer so2 ON fl2.offerID = so2.offerID AND so2.semID = @semID
                INNER JOIN section sec1 ON sc1.sectionID = sec1.sectionID
                INNER JOIN section sec2 ON sc2.sectionID = sec2.sectionID
                INNER JOIN room rm ON sc1.roomID = rm.roomID

                UNION ALL

                SELECT 
                    'Faculty Time Overlap' AS ConflictType,
                    CONCAT(u.first_name, ' ', u.last_name) AS ResourceName,
                    CONCAT(so1.subject_code, ' (', sec1.section_name, ') vs ', so2.subject_code, ' (', sec2.section_name, ')') AS Classes,
                    CONCAT(ts1.day_of_week, ' ', TIME_FORMAT(ts1.start_time, '%h:%i %p'), '-', TIME_FORMAT(ts1.end_time, '%h:%i %p')) AS Slot
                FROM schedule sc1
                INNER JOIN schedule sc2 ON sc1.scheduleID < sc2.scheduleID
                INNER JOIN time_slot ts1 ON sc1.slotID = ts1.slotID
                INNER JOIN time_slot ts2 ON sc2.slotID = ts2.slotID
                    AND ts1.day_of_week = ts2.day_of_week
                    AND ts1.start_time < ts2.end_time
                    AND ts1.end_time > ts2.start_time
                INNER JOIN faculty_load fl1 ON sc1.loadID = fl1.loadID
                INNER JOIN faculty_load fl2 ON sc2.loadID = fl2.loadID AND fl1.userProfileID = fl2.userProfileID
                INNER JOIN subject_offer so1 ON fl1.offerID = so1.offerID AND so1.semID = @semID
                INNER JOIN subject_offer so2 ON fl2.offerID = so2.offerID AND so2.semID = @semID
                INNER JOIN user_profile up ON fl1.userProfileID = up.userProfileID
                INNER JOIN `user` u ON up.userID = u.userID
                INNER JOIN section sec1 ON sc1.sectionID = sec1.sectionID
                INNER JOIN section sec2 ON sc2.sectionID = sec2.sectionID

                UNION ALL

                SELECT 
                    'Section Time Overlap' AS ConflictType,
                    CONCAT(sec1.program, ' ', sec1.year_level, '-', sec1.section_name) AS ResourceName,
                    CONCAT(so1.subject_code, ' vs ', so2.subject_code) AS Classes,
                    CONCAT(ts1.day_of_week, ' ', TIME_FORMAT(ts1.start_time, '%h:%i %p'), '-', TIME_FORMAT(ts1.end_time, '%h:%i %p')) AS Slot
                FROM schedule sc1
                INNER JOIN schedule sc2 ON sc1.scheduleID < sc2.scheduleID AND sc1.sectionID = sc2.sectionID
                INNER JOIN time_slot ts1 ON sc1.slotID = ts1.slotID
                INNER JOIN time_slot ts2 ON sc2.slotID = ts2.slotID
                    AND ts1.day_of_week = ts2.day_of_week
                    AND ts1.start_time < ts2.end_time
                    AND ts1.end_time > ts2.start_time
                INNER JOIN faculty_load fl1 ON sc1.loadID = fl1.loadID
                INNER JOIN faculty_load fl2 ON sc2.loadID = fl2.loadID
                INNER JOIN subject_offer so1 ON fl1.offerID = so1.offerID AND so1.semID = @semID
                INNER JOIN subject_offer so2 ON fl2.offerID = so2.offerID AND so2.semID = @semID
                INNER JOIN section sec1 ON sc1.sectionID = sec1.sectionID;";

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
