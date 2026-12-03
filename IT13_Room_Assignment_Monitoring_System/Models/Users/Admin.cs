using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.User
{
    public class Admin : User
    {
        public Admin()
        {
            Role = "Admin";
        }

        public override string GetDashboardTitle()
        {
            return $"System Administrator - {GetFullName()}";
        }
    }
}
