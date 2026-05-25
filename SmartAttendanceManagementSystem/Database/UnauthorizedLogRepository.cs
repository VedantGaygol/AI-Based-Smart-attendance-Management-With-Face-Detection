using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartAttendanceManagementSystem.Models;

namespace SmartAttendanceManagementSystem.Database
{
    public class UnauthorizedLogRepository
    {
        private DbConnection dbConnection = new DbConnection();

        public void LogUnauthorizedAttempt(string imagePath, string reason)
        {
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO unauthorized_logs (image_path, reason) VALUES (@path, @reason)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@path", imagePath);
                    cmd.Parameters.AddWithValue("@reason", reason);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<UnauthorizedLog> GetLogs()
        {
            var list = new List<UnauthorizedLog>();
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM unauthorized_logs ORDER BY detected_time DESC";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new UnauthorizedLog
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                ImagePath = reader["image_path"].ToString(),
                                Reason = reader["reason"].ToString(),
                                DetectedTime = Convert.ToDateTime(reader["detected_time"])
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}
