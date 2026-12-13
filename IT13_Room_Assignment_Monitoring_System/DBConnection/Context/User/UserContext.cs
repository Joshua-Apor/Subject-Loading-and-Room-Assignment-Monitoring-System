
using IT13_Room_Assignment_Monitoring_System.Models;
using IT13_Room_Assignment_Monitoring_System.Models.User;
using IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers;
using IT13_Room_Assignment_Monitoring_System.Models.Users;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class UserContext : BaseMySQLContext
    {

        // Login 
        public User Authenticate(string email, string password)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string qry = @"SELECT userID, email, password, first_name, middle_name,
                                          last_name, role, is_active
                                   FROM `user`
                                   WHERE email = @email
                                   AND is_active = 1
                                   LIMIT 1";

                    User authenticatedUser = null;
                    string storedPassword = null;

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                storedPassword = reader["password"].ToString();
                                authenticatedUser = new User
                                {
                                    userID = Convert.ToInt32(reader["userID"]),
                                    Email = reader["email"].ToString(),
                                    Fname = reader["first_name"].ToString(),
                                    Mname = reader["middle_name"] == DBNull.Value
                                        ? "" : reader["middle_name"].ToString(),
                                    Lname = reader["last_name"].ToString(),
                                    Role = reader["role"].ToString(),
                                    is_active = Convert.ToBoolean(reader["is_active"])
                                };
                            }
                        }
                    }

                    if (authenticatedUser == null ||
                        !PasswordHasher.VerifyPassword(password, storedPassword))
                        return null;

                    if (PasswordHasher.NeedsRehash(storedPassword))
                        TryUpgradePasswordHash(conn, authenticatedUser.userID, password, storedPassword);

                    return authenticatedUser;
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("authenticating user", ex);
            }

            return null;
        }

        private void TryUpgradePasswordHash(
            MySqlConnection conn, int userID, string password, string oldStoredValue)
        {
            try
            {
                const string query = @"UPDATE `user`
                                      SET password = @newPassword
                                      WHERE userID = @userID
                                      AND password = @oldPassword";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@newPassword", PasswordHasher.HashPassword(password));
                    cmd.Parameters.AddWithValue("@userID", userID);
                    cmd.Parameters.AddWithValue("@oldPassword", oldStoredValue);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("upgrading a stored password hash", ex);
            }
        }

        public List<User> GetAllUsers()
        {
            List<User> list = new List<User>();

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string qry = @"SELECT * FROM `user`
                                   ORDER BY last_name, first_name";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new User
                            {
                                userID = Convert.ToInt32(reader["userID"]),
                                Email = reader["email"].ToString(),
                                Fname = reader["first_name"].ToString(),
                                Mname = reader["middle_name"] == DBNull.Value
                                    ? "" : reader["middle_name"].ToString(),
                                Lname = reader["last_name"].ToString(),
                                Role = reader["role"].ToString(),
                                is_active = Convert.ToBoolean(reader["is_active"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading users", ex);
            }

            return list;
        }

        public int AddUser(User u)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string qry = @"INSERT INTO `user`
                        (email, password, first_name, middle_name,
                         last_name, role, is_active)
                        VALUES
                        (@email, @pass, @fname, @mname,
                         @lname, @role, @active);

                        SELECT LAST_INSERT_ID();";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", u.Email);
                        cmd.Parameters.AddWithValue("@pass", PasswordHasher.HashPassword(u.Password));
                        cmd.Parameters.AddWithValue("@fname", u.Fname);
                        cmd.Parameters.AddWithValue("@mname",
                            string.IsNullOrWhiteSpace(u.Mname)
                                ? (object)DBNull.Value : u.Mname);
                        cmd.Parameters.AddWithValue("@lname", u.Lname);
                        cmd.Parameters.AddWithValue("@role", u.Role);
                        cmd.Parameters.AddWithValue("@active", u.is_active ? 1 : 0);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("adding user", ex);
                return 0;
            }
        }
        public int AddUserWithProfile(User u, UserProfile profile)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        string userQry = @"INSERT INTO `user`
                            (email, password, first_name, middle_name, last_name, role, is_active)
                            VALUES
                            (@email, @pass, @fname, @mname, @lname, @role, @active);
                            SELECT LAST_INSERT_ID();";

                        int newUserId;
                        using (MySqlCommand cmd = new MySqlCommand(userQry, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@email", u.Email);
                            cmd.Parameters.AddWithValue("@pass", PasswordHasher.HashPassword(u.Password));
                            cmd.Parameters.AddWithValue("@fname", u.Fname);
                            cmd.Parameters.AddWithValue("@mname",
                                string.IsNullOrWhiteSpace(u.Mname) ? (object)DBNull.Value : u.Mname);
                            cmd.Parameters.AddWithValue("@lname", u.Lname);
                            cmd.Parameters.AddWithValue("@role", u.Role);
                            cmd.Parameters.AddWithValue("@active", u.is_active ? 1 : 0);

                            newUserId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        if (newUserId <= 0)
                        {
                            tx.Rollback();
                            return 0;
                        }

                        if (profile != null)
                        {
                            string profileQry = @"INSERT INTO user_profile
                                (userID, departmentID, employment_type, max_unit)
                                VALUES
                                (@uid, @did, @empType, @maxUnit);";

                            using (MySqlCommand pCmd = new MySqlCommand(profileQry, conn, tx))
                            {
                                pCmd.Parameters.AddWithValue("@uid", newUserId);
                                pCmd.Parameters.AddWithValue("@did", profile.departmentID);
                                pCmd.Parameters.AddWithValue("@empType", profile.employee_type);
                                pCmd.Parameters.AddWithValue("@maxUnit", profile.max_unit);
                                pCmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return newUserId;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("adding user account", ex);
                return 0;
            }
        }
        public bool UpdateUser(User u, bool updatePassword)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string checkQuery = @"SELECT COUNT(*) FROM `user`
                                          WHERE email = @email
                                          AND userID <> @userID";

                    using (MySqlCommand checkCmd =
                        new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@email", u.Email);
                        checkCmd.Parameters.AddWithValue("@userID", u.userID);

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show(
                                "This email is already used by another account.",
                                "Duplicate Email",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return false;
                        }
                    }

                    string qry = @"UPDATE `user` SET
                        email = @email,
                        first_name = @fname,
                        middle_name = @mname,
                        last_name = @lname,
                        role = @role";

                    if (updatePassword)
                        qry += ", password = @password";

                    qry += " WHERE userID = @userID";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", u.Email);
                        cmd.Parameters.AddWithValue("@fname", u.Fname);
                        cmd.Parameters.AddWithValue("@mname",
                            string.IsNullOrWhiteSpace(u.Mname)
                                ? (object)DBNull.Value : u.Mname);
                        cmd.Parameters.AddWithValue("@lname", u.Lname);
                        cmd.Parameters.AddWithValue("@role", u.Role);
                        cmd.Parameters.AddWithValue("@userID", u.userID);

                        if (updatePassword)
                            cmd.Parameters.AddWithValue("@password", PasswordHasher.HashPassword(u.Password));

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("updating user", ex);
                return false;
            }
        }

        public bool DeleteUser(int userID)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string checkQuery = @"SELECT COUNT(*)
                                          FROM user_profile
                                          WHERE userID = @userID";

                    using (MySqlCommand checkCmd =
                        new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@userID", userID);

                        int profileCount =
                            Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (profileCount > 0)
                        {
                            MessageBox.Show(
                                "This user has an associated profile. " +
                                "Deactivate the account instead to preserve academic records.",
                                "Cannot Delete User",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return false;
                        }
                    }

                    string deleteQuery =
                        "DELETE FROM `user` WHERE userID = @userID";

                    using (MySqlCommand cmd =
                        new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@userID", userID);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("deleting user", ex);
                return false;
            }
        }

        public bool SetUserStatus(int userID, bool isActive)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string qry = @"UPDATE `user`
                                   SET is_active = @status
                                   WHERE userID = @userID";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", isActive ? 1 : 0);
                        cmd.Parameters.AddWithValue("@userID", userID);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("changing user account status", ex);
                return false;
            }
        }

        public bool SaveUserProfile(UserProfile profile)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string qry = @"INSERT INTO user_profile
                        (userID, departmentID, employment_type, max_unit)
                        VALUES
                        (@uid, @did, @empType, @maxUnit)";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", profile.userID);
                        cmd.Parameters.AddWithValue("@did", profile.departmentID);
                        cmd.Parameters.AddWithValue("@empType", profile.employee_type);
                        cmd.Parameters.AddWithValue("@maxUnit", profile.max_unit);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("saving user profile", ex);
                return false;
            }
        }

        public UserProfile GetUserProfile(int userID)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    const string qry = @"SELECT userProfileID, userID, departmentID, employment_type, max_unit
                                         FROM user_profile
                                         WHERE userID = @uid
                                         LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", userID);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new UserProfile
                                {
                                    userProfileID = Convert.ToInt32(reader["userProfileID"]),
                                    userID = Convert.ToInt32(reader["userID"]),
                                    departmentID = Convert.ToInt32(reader["departmentID"]),
                                    employee_type = reader["employment_type"].ToString(),
                                    max_unit = Convert.ToInt32(reader["max_unit"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading user profile", ex);
            }

            return null;
        }

        public bool SaveOrUpdateUserProfile(UserProfile profile)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    const string checkQry = "SELECT COUNT(*) FROM user_profile WHERE userID = @uid";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQry, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@uid", profile.userID);
                        bool exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;

                        string qry = exists
                            ? @"UPDATE user_profile
                                SET departmentID = @did,
                                    employment_type = @empType,
                                    max_unit = @maxUnit
                                WHERE userID = @uid"
                            : @"INSERT INTO user_profile
                                (userID, departmentID, employment_type, max_unit)
                                VALUES
                                (@uid, @did, @empType, @maxUnit)";

                        using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", profile.userID);
                            cmd.Parameters.AddWithValue("@did", profile.departmentID);
                            cmd.Parameters.AddWithValue("@empType", profile.employee_type);
                            cmd.Parameters.AddWithValue("@maxUnit", profile.max_unit);

                            return cmd.ExecuteNonQuery() > 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("saving user profile", ex);
                return false;
            }
        }

        public int GetCurrentAssignedUnits(int userProfileID)
        {
            if (userProfileID <= 0) return 0;

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        SELECT COALESCE(SUM(fl.assigned_unit), 0)
                        FROM faculty_load fl
                        INNER JOIN subject_offer so ON so.offerID = fl.offerID
                        INNER JOIN acad_sem s ON s.semID = so.semID
                        WHERE fl.userProfileID = @pid
                          AND s.is_available = 1
                          AND fl.approval_status = 'Approved';";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", userProfileID);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("loading assigned teaching units", ex);
                return 0;
            }
        }
    }
}
