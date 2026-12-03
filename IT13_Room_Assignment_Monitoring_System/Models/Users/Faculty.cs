using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.User
{
    public class Faculty : User
    {
        public int UserProfileID { get; set; }
        public int DepartmentID { get; set; }
        public string DepartmentCode { get; set; } 
        public string EmploymentType { get; set; } 
        public int MaxUnit { get; set; }

        public Faculty()
        {
            Role = "Faculty";
        }

        public bool IsOverloaded(int currentAssignedUnits)
        {
            return currentAssignedUnits > MaxUnit;
        }

        public override string GetDashboardTitle()
        {
            return $"Faculty Portal - {GetFullName()}";
        }
    }
}
