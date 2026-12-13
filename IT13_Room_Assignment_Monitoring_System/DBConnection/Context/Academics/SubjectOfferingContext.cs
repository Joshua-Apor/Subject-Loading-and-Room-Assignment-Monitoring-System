
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class SubjectOfferingContext : BaseMySQLContext
    {
        public class AcademicSemester
        {
            public int SemID { get; set; }
            public string SchoolYear { get; set; }
            public string Semester { get; set; }
            public string DisplayName
            {
                get { return SchoolYear + " - " + Semester; }
            }
        }

        public class SubjectOffering
        {
            public int OfferID { get; set; }
            public int SubjectID { get; set; }
            public int SemID { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public string SchoolYear { get; set; }
            public string Semester { get; set; }
            public string Room { get; set; }
            public string Time { get; set; }
            public string LectureTime { get; set; }
            public string LectureRoom { get; set; }
            public string LectureDays { get; set; }
            public string LaboratoryTime { get; set; }
            public string LaboratoryRoom { get; set; }
            public string LaboratoryDays { get; set; }
            public string Faculty { get; set; }
            public string FacultyAssignmentStatus { get; set; }
            public string Description { get; set; }
            public string Department { get; set; }
            public string Category { get; set; }
            public string Program { get; set; }
            public int LectureUnit { get; set; }
            public int LabUnit { get; set; }
        }

        public List<AcademicSemester> GetAvailableSemesters()
        {
            List<AcademicSemester> semesters = new List<AcademicSemester>();

            using (MySqlConnection conn = GetConnection())
            {
                string query = SessionManager.SelectedSemID > 0 ? @"
                    SELECT semID, school_year, semester
                    FROM acad_sem
                    WHERE semID = @selectedSemID
                    ORDER BY semID DESC;" : @"
                    SELECT semID, school_year, semester
                    FROM acad_sem
                    WHERE is_available = 1
                    ORDER BY semID DESC;";

                try
                {
                    conn.Open();

                    {
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            if (SessionManager.SelectedSemID > 0)
                                cmd.Parameters.AddWithValue("@selectedSemID", SessionManager.SelectedSemID);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    semesters.Add(new AcademicSemester
                                    {
                                        SemID = Convert.ToInt32(reader["semID"]),
                                        SchoolYear = reader["school_year"].ToString(),
                                        Semester = reader["semester"].ToString()
                                    });
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("loading academic semesters", ex);
                }
            }

            return semesters;
        }

        public List<AcademicSemester> GetAcademicSemesters()
        {
            List<AcademicSemester> semesters = new List<AcademicSemester>();
            const string query = @"SELECT semID, school_year, semester
                FROM acad_sem
                ORDER BY school_year DESC,
                    FIELD(semester, '1st Semester', '2nd Semester', 'Summer'), semID DESC";
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read())
                            semesters.Add(new AcademicSemester
                            {
                                SemID = Convert.ToInt32(reader["semID"]),
                                SchoolYear = reader["school_year"].ToString(),
                                Semester = reader["semester"].ToString()
                            });
                }
            }
            catch (Exception ex) { ShowDbWarning("loading academic semesters", ex); }
            return semesters;
        }

        public bool AddAcademicSemester(string schoolYear, string semester)
        {
            schoolYear = (schoolYear ?? "").Trim();
            semester = (semester ?? "").Trim();
            if (schoolYear.Length == 0 || semester.Length == 0)
            {
                MessageBox.Show("Enter a school year and semester.", "Invalid Academic Semester",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand check = new MySqlCommand(@"SELECT COUNT(*) FROM acad_sem
                        WHERE LOWER(TRIM(school_year)) = LOWER(@year)
                        AND LOWER(TRIM(semester)) = LOWER(@semester)", conn))
                    {
                        check.Parameters.AddWithValue("@year", schoolYear);
                        check.Parameters.AddWithValue("@semester", semester);
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("That academic semester already exists.", "Duplicate Academic Semester",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return false;
                        }
                    }
                    using (MySqlCommand insert = new MySqlCommand(@"INSERT INTO acad_sem
                        (school_year,semester,is_available) VALUES (@year,@semester,1)", conn))
                    {
                        insert.Parameters.AddWithValue("@year", schoolYear);
                        insert.Parameters.AddWithValue("@semester", semester);
                        return insert.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("creating an academic semester", ex);
                return false;
            }
        }
        public List<SubjectOffering> GetAllOfferings(int semID)
        {
            List<SubjectOffering> offerings = new List<SubjectOffering>();

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT
                        so.offerID,
                        so.subjectID,
                        so.semID,
                        so.subject_code,
                        s.title,
                        s.description,
                        s.lecture_unit,
                        s.lab_unit,
                        d.department_name,
                        s.subject_category,
                        s.program,
                        at.school_year,
                        at.semester,
                        GROUP_CONCAT(DISTINCT CONCAT(m.component_type, ': ', r.room_number, ' - ', r.room_type)
                            ORDER BY m.component_type SEPARATOR ' / ') AS room_name,
                        GROUP_CONCAT(DISTINCT CONCAT(u.first_name, ' ', u.last_name)
                            ORDER BY u.last_name, u.first_name SEPARATOR ', ') AS faculty_names,
                        MAX(CASE WHEN fl.approval_status = 'Pending' THEN 1 ELSE 0 END) AS faculty_pending,
                        GROUP_CONCAT(DISTINCT CONCAT(m.day_of_week, ' ',
                            TIME_FORMAT(m.start_time, '%h:%i %p'), ' - ',
                            TIME_FORMAT(m.end_time, '%h:%i %p'))
                            ORDER BY FIELD(m.day_of_week, 'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'),
                            m.start_time SEPARATOR ', ') AS meeting_times,
                        GROUP_CONCAT(DISTINCT CASE WHEN m.component_type = 'Lecture'
                            THEN CONCAT(TIME_FORMAT(m.start_time, '%h:%i %p'), ' - ', TIME_FORMAT(m.end_time, '%h:%i %p')) END
                            ORDER BY m.start_time SEPARATOR ', ') AS lecture_times,
                        GROUP_CONCAT(DISTINCT CASE WHEN m.component_type = 'Lecture'
                            THEN CONCAT(r.room_number, ' - ', r.room_type) END
                            ORDER BY r.room_number SEPARATOR ', ') AS lecture_rooms,
                        GROUP_CONCAT(DISTINCT CASE WHEN m.component_type = 'Lecture' THEN m.day_of_week END
                            ORDER BY FIELD(m.day_of_week, 'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday')
                            SEPARATOR ', ') AS lecture_days,
                        GROUP_CONCAT(DISTINCT CASE WHEN m.component_type = 'Laboratory'
                            THEN CONCAT(TIME_FORMAT(m.start_time, '%h:%i %p'), ' - ', TIME_FORMAT(m.end_time, '%h:%i %p')) END
                            ORDER BY m.start_time SEPARATOR ', ') AS laboratory_times,
                        GROUP_CONCAT(DISTINCT CASE WHEN m.component_type = 'Laboratory'
                            THEN CONCAT(r.room_number, ' - ', r.room_type) END
                            ORDER BY r.room_number SEPARATOR ', ') AS laboratory_rooms,
                        GROUP_CONCAT(DISTINCT CASE WHEN m.component_type = 'Laboratory' THEN m.day_of_week END
                            ORDER BY FIELD(m.day_of_week, 'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday')
                            SEPARATOR ', ') AS laboratory_days
                    FROM subject_offer so
                    INNER JOIN subject s ON so.subjectID = s.subjectID
                    INNER JOIN acad_sem at ON so.semID = at.semID
                    INNER JOIN department d ON d.departmentID = s.departmentID
                    LEFT JOIN offering_meeting m ON m.offerID = so.offerID
                    LEFT JOIN room r ON r.roomID = m.roomID
                    LEFT JOIN faculty_load fl ON fl.offerID = so.offerID
                    LEFT JOIN user_profile up ON up.userProfileID = fl.userProfileID
                    LEFT JOIN `user` u ON u.userID = up.userID
                    WHERE so.semID = @semID
                    GROUP BY so.offerID, so.subjectID, so.semID, so.subject_code,
                        s.title, s.description, s.lecture_unit, s.lab_unit, d.department_name,
                        s.subject_category, s.is_mix,
                        s.program, at.school_year, at.semester
                    ORDER BY so.subject_code;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@semID", semID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                offerings.Add(new SubjectOffering
                                {
                                    OfferID = Convert.ToInt32(reader["offerID"]),
                                    SubjectID = Convert.ToInt32(reader["subjectID"]),
                                    SemID = Convert.ToInt32(reader["semID"]),
                                    SubjectCode = reader["subject_code"].ToString(),
                                    SubjectTitle = reader["title"].ToString(),
                                    Description = reader["description"] == DBNull.Value ? "" : reader["description"].ToString(),
                                    LectureUnit = Convert.ToInt32(reader["lecture_unit"]),
                                    LabUnit = Convert.ToInt32(reader["lab_unit"]),
                                    Department = reader["department_name"].ToString(),
                                    Category = reader["subject_category"].ToString(),
                                    Program = reader["program"].ToString(),
                                    Faculty = reader["faculty_names"] == DBNull.Value ? "" : reader["faculty_names"].ToString(),
                                    FacultyAssignmentStatus = Convert.ToInt32(reader["faculty_pending"]) == 1
                                        ? "Pending"
                                        : reader["faculty_names"] == DBNull.Value ? "Unassigned" : "Approved",
                                    SchoolYear = reader["school_year"].ToString(),
                                    Semester = reader["semester"].ToString(),
                                    Room = reader["room_name"] == DBNull.Value ? "" : reader["room_name"].ToString(),
                                    Time = reader["meeting_times"] == DBNull.Value ? "" : reader["meeting_times"].ToString(),
                                    LectureTime = reader["lecture_times"] == DBNull.Value ? "" : reader["lecture_times"].ToString(),
                                    LectureRoom = reader["lecture_rooms"] == DBNull.Value ? "" : reader["lecture_rooms"].ToString(),
                                    LectureDays = reader["lecture_days"] == DBNull.Value ? "" : reader["lecture_days"].ToString(),
                                    LaboratoryTime = reader["laboratory_times"] == DBNull.Value ? "" : reader["laboratory_times"].ToString(),
                                    LaboratoryRoom = reader["laboratory_rooms"] == DBNull.Value ? "" : reader["laboratory_rooms"].ToString(),
                                    LaboratoryDays = reader["laboratory_days"] == DBNull.Value ? "" : reader["laboratory_days"].ToString()
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("loading subject offerings", ex);
                }
            }

            return offerings;
        }

        public List<int> GetOfferedSubjectIDs(int semID)
        {
            List<int> subjectIDs = new List<int>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(
                    "SELECT subjectID FROM subject_offer WHERE semID=@semID", conn))
                {
                    cmd.Parameters.AddWithValue("@semID", semID);
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read()) subjectIDs.Add(Convert.ToInt32(reader["subjectID"]));
                }
            }
            catch (Exception ex) { ShowDbWarning("checking existing subject offerings", ex); }
            return subjectIDs;
        }

        public sealed class MeetingPattern
        {
            public List<string> Days { get; set; }
            public TimeSpan StartTime { get; set; }
            public TimeSpan EndTime { get; set; }
        }

        public sealed class OfferingRequest
        {
            public int SubjectID { get; set; }
            public bool HasLecture { get; set; }
            public bool HasLaboratory { get; set; }
            public bool AutoSelectDays { get; set; }
            public string LectureRoomType { get; set; }
            public string LaboratoryRoomType { get; set; }
            public MeetingPattern LecturePattern { get; set; }
            public MeetingPattern LaboratoryPattern { get; set; }
        }

        public bool AddOfferings(int semID, List<OfferingRequest> requests)
        {
            if (requests == null || requests.Count == 0) return false;
            using (MySqlConnection conn = GetConnection())
            {
                MySqlTransaction transaction = null;
                try
                {
                    conn.Open();

                    transaction = conn.BeginTransaction();
                    using (MySqlCommand lockSem = new MySqlCommand(
                        "SELECT semID FROM acad_sem WHERE semID=@semID FOR UPDATE", conn, transaction))
                    {
                        lockSem.Parameters.AddWithValue("@semID", semID);
                        if (lockSem.ExecuteScalar() == null)
                        {
                            MessageBox.Show("Select a valid academic semester.", "Invalid Semester",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            transaction.Rollback();
                            return false;
                        }
                    }

                    foreach (OfferingRequest request in requests)
                    {
                        int lectureUnits;
                        int laboratoryUnits;
                        using (MySqlCommand unitsCmd = new MySqlCommand(
                            "SELECT lecture_unit, lab_unit FROM subject WHERE subjectID=@subjectID", conn, transaction))
                        {
                            unitsCmd.Parameters.AddWithValue("@subjectID", request.SubjectID);
                            using (MySqlDataReader reader = unitsCmd.ExecuteReader())
                            {
                                if (!reader.Read()) throw new Exception("The selected subject could not be found.");
                                lectureUnits = Convert.ToInt32(reader["lecture_unit"]);
                                laboratoryUnits = Convert.ToInt32(reader["lab_unit"]);
                            }
                        }

                        if (request.HasLecture != (lectureUnits > 0) ||
                            request.HasLaboratory != (laboratoryUnits > 0))
                            throw new Exception("The subject components do not match the selected subject's units.");
                        if (lectureUnits <= 0 && laboratoryUnits <= 0)
                            throw new Exception("The subject has no lecture or laboratory units to schedule.");
                        if ((request.HasLecture && !(request.AutoSelectDays
                                ? ValidTimePattern(request.LecturePattern)
                                : ValidPattern(request.LecturePattern))) ||
                            (request.HasLaboratory && !(request.AutoSelectDays
                                ? ValidTimePattern(request.LaboratoryPattern)
                                : ValidPattern(request.LaboratoryPattern))))
                            throw new Exception("Choose at least one day and a valid start and finish time for each subject component.");
                        if (!request.AutoSelectDays &&
                            ((request.HasLecture && request.LecturePattern.Days.Distinct(StringComparer.OrdinalIgnoreCase).Count() != lectureUnits) ||
                             (request.HasLaboratory && request.LaboratoryPattern.Days.Distinct(StringComparer.OrdinalIgnoreCase).Count() != laboratoryUnits)))
                            throw new Exception("Choose exactly as many unique meeting days as the subject has units for each component.");
                        if (request.AutoSelectDays && lectureUnits + laboratoryUnits > 6)
                            throw new Exception("There are not enough distinct weekdays to auto-select for both components.");
                        if (request.HasLecture && request.HasLaboratory &&
                            (request.LecturePattern.StartTime != request.LaboratoryPattern.StartTime ||
                             request.LecturePattern.EndTime != request.LaboratoryPattern.EndTime))
                            throw new Exception("Lecture and laboratory meetings must use the same start and finish time.");
                        if (!request.AutoSelectDays && request.HasLecture && request.HasLaboratory &&
                            request.LecturePattern.Days.Intersect(request.LaboratoryPattern.Days,
                                StringComparer.OrdinalIgnoreCase).Any())
                            throw new Exception("Lecture and laboratory meetings must use different weekdays.");
                        if ((request.HasLecture && string.IsNullOrWhiteSpace(request.LectureRoomType)) ||
                            (request.HasLaboratory && string.IsNullOrWhiteSpace(request.LaboratoryRoomType)))
                            throw new Exception("Choose a room type for each subject component.");
                        int nextCode;
                        using (MySqlCommand codeCmd = new MySqlCommand(@"SELECT COALESCE(MAX(subject_code), 0) + 1
                            FROM subject_offer WHERE semID=@semID", conn, transaction))
                        {
                            codeCmd.Parameters.AddWithValue("@semID", semID);
                            nextCode = Convert.ToInt32(codeCmd.ExecuteScalar());
                        }

                        if (nextCode > 9999)
                        {
                            MessageBox.Show("This semester has reached the 9,999 subject-offering limit.",
                                "Offering Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            transaction.Rollback();
                            return false;
                        }

                        int offerID;
                        using (MySqlCommand cmd = new MySqlCommand(@"INSERT INTO subject_offer
                            (subjectID, semID, subject_code) VALUES (@subjectID, @semID, @subjectCode)", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@subjectID", request.SubjectID);
                            cmd.Parameters.AddWithValue("@semID", semID);
                            cmd.Parameters.AddWithValue("@subjectCode", nextCode);
                            cmd.ExecuteNonQuery();
                        }
                        using (MySqlCommand idCmd = new MySqlCommand("SELECT LAST_INSERT_ID()", conn, transaction))
                            offerID = Convert.ToInt32(idCmd.ExecuteScalar());
                        if (request.AutoSelectDays)
                        {
                            if (!InsertAutoMeetings(conn, transaction, semID, offerID, request,
                                lectureUnits, laboratoryUnits))
                                throw new Exception("No set of distinct weekdays has vacant rooms of the selected types for this time. Choose another time or use manual day selection.");
                        }
                        else
                        {
                            if (request.HasLecture && !InsertMeetings(conn, transaction, semID, offerID,
                                "Lecture", request.LectureRoomType, request.LecturePattern))
                                throw new Exception("No vacant " + request.LectureRoomType + " is available for the selected lecture day and time.");
                            if (request.HasLaboratory && !InsertMeetings(conn, transaction, semID, offerID,
                                "Laboratory", request.LaboratoryRoomType, request.LaboratoryPattern))
                                throw new Exception("No vacant " + request.LaboratoryRoomType + " is available for the selected laboratory day and time.");
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        try { transaction.Rollback(); }
                        catch { }
                    }
                    ShowDbWarning("adding subject offering", ex);
                    return false;
                }
                finally { if (transaction != null) transaction.Dispose(); }
            }
        }

        private static bool ValidPattern(MeetingPattern pattern)
        {
            return pattern != null && pattern.Days != null && pattern.Days.Count > 0 && ValidTimePattern(pattern);
        }

        private static bool ValidTimePattern(MeetingPattern pattern)
        {
            if (pattern == null ||
                pattern.StartTime < TimeSpan.FromHours(7) ||
                pattern.EndTime > TimeSpan.FromHours(21.5) || pattern.EndTime <= pattern.StartTime ||
                pattern.StartTime.Minutes % 30 != 0 || pattern.EndTime.Minutes % 30 != 0)
                return false;

            TimeSpan noon = TimeSpan.FromHours(12);
            TimeSpan afternoonStart = TimeSpan.FromHours(12.5);
            return pattern.EndTime <= noon || pattern.StartTime >= afternoonStart;
        }

        private bool InsertMeetings(MySqlConnection conn, MySqlTransaction transaction,
            int semID, int offerID, string componentType, string roomType, MeetingPattern pattern)
        {
            foreach (string day in pattern.Days.Distinct())
            {
                int roomID = FindVacantRoom(conn, transaction, semID, day,
                    pattern.StartTime, pattern.EndTime, roomType);
                if (roomID == 0) return false;
                const string insert = @"INSERT INTO offering_meeting
                    (offerID, component_type, day_of_week, start_time, end_time, roomID)
                    VALUES (@offerID, @component, @day, @start, @end, @roomID)";
                using (MySqlCommand cmd = new MySqlCommand(insert, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@offerID", offerID);
                    cmd.Parameters.AddWithValue("@component", componentType);
                    cmd.Parameters.AddWithValue("@day", day);
                    cmd.Parameters.AddWithValue("@start", pattern.StartTime);
                    cmd.Parameters.AddWithValue("@end", pattern.EndTime);
                    cmd.Parameters.AddWithValue("@roomID", roomID);
                    cmd.ExecuteNonQuery();
                }
            }
            return true;
        }

        private bool InsertAutoMeetings(MySqlConnection conn, MySqlTransaction transaction,
            int semID, int offerID, OfferingRequest request, int lectureUnits, int laboratoryUnits)
        {
            MeetingPattern sharedPattern = request.HasLecture ? request.LecturePattern : request.LaboratoryPattern;
            TimeSpan startTime = sharedPattern.StartTime;
            TimeSpan endTime = sharedPattern.EndTime;
            Random random = new Random(Guid.NewGuid().GetHashCode());
            List<string> weekdays = new List<string>
                { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" }
                .OrderBy(day => random.Next()).ToList();

            Dictionary<string, int> lectureRooms = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, int> laboratoryRooms = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (string day in weekdays)
            {
                if (request.HasLecture)
                {
                    int roomID = FindVacantRoom(conn, transaction, semID, day,
                        startTime, endTime, request.LectureRoomType);
                    if (roomID > 0) lectureRooms[day] = roomID;
                }
                if (request.HasLaboratory)
                {
                    int roomID = FindVacantRoom(conn, transaction, semID, day,
                        startTime, endTime, request.LaboratoryRoomType);
                    if (roomID > 0) laboratoryRooms[day] = roomID;
                }
            }

            List<List<string>> lectureChoices = GetDayCombinations(
                weekdays.Where(lectureRooms.ContainsKey).ToList(), lectureUnits);
            foreach (List<string> lectureDays in lectureChoices)
            {
                List<string> laboratoryDays = weekdays
                    .Where(day => laboratoryRooms.ContainsKey(day) &&
                        !lectureDays.Contains(day, StringComparer.OrdinalIgnoreCase))
                    .Take(laboratoryUnits).ToList();
                if (laboratoryDays.Count != laboratoryUnits) continue;

                foreach (string day in lectureDays)
                    InsertOfferingMeeting(conn, transaction, offerID, "Lecture", day,
                        startTime, endTime, lectureRooms[day]);
                foreach (string day in laboratoryDays)
                    InsertOfferingMeeting(conn, transaction, offerID, "Laboratory", day,
                        startTime, endTime, laboratoryRooms[day]);
                return true;
            }
            return false;
        }

        private static List<List<string>> GetDayCombinations(List<string> days, int requiredCount)
        {
            List<List<string>> combinations = new List<List<string>>();
            BuildDayCombinations(days, requiredCount, 0, new List<string>(), combinations);
            return combinations;
        }

        private static void BuildDayCombinations(List<string> days, int requiredCount, int startIndex,
            List<string> current, List<List<string>> combinations)
        {
            if (current.Count == requiredCount)
            {
                combinations.Add(new List<string>(current));
                return;
            }
            int stillNeeded = requiredCount - current.Count;
            for (int i = startIndex; i <= days.Count - stillNeeded; i++)
            {
                current.Add(days[i]);
                BuildDayCombinations(days, requiredCount, i + 1, current, combinations);
                current.RemoveAt(current.Count - 1);
            }
        }

        private static void InsertOfferingMeeting(MySqlConnection conn, MySqlTransaction transaction,
            int offerID, string componentType, string day, TimeSpan startTime, TimeSpan endTime, int roomID)
        {
            const string insert = @"INSERT INTO offering_meeting
                (offerID, component_type, day_of_week, start_time, end_time, roomID)
                VALUES (@offerID, @component, @day, @start, @end, @roomID)";
            using (MySqlCommand cmd = new MySqlCommand(insert, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@offerID", offerID);
                cmd.Parameters.AddWithValue("@component", componentType);
                cmd.Parameters.AddWithValue("@day", day);
                cmd.Parameters.AddWithValue("@start", startTime);
                cmd.Parameters.AddWithValue("@end", endTime);
                cmd.Parameters.AddWithValue("@roomID", roomID);
                cmd.ExecuteNonQuery();
            }
        }

        private int FindVacantRoom(MySqlConnection conn, MySqlTransaction transaction,
            int semID, string day, TimeSpan startTime, TimeSpan endTime, string roomType)
        {
            const string query = @"SELECT r.roomID
                FROM room r
                WHERE r.is_available=1 AND r.room_type=@roomType
                AND NOT EXISTS (
                    SELECT 1 FROM offering_meeting m
                    JOIN subject_offer so ON so.offerID=m.offerID
                    WHERE m.roomID=r.roomID AND so.semID=@semID
                    AND m.day_of_week=@day
                    AND m.start_time < @endTime AND m.end_time > @startTime
                )
                ORDER BY r.capacity, r.room_number
                LIMIT 1 FOR UPDATE";
            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@day", day);
                cmd.Parameters.AddWithValue("@startTime", startTime);
                cmd.Parameters.AddWithValue("@endTime", endTime);
                cmd.Parameters.AddWithValue("@roomType", roomType ?? "");
                cmd.Parameters.AddWithValue("@semID", semID);
                object result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
        }

        public bool RemoveOffering(int offerID)
        {
            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    DELETE FROM subject_offer
                    WHERE offerID = @offerID;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@offerID", offerID);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("removing subject offering", ex);
                    return false;
                }
            }
        }
    }
}
