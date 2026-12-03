using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Scheduling;
using MySql.Data.MySqlClient;
using IT13_Room_Assignment_Monitoring_System.Models;
using System;
using System.Collections.Generic;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class SchedulingContext : BaseMySQLContext
    {
        public bool AssignFacultyLoad(Faculty_load load)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string qry = @"INSERT INTO faculty_load (userProfileID, offerID, assigned_unit, is_overload, approval_status)
                                   VALUES (@pid, @oid, @units, @overload, @status)";
                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", load.userProfileID);
                        cmd.Parameters.AddWithValue("@oid", load.offerID);
                        cmd.Parameters.AddWithValue("@units", load.assigned_unit);
                        cmd.Parameters.AddWithValue("@overload", load.is_overload ? 1 : 0);
                        cmd.Parameters.AddWithValue("@status", load.approval_status);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("assigning faculty load", ex); return false; }
        }

        public bool HasScheduleConflict(int roomId, int sectionId, int slotId)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string qry = @"SELECT COUNT(*) FROM schedule
                                   WHERE slotID = @slot AND (roomID = @room OR sectionID = @sec)";
                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@slot", slotId);
                        cmd.Parameters.AddWithValue("@room", roomId);
                        cmd.Parameters.AddWithValue("@sec", sectionId);
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("checking schedule conflict", ex); return true; }
        }

        public bool AddSchedule(Schedule sched)
        {
            if (HasScheduleConflict(sched.roomID, sched.sectionID, sched.slotID))
            {
                System.Windows.Forms.MessageBox.Show(
                    "Schedule conflict detected: the room or section is already booked for this time slot.",
                    "Conflict Warning",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string qry = @"INSERT INTO schedule (roomID, loadID, sectionID, slotID, component_type)
                                   VALUES (@room, @load, @sec, @slot, @comp)";
                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@room", sched.roomID);
                        cmd.Parameters.AddWithValue("@load", sched.loadID);
                        cmd.Parameters.AddWithValue("@sec", sched.sectionID);
                        cmd.Parameters.AddWithValue("@slot", sched.slotID);
                        cmd.Parameters.AddWithValue("@comp", sched.component_type);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("saving schedule", ex); return false; }
        }

        public List<Schedule> GetSchedules()
        {
            List<Schedule> list = new List<Schedule>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM schedule ORDER BY scheduleID DESC", conn))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Schedule
                            {
                                scheduleID = Convert.ToInt32(r["scheduleID"]),
                                roomID = Convert.ToInt32(r["roomID"]),
                                loadID = Convert.ToInt32(r["loadID"]),
                                sectionID = Convert.ToInt32(r["sectionID"]),
                                slotID = Convert.ToInt32(r["slotID"]),
                                component_type = r["component_type"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading schedules", ex); }
            return list;
        }
    }
}