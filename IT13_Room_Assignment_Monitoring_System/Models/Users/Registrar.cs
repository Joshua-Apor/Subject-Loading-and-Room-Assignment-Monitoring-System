using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IT13_Room_Assignment_Monitoring_System.Models.User
{
    public class Registrar : User
    {
        public Registrar()
        {
            Role = "Registrar";
        }

        public override string GetDashboardTitle()
        {
            return $"Office of the Registrar - {GetFullName()}";
        }
    }
}
