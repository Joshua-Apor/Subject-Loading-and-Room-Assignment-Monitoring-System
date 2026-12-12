using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.Academics
{
    public class AcadSem
    {
        public int semID { get; set; }
        public string school_year { get; set; }
        public string semester { get; set; }
        public bool is_available { get; set; }
    }
}
