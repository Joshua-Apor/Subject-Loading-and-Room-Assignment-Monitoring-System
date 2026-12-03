
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class FacultyLoadingContext : BaseMySQLContext
    {
        public class FacultyOption
        {
            public int UserProfileID { get; set; }
            public int UserID { get; set; }
            public string FacultyName { get; set; }
            public string DepartmentName { get; set; }
            public int MaxUnit { get; set; }

            public string DisplayName
            {
                get { return FacultyName + " - " + DepartmentName; }
            }
        }

        public class OfferingOption
        {
            public int OfferID { get; set; }
            public int SubjectID { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public int LectureUnit { get; set; }
            public int LabUnit { get; set; }

            public string DisplayName
            {
                get
                {
                    return SubjectCode + " - " + SubjectTitle +
                        " (" + (LectureUnit + LabUnit) + " units)";
                }
            }
        }

        public class SectionOption
        {
            public int SectionID { get; set; }
            public string DisplayName { get; set; }
        }

        public class RoomOption
        {
            public int RoomID { get; set; }
            public string DisplayName { get; set; }
        }

        public class TimeSlotOption
        {
            public int SlotID { get; set; }
            public string Day { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }

            public string DisplayName
            {
                get
                {
                    return Day + " " +
                        DateTime.Today.Add(StartTime).ToString("hh:mm tt") +
                        " - " +
                        DateTime.Today.Add(EndTime).ToString("hh:mm tt");
                }
            }
        }

        public class FacultyLoadRecord
        {
            public int UserProfileID { get; set; }
            public string FacultyName { get; set; }
            public string DepartmentName { get; set; }
            public int MaxUnit { get; set; }
            public int AssignedUnit { get; set; }
            public decimal TeachingHours { get; set; }
            public string Subjects { get; set; }
            public string Status { get; set; }
        }

        public List<FacultyOption> GetFacultyMembers()
        {
            List<FacultyOption> list = new List<FacultyOption>();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            up.userProfileID,
                            u.userID,
                            CONCAT(u.first_name, ' ', u.last_name) AS faculty_name,
                            d.department_name,
                            up.max_unit
                        FROM user_profile up
                        INNER JOIN `user` u ON up.userID = u.userID
                        INNER JOIN department d ON up.departmentID = d.departmentID
                        WHERE u.role = 'Faculty'
                        AND u.is_active = 1
                        ORDER BY u.last_name, u.first_name;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new FacultyOption
                            {
                                UserProfileID = Convert.ToInt32(reader["userProfileID"]),
                                UserID = Convert.ToInt32(reader["userID"]),
                                FacultyName = reader["faculty_name"].ToString(),
                                DepartmentName = reader["department_name"].ToString(),
                                MaxUnit = Convert.ToInt32(reader["max_unit"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading faculty members", ex);
            }

            return list;
        }

        public List<OfferingOption> GetAvailableOfferings(int termID)
        {
            List<OfferingOption> list = new List<OfferingOption>();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            so.offerID,
                            s.subjectID,
                            s.subject_code,
                            s.title,
                            s.lecture_unit,
                            s.lab_unit
                        FROM subject_offer so
                        INNER JOIN subject s ON so.subjectID = s.subjectID
                        INNER JOIN acad_term at ON so.termID = at.termID
                        WHERE so.termID = @termID
                        AND at.is_available = 1
                        ORDER BY s.subject_code;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@termID", termID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new OfferingOption
                                {
                                    OfferID = Convert.ToInt32(reader["offerID"]),
                                    SubjectID = Convert.ToInt32(reader["subjectID"]),
                                    SubjectCode = reader["subject_code"].ToString(),
                                    SubjectTitle = reader["title"].ToString(),
                                    LectureUnit = Convert.ToInt32(reader["lecture_unit"]),
                                    LabUnit = Convert.ToInt32(reader["lab_unit"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading available subject offerings", ex);
            }

            return list;
        }

        public List<SectionOption> GetSections()
        {
            List<SectionOption> list = new List<SectionOption>();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT sectionID, program, year_level, section_name
                        FROM section
                        ORDER BY program, year_level, section_name;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new SectionOption
                            {
                                SectionID = Convert.ToInt32(reader["sectionID"]),
                                DisplayName = reader["program"] + " - Year " +
                                    reader["year_level"] + " - " +
                                    reader["section_name"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading sections", ex);
            }

            return list;
        }

        public List<RoomOption> GetAvailableRooms()
        {
            List<RoomOption> list = new List<RoomOption>();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT roomID, room_number, room_type
                        FROM room
                        WHERE is_available = 1
                        ORDER BY room_number;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new RoomOption
                            {
                                RoomID = Convert.ToInt32(reader["roomID"]),
                                DisplayName = reader["room_number"] + " - " +
                                    reader["room_type"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading available rooms", ex);
            }

            return list;
        }

        public List<TimeSlotOption> GetTimeSlots()
        {
            List<TimeSlotOption> list = new List<TimeSlotOption>();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT slotID, day_of_week, start_time, end_time
                        FROM time_slot
                        ORDER BY
                            FIELD(day_of_week,
                                'Monday', 'Tuesday', 'Wednesday',
                                'Thursday', 'Friday', 'Saturday', 'Sunday'),
                            start_time;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new TimeSlotOption
                            {
                                SlotID = Convert.ToInt32(reader["slotID"]),
                                Day = reader["day_of_week"].ToString(),
                                StartTime = (TimeSpan)reader["start_time"],
                                EndTime = (TimeSpan)reader["end_time"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading time slots", ex);
            }

            return list;
        }

        public List<FacultyLoadRecord> GetFacultyLoads(int termID)
        {
            List<FacultyLoadRecord> list = new List<FacultyLoadRecord>();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            up.userProfileID,
                            CONCAT(u.first_name, ' ', u.last_name) AS faculty_name,
                            d.department_name,
                            up.max_unit,

                            COALESCE((
                                SELECT SUM(fl.assigned_unit)
                                FROM faculty_load fl
                                INNER JOIN subject_offer so
                                    ON fl.offerID = so.offerID
                                WHERE fl.userProfileID = up.userProfileID
                                AND so.termID = @termID
                            ), 0) AS assigned_unit,

                            COALESCE((
                                SELECT SUM(
                                    TIME_TO_SEC(
                                        TIMEDIFF(ts.end_time, ts.start_time)
                                    ) / 3600
                                )
                                FROM faculty_load fl
                                INNER JOIN subject_offer so
                                    ON fl.offerID = so.offerID
                                INNER JOIN schedule sc
                                    ON fl.loadID = sc.loadID
                                INNER JOIN time_slot ts
                                    ON sc.slotID = ts.slotID
                                WHERE fl.userProfileID = up.userProfileID
                                AND so.termID = @termID
                            ), 0) AS teaching_hours,

                            (
                                SELECT GROUP_CONCAT(
                                    CONCAT(s.subject_code, ' (',
                                        fl.assigned_unit, ')')
                                    ORDER BY s.subject_code
                                    SEPARATOR ', '
                                )
                                FROM faculty_load fl
                                INNER JOIN subject_offer so
                                    ON fl.offerID = so.offerID
                                INNER JOIN subject s
                                    ON so.subjectID = s.subjectID
                                WHERE fl.userProfileID = up.userProfileID
                                AND so.termID = @termID
                            ) AS subjects

                        FROM user_profile up
                        INNER JOIN `user` u ON up.userID = u.userID
                        INNER JOIN department d
                            ON up.departmentID = d.departmentID
                        WHERE u.role = 'Faculty'
                        AND u.is_active = 1
                        ORDER BY u.last_name, u.first_name;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@termID", termID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int maxUnit = Convert.ToInt32(reader["max_unit"]);
                                int assignedUnit = Convert.ToInt32(reader["assigned_unit"]);

                                list.Add(new FacultyLoadRecord
                                {
                                    UserProfileID = Convert.ToInt32(reader["userProfileID"]),
                                    FacultyName = reader["faculty_name"].ToString(),
                                    DepartmentName = reader["department_name"].ToString(),
                                    MaxUnit = maxUnit,
                                    AssignedUnit = assignedUnit,
                                    TeachingHours = Convert.ToDecimal(reader["teaching_hours"]),
                                    Subjects = reader["subjects"] == DBNull.Value
                                        ? "No assigned subjects"
                                        : reader["subjects"].ToString(),
                                    Status = assignedUnit == 0
                                        ? "No Load"
                                        : assignedUnit > maxUnit
                                            ? "Overload"
                                            : assignedUnit == maxUnit
                                                ? "Full Load"
                                                : "Normal"
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading faculty teaching loads", ex);
            }

            return list;
        }

        public bool UpdateMaximumUnits(int userProfileID, int maxUnit)
        {
            if (maxUnit <= 0)
            {
                MessageBox.Show(
                    "Maximum teaching units must be greater than zero.",
                    "Invalid Maximum Units",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string checkQuery = @"
                        SELECT COALESCE(MAX(term_load.total_units), 0)
                        FROM (
                            SELECT SUM(fl.assigned_unit) AS total_units
                            FROM faculty_load fl
                            INNER JOIN subject_offer so
                                ON fl.offerID = so.offerID
                            WHERE fl.userProfileID = @profileID
                            GROUP BY so.termID
                        ) AS term_load;";

                    using (MySqlCommand cmd = new MySqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);

                        int currentLoad = Convert.ToInt32(cmd.ExecuteScalar());

                        if (maxUnit < currentLoad)
                        {
                            MessageBox.Show(
                                "The maximum units cannot be lower than the faculty member's existing teaching load in an academic term.",
                                "Invalid Maximum Units",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return false;
                        }
                    }

                    string updateQuery = @"
                        UPDATE user_profile
                        SET max_unit = @maxUnit
                        WHERE userProfileID = @profileID;";

                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@maxUnit", maxUnit);
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("updating maximum teaching units", ex);
                return false;
            }
        }

        public bool AssignFaculty(
            int userProfileID,
            int offerID,
            int sectionID,
            int roomID,
            int slotID,
            string componentType)
        {
            if (componentType != "Lecture" &&
                componentType != "Laboratory")
            {
                MessageBox.Show(
                    "Select a valid teaching component.",
                    "Invalid Component",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            MySqlTransaction transaction = null;

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    int assignedUnit;
                    int maxUnit;
                    int termID;

                    string detailsQuery = @"
                        SELECT
                            up.max_unit,
                            so.termID,
                            s.lecture_unit,
                            s.lab_unit
                        FROM user_profile up
                        INNER JOIN `user` u ON up.userID = u.userID
                        INNER JOIN subject_offer so ON so.offerID = @offerID
                        INNER JOIN acad_term at ON so.termID = at.termID
                        INNER JOIN subject s ON so.subjectID = s.subjectID
                        WHERE up.userProfileID = @profileID
                        AND u.role = 'Faculty'
                        AND u.is_active = 1
                        AND at.is_available = 1
                        FOR UPDATE;";

                    using (MySqlCommand cmd =
                        new MySqlCommand(detailsQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new Exception(
                                    "The selected faculty member or subject offering is unavailable.");
                            }

                            maxUnit = Convert.ToInt32(reader["max_unit"]);
                            termID = Convert.ToInt32(reader["termID"]);

                            assignedUnit = componentType == "Lecture"
                                ? Convert.ToInt32(reader["lecture_unit"])
                                : Convert.ToInt32(reader["lab_unit"]);
                        }
                    }

                    if (assignedUnit <= 0)
                    {
                        throw new Exception(
                            "The selected subject does not have units for this component.");
                    }

                    string roomCheckQuery = @"
                        SELECT COUNT(*)
                        FROM room
                        WHERE roomID = @roomID
                        AND is_available = 1;";

                    using (MySqlCommand cmd =
                        new MySqlCommand(roomCheckQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@roomID", roomID);

                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        {
                            throw new Exception(
                                "The selected room is unavailable.");
                        }
                    }

                    string sectionCheckQuery = @"
                        SELECT COUNT(*)
                        FROM section
                        WHERE sectionID = @sectionID;";

                    using (MySqlCommand cmd =
                        new MySqlCommand(sectionCheckQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@sectionID", sectionID);

                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        {
                            throw new Exception(
                                "The selected section does not exist.");
                        }
                    }

                    string duplicateQuery = @"
                        SELECT COUNT(*)
                        FROM faculty_load fl
                        INNER JOIN subject_offer so
                            ON fl.offerID = so.offerID
                        INNER JOIN schedule sc
                            ON fl.loadID = sc.loadID
                        WHERE fl.userProfileID = @profileID
                        AND fl.offerID = @offerID
                        AND so.termID = @termID
                        AND sc.component_type = @component;";

                    using (MySqlCommand cmd =
                        new MySqlCommand(duplicateQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@termID", termID);
                        cmd.Parameters.AddWithValue("@component", componentType);

                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        {
                            throw new Exception(
                                "This faculty member already has this subject component assigned.");
                        }
                    }

                    string loadQuery = @"
                        SELECT COALESCE(SUM(fl.assigned_unit), 0)
                        FROM faculty_load fl
                        INNER JOIN subject_offer so
                            ON fl.offerID = so.offerID
                        WHERE fl.userProfileID = @profileID
                        AND so.termID = @termID;";

                    int currentLoad;

                    using (MySqlCommand cmd =
                        new MySqlCommand(loadQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@termID", termID);

                        currentLoad = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (currentLoad + assignedUnit > maxUnit)
                    {
                        throw new Exception(
                            "Assignment rejected. The maximum teaching load is " +
                            maxUnit + " units. Current load: " + currentLoad +
                            " units. Requested: " + assignedUnit + " units.");
                    }

                    string slotQuery = @"
                        SELECT day_of_week, start_time, end_time
                        FROM time_slot
                        WHERE slotID = @slotID;";

                    string day;
                    TimeSpan startTime;
                    TimeSpan endTime;

                    using (MySqlCommand cmd =
                        new MySqlCommand(slotQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@slotID", slotID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new Exception(
                                    "The selected time slot does not exist.");
                            }

                            day = reader["day_of_week"].ToString();
                            startTime = (TimeSpan)reader["start_time"];
                            endTime = (TimeSpan)reader["end_time"];
                        }
                    }

                    if (endTime <= startTime)
                    {
                        throw new Exception(
                            "The selected time slot has an invalid time range.");
                    }

                    CheckScheduleConflict(
                        conn,
                        transaction,
                        userProfileID,
                        offerID,
                        sectionID,
                        roomID,
                        day,
                        startTime,
                        endTime);

                    string insertLoadQuery = @"
                        INSERT INTO faculty_load
                            (userProfileID, offerID, assigned_unit,
                             is_overload, approval_status)
                        VALUES
                            (@profileID, @offerID, @units, 0, 'Approved');

                        SELECT LAST_INSERT_ID();";

                    int loadID;

                    using (MySqlCommand cmd =
                        new MySqlCommand(insertLoadQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@units", assignedUnit);

                        loadID = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    string insertScheduleQuery = @"
                        INSERT INTO schedule
                            (roomID, loadID, sectionID, slotID, component_type)
                        VALUES
                            (@roomID, @loadID, @sectionID, @slotID, @component);";

                    using (MySqlCommand cmd =
                        new MySqlCommand(insertScheduleQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@roomID", roomID);
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        cmd.Parameters.AddWithValue("@sectionID", sectionID);
                        cmd.Parameters.AddWithValue("@slotID", slotID);
                        cmd.Parameters.AddWithValue("@component", componentType);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                    }
                }

                MessageBox.Show(
                    ex.Message,
                    "Faculty Assignment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }
            finally
            {
                if (transaction != null)
                    transaction.Dispose();
            }
        }

        private void CheckScheduleConflict(
            MySqlConnection conn,
            MySqlTransaction transaction,
            int userProfileID,
            int offerID,
            int sectionID,
            int roomID,
            string day,
            TimeSpan startTime,
            TimeSpan endTime)
        {
            string query = @"
                SELECT
                    fl.userProfileID,
                    sc.roomID,
                    sc.sectionID
                FROM schedule sc
                INNER JOIN faculty_load fl ON sc.loadID = fl.loadID
                INNER JOIN subject_offer so ON fl.offerID = so.offerID
                INNER JOIN time_slot ts ON sc.slotID = ts.slotID
                WHERE so.termID = (
                    SELECT termID
                    FROM subject_offer
                    WHERE offerID = @offerID
                )
                AND ts.day_of_week = @day
                AND ts.start_time < @endTime
                AND ts.end_time > @startTime
                AND (
                    fl.userProfileID = @profileID
                    OR sc.roomID = @roomID
                    OR sc.sectionID = @sectionID
                )
                LIMIT 1;";

            using (MySqlCommand cmd =
                new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@profileID", userProfileID);
                cmd.Parameters.AddWithValue("@offerID", offerID);
                cmd.Parameters.AddWithValue("@roomID", roomID);
                cmd.Parameters.AddWithValue("@sectionID", sectionID);
                cmd.Parameters.AddWithValue("@day", day);
                cmd.Parameters.AddWithValue("@startTime", startTime);
                cmd.Parameters.AddWithValue("@endTime", endTime);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (Convert.ToInt32(reader["userProfileID"]) == userProfileID)
                        {
                            throw new Exception(
                                "The faculty member already has a class during this time.");
                        }

                        if (Convert.ToInt32(reader["roomID"]) == roomID)
                        {
                            throw new Exception(
                                "The selected room is already occupied during this time.");
                        }

                        if (Convert.ToInt32(reader["sectionID"]) == sectionID)
                        {
                            throw new Exception(
                                "The selected section already has a class during this time.");
                        }
                    }
                }
            }
        }
    }
}
