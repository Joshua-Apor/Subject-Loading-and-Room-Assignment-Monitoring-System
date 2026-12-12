using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.Scheduling
{
    public class Faculty_load
    {
        public int loadID { get; set; }
        public int userProfileID { get; set; }
        public int offerID { get; set; }
        public string component_type { get; set; }
        public int assigned_unit { get; set; }
        public bool is_overload { get; set; }
        public string approval_status { get; set; }
    }
}
