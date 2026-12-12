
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

        public class RoomOption
        {
            public int RoomID { get; set; }
            public string DisplayName { get; set; }
        }

        public class MeetingOption
        {
            public int MeetingID { get; set; }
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
            const string query = @"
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

            return QueryList(query, "loading faculty members", null, reader =>
                new FacultyOption
                {
                    UserProfileID = Convert.ToInt32(reader["userProfileID"]),
                    UserID = Convert.ToInt32(reader["userID"]),
                    FacultyName = reader["faculty_name"].ToString(),
                    DepartmentName = reader["department_name"].ToString(),
                    MaxUnit = Convert.ToInt32(reader["max_unit"])
                });
        }

        public List<OfferingOption> GetAvailableOfferings(int semID)
        {
            const string query = @"
                SELECT
                    so.offerID,
                    s.subjectID,
                    so.subject_code,
                    s.title,
                    s.lecture_unit,
                    s.lab_unit
                FROM subject_offer so
                INNER JOIN subject s ON so.subjectID = s.subjectID
                INNER JOIN acad_sem at ON so.semID = at.semID
                WHERE so.semID = @semID
                ORDER BY so.subject_code;";

            return QueryList(query, "loading available subject offerings",
                cmd => cmd.Parameters.AddWithValue("@semID", semID), reader =>
                    new OfferingOption
                    {
                        OfferID = Convert.ToInt32(reader["offerID"]),
                        SubjectID = Convert.ToInt32(reader["subjectID"]),
                        SubjectCode = reader["subject_code"].ToString(),
                        SubjectTitle = reader["title"].ToString(),
                        LectureUnit = Convert.ToInt32(reader["lecture_unit"]),
                        LabUnit = Convert.ToInt32(reader["lab_unit"])
                    });
        }

        public List<RoomOption> GetAvailableRooms()
        {
            const string query = @"
                SELECT roomID, room_number, room_type
                FROM room
                WHERE is_available = 1
                ORDER BY room_number;";

            return QueryList(query, "loading available rooms", null, reader =>
                new RoomOption
                {
                    RoomID = Convert.ToInt32(reader["roomID"]),
                    DisplayName = reader["room_number"] + " - " + reader["room_type"]
                });
        }

        public List<MeetingOption> GetOfferingMeetings()
        {
            const string query = @"
                SELECT meetingID, day_of_week, start_time, end_time
                FROM offering_meeting
                ORDER BY FIELD(day_of_week,
                    'Monday', 'Tuesday', 'Wednesday', 'Thursday',
                    'Friday', 'Saturday'), start_time;";

            return QueryList(query, "loading offering meetings", null, reader =>
                new MeetingOption
                {
                    MeetingID = Convert.ToInt32(reader["meetingID"]),
                    Day = reader["day_of_week"].ToString(),
                    StartTime = (TimeSpan)reader["start_time"],
                    EndTime = (TimeSpan)reader["end_time"]
                });
        }

        public List<FacultyLoadRecord> GetFacultyLoads(int semID)
        {
            const string query = @"
                SELECT
                    up.userProfileID,
                    CONCAT(u.first_name, ' ', u.last_name) AS faculty_name,
                    d.department_name,
                    up.max_unit,
                    COALESCE((
                        SELECT SUM(fl.assigned_unit)
                        FROM faculty_load fl
                        INNER JOIN subject_offer so ON fl.offerID = so.offerID
                        WHERE fl.userProfileID = up.userProfileID
                        AND so.semID = @semID
                    ), 0) AS assigned_unit,
                    COALESCE((
                        SELECT SUM(
                            TIME_TO_SEC(TIMEDIFF(m.end_time, m.start_time)) / 3600
                        )
                        FROM faculty_load fl
                        INNER JOIN subject_offer so ON fl.offerID = so.offerID
                        INNER JOIN schedule sc ON fl.loadID = sc.loadID
                        INNER JOIN offering_meeting m ON m.meetingID = sc.meetingID
                        WHERE fl.userProfileID = up.userProfileID
                        AND so.semID = @semID
                    ), 0) AS teaching_hours,
                    (
                        SELECT GROUP_CONCAT(
                            CONCAT(so.subject_code, ' (', fl.assigned_unit, ')')
                            ORDER BY so.subject_code SEPARATOR ', '
                        )
                        FROM faculty_load fl
                        INNER JOIN subject_offer so ON fl.offerID = so.offerID
                        INNER JOIN subject s ON so.subjectID = s.subjectID
                        WHERE fl.userProfileID = up.userProfileID
                        AND so.semID = @semID
                    ) AS subjects
                FROM user_profile up
                INNER JOIN `user` u ON up.userID = u.userID
                INNER JOIN department d ON up.departmentID = d.departmentID
                WHERE u.role = 'Faculty'
                AND u.is_active = 1
                ORDER BY u.last_name, u.first_name;";

            return QueryList(query, "loading faculty teaching loads",
                cmd => cmd.Parameters.AddWithValue("@semID", semID), reader =>
                {
                    int maxUnit = Convert.ToInt32(reader["max_unit"]);
                    int assignedUnit = Convert.ToInt32(reader["assigned_unit"]);

                    return new FacultyLoadRecord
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
                        Status = assignedUnit == 0 ? "No Load"
                            : assignedUnit > maxUnit ? "Overload"
                            : assignedUnit == maxUnit ? "Full Load" : "Normal"
                    };
                });
        }

        private List<T> QueryList<T>(
            string query,
            string action,
            Action<MySqlCommand> configureCommand,
            Func<MySqlDataReader, T> mapRecord)
        {
            List<T> list = new List<T>();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (configureCommand != null)
                            configureCommand(cmd);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                                list.Add(mapRecord(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning(action, ex);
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
                            GROUP BY so.semID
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

        public bool AssignFaculty(int userProfileID, int offerID, string componentType)
        {
            MySqlTransaction transaction = null;
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();
                    int semID, assignedUnit, maxUnit;
                    const string details = @"SELECT up.max_unit, so.semID, s.lecture_unit, s.lab_unit
                        FROM user_profile up JOIN `user` u ON u.userID=up.userID
                        JOIN subject_offer so ON so.offerID=@offerID JOIN acad_sem sem ON sem.semID=so.semID
                        JOIN subject s ON s.subjectID=so.subjectID
                        WHERE up.userProfileID=@profileID AND u.role='Faculty' AND u.is_active=1 AND sem.is_available=1 FOR UPDATE";
                    using (MySqlCommand cmd = new MySqlCommand(details, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The selected faculty member or offering is unavailable.");
                            maxUnit = Convert.ToInt32(reader["max_unit"]);
                            semID = Convert.ToInt32(reader["semID"]);
                            assignedUnit = componentType == "Lecture" ? Convert.ToInt32(reader["lecture_unit"]) : Convert.ToInt32(reader["lab_unit"]);
                        }
                    }
                    if (componentType != "Lecture" && componentType != "Laboratory") throw new Exception("Choose a valid component.");
                    if (assignedUnit <= 0) throw new Exception("The subject has no units for this component.");
                    using (MySqlCommand cmd = new MySqlCommand("SELECT userProfileID FROM user_profile WHERE userProfileID=@id FOR UPDATE", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", userProfileID);
                        if (cmd.ExecuteScalar() == null) throw new Exception("The faculty member no longer exists.");
                    }
                    using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM offering_meeting WHERE offerID=@offerID AND component_type=@component", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@component", componentType);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0) throw new Exception("Set the offering's meeting time before assigning faculty.");
                    }
                    const string duplicate = @"SELECT COUNT(*) FROM faculty_load WHERE userProfileID=@profileID
                        AND offerID=@offerID AND component_type=@component";
                    using (MySqlCommand cmd = new MySqlCommand(duplicate, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@component", componentType);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) throw new Exception("This faculty member already has this offering component assigned.");
                    }
                    const string conflict = @"SELECT COUNT(*) FROM schedule otherSchedule
                        JOIN faculty_load otherLoad ON otherLoad.loadID=otherSchedule.loadID
                        JOIN offering_meeting otherMeeting ON otherMeeting.meetingID=otherSchedule.meetingID
                        JOIN offering_meeting newMeeting ON newMeeting.offerID=@offerID AND newMeeting.component_type=@component
                        JOIN subject_offer otherOffer ON otherOffer.offerID=otherLoad.offerID
                        WHERE otherLoad.userProfileID=@profileID AND otherOffer.semID=@semID
                          AND otherMeeting.day_of_week=newMeeting.day_of_week
                          AND otherMeeting.start_time<newMeeting.end_time AND otherMeeting.end_time>newMeeting.start_time";
                    using (MySqlCommand cmd = new MySqlCommand(conflict, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@component", componentType);
                        cmd.Parameters.AddWithValue("@semID", semID);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) throw new Exception("The faculty member has another class that overlaps this meeting time.");
                    }
                    int currentLoad;
                    using (MySqlCommand cmd = new MySqlCommand(@"SELECT COALESCE(SUM(assigned_unit),0) FROM faculty_load
                        WHERE userProfileID=@profileID AND offerID IN (SELECT offerID FROM subject_offer WHERE semID=@semID)", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@semID", semID);
                        currentLoad = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    if (currentLoad + assignedUnit > maxUnit) throw new Exception("This assignment would exceed the faculty member's maximum teaching load.");
                    int loadID;
                    const string insertLoad = @"INSERT INTO faculty_load
                        (userProfileID, offerID, component_type, assigned_unit, is_overload, approval_status)
                        VALUES (@profileID,@offerID,@component,@units,0,'Approved')";
                    using (MySqlCommand cmd = new MySqlCommand(insertLoad, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@component", componentType);
                        cmd.Parameters.AddWithValue("@units", assignedUnit);
                        cmd.ExecuteNonQuery();
                    }
                    using (MySqlCommand cmd = new MySqlCommand("SELECT LAST_INSERT_ID()", conn, transaction))
                        loadID = Convert.ToInt32(cmd.ExecuteScalar());
                    using (MySqlCommand cmd = new MySqlCommand(@"INSERT INTO schedule(loadID,meetingID)
                        SELECT @loadID, meetingID FROM offering_meeting WHERE offerID=@offerID AND component_type=@component", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@loadID", loadID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@component", componentType);
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                if (transaction != null) { try { transaction.Rollback(); } catch { } }
                MessageBox.Show(ex.Message, "Faculty Assignment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            finally { if (transaction != null) transaction.Dispose(); }
        }

        public bool AssignFaculty(int userProfileID, int offerID, int roomID, int meetingID, string componentType)
        {
            return AssignFaculty(userProfileID, offerID, componentType);
        }

    }
}
