using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.Users
{
    public class UserProfile
    {
        public int userProfileID { get; set; }
        public int userID { get; set; }
        public int departmentID { get; set; }
        public string employee_type { get; set; }
        public int max_unit { get; set; }

    }
}
