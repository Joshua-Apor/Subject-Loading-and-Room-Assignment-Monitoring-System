using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IT13_Room_Assignment_Monitoring_System.DBConnection.Context
{
    public abstract class BaseMySQLContext
    {
        protected readonly string _conStr = DBConnection.Helpers.MySQLConnection.GetConnectionString();

        protected MySqlConnection GetConnection()
        {
            return new MySqlConnection(_conStr);
        }

        protected void ShowDbWarning(string action, Exception ex)
        {
            MessageBox.Show(
                $"Database error while {action}:\n{ex.Message}",
                "Database Warning",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
