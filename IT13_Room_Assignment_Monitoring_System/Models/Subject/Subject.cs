
using System;

namespace IT13_Room_Assignment_Monitoring_System.Models.Subject
{
    public class Subject
    {
        public int SubjectID { get; set; }
        public int DepartmentID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int LectureUnit { get; set; }
        public int LabUnit { get; set; }
        public string Program { get; set; }
        public string Category { get; set; }
        public string DepartmentName { get; set; }
        public bool IsMix { get; set; }

        public int TotalUnits
        {
            get { return LectureUnit + LabUnit; }
        }

        public string Component
        {
            get
            {
                return LectureUnit + " Lec / " + LabUnit + " Lab";
            }
        }
    }
}
