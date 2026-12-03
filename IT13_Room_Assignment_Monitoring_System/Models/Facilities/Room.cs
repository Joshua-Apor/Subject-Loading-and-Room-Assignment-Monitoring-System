using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.Facilities
{
    public class Room
    {
        public int roomID { get; set; }
        public string room_number { get; set; }
        public string room_type { get; set; }
        public int capacity { get; set; }
        public bool is_available { get; set; }
    }
}
