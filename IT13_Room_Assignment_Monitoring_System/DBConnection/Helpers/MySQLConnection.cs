using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Helpers
{
    public class MySQLConnection
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings
                ["MySQLConnection"].ConnectionString;
        }
    }
}
