
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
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
                        at.school_year,
                        at.semester
                    FROM subject_offer so
                    INNER JOIN subject s ON so.subjectID = s.subjectID
                    INNER JOIN acad_sem at ON so.semID = at.semID
                    WHERE so.semID = @semID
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
                                    SchoolYear = reader["school_year"].ToString(),
                                    Semester = reader["semester"].ToString()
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

        public bool AddOffering(int subjectID, int semID)
        {
            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    string subjectCode;
                    const string existingCodeQuery = @"
                        SELECT subject_code
                        FROM subject_offer
                        WHERE subjectID = @subjectID
                        LIMIT 1;";

                    using (MySqlCommand codeCmd = new MySqlCommand(existingCodeQuery, conn))
                    {
                        codeCmd.Parameters.AddWithValue("@subjectID", subjectID);
                        object existingCode = codeCmd.ExecuteScalar();
                        subjectCode = existingCode == null || existingCode == DBNull.Value
                            ? "SUB-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant()
                            : existingCode.ToString();
                    }

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM subject_offer
                        WHERE subjectID = @subjectID
                        AND semID = @semID;";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@subjectID", subjectID);
                        checkCmd.Parameters.AddWithValue("@semID", semID);

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show(
                                "This subject is already offered for the selected academic semester.",
                                "Duplicate Offering",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return false;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO subject_offer (subjectID, semID, subject_code)
                        VALUES (@subjectID, @semID, @subjectCode);";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@subjectID", subjectID);
                        cmd.Parameters.AddWithValue("@semID", semID);
                        cmd.Parameters.AddWithValue("@subjectCode", subjectCode);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("adding subject offering", ex);
                    return false;
                }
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
