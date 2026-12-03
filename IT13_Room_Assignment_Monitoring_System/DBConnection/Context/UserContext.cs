using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models;
using IT13_Room_Assignment_Monitoring_System.Models.User;
using IT13_Room_Assignment_Monitoring_System.Models.Users;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class UserContext : BaseMySQLContext
    {
        // Login verification
        public User Authenticate(string username, string password)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string qry = "SELECT * FROM `user` WHERE username = @user AND password = @pass AND is_active = 1 LIMIT 1";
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
                                    Mname = reader["middle_name"] == DBNull.Value ? "" : reader["middle_name"].ToString(),
                                    Lname = reader["last_name"].ToString(),
                                    Role = reader["role"].ToString(),
                                    is_active = Convert.ToBoolean(reader["is_active"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("authenticating user", ex); }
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
                    string qry = "SELECT * FROM `user` ORDER BY last_name, first_name";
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
                                Mname = reader["middle_name"] == DBNull.Value ? "" : reader["middle_name"].ToString(),
                                Lname = reader["last_name"].ToString(),
                                Role = reader["role"].ToString(),
                                is_active = Convert.ToBoolean(reader["is_active"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading users", ex); }
            return list;
        }

        public int AddUser(User u)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string qry = @"INSERT INTO `user` (username, password, first_name, middle_name, last_name, role, is_active)
                                   VALUES (@user, @pass, @fname, @mname, @lname, @role, @active);
                                   SELECT LAST_INSERT_ID();";

                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", u.Username);
                        cmd.Parameters.AddWithValue("@pass", u.Password);
                        cmd.Parameters.AddWithValue("@fname", u.Fname);
                        cmd.Parameters.AddWithValue("@mname", string.IsNullOrWhiteSpace(u.Mname) ? (object)DBNull.Value : u.Mname);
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

        public bool SaveUserProfile(UserProfile profile)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string qry = @"INSERT INTO user_profile (userID, departmentID, employment_type, max_unit)
                                   VALUES (@uid, @did, @empType, @maxUnit)";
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
            catch (Exception ex) { ShowDbWarning("saving user profile", ex); return false; }
        }
    }
}