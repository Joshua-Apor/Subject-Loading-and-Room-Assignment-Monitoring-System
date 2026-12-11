using IT13_Room_Assignment_Monitoring_System.Models;
using IT13_Room_Assignment_Monitoring_System.Models.Scheduling;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class SchedulingContext : BaseMySQLContext
    {
        public class ScheduleViewRow
        {
            public int ScheduleID { get; set; }
            public int LoadID { get; set; }
            public int OfferID { get; set; }
            public int UserProfileID { get; set; }
            public int RoomID { get; set; }
            public int SectionID { get; set; }
            public int SlotID { get; set; }
            public string Day { get; set; }
            public string Time { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
            public string Subject { get; set; }
            public string Section { get; set; }
            public string Faculty { get; set; }
            public string Room { get; set; }
            public string Component { get; set; }
        }

        public bool AssignFacultyLoad(Faculty_load load)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    const string query = @"INSERT INTO faculty_load
                        (userProfileID, offerID, assigned_unit, is_overload, approval_status)
                        VALUES (@profileID, @offerID, @units, @overload, @status)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@profileID", load.userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", load.offerID);
                        cmd.Parameters.AddWithValue("@units", load.assigned_unit);
                        cmd.Parameters.AddWithValue("@overload", load.is_overload ? 1 : 0);
                        cmd.Parameters.AddWithValue("@status", load.approval_status);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("assigning faculty load", ex); return false; }
        }

        public bool HasScheduleConflict(int roomID, int sectionID, int slotID, int termID = 0)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    const string query = @"
                        SELECT sc.scheduleID
                        FROM schedule sc
                        INNER JOIN time_slot booked ON booked.slotID=sc.slotID
                        INNER JOIN time_slot requested ON requested.slotID=@slotID
                        INNER JOIN faculty_load fl ON fl.loadID=sc.loadID
                        INNER JOIN subject_offer so ON so.offerID=fl.offerID
                        WHERE booked.day_of_week=requested.day_of_week
                        AND booked.start_time < requested.end_time
                        AND booked.end_time > requested.start_time
                        AND (sc.roomID=@roomID OR sc.sectionID=@sectionID)
                        AND (@termID=0 OR so.termID=@termID)
                        LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@slotID", slotID);
                        cmd.Parameters.AddWithValue("@roomID", roomID);
                        cmd.Parameters.AddWithValue("@sectionID", sectionID);
                        cmd.Parameters.AddWithValue("@termID", termID);
                        return cmd.ExecuteScalar() != null;
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("checking schedule conflict", ex); return true; }
        }

        public bool AddSchedule(Schedule sched)
        {
            MySqlTransaction transaction = null;
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();
                    int termID, profileID;
                    const string loadQuery = @"SELECT so.termID, fl.userProfileID
                        FROM faculty_load fl JOIN subject_offer so ON so.offerID=fl.offerID
                        WHERE fl.loadID=@loadID";
                    using (MySqlCommand cmd = new MySqlCommand(loadQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@loadID", sched.loadID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The selected faculty load does not exist.");
                            termID = Convert.ToInt32(reader["termID"]);
                            profileID = Convert.ToInt32(reader["userProfileID"]);
                        }
                    }
                    LockResource(conn, transaction, "SELECT roomID FROM room WHERE roomID=@id FOR UPDATE", sched.roomID);
                    LockResource(conn, transaction, "SELECT sectionID FROM section WHERE sectionID=@id FOR UPDATE", sched.sectionID);
                    LockResource(conn, transaction, "SELECT userProfileID FROM user_profile WHERE userProfileID=@id FOR UPDATE", profileID);

                    const string capacityQuery = @"SELECT r.is_available, r.capacity, sec.student_count
                        FROM room r CROSS JOIN section sec
                        WHERE r.roomID=@roomID AND sec.sectionID=@sectionID";
                    using (MySqlCommand cmd = new MySqlCommand(capacityQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@roomID", sched.roomID);
                        cmd.Parameters.AddWithValue("@sectionID", sched.sectionID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The selected room or section does not exist.");
                            if (!Convert.ToBoolean(reader["is_available"]))
                                throw new Exception("The selected room is marked unavailable.");
                            if (Convert.ToInt32(reader["student_count"]) > Convert.ToInt32(reader["capacity"]))
                                throw new Exception("The selected room is too small for this section.");
                        }
                    }

                    if (HasConflictInTransaction(conn, transaction, sched.scheduleID,
                        termID, profileID, sched.roomID, sched.sectionID, sched.slotID))
                        throw new Exception("The room, section, or faculty member already has an overlapping class.");

                    const string insertQuery = @"INSERT INTO schedule
                        (roomID, loadID, sectionID, slotID, component_type)
                        VALUES (@room, @load, @section, @slot, @component)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@room", sched.roomID);
                        cmd.Parameters.AddWithValue("@load", sched.loadID);
                        cmd.Parameters.AddWithValue("@section", sched.sectionID);
                        cmd.Parameters.AddWithValue("@slot", sched.slotID);
                        cmd.Parameters.AddWithValue("@component", sched.component_type);
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception ex) { ShowDbWarning("saving schedule", ex); return false; }
            finally { if (transaction != null) transaction.Dispose(); }
        }

        public bool AddBlockSlots(int loadID, int roomID, int sectionID,
            string componentType, IList<int> slotIDs)
        {
            if (slotIDs == null || slotIDs.Count == 0) return false;
            if (componentType != "Lecture" && componentType != "Laboratory") return false;

            MySqlTransaction transaction = null;
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();
                    int termID, profileID;
                    const string loadQuery = @"SELECT so.termID, fl.userProfileID
                        FROM faculty_load fl JOIN subject_offer so ON so.offerID=fl.offerID
                        WHERE fl.loadID=@loadID";
                    using (MySqlCommand cmd = new MySqlCommand(loadQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The selected faculty load does not exist.");
                            termID = Convert.ToInt32(reader["termID"]);
                            profileID = Convert.ToInt32(reader["userProfileID"]);
                        }
                    }

                    LockResource(conn, transaction, "SELECT roomID FROM room WHERE roomID=@id FOR UPDATE", roomID);
                    LockResource(conn, transaction, "SELECT sectionID FROM section WHERE sectionID=@id FOR UPDATE", sectionID);
                    LockResource(conn, transaction, "SELECT userProfileID FROM user_profile WHERE userProfileID=@id FOR UPDATE", profileID);

                    const string capacityQuery = @"SELECT r.is_available,r.capacity,sec.student_count
                        FROM room r CROSS JOIN section sec
                        WHERE r.roomID=@roomID AND sec.sectionID=@sectionID";
                    using (MySqlCommand cmd = new MySqlCommand(capacityQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@roomID", roomID);
                        cmd.Parameters.AddWithValue("@sectionID", sectionID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The selected room or block no longer exists.");
                            if (!Convert.ToBoolean(reader["is_available"])) throw new Exception("The room is unavailable.");
                            if (Convert.ToInt32(reader["student_count"]) > Convert.ToInt32(reader["capacity"]))
                                throw new Exception("The room is too small for this block.");
                        }
                    }

                    HashSet<int> existingSlots = new HashSet<int>();
                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT slotID FROM schedule WHERE loadID=@loadID", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                            while (reader.Read()) existingSlots.Add(Convert.ToInt32(reader["slotID"]));
                    }

                    List<Tuple<int, string, TimeSpan, TimeSpan>> pending =
                        new List<Tuple<int, string, TimeSpan, TimeSpan>>();
                    foreach (int slotID in slotIDs)
                    {
                        if (existingSlots.Contains(slotID) || pending.Exists(x => x.Item1 == slotID))
                            continue;

                        string day;
                        TimeSpan start;
                        TimeSpan end;
                        using (MySqlCommand cmd = new MySqlCommand(
                            "SELECT day_of_week,start_time,end_time FROM time_slot WHERE slotID=@id", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", slotID);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read()) throw new Exception("A selected time slot no longer exists.");
                                day = reader["day_of_week"].ToString();
                                start = (TimeSpan)reader["start_time"];
                                end = (TimeSpan)reader["end_time"];
                            }
                        }
                        if (end <= start) throw new Exception("A selected time slot has an invalid time range.");
                        foreach (var other in pending)
                            if (string.Equals(day, other.Item2, StringComparison.OrdinalIgnoreCase) &&
                                start < other.Item4 && end > other.Item3)
                                throw new Exception("Selected block time slots overlap each other.");
                        if (HasConflictInTransaction(conn, transaction, 0, termID,
                            profileID, roomID, sectionID, slotID))
                            throw new Exception("The room, block, or faculty member already has an overlapping class.");
                        pending.Add(Tuple.Create(slotID, day, start, end));
                    }
                    if (pending.Count == 0) throw new Exception("Choose at least one new time slot.");

                    const string insertQuery = @"INSERT INTO schedule
                        (roomID,loadID,sectionID,slotID,component_type)
                        VALUES (@roomID,@loadID,@sectionID,@slotID,@component)";
                    foreach (var item in pending)
                    {
                        using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@roomID", roomID);
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@sectionID", sectionID);
                            cmd.Parameters.AddWithValue("@slotID", item.Item1);
                            cmd.Parameters.AddWithValue("@component", componentType);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception ex) { ShowDbWarning("adding block time slots", ex); return false; }
            finally { if (transaction != null) transaction.Dispose(); }
        }
        public bool UpdateSchedule(int scheduleID, int profileID, int offerID,
            int roomID, int sectionID, int slotID, string componentType)
        {
            if (componentType != "Lecture" && componentType != "Laboratory") return false;
            MySqlTransaction transaction = null;
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();
                    int loadID, oldTermID;
                    const string currentQuery = @"SELECT loadID FROM schedule WHERE scheduleID=@id FOR UPDATE";
                    using (MySqlCommand cmd = new MySqlCommand(currentQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", scheduleID);
                        object value = cmd.ExecuteScalar();
                        if (value == null) throw new Exception("The selected schedule no longer exists.");
                        loadID = Convert.ToInt32(value);
                    }

                    int targetTermID, maxUnits, newUnits;
                    const string detailsQuery = @"
                        SELECT up.max_unit, so.termID, s.lecture_unit, s.lab_unit
                        FROM user_profile up
                        JOIN `user` u ON u.userID=up.userID
                        JOIN subject_offer so ON so.offerID=@offerID
                        JOIN acad_term at ON at.termID=so.termID
                        JOIN subject s ON s.subjectID=so.subjectID
                        WHERE up.userProfileID=@profileID AND u.role='Faculty'
                          AND u.is_active=1 AND at.is_available=1
                        FOR UPDATE";
                    using (MySqlCommand cmd = new MySqlCommand(detailsQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", profileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The selected faculty or subject offering is unavailable.");
                            maxUnits = Convert.ToInt32(reader["max_unit"]);
                            targetTermID = Convert.ToInt32(reader["termID"]);
                            newUnits = componentType == "Lecture"
                                ? Convert.ToInt32(reader["lecture_unit"])
                                : Convert.ToInt32(reader["lab_unit"]);
                        }
                    }
                    if (newUnits <= 0) throw new Exception("The subject has no units for the selected component.");

                    const string oldLoadQuery = @"SELECT fl.assigned_unit, so.termID
                        FROM faculty_load fl JOIN subject_offer so ON so.offerID=fl.offerID
                        WHERE fl.loadID=@loadID";
                    using (MySqlCommand cmd = new MySqlCommand(oldLoadQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The existing faculty load no longer exists.");
                            oldTermID = Convert.ToInt32(reader["termID"]);
                        }
                    }
                    if (oldTermID != targetTermID)
                        throw new Exception("A schedule can only be edited within its academic term.");

                    LockResource(conn, transaction, "SELECT roomID FROM room WHERE roomID=@id FOR UPDATE", roomID);
                    LockResource(conn, transaction, "SELECT sectionID FROM section WHERE sectionID=@id FOR UPDATE", sectionID);
                    LockResource(conn, transaction, "SELECT userProfileID FROM user_profile WHERE userProfileID=@id FOR UPDATE", profileID);

                    const string roomCapacityQuery = @"SELECT r.is_available, r.capacity, sec.student_count
                        FROM room r CROSS JOIN section sec
                        WHERE r.roomID=@roomID AND sec.sectionID=@sectionID";
                    using (MySqlCommand cmd = new MySqlCommand(roomCapacityQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@roomID", roomID);
                        cmd.Parameters.AddWithValue("@sectionID", sectionID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The selected room or block does not exist.");
                            if (!Convert.ToBoolean(reader["is_available"])) throw new Exception("The selected room is unavailable.");
                            if (Convert.ToInt32(reader["student_count"]) > Convert.ToInt32(reader["capacity"]))
                                throw new Exception("The room capacity is too small for this block.");
                        }
                    }

                    const string maxLoadQuery = @"SELECT COALESCE(SUM(assigned_unit),0)
                        FROM faculty_load fl JOIN subject_offer so ON so.offerID=fl.offerID
                        WHERE fl.userProfileID=@profileID AND so.termID=@termID AND fl.loadID<>@loadID";
                    using (MySqlCommand cmd = new MySqlCommand(maxLoadQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", profileID);
                        cmd.Parameters.AddWithValue("@termID", targetTermID);
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) + newUnits > maxUnits)
                            throw new Exception("This change would exceed the faculty member's maximum teaching load.");
                    }

                    const string duplicateQuery = @"SELECT COUNT(*) FROM faculty_load fl
                        JOIN subject_offer so ON so.offerID=fl.offerID
                        JOIN schedule sc ON sc.loadID=fl.loadID
                        WHERE fl.userProfileID=@profileID AND fl.offerID=@offerID
                          AND so.termID=@termID AND sc.component_type=@component
                          AND fl.loadID<>@loadID";
                    using (MySqlCommand cmd = new MySqlCommand(duplicateQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", profileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@termID", targetTermID);
                        cmd.Parameters.AddWithValue("@component", componentType);
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                            throw new Exception("This faculty member already has this subject component assigned.");
                    }

                    if (HasConflictInTransaction(conn, transaction, scheduleID,
                        targetTermID, profileID, roomID, sectionID, slotID))
                        throw new Exception("The room, block, or faculty member already has an overlapping class.");

                    const string updateLoad = @"UPDATE faculty_load
                        SET userProfileID=@profileID, offerID=@offerID, assigned_unit=@units
                        WHERE loadID=@loadID";
                    using (MySqlCommand cmd = new MySqlCommand(updateLoad, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", profileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@units", newUnits);
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        cmd.ExecuteNonQuery();
                    }
                    const string updateSchedule = @"UPDATE schedule SET roomID=@roomID,
                        sectionID=@sectionID, slotID=@slotID, component_type=@component
                        WHERE scheduleID=@scheduleID";
                    using (MySqlCommand cmd = new MySqlCommand(updateSchedule, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@roomID", roomID);
                        cmd.Parameters.AddWithValue("@sectionID", sectionID);
                        cmd.Parameters.AddWithValue("@slotID", slotID);
                        cmd.Parameters.AddWithValue("@component", componentType);
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        cmd.ExecuteNonQuery();
                    }
                    using (MySqlCommand cmd = new MySqlCommand(
                        "UPDATE schedule SET component_type=@component WHERE loadID=@loadID", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@component", componentType);
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception ex) { ShowDbWarning("updating schedule", ex); return false; }
            finally { if (transaction != null) transaction.Dispose(); }
        }
        public bool DeleteSchedule(int scheduleID)
        {
            MySqlTransaction transaction = null;
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();
                    int loadID;
                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT loadID FROM schedule WHERE scheduleID=@id FOR UPDATE", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", scheduleID);
                        object value = cmd.ExecuteScalar();
                        if (value == null) throw new Exception("The selected schedule no longer exists.");
                        loadID = Convert.ToInt32(value);
                    }
                    using (MySqlCommand cmd = new MySqlCommand(
                        "DELETE FROM schedule WHERE scheduleID=@id", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", scheduleID);
                        cmd.ExecuteNonQuery();
                    }
                    const string cleanup = @"DELETE FROM faculty_load
                        WHERE loadID=@loadID AND NOT EXISTS
                            (SELECT 1 FROM schedule WHERE loadID=@loadID)";
                    using (MySqlCommand cmd = new MySqlCommand(cleanup, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception ex) { ShowDbWarning("deleting schedule", ex); return false; }
            finally { if (transaction != null) transaction.Dispose(); }
        }

        private bool HasConflictInTransaction(MySqlConnection conn, MySqlTransaction transaction,
            int excludeScheduleID, int termID, int profileID, int roomID, int sectionID, int slotID)
        {
            const string query = @"
                SELECT sc.scheduleID
                FROM schedule sc
                JOIN time_slot booked ON booked.slotID=sc.slotID
                JOIN time_slot requested ON requested.slotID=@slotID
                JOIN faculty_load fl ON fl.loadID=sc.loadID
                JOIN subject_offer so ON so.offerID=fl.offerID
                WHERE so.termID=@termID AND sc.scheduleID<>@excludeID
                AND booked.day_of_week=requested.day_of_week
                AND booked.start_time<requested.end_time
                AND booked.end_time>requested.start_time
                AND (sc.roomID=@roomID OR sc.sectionID=@sectionID OR fl.userProfileID=@profileID)
                LIMIT 1 FOR UPDATE";
            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@slotID", slotID);
                cmd.Parameters.AddWithValue("@termID", termID);
                cmd.Parameters.AddWithValue("@excludeID", excludeScheduleID);
                cmd.Parameters.AddWithValue("@roomID", roomID);
                cmd.Parameters.AddWithValue("@sectionID", sectionID);
                cmd.Parameters.AddWithValue("@profileID", profileID);
                return cmd.ExecuteScalar() != null;
            }
        }

        private void LockResource(MySqlConnection conn, MySqlTransaction transaction, string query, int id)
        {
            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (cmd.ExecuteScalar() == null) throw new Exception("A selected schedule resource does not exist.");
            }
        }

        public List<ScheduleViewRow> GetScheduleRows(int termID)
        {
            List<ScheduleViewRow> rows = new List<ScheduleViewRow>();
            const string query = @"
                SELECT sc.scheduleID, sc.loadID, fl.userProfileID, so.offerID, sc.roomID, sc.sectionID, sc.slotID, sc.component_type,
                    ts.day_of_week, ts.start_time, ts.end_time,
                    CONCAT(TIME_FORMAT(ts.start_time, '%h:%i %p'), ' - ',
                           TIME_FORMAT(ts.end_time, '%h:%i %p')) AS class_time,
                    CONCAT(so.subject_code, ' - ', s.title) AS subject_name,
                    CONCAT(sec.program, ' - Year ', sec.year_level, ' - ', sec.section_name) AS section_name,
                    CONCAT(u.first_name, ' ', u.last_name) AS faculty_name,
                    r.room_number, r.room_type
                FROM schedule sc
                JOIN time_slot ts ON ts.slotID=sc.slotID
                JOIN section sec ON sec.sectionID=sc.sectionID
                JOIN room r ON r.roomID=sc.roomID
                JOIN faculty_load fl ON fl.loadID=sc.loadID
                JOIN subject_offer so ON so.offerID=fl.offerID
                JOIN subject s ON s.subjectID=so.subjectID
                JOIN user_profile up ON up.userProfileID=fl.userProfileID
                JOIN `user` u ON u.userID=up.userID
                WHERE so.termID=@termID
                ORDER BY FIELD(ts.day_of_week,'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday','Sunday'),
                    ts.start_time, sec.program, sec.year_level, sec.section_name, r.room_number;";
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@termID", termID);
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            rows.Add(new ScheduleViewRow {
                                ScheduleID = Convert.ToInt32(reader["scheduleID"]),
                                LoadID = Convert.ToInt32(reader["loadID"]),
                                UserProfileID = Convert.ToInt32(reader["userProfileID"]),
                                OfferID = Convert.ToInt32(reader["offerID"]),
                                RoomID = Convert.ToInt32(reader["roomID"]),
                                SectionID = Convert.ToInt32(reader["sectionID"]),
                                SlotID = Convert.ToInt32(reader["slotID"]),
                                Component = reader["component_type"].ToString(),
                                Day = reader["day_of_week"].ToString(),
                                Time = reader["class_time"].ToString(),
                                StartTime = (TimeSpan)reader["start_time"],
                                EndTime = (TimeSpan)reader["end_time"],
                                Subject = reader["subject_name"].ToString(),
                                Section = reader["section_name"].ToString(),
                                Faculty = reader["faculty_name"].ToString(),
                                Room = reader["room_number"].ToString()
                            });
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading schedules", ex); }
            return rows;
        }

        public List<Schedule> GetSchedules()
        {
            List<Schedule> list = new List<Schedule>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM schedule ORDER BY scheduleID DESC", conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            list.Add(new Schedule {
                                scheduleID = Convert.ToInt32(reader["scheduleID"]),
                                roomID = Convert.ToInt32(reader["roomID"]),
                                loadID = Convert.ToInt32(reader["loadID"]),
                                sectionID = Convert.ToInt32(reader["sectionID"]),
                                slotID = Convert.ToInt32(reader["slotID"]),
                                component_type = reader["component_type"].ToString()
                            });
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading schedules", ex); }
            return list;
        }
    }
}
