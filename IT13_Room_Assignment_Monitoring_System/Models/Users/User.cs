using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.User
{
    public class User
    {
        public int userID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Fname { get; set; }
        public string Mname { get; set; }
        public string Lname { get; set; }
        public string Role { get; set; }
        public bool is_active { get; set; }
        public DateTime update_at { get; set; }
        public DateTime create_at { get; set; }

        public string GetFullName()
        {
            return string.IsNullOrWhiteSpace(Mname)
                ? $"{Lname}, {Fname}"
                : $"{Lname}, {Fname} {Mname[0]}.";
        }

        public virtual string GetDashboardTitle()
        {
            return $"{Role} Dashboard - {GetFullName()}";
        }

    }

}
