using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Academics;
using MySql.Data.MySqlClient;
using IT13_Room_Assignment_Monitoring_System.Models;
using System;
using System.Collections.Generic;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class AcademicContext : BaseMySQLContext
    {
        public class SemesterHistoryItem
        {
            public int SemID { get; set; }
            public string SchoolYear { get; set; }
            public string Semester { get; set; }
            public bool IsAvailable { get; set; }
            public int OfferingCount { get; set; }
            public int ScheduleCount { get; set; }
        }

        public List<Department> GetDepartments()
        {
            List<Department> list = new List<Department>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT * FROM department WHERE department_code <> 'MIX' ORDER BY department_code", conn))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Department
                            {
                                departmentID = Convert.ToInt32(r["departmentID"]),
                                department_name = r["department_name"].ToString(),
                                department_code = r["department_code"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading departments", ex); }
            return list;
        }
        public List<SemesterHistoryItem> GetSemesterHistory()
        {
            var list = new List<SemesterHistoryItem>();
            const string sql = @"
                SELECT s.semID, s.school_year, s.semester, s.is_available,
                       (SELECT COUNT(*) FROM subject_offer so WHERE so.semID = s.semID) AS offering_count,
                       (SELECT COUNT(*) FROM schedule sch
                        INNER JOIN faculty_load fl ON fl.loadID = sch.loadID
                        INNER JOIN subject_offer so2 ON so2.offerID = fl.offerID
                        WHERE so2.semID = s.semID AND fl.approval_status = 'Approved') AS schedule_count
                FROM acad_sem s;";

            try
            {
                using (MySqlConnection conn = GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    conn.Open();
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new SemesterHistoryItem
                            {
                                SemID = Convert.ToInt32(r["semID"]),
                                SchoolYear = r["school_year"].ToString(),
                                Semester = r["semester"].ToString(),
                                IsAvailable = Convert.ToInt32(r["is_available"]) == 1,
                                OfferingCount = Convert.ToInt32(r["offering_count"]),
                                ScheduleCount = Convert.ToInt32(r["schedule_count"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading academic semester history", ex);
            }

            return list;
        }

        public bool SetCurrentSemester(int semID)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        using (var clear = new MySqlCommand("UPDATE acad_sem SET is_available = 0;", conn, tx))
                            clear.ExecuteNonQuery();

                        using (var set = new MySqlCommand("UPDATE acad_sem SET is_available = 1 WHERE semID = @semID;", conn, tx))
                        {
                            set.Parameters.AddWithValue("@semID", semID);
                            if (set.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("Could not activate semester.");
                        }

                        tx.Commit();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("setting the current academic semester", ex);
                return false;
            }
        }

        public int AddAcademicSemester(string schoolYear, string semester, bool makeActive, out string validationError)
        {
            validationError = null;
            schoolYear = (schoolYear ?? string.Empty).Trim();
            semester = (semester ?? string.Empty).Trim();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        const string checkSql = @"SELECT COUNT(*) FROM acad_sem
                            WHERE LOWER(TRIM(school_year)) = LOWER(@sy)
                              AND LOWER(TRIM(semester)) = LOWER(@sem);";

                        using (var check = new MySqlCommand(checkSql, conn, tx))
                        {
                            check.Parameters.AddWithValue("@sy", schoolYear);
                            check.Parameters.AddWithValue("@sem", semester);
                            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                            {
                                tx.Rollback();
                                validationError = "That semester already exists for this academic year.";
                                return 0;
                            }
                        }

                        if (makeActive)
                        {
                            using (var clear = new MySqlCommand("UPDATE acad_sem SET is_available = 0;", conn, tx))
                                clear.ExecuteNonQuery();
                        }

                        const string insertSql = @"INSERT INTO acad_sem (school_year, semester, is_available)
                            VALUES (@sy, @sem, @avail); SELECT LAST_INSERT_ID();";

                        int newSemId;
                        using (var cmd = new MySqlCommand(insertSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@sy", schoolYear);
                            cmd.Parameters.AddWithValue("@sem", semester);
                            cmd.Parameters.AddWithValue("@avail", makeActive ? 1 : 0);
                            newSemId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        tx.Commit();
                        return newSemId;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("saving academic semester", ex);
                return 0;
            }
        }

    }
}
