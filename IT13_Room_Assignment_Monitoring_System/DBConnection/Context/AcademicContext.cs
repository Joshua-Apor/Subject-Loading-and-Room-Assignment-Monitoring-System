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
        public List<Department> GetDepartments()
        {
            List<Department> list = new List<Department>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM department ORDER BY department_code", conn))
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

        public List<AcadTerm> GetTerms()
        {
            List<AcadTerm> list = new List<AcadTerm>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM acad_term ORDER BY termID DESC", conn))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new AcadTerm
                            {
                                termID = Convert.ToInt32(r["termID"]),
                                school_year = r["school_year"].ToString(),
                                semester = r["semester"].ToString(),
                                is_available = Convert.ToBoolean(r["is_available"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading academic terms", ex); }
            return list;
        }

        public List<Subject> GetSubjects()
        {
            List<Subject> list = new List<Subject>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM subject ORDER BY subject_code", conn))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Subject
                            {
                                subjectID = Convert.ToInt32(r["subjectID"]),
                                departmentID = Convert.ToInt32(r["departmentID"]),
                                title = r["title"].ToString(),
                                subject_code = r["subject_code"].ToString(),
                                lecture_unit = Convert.ToInt32(r["lecture_unit"]),
                                lab_unit = Convert.ToInt32(r["lab_unit"]),
                                program = r["program"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading subjects", ex); }
            return list;
        }

        public bool OfferSubject(int subjectId, int termId)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string qry = "INSERT INTO subject_offer (subjectID, termID) VALUES (@sid, @tid)";
                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", subjectId);
                        cmd.Parameters.AddWithValue("@tid", termId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("offering subject", ex); return false; }
        }

        public List<Section> GetSections()
        {
            List<Section> list = new List<Section>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM section ORDER BY program, year_level, section_name", conn))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Section
                            {
                                sectionID = Convert.ToInt32(r["sectionID"]),
                                program = r["program"].ToString(),
                                year_level = Convert.ToInt32(r["year_level"]),
                                section_name = r["section_name"].ToString(),
                                student_count = Convert.ToInt32(r["student_count"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading sections", ex); }
            return list;
        }
    }
}