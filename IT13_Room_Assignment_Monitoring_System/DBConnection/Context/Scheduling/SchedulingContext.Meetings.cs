using IT13_Room_Assignment_Monitoring_System.Models.Scheduling;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class SchedulingContext : BaseMySQLContext
    {
        public sealed class ScheduleViewRow
        {
            public int ScheduleID { get; set; }
            public int LoadID { get; set; }
            public int OfferID { get; set; }
            public int UserProfileID { get; set; }
            public int RoomID { get; set; }
            public int MeetingID { get; set; }
            public string Day { get; set; }
            public string Time { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
            public string Subject { get; set; }
            public string SubjectCode { get; set; }
            public string Faculty { get; set; }
            public string Room { get; set; }
            public string Component { get; set; }
        }

        public SubjectOfferingContext.AcademicSemester GetCurrentActiveSemester()
        {
            const string sql = @"SELECT semID, school_year, semester
                                 FROM acad_sem
                                 WHERE is_available = 1
                                 ORDER BY semID DESC
                                 LIMIT 1;";
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new SubjectOfferingContext.AcademicSemester
                            {
                                SemID = Convert.ToInt32(reader["semID"]),
                                SchoolYear = reader["school_year"].ToString(),
                                Semester = reader["semester"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading current active semester", ex); }
            return null;
        }

        public List<ScheduleViewRow> GetScheduleRows(int semID)
        {
            const string sql = @"SELECT COALESCE(sc.scheduleID,0) AS scheduleID,
                    COALESCE(sc.loadID,0) AS loadID, m.meetingID,
                    COALESCE(fl.userProfileID,0) AS userProfileID, so.offerID,
                    so.subject_code, m.roomID, m.component_type, m.day_of_week,
                    m.start_time, m.end_time,
                    CONCAT(TIME_FORMAT(m.start_time,'%h:%i %p'),' - ',TIME_FORMAT(m.end_time,'%h:%i %p')) AS class_time,
                    CONCAT(so.subject_code,' - ',s.title) AS subject_name,
                    COALESCE(CONCAT(u.first_name,' ',u.last_name),'Faculty not assigned') AS faculty_name,
                    r.room_number
                FROM offering_meeting m
                JOIN subject_offer so ON so.offerID=m.offerID
                JOIN subject s ON s.subjectID=so.subjectID
                JOIN room r ON r.roomID=m.roomID
                LEFT JOIN faculty_load fl ON fl.offerID=m.offerID AND fl.approval_status='Approved'
                LEFT JOIN schedule sc ON sc.meetingID=m.meetingID AND sc.loadID=fl.loadID
                LEFT JOIN user_profile up ON up.userProfileID=fl.userProfileID
                LEFT JOIN `user` u ON u.userID=up.userID
                WHERE so.semID=@semID
                ORDER BY FIELD(m.day_of_week,'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'),m.start_time,so.subject_code,r.room_number";
            List<ScheduleViewRow> rows = new List<ScheduleViewRow>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@semID", semID);
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            rows.Add(new ScheduleViewRow
                            {
                                ScheduleID = Convert.ToInt32(reader["scheduleID"]),
                                LoadID = Convert.ToInt32(reader["loadID"]),
                                MeetingID = Convert.ToInt32(reader["meetingID"]),
                                UserProfileID = Convert.ToInt32(reader["userProfileID"]),
                                OfferID = Convert.ToInt32(reader["offerID"]),
                                RoomID = Convert.ToInt32(reader["roomID"]),
                                Day = reader["day_of_week"].ToString(),
                                Time = reader["class_time"].ToString(),
                                StartTime = (TimeSpan)reader["start_time"],
                                EndTime = (TimeSpan)reader["end_time"],
                                Subject = reader["subject_name"].ToString(),
                                SubjectCode = reader["subject_code"].ToString(),
                                Faculty = reader["faculty_name"].ToString(),
                                Room = reader["room_number"].ToString(),
                                Component = reader["component_type"].ToString()
                            });
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading schedules", ex); }
            return rows;
        }

        public List<Schedule> GetSchedules()
        {
            List<Schedule> rows = new List<Schedule>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(@"SELECT sc.scheduleID,sc.loadID,sc.meetingID
                    FROM schedule sc
                    INNER JOIN faculty_load fl ON fl.loadID=sc.loadID AND fl.approval_status='Approved'
                    ORDER BY sc.scheduleID DESC", conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) rows.Add(new Schedule
                        {
                            scheduleID = Convert.ToInt32(reader["scheduleID"]),
                            loadID = Convert.ToInt32(reader["loadID"]),
                            meetingID = Convert.ToInt32(reader["meetingID"])
                        });
                }
            }
            catch (Exception ex) { ShowDbWarning("loading schedules", ex); }
            return rows;
        }

        public List<FacultyLoadingContext.MeetingOption> GetUnassignedOfferingMeetings(int offerID, string componentType)
        {
            const string sql = @"
                SELECT m.meetingID, m.day_of_week, m.start_time, m.end_time
                FROM offering_meeting m
                LEFT JOIN faculty_load fl ON fl.offerID=m.offerID AND fl.approval_status='Approved'
                LEFT JOIN schedule sc ON sc.meetingID = m.meetingID AND sc.loadID=fl.loadID
                WHERE m.offerID = @offerID
                  AND m.component_type = @component
                  AND sc.scheduleID IS NULL
                ORDER BY FIELD(m.day_of_week,
                    'Monday', 'Tuesday', 'Wednesday', 'Thursday',
                    'Friday', 'Saturday'), m.start_time;";

            var list = new List<FacultyLoadingContext.MeetingOption>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@offerID", offerID);
                    cmd.Parameters.AddWithValue("@component", componentType);
                    conn.Open();
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new FacultyLoadingContext.MeetingOption
                            {
                                MeetingID = Convert.ToInt32(r["meetingID"]),
                                Day = r["day_of_week"].ToString(),
                                StartTime = (TimeSpan)r["start_time"],
                                EndTime = (TimeSpan)r["end_time"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading available offering meetings", ex); }
            return list;
        }

        public bool AddAdditionalSlots(int loadID, int roomID, string componentType, IList<int> meetingIDs)
        {
            if (meetingIDs == null || meetingIDs.Count == 0) return false;
            MySqlTransaction transaction = null;
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open(); transaction = conn.BeginTransaction();
                    int offerID; string assignedComponent;
                    using (MySqlCommand cmd = new MySqlCommand("SELECT offerID,component_type FROM faculty_load WHERE loadID=@id FOR UPDATE", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", loadID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The faculty assignment was not found.");
                            offerID = Convert.ToInt32(reader["offerID"]);
                            assignedComponent = reader["component_type"].ToString();
                        }
                    }
                    if (assignedComponent != componentType) throw new Exception("The selected component does not match this faculty assignment.");
                    foreach (int meetingID in meetingIDs)
                    {
                        using (MySqlCommand cmd = new MySqlCommand(@"INSERT IGNORE INTO schedule(loadID,meetingID)
                            SELECT @loadID,meetingID FROM offering_meeting WHERE meetingID=@meetingID
                            AND offerID=@offerID AND component_type=@component", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@meetingID", meetingID);
                            cmd.Parameters.AddWithValue("@offerID", offerID);
                            cmd.Parameters.AddWithValue("@component", componentType);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit(); return true;
                }
            }
            catch (Exception ex) { if (transaction != null) { try { transaction.Rollback(); } catch { } } ShowDbWarning("adding assigned meetings", ex); return false; }
            finally { if (transaction != null) transaction.Dispose(); }
        }

        public bool UpdateSchedule(int scheduleID, int profileID, int offerID, int roomID, int meetingID, string componentType)
        {
            // Meeting days and times are edited on the offering; schedule rows only connect faculty to meetings.
            return false;
        }

        public bool DeleteSchedule(int scheduleID)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        int loadID;
                        using (MySqlCommand cmd = new MySqlCommand("SELECT loadID FROM schedule WHERE scheduleID=@id FOR UPDATE", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", scheduleID);
                            object value = cmd.ExecuteScalar();
                            if (value == null) return false;
                            loadID = Convert.ToInt32(value);
                        }
                        using (MySqlCommand cmd = new MySqlCommand("DELETE FROM schedule WHERE scheduleID=@id", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", scheduleID); cmd.ExecuteNonQuery();
                        }
                        using (MySqlCommand cmd = new MySqlCommand("DELETE FROM faculty_load WHERE loadID=@id AND NOT EXISTS (SELECT 1 FROM schedule WHERE loadID=@id)", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", loadID); cmd.ExecuteNonQuery();
                        }
                        transaction.Commit(); return true;
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("deleting schedule", ex); return false; }
        }

        public bool HasScheduleConflict(int roomID, int meetingID, int semID = 0)
        {
            const string sql = @"SELECT COUNT(*) FROM offering_meeting requested
                JOIN offering_meeting booked ON booked.roomID=@roomID
                  AND booked.day_of_week=requested.day_of_week
                  AND booked.start_time<requested.end_time AND booked.end_time>requested.start_time
                JOIN subject_offer so ON so.offerID=booked.offerID
                WHERE requested.meetingID=@meetingID AND booked.meetingID<>requested.meetingID
                  AND (@semID=0 OR so.semID=@semID)";
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@roomID", roomID); cmd.Parameters.AddWithValue("@meetingID", meetingID); cmd.Parameters.AddWithValue("@semID", semID);
                    conn.Open(); return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch (Exception ex) { ShowDbWarning("checking room availability", ex); return true; }
        }
    }
}
