using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.Scheduling
{
    public class Schedule
    {
        public int scheduleID { get; set; }
        public int roomID { get; set; }
        public int loadID { get; set; }
        public int sectionID { get; set; }
        public int slotID { get; set; }
        public string component_type { get; set; }
    }
}
