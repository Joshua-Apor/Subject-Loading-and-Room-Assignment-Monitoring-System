
using IT13_Room_Assignment_Monitoring_System.Models;
using IT13_Room_Assignment_Monitoring_System.Models.User;
using IT13_Room_Assignment_Monitoring_System.Models.Users;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class UserContext : BaseMySQLContext
    {
        public User Authenticate(string username, string password)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string qry = @"SELECT * FROM `user`
                                   WHERE username = @user
                                   AND password = @pass
                                   AND is_active = 1
                                   LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    userID = Convert.ToInt32(reader["userID"]),
                                    Username = reader["username"].ToString(),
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
                }
            }
            catch (Exception ex)
            {
                ShowDbWarning("authenticating user", ex);
            }

            return null;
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
                                Username = reader["username"].ToString(),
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
                        (username, password, first_name, middle_name,
                         last_name, role, is_active)
                        VALUES
                        (@user, @pass, @fname, @mname,
                         @lname, @role, @active);

                        SELECT LAST_INSERT_ID();";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", u.Username);
                        cmd.Parameters.AddWithValue("@pass", u.Password);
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

        public bool UpdateUser(User u, bool updatePassword)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string checkQuery = @"SELECT COUNT(*) FROM `user`
                                          WHERE username = @username
                                          AND userID <> @userID";

                    using (MySqlCommand checkCmd =
                        new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", u.Username);
                        checkCmd.Parameters.AddWithValue("@userID", u.userID);

                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show(
                                "This username is already used by another account.",
                                "Duplicate Username",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return false;
                        }
                    }

                    string qry = updatePassword
                        ? @"UPDATE `user` SET
                            username = @username,
                            password = @password,
                            first_name = @fname,
                            middle_name = @mname,
                            last_name = @lname,
                            role = @role
                            WHERE userID = @userID"
                        : @"UPDATE `user` SET
                            username = @username,
                            first_name = @fname,
                            middle_name = @mname,
                            last_name = @lname,
                            role = @role
                            WHERE userID = @userID";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", u.Username);
                        cmd.Parameters.AddWithValue("@fname", u.Fname);
                        cmd.Parameters.AddWithValue("@mname",
                            string.IsNullOrWhiteSpace(u.Mname)
                                ? (object)DBNull.Value : u.Mname);
                        cmd.Parameters.AddWithValue("@lname", u.Lname);
                        cmd.Parameters.AddWithValue("@role", u.Role);
                        cmd.Parameters.AddWithValue("@userID", u.userID);

                        if (updatePassword)
                            cmd.Parameters.AddWithValue("@password", u.Password);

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
                                "This user has an associated profile. Deactivate the account instead to preserve academic records.",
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
    }
}
