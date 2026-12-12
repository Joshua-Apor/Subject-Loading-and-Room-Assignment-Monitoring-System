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

        public List<AcadSem> GetTerms()
        {
            List<AcadSem> list = new List<AcadSem>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM acad_sem ORDER BY semID DESC", conn))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new AcadSem
                            {
                                semID = Convert.ToInt32(r["semID"]),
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

    }
}
