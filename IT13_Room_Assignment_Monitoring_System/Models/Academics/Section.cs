using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.Academics
{
    public class Section
    {
        public int sectionID { get; set; }
        public string program { get; set; }
        public int year_level { get; set; }
        public string section_name { get; set; }
        public int student_count { get; set; }
    }
}
