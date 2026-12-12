
using IT13_Room_Assignment_Monitoring_System.Models.Subject;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class SubjectContext : BaseMySQLContext
    {
        public class ProgramChoice
        {
            public int ProgramID { get; set; }
            public int DepartmentID { get; set; }
            public string ProgramTitle { get; set; }
            public string ProgramName { get; set; }
            public string DepartmentName { get; set; }

            public string DisplayName
            {
                get
                {
                    return ProgramTitle + " - " + ProgramName + " (" + DepartmentName + ")";
                }
            }

            public override string ToString()
            {
                return DisplayName;
            }
        }

        public List<Subject> GetAllSubjects()
        {
            List<Subject> subjects = new List<Subject>();

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT
                        s.subjectID,
                        s.departmentID,
                        s.title,
                        s.description,
                        s.lecture_unit,
                        s.lab_unit,
                        s.subject_category,
                        COALESCE((
                            SELECT CASE
                                WHEN COUNT(*) > 5 THEN CONCAT(COUNT(*), ' programs selected')
                                ELSE GROUP_CONCAT(DISTINCT p.program_title ORDER BY p.program_title SEPARATOR ', ')
                            END
                            FROM subject_program sp
                            INNER JOIN program p ON p.programID = sp.programID
                            WHERE sp.subjectID = s.subjectID
                        ), s.program) AS program,
                        d.department_name,
                        s.is_mix
                    FROM subject s
                    INNER JOIN department d
                        ON s.departmentID = d.departmentID
                    ORDER BY s.title;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            subjects.Add(new Subject
                            {
                                SubjectID = Convert.ToInt32(reader["subjectID"]),
                                DepartmentID = Convert.ToInt32(reader["departmentID"]),
                                Title = reader["title"].ToString(),
                                Description = reader["description"] == DBNull.Value ? string.Empty : reader["description"].ToString(),
                                LectureUnit = Convert.ToInt32(reader["lecture_unit"]),
                                LabUnit = Convert.ToInt32(reader["lab_unit"]),
                                Category = reader["subject_category"].ToString(),
                                Program = reader["program"].ToString(),
                                DepartmentName = reader["department_name"].ToString(),
                                IsMix = Convert.ToBoolean(reader["is_mix"])
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("loading subjects", ex);
                }
            }

            return subjects;
        }

        private static bool HasValidUnitTotal(Subject subject)
        {
            return subject != null && subject.LectureUnit >= 0 && subject.LabUnit >= 0 &&
                subject.LectureUnit + subject.LabUnit >= 1 && subject.LectureUnit + subject.LabUnit <= 5;
        }

        private static bool ProgramsBelongToDepartment(
            MySqlConnection conn,
            MySqlTransaction transaction,
            int departmentID,
            IEnumerable<int> programIDs)
        {
            List<int> distinctProgramIDs = programIDs.Distinct().ToList();
            if (distinctProgramIDs.Count == 0)
                return false;

            string parameterNames = string.Join(", ", distinctProgramIDs
                .Select((programID, index) => "@programID" + index));
            string query = @"
                SELECT COUNT(DISTINCT programID)
                FROM program
                WHERE departmentID = @departmentID
                  AND programID IN (" + parameterNames + ");";

            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@departmentID", departmentID);
                for (int index = 0; index < distinctProgramIDs.Count; index++)
                    cmd.Parameters.AddWithValue("@programID" + index, distinctProgramIDs[index]);

                return Convert.ToInt32(cmd.ExecuteScalar()) == distinctProgramIDs.Count;
            }
        }

        private static bool IsMixDepartment(
            MySqlConnection conn,
            MySqlTransaction transaction,
            int departmentID)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM department
                WHERE departmentID = @departmentID
                  AND department_code IN ('MIX', 'PATHFIT', 'NSTP');";

            using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@departmentID", departmentID);
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        public bool AddSubject(Subject subject, List<int> programIDs)
        {
            if (!HasValidUnitTotal(subject) || programIDs == null || programIDs.Count == 0 ||
                string.IsNullOrWhiteSpace(subject.Category))
                return false;

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO subject
                    (departmentID, title, description, lecture_unit, lab_unit, program, is_mix, subject_category)
                    VALUES
                    (@departmentID, @title, @description, @lectureUnit, @labUnit, @program, @isMix, @category);";

                try
                {
                    conn.Open();
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        if (!subject.IsMix && !ProgramsBelongToDepartment(
                            conn, transaction, subject.DepartmentID, programIDs))
                        {
                            return false;
                        }

                        if (subject.IsMix && !IsMixDepartment(
                            conn, transaction, subject.DepartmentID))
                        {
                            return false;
                        }

                        int subjectID;
                        using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@departmentID", subject.DepartmentID);
                            cmd.Parameters.AddWithValue("@title", subject.Title.Trim());
                            cmd.Parameters.AddWithValue("@description", subject.Description ?? string.Empty);
                            cmd.Parameters.AddWithValue("@lectureUnit", subject.LectureUnit);
                            cmd.Parameters.AddWithValue("@labUnit", subject.LabUnit);
                            cmd.Parameters.AddWithValue("@program", subject.Program.Trim());
                            cmd.Parameters.AddWithValue("@isMix", subject.IsMix);
                            cmd.Parameters.AddWithValue("@category", subject.Category.Trim());

                            if (cmd.ExecuteNonQuery() <= 0)
                                return false;

                            subjectID = Convert.ToInt32(cmd.LastInsertedId);
                        }

                        InsertSubjectPrograms(conn, transaction, subjectID, programIDs);
                        transaction.Commit();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("adding subject", ex);
                    return false;
                }
            }
        }

        private static void InsertSubjectPrograms(
            MySqlConnection conn,
            MySqlTransaction transaction,
            int subjectID,
            IEnumerable<int> programIDs)
        {
            const string query = @"
                INSERT INTO subject_program (subjectID, programID)
                VALUES (@subjectID, @programID);";

            foreach (int programID in programIDs.Distinct())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@subjectID", subjectID);
                    cmd.Parameters.AddWithValue("@programID", programID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool UpdateSubject(Subject subject)
        {
            if (!HasValidUnitTotal(subject) || string.IsNullOrWhiteSpace(subject.Category))
                return false;

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    UPDATE subject
                    SET
                        departmentID = @departmentID,
                        title = @title,
                        description = @description,
                        lecture_unit = @lectureUnit,
                        lab_unit = @labUnit,
                        program = @program,
                        is_mix = @isMix,
                        subject_category = @category
                    WHERE subjectID = @subjectID;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@departmentID", subject.DepartmentID);
                        cmd.Parameters.AddWithValue("@title", subject.Title.Trim());
                        cmd.Parameters.AddWithValue("@description", subject.Description ?? string.Empty);
                        cmd.Parameters.AddWithValue("@lectureUnit", subject.LectureUnit);
                        cmd.Parameters.AddWithValue("@labUnit", subject.LabUnit);
                        cmd.Parameters.AddWithValue("@program", subject.Program.Trim());
                        cmd.Parameters.AddWithValue("@isMix", subject.IsMix);
                        cmd.Parameters.AddWithValue("@category", subject.Category.Trim());
                        cmd.Parameters.AddWithValue("@subjectID", subject.SubjectID);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("updating subject", ex);
                    return false;
                }
            }
        }

        public bool DeleteSubject(int subjectID)
        {
            using (MySqlConnection conn = GetConnection())
            {
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM subject_offer
                    WHERE subjectID = @subjectID;";

                string deleteQuery = @"
                    DELETE FROM subject
                    WHERE subjectID = @subjectID;";

                try
                {
                    conn.Open();

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@subjectID", subjectID);

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                            return false;
                    }

                    using (MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@subjectID", subjectID);
                        return deleteCmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("deleting subject", ex);
                    return false;
                }
            }
        }

        public Dictionary<int, string> GetDepartments()
        {
            Dictionary<int, string> departments = new Dictionary<int, string>();

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT departmentID, department_name
                    FROM department
                    WHERE department_code <> 'MIX'
                    ORDER BY department_name;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            departments.Add(
                                Convert.ToInt32(reader["departmentID"]),
                                reader["department_name"].ToString()
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("loading departments", ex);
                }
            }

            return departments;
        }

        public int GetMixDepartmentID()
        {
            using (MySqlConnection conn = GetConnection())
            {
                const string query = @"
                    SELECT departmentID
                    FROM department
                    WHERE department_code = 'MIX'
                    LIMIT 1;";

                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("loading the Common Courses department", ex);
                    return 0;
                }
            }
        }

        public Dictionary<int, List<ProgramChoice>> GetProgramsByDepartment()
        {
            Dictionary<int, List<ProgramChoice>> programs = new Dictionary<int, List<ProgramChoice>>();

            using (MySqlConnection conn = GetConnection())
            {
                const string query = @"
                    SELECT p.programID, p.departmentID, p.program_title, p.program_name,
                        d.department_name
                    FROM program p
                    INNER JOIN department d ON d.departmentID = p.departmentID
                    ORDER BY p.program_title;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int departmentID = Convert.ToInt32(reader["departmentID"]);
                            if (!programs.ContainsKey(departmentID))
                                programs[departmentID] = new List<ProgramChoice>();

                            programs[departmentID].Add(new ProgramChoice
                            {
                                ProgramID = Convert.ToInt32(reader["programID"]),
                                DepartmentID = departmentID,
                                ProgramTitle = reader["program_title"].ToString(),
                                ProgramName = reader["program_name"].ToString(),
                                DepartmentName = reader["department_name"].ToString()
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("loading programs", ex);
                }
            }

            return programs;
        }
    }
}
