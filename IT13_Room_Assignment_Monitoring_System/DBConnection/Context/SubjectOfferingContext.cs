
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class SubjectOfferingContext : BaseMySQLContext
    {
        public class AcademicTerm
        {
            public int TermID { get; set; }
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
            public int TermID { get; set; }
            public string SubjectCode { get; set; }
            public string SubjectTitle { get; set; }
            public string SchoolYear { get; set; }
            public string Semester { get; set; }
        }

        public List<AcademicTerm> GetAvailableTerms()
        {
            List<AcademicTerm> terms = new List<AcademicTerm>();

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT termID, school_year, semester
                    FROM acad_term
                    WHERE is_available = 1
                    ORDER BY school_year DESC, semester;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            terms.Add(new AcademicTerm
                            {
                                TermID = Convert.ToInt32(reader["termID"]),
                                SchoolYear = reader["school_year"].ToString(),
                                Semester = reader["semester"].ToString()
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowDbWarning("loading academic terms", ex);
                }
            }

            return terms;
        }

        public List<SubjectOffering> GetAllOfferings(int termID)
        {
            List<SubjectOffering> offerings = new List<SubjectOffering>();

            using (MySqlConnection conn = GetConnection())
            {
                string query = @"
                    SELECT
                        so.offerID,
                        so.subjectID,
                        so.termID,
                        s.subject_code,
                        s.title,
                        at.school_year,
                        at.semester
                    FROM subject_offer so
                    INNER JOIN subject s ON so.subjectID = s.subjectID
                    INNER JOIN acad_term at ON so.termID = at.termID
                    WHERE so.termID = @termID
                    ORDER BY s.subject_code;";

                try
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@termID", termID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                offerings.Add(new SubjectOffering
                                {
                                    OfferID = Convert.ToInt32(reader["offerID"]),
                                    SubjectID = Convert.ToInt32(reader["subjectID"]),
                                    TermID = Convert.ToInt32(reader["termID"]),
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

        public bool AddOffering(int subjectID, int termID)
        {
            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM subject_offer
                        WHERE subjectID = @subjectID
                        AND termID = @termID;";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@subjectID", subjectID);
                        checkCmd.Parameters.AddWithValue("@termID", termID);

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show(
                                "This subject is already offered for the selected academic term.",
                                "Duplicate Offering",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return false;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO subject_offer (subjectID, termID)
                        VALUES (@subjectID, @termID);";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@subjectID", subjectID);
                        cmd.Parameters.AddWithValue("@termID", termID);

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
