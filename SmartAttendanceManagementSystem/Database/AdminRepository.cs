using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartAttendanceManagementSystem.Models;

namespace SmartAttendanceManagementSystem.Database
{
    public class AdminRepository
    {
        private DbConnection dbConnection = new DbConnection();

        public bool ValidateLogin(string username, string password)
        {
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM admins WHERE username = @username AND password = @password";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}
