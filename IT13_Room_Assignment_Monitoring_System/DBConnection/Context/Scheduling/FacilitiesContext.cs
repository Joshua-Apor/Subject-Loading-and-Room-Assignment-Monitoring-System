using IT13_Room_Assignment_Monitoring_System.DBConnection.Context;
using IT13_Room_Assignment_Monitoring_System.Models.Facilities;
using IT13_Room_Assignment_Monitoring_System.Models.Scheduling;
using MySql.Data.MySqlClient;
using IT13_Room_Assignment_Monitoring_System.Models;
using System;
using System.Collections.Generic;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public class FacilityContext : BaseMySQLContext
    {
        public List<Room> GetRooms()
        {
            List<Room> list = new List<Room>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM room ORDER BY room_number", conn))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Room
                            {
                                roomID = Convert.ToInt32(r["roomID"]),
                                room_number = r["room_number"].ToString(),
                                room_type = r["room_type"].ToString(),
                                capacity = Convert.ToInt32(r["capacity"]),
                                is_available = Convert.ToBoolean(r["is_available"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading rooms", ex); }
            return list;
        }

        public bool AddRoom(Room room)
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string qry = "INSERT INTO room (room_number, room_type, capacity, is_available) VALUES (@num, @type, @cap, @avail)";
                    using (MySqlCommand cmd = new MySqlCommand(qry, conn))
                    {
                        cmd.Parameters.AddWithValue("@num", room.room_number);
                        cmd.Parameters.AddWithValue("@type", room.room_type);
                        cmd.Parameters.AddWithValue("@cap", room.capacity);
                        cmd.Parameters.AddWithValue("@avail", room.is_available ? 1 : 0);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("adding room", ex); return false; }
        }

        public List<MeetingOption> GetOfferingMeetings()
        {
            List<MeetingOption> list = new List<MeetingOption>();
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("SELECT meetingID, day_of_week, start_time, end_time FROM offering_meeting ORDER BY FIELD(day_of_week,'Monday','Tuesday','Wednesday','Thursday','Friday','Saturday'), start_time", conn))
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new MeetingOption
                            {
                                MeetingID = Convert.ToInt32(r["meetingID"]),
                                DayOfWeek = r["day_of_week"].ToString(),
                                StartTime = (TimeSpan)r["start_time"],
                                EndTime = (TimeSpan)r["end_time"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { ShowDbWarning("loading time slots", ex); }
            return list;
        }
    }
}
