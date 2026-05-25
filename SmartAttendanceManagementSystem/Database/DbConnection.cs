using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace SmartAttendanceManagementSystem.Database
{
    public class DbConnection
    {
        // Replace with your actual MySQL credentials
        private string connectionString = "Server=localhost;Database=smart_attendance_db;Uid=root;Pwd=root;";
        
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
