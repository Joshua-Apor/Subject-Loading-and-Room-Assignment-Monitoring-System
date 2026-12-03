using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.Academics
{
    public class Subject
    {
        public int subjectID { get; set; }
        public int departmentID { get; set; }
        public string title { get; set; }
        public string subject_code { get; set; }
        public int lecture_unit { get; set; }
        public int lab_unit { get; set; }
        public string program { get; set; }
    }
}
