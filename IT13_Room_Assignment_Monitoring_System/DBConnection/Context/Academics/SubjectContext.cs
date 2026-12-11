
using IT13_Room_Assignment_Monitoring_System.Models.Subject;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class SubjectContext : BaseMySQLContext
    {
        public List<Subject> GetAllSubjects()
        {
            List<Subject> subjects = new List<Subject>();

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT
                        s.subjectID,
                        s.departmentID,
                        s.subject_code,
                        s.title,
                        s.lecture_unit,
                        s.lab_unit,
                        s.program,
                        d.department_name
                    FROM subject s
                    INNER JOIN department d
                        ON s.departmentID = d.departmentID
                    ORDER BY s.subject_code;";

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
                                SubjectCode = reader["subject_code"].ToString(),
                                Title = reader["title"].ToString(),
                                LectureUnit = Convert.ToInt32(reader["lecture_unit"]),
                                LabUnit = Convert.ToInt32(reader["lab_unit"]),
                                Program = reader["program"].ToString(),
                                DepartmentName = reader["department_name"].ToString()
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

        public bool SubjectCodeExists(string subjectCode, int excludeSubjectID = 0)
        {
            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM subject
                    WHERE subject_code = @subjectCode
                    AND subjectID != @subjectID;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@subjectCode", subjectCode.Trim());
                        cmd.Parameters.AddWithValue("@subjectID", excludeSubjectID);

                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("checking subject code", ex);
                    return true;
                }
            }
        }

        public bool AddSubject(Subject subject)
        {
            if (SubjectCodeExists(subject.SubjectCode))
                return false;

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    INSERT INTO subject
                    (departmentID, title, subject_code, lecture_unit, lab_unit, program)
                    VALUES
                    (@departmentID, @title, @subjectCode, @lectureUnit, @labUnit, @program);";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@departmentID", subject.DepartmentID);
                        cmd.Parameters.AddWithValue("@title", subject.Title.Trim());
                        cmd.Parameters.AddWithValue("@subjectCode", subject.SubjectCode.Trim());
                        cmd.Parameters.AddWithValue("@lectureUnit", subject.LectureUnit);
                        cmd.Parameters.AddWithValue("@labUnit", subject.LabUnit);
                        cmd.Parameters.AddWithValue("@program", subject.Program.Trim());

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("adding subject", ex);
                    return false;
                }
            }
        }

        public bool UpdateSubject(Subject subject)
        {
            if (SubjectCodeExists(subject.SubjectCode, subject.SubjectID))
                return false;

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    UPDATE subject
                    SET
                        departmentID = @departmentID,
                        title = @title,
                        subject_code = @subjectCode,
                        lecture_unit = @lectureUnit,
                        lab_unit = @labUnit,
                        program = @program
                    WHERE subjectID = @subjectID;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@departmentID", subject.DepartmentID);
                        cmd.Parameters.AddWithValue("@title", subject.Title.Trim());
                        cmd.Parameters.AddWithValue("@subjectCode", subject.SubjectCode.Trim());
                        cmd.Parameters.AddWithValue("@lectureUnit", subject.LectureUnit);
                        cmd.Parameters.AddWithValue("@labUnit", subject.LabUnit);
                        cmd.Parameters.AddWithValue("@program", subject.Program.Trim());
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
    }
}
