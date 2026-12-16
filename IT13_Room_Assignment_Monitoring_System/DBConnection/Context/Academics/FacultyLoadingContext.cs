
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
            public string DepartmentName { get; set; }
            public string Category { get; set; }
            public int LectureUnit { get; set; }
            public int LabUnit { get; set; }

            public string DisplayName
            {
                get
                {
                    return SubjectCode + " - " + SubjectTitle +
                        " (" + (LectureUnit + LabUnit) + " units) - " +
                        DepartmentName + " / " + Category;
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

        public List<string> GetDepartmentNames()
        {
            const string query = "SELECT department_name FROM department ORDER BY department_name;";
            return QueryList(query, "loading departments", null,
                reader => reader["department_name"].ToString());
        }

        public List<OfferingOption> GetAvailableOfferings(int semID)
        {
            const string query = @"
                SELECT
                    so.offerID,
                    s.subjectID,
                    so.subject_code,
                    s.title,
                    d.department_name,
                    s.subject_category,
                    s.lecture_unit,
                    s.lab_unit
                FROM subject_offer so
                INNER JOIN subject s ON so.subjectID = s.subjectID
                INNER JOIN department d ON d.departmentID = s.departmentID
                INNER JOIN acad_sem at ON so.semID = at.semID
                WHERE so.semID = @semID
                AND NOT EXISTS (
                    SELECT 1 FROM faculty_load assigned WHERE assigned.offerID = so.offerID
                )
                ORDER BY so.subject_code;";

            return QueryList(query, "loading available subject offerings",
                cmd => cmd.Parameters.AddWithValue("@semID", semID), reader =>
                    new OfferingOption
                    {
                        OfferID = Convert.ToInt32(reader["offerID"]),
                        SubjectID = Convert.ToInt32(reader["subjectID"]),
                        SubjectCode = reader["subject_code"].ToString(),
                        SubjectTitle = reader["title"].ToString(),
                        Category = reader["subject_category"].ToString(),
                        DepartmentName = reader["department_name"].ToString(),
                        LectureUnit = Convert.ToInt32(reader["lecture_unit"]),
                        LabUnit = Convert.ToInt32(reader["lab_unit"])
                    });
        }

        /// <summary>
        /// Unassigned offerings that have a meeting on the given day
        /// which occupies the given calendar slot.
        /// </summary>
        public List<OfferingOption> GetAvailableOfferings(
            int semID, string day, TimeSpan slotStart, TimeSpan slotEnd)
        {
            const string query = @"
                SELECT DISTINCT m.offerID
                FROM offering_meeting m
                INNER JOIN subject_offer so ON so.offerID = m.offerID
                WHERE so.semID = @semID
                AND m.day_of_week = @day
                AND m.start_time < @slotEnd
                AND m.end_time > @slotStart;";

            var matchingIDs = new HashSet<int>(QueryList(query, "loading offerings for the time slot",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@semID", semID);
                    cmd.Parameters.AddWithValue("@day", day);
                    cmd.Parameters.AddWithValue("@slotStart", slotStart);
                    cmd.Parameters.AddWithValue("@slotEnd", slotEnd);
                },
                reader => Convert.ToInt32(reader["offerID"])));

            return GetAvailableOfferings(semID)
                .FindAll(o => matchingIDs.Contains(o.OfferID));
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
                        AND fl.approval_status = 'Approved'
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
                        AND fl.approval_status = 'Approved'
                    ), 0) AS teaching_hours,
                    (
                        SELECT GROUP_CONCAT(
                            CONCAT(so.subject_code, ' (', loads.assigned_unit, ')')
                            ORDER BY so.subject_code SEPARATOR ', '
                        )
                        FROM (
                            SELECT fl.userProfileID, fl.offerID, SUM(fl.assigned_unit) AS assigned_unit
                            FROM faculty_load fl
                            WHERE fl.approval_status = 'Approved'
                            GROUP BY fl.userProfileID, fl.offerID
                        ) loads
                        INNER JOIN subject_offer so ON so.offerID = loads.offerID
                        WHERE loads.userProfileID = up.userProfileID AND so.semID = @semID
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
        public class ScheduleRejectionRecord
        {
            public int RejectionID { get; set; }
            public string FacultyName { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public string Reason { get; set; }
            public DateTime RejectedAt { get; set; }
        }

        public List<ScheduleRejectionRecord> GetScheduleRejections()
        {
            const string query = @"
                SELECT
                    sr.rejectionID,
                    CONCAT(u.first_name, ' ', u.last_name) AS faculty_name,
                    so.subject_code,
                    s.title AS subject_title,
                    sr.reason,
                    sr.rejected_at
                FROM schedule_rejection sr
                INNER JOIN user_profile up
                    ON up.userProfileID = sr.userProfileID
                INNER JOIN `user` u
                    ON u.userID = up.userID
                INNER JOIN subject_offer so
                    ON so.offerID = sr.offerID
                INNER JOIN subject s
                    ON s.subjectID = so.subjectID
                ORDER BY sr.rejected_at DESC, sr.rejectionID DESC;";

                    return QueryList(
                        query,
                        "loading schedule rejection records",
                        null,
                        reader => new ScheduleRejectionRecord
                        {
                            RejectionID = Convert.ToInt32(reader["rejectionID"]),
                            FacultyName = reader["faculty_name"].ToString(),
                            SubjectCode = reader["subject_code"].ToString(),
                            SubjectTitle = reader["subject_title"].ToString(),
                            Reason = reader["reason"].ToString(),
                            RejectedAt = Convert.ToDateTime(reader["rejected_at"])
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

        public bool AssignFacultyToOffering(int userProfileID, int offerID)
        {
            MySqlTransaction transaction = null;
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    int semID, lectureUnits, laboratoryUnits, maxUnits;
                    const string details = @"SELECT up.max_unit, so.semID, s.lecture_unit, s.lab_unit
                        FROM user_profile up
                        JOIN `user` u ON u.userID = up.userID
                        JOIN subject_offer so ON so.offerID = @offerID
                        JOIN acad_sem sem ON sem.semID = so.semID
                        JOIN subject s ON s.subjectID = so.subjectID
                        WHERE up.userProfileID = @profileID AND u.role = 'Faculty'
                          AND u.is_active = 1 AND sem.is_available = 1 FOR UPDATE";

                    using (MySqlCommand cmd = new MySqlCommand(details, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("The selected faculty member or offering is unavailable.");
                            maxUnits = Convert.ToInt32(reader["max_unit"]);
                            semID = Convert.ToInt32(reader["semID"]);
                            lectureUnits = Convert.ToInt32(reader["lecture_unit"]);
                            laboratoryUnits = Convert.ToInt32(reader["lab_unit"]);
                        }
                    }

                    int totalUnits = lectureUnits + laboratoryUnits;
                    if (totalUnits <= 0) throw new Exception("The subject offering has no assigned units.");

                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM faculty_load WHERE offerID = @offerID", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                            throw new Exception("This offering already has a faculty assignment.");
                    }

                    if (lectureUnits > 0 && !HasOfferingMeetings(conn, transaction, offerID, "Lecture"))
                        throw new Exception("Set the offering's lecture meeting time before assigning faculty.");

                    if (laboratoryUnits > 0 && !HasOfferingMeetings(conn, transaction, offerID, "Laboratory"))
                        throw new Exception("Set the offering's laboratory meeting time before assigning faculty.");

                    const string conflict = @"SELECT COUNT(*)
                        FROM faculty_load otherLoad
                        JOIN subject_offer otherOffer ON otherOffer.offerID = otherLoad.offerID
                        JOIN offering_meeting otherMeeting ON otherMeeting.offerID = otherOffer.offerID
                        JOIN offering_meeting newMeeting ON newMeeting.offerID = @offerID
                        WHERE otherLoad.userProfileID = @profileID AND otherOffer.semID = @semID
                          AND otherLoad.approval_status IN ('Pending', 'Approved')
                          AND otherMeeting.day_of_week = newMeeting.day_of_week
                          AND otherMeeting.start_time < newMeeting.end_time
                          AND otherMeeting.end_time > newMeeting.start_time";

                    using (MySqlCommand cmd = new MySqlCommand(conflict, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@semID", semID);
                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                            throw new Exception("The faculty member has another class that overlaps this offering's meeting time.");
                    }

                    int currentLoad;
                    using (MySqlCommand cmd = new MySqlCommand(@"SELECT COALESCE(SUM(assigned_unit), 0)
                        FROM faculty_load
                        WHERE userProfileID = @profileID
                          AND approval_status IN ('Pending', 'Approved')
                          AND offerID IN (SELECT offerID FROM subject_offer WHERE semID = @semID)", conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@semID", semID);
                        currentLoad = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (currentLoad + totalUnits > maxUnits)
                        throw new Exception("This assignment would exceed the faculty member's maximum teaching load.");

                    const string insertLoad = @"INSERT INTO faculty_load
                        (userProfileID, offerID, assigned_unit, is_overload, approval_status)
                        VALUES (@profileID, @offerID, @units, 0, 'Pending')";

                    using (MySqlCommand cmd = new MySqlCommand(insertLoad, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@profileID", userProfileID);
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        cmd.Parameters.AddWithValue("@units", totalUnits);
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

        // ---------------------------------------------------------------
        // Faculty acceptance of assigned (pending) schedules
        // ---------------------------------------------------------------

        public class PendingLoad
        {
            public int LoadID { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public int Units { get; set; }
            public bool IsOverload { get; set; }
            public string Meetings { get; set; }
        }

        public int GetPendingLoadCount(int userProfileID, int semID)
        {
            if (userProfileID <= 0 || semID <= 0) return 0;

            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(@"SELECT COUNT(*)
                    FROM faculty_load fl
                    INNER JOIN subject_offer so ON so.offerID = fl.offerID
                    WHERE fl.userProfileID = @profileID
                      AND fl.approval_status = 'Pending'
                      AND so.semID = @semID", conn))
                {
                    cmd.Parameters.AddWithValue("@profileID", userProfileID);
                    cmd.Parameters.AddWithValue("@semID", semID);
                    conn.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("counting pending schedules", ex);
                return 0;
            }
        }

        public List<PendingLoad> GetPendingLoadsForFaculty(int userProfileID, int semID)
        {
            const string query = @"
                SELECT fl.loadID, so.subject_code, s.title, fl.assigned_unit, fl.is_overload,
                       GROUP_CONCAT(
                           CONCAT(LEFT(m.day_of_week, 3), ' ',
                                  TIME_FORMAT(m.start_time, '%h:%i %p'), ' - ',
                                  TIME_FORMAT(m.end_time, '%h:%i %p'), ', Room ',
                                  r.room_number, ' (', m.component_type, ')')
                           ORDER BY FIELD(m.day_of_week,'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'),
                                    m.start_time
                           SEPARATOR ' || ') AS meetings
                FROM faculty_load fl
                INNER JOIN subject_offer so ON so.offerID = fl.offerID
                INNER JOIN subject s ON s.subjectID = so.subjectID
                LEFT JOIN offering_meeting m ON m.offerID = so.offerID
                LEFT JOIN room r ON r.roomID = m.roomID
                WHERE fl.userProfileID = @profileID
                  AND fl.approval_status = 'Pending'
                  AND so.semID = @semID
                GROUP BY fl.loadID, so.subject_code, s.title, fl.assigned_unit, fl.is_overload
                ORDER BY fl.loadID;";

            return QueryList(query, "loading pending schedules",
                cmd =>
                {
                    cmd.Parameters.AddWithValue("@profileID", userProfileID);
                    cmd.Parameters.AddWithValue("@semID", semID);
                },
                reader => new PendingLoad
                {
                    LoadID = Convert.ToInt32(reader["loadID"]),
                    SubjectCode = reader["subject_code"].ToString(),
                    SubjectTitle = reader["title"].ToString(),
                    Units = Convert.ToInt32(reader["assigned_unit"]),
                    IsOverload = Convert.ToBoolean(reader["is_overload"]),
                    Meetings = reader["meetings"] == DBNull.Value ? "" : reader["meetings"].ToString()
                });
        }

        /// <summary>
        /// Accepting revalidates the invitation and creates its official schedule atomically.
        /// Rejecting removes the invitation and logs the rejection reason for the admin.
        /// </summary>
        public bool RespondToPendingLoad(
            int loadID,
            int userProfileID,
            bool accept,
            string reason = "")
        {
            if (!accept && string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show(
                    "Please provide a reason for rejecting this schedule.",
                    "Rejection Reason Required",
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

                    // DDL commits implicitly, so make sure the rejection log exists before the transaction starts.
                    if (!accept)
                        EnsureRejectionTable(conn);

                    transaction = conn.BeginTransaction();

                    if (accept)
                    {
                        int offerID, semID, units, maxUnits, lectureUnits, laboratoryUnits;
                        bool semesterAvailable;

                        const string invitation = @"SELECT fl.offerID, fl.assigned_unit, up.max_unit,
                                so.semID, s.lecture_unit, s.lab_unit, sem.is_available
                            FROM faculty_load fl
                            INNER JOIN user_profile up ON up.userProfileID = fl.userProfileID
                            INNER JOIN `user` u ON u.userID = up.userID
                            INNER JOIN subject_offer so ON so.offerID = fl.offerID
                            INNER JOIN acad_sem sem ON sem.semID = so.semID
                            INNER JOIN subject s ON s.subjectID = so.subjectID
                            WHERE fl.loadID = @loadID AND fl.userProfileID = @profileID
                              AND fl.approval_status = 'Pending'
                              AND u.role = 'Faculty' AND u.is_active = 1
                            FOR UPDATE";

                        using (MySqlCommand cmd = new MySqlCommand(invitation, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@profileID", userProfileID);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("This schedule is no longer pending or is no longer available.");

                                offerID = Convert.ToInt32(reader["offerID"]);
                                units = Convert.ToInt32(reader["assigned_unit"]);
                                maxUnits = Convert.ToInt32(reader["max_unit"]);
                                semID = Convert.ToInt32(reader["semID"]);
                                lectureUnits = Convert.ToInt32(reader["lecture_unit"]);
                                laboratoryUnits = Convert.ToInt32(reader["lab_unit"]);
                                semesterAvailable = Convert.ToInt32(reader["is_available"]) == 1;
                            }
                        }

                        if (!semesterAvailable)
                            throw new Exception("This invitation belongs to an archived semester and can no longer be accepted.");

                        if (units != lectureUnits + laboratoryUnits)
                            throw new Exception("The offering units changed after this invitation was sent. Ask the admin to resend it.");

                        if (lectureUnits > 0 && !HasOfferingMeetings(conn, transaction, offerID, "Lecture"))
                            throw new Exception("The offering no longer has its required lecture meeting.");

                        if (laboratoryUnits > 0 && !HasOfferingMeetings(conn, transaction, offerID, "Laboratory"))
                            throw new Exception("The offering no longer has its required laboratory meeting.");

                        using (MySqlCommand cmd = new MySqlCommand(@"SELECT COUNT(*) FROM faculty_load
                            WHERE offerID = @offerID AND loadID <> @loadID
                              AND approval_status IN ('Pending', 'Approved')", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@offerID", offerID);
                            cmd.Parameters.AddWithValue("@loadID", loadID);

                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new Exception("This offering already has another active assignment or invitation.");
                        }

                        const string conflict = @"SELECT COUNT(*)
                            FROM faculty_load otherLoad
                            INNER JOIN subject_offer otherOffer ON otherOffer.offerID = otherLoad.offerID
                            INNER JOIN offering_meeting otherMeeting ON otherMeeting.offerID = otherOffer.offerID
                            INNER JOIN offering_meeting newMeeting ON newMeeting.offerID = @offerID
                            WHERE otherLoad.userProfileID = @profileID AND otherOffer.semID = @semID
                              AND otherLoad.loadID <> @loadID
                              AND otherLoad.approval_status IN ('Pending', 'Approved')
                              AND otherMeeting.day_of_week = newMeeting.day_of_week
                              AND otherMeeting.start_time < newMeeting.end_time
                              AND otherMeeting.end_time > newMeeting.start_time";

                        using (MySqlCommand cmd = new MySqlCommand(conflict, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@profileID", userProfileID);
                            cmd.Parameters.AddWithValue("@semID", semID);
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@offerID", offerID);

                            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                                throw new Exception("Your teaching schedule now overlaps another accepted or pending assignment.");
                        }

                        using (MySqlCommand cmd = new MySqlCommand(@"SELECT COALESCE(SUM(fl.assigned_unit), 0)
                            FROM faculty_load fl
                            INNER JOIN subject_offer so ON so.offerID = fl.offerID
                            WHERE fl.userProfileID = @profileID AND so.semID = @semID
                              AND fl.loadID <> @loadID
                              AND fl.approval_status IN ('Pending', 'Approved')", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@profileID", userProfileID);
                            cmd.Parameters.AddWithValue("@semID", semID);
                            cmd.Parameters.AddWithValue("@loadID", loadID);

                            int reservedUnits = Convert.ToInt32(cmd.ExecuteScalar());

                            if (reservedUnits + units > maxUnits)
                                throw new Exception("Accepting this schedule would exceed your maximum teaching units.");
                        }

                        // Remove any schedule rows created by the earlier immediate-assignment behavior.
                        using (MySqlCommand cmd = new MySqlCommand(
                            "DELETE FROM schedule WHERE loadID = @loadID", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.ExecuteNonQuery();
                        }

                        using (MySqlCommand cmd = new MySqlCommand(@"INSERT INTO schedule (loadID, meetingID)
                            SELECT @loadID, meetingID FROM offering_meeting WHERE offerID = @offerID", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@offerID", offerID);

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("The offering has no meeting times to add to your schedule.");
                        }

                        using (MySqlCommand cmd = new MySqlCommand(@"UPDATE faculty_load
                            SET approval_status = 'Approved'
                            WHERE loadID = @loadID AND userProfileID = @profileID AND approval_status = 'Pending'",
                            conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@profileID", userProfileID);

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("This schedule is no longer pending (it may have already been handled).");
                        }

                        transaction.Commit();
                        return true;
                    }
                    else
                    {
                        // Save the rejection reason before removing the pending assignment.
                        using (MySqlCommand cmd = new MySqlCommand(@"INSERT INTO schedule_rejection
                            (userProfileID, offerID, reason)
                            SELECT userProfileID, offerID, @reason
                            FROM faculty_load
                            WHERE loadID = @loadID
                              AND userProfileID = @profileID
                              AND approval_status = 'Pending'",
                            conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@reason", reason.Trim());
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@profileID", userProfileID);

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("The rejection could not be recorded. This schedule may no longer be pending.");
                        }

                        using (MySqlCommand cmd = new MySqlCommand(@"DELETE FROM schedule
                            WHERE loadID IN (
                                SELECT loadID FROM faculty_load
                                WHERE loadID = @loadID
                                  AND userProfileID = @profileID
                                  AND approval_status = 'Pending'
                            )",
                            conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@profileID", userProfileID);
                            cmd.ExecuteNonQuery();
                        }

                        using (MySqlCommand cmd = new MySqlCommand(@"DELETE FROM faculty_load
                            WHERE loadID = @loadID
                              AND userProfileID = @profileID
                              AND approval_status = 'Pending'",
                            conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@loadID", loadID);
                            cmd.Parameters.AddWithValue("@profileID", userProfileID);

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("This schedule is no longer pending (it may have already been handled).");
                        }
                    }

                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception ex)
            {
                if (transaction != null)
                {
                    try { transaction.Rollback(); }
                    catch { }
                }

                ShowDbWarning(
                    accept ? "accepting the schedule" : "rejecting the schedule",
                    ex);

                return false;
            }
            finally
            {
                if (transaction != null)
                    transaction.Dispose();
            }
        }

        private static void EnsureRejectionTable(MySqlConnection conn)
        {
            using (MySqlCommand cmd = new MySqlCommand(@"CREATE TABLE IF NOT EXISTS schedule_rejection (
                    rejectionID INT AUTO_INCREMENT PRIMARY KEY,
                    userProfileID INT NOT NULL,
                    offerID INT NOT NULL,
                    reason TEXT NOT NULL,
                    rejected_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    CONSTRAINT fk_rejection_profile
                        FOREIGN KEY (userProfileID)
                        REFERENCES user_profile(userProfileID)
                        ON DELETE CASCADE,
                    CONSTRAINT fk_rejection_offer
                        FOREIGN KEY (offerID)
                        REFERENCES subject_offer(offerID)
                        ON DELETE CASCADE
                ) ENGINE=InnoDB;", conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static bool HasOfferingMeetings(
            MySqlConnection conn,
            MySqlTransaction transaction,
            int offerID,
            string componentType)
        {
            using (MySqlCommand cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM offering_meeting WHERE offerID = @offerID AND component_type = @component",
                conn,
                transaction))
            {
                cmd.Parameters.AddWithValue("@offerID", offerID);
                cmd.Parameters.AddWithValue("@component", componentType);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}
