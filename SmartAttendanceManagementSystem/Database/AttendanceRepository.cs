using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;
using SmartAttendanceManagementSystem.Models;

namespace SmartAttendanceManagementSystem.Database
{
    public class AttendanceRepository
    {
        private DbConnection dbConnection = new DbConnection();

        /// <summary>
        /// Marks InTime for the employee for today.
        /// Returns a status message.
        /// </summary>
        public string MarkInTime(string employeeId)
        {
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string today = DateTime.Now.ToString("yyyy-MM-dd");

                // Check if already has a record today
                string checkQuery = "SELECT id, in_time FROM attendance WHERE employee_id = @id AND attendance_date = @date";
                using (var cmd = new MySqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    cmd.Parameters.AddWithValue("@date", today);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Already has in_time for today
                            reader.Close();
                            return "Already checked IN for today. Use OUT scan to check out.";
                        }
                        reader.Close();
                    }
                }

                // Insert new in-time record
                string insertQuery = "INSERT INTO attendance (employee_id, attendance_date, in_time, attendance_status) VALUES (@id, @date, @time, 'Present')";
                using (var insertCmd = new MySqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@id", employeeId);
                    insertCmd.Parameters.AddWithValue("@date", today);
                    insertCmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("HH:mm:ss"));
                    insertCmd.ExecuteNonQuery();
                    return $"IN Time marked at {DateTime.Now:hh:mm tt}";
                }
            }
        }

        /// <summary>
        /// Marks OutTime for the employee for today.
        /// Returns a status message.
        /// </summary>
        public string MarkOutTime(string employeeId)
        {
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string today = DateTime.Now.ToString("yyyy-MM-dd");

                string checkQuery = "SELECT id, in_time, out_time FROM attendance WHERE employee_id = @id AND attendance_date = @date";
                using (var cmd = new MySqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    cmd.Parameters.AddWithValue("@date", today);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            reader.Close();
                            return "No IN record found for today. Please scan IN first.";
                        }

                        if (reader["out_time"] != DBNull.Value)
                        {
                            reader.Close();
                            return "Already checked OUT for today.";
                        }

                        reader.Close();
                    }
                }

                // Update out_time
                string updateQuery = "UPDATE attendance SET out_time = @time WHERE employee_id = @id AND attendance_date = @date";
                using (var updateCmd = new MySqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("HH:mm:ss"));
                    updateCmd.Parameters.AddWithValue("@id", employeeId);
                    updateCmd.Parameters.AddWithValue("@date", today);
                    updateCmd.ExecuteNonQuery();
                    return $"OUT Time marked at {DateTime.Now:hh:mm tt}";
                }
            }
        }

        /// <summary>
        /// Legacy method kept for compatibility.
        /// </summary>
        public string MarkAttendance(string employeeId)
        {
            return MarkInTime(employeeId);
        }

        public List<Attendance> GetTodaysAttendance()
        {
            var list = new List<Attendance>();
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                string query = @"SELECT a.*, e.full_name 
                                 FROM attendance a 
                                 JOIN employees e ON a.employee_id = e.employee_id 
                                 WHERE a.attendance_date = @date ORDER BY a.id DESC";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@date", today);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Attendance
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                EmployeeId = reader["employee_id"].ToString(),
                                EmployeeName = reader["full_name"].ToString(),
                                AttendanceDate = Convert.ToDateTime(reader["attendance_date"]),
                                InTime = reader["in_time"] == DBNull.Value ? (TimeSpan?)null : ((TimeSpan)reader["in_time"]),
                                OutTime = reader["out_time"] == DBNull.Value ? (TimeSpan?)null : ((TimeSpan)reader["out_time"]),
                                AttendanceStatus = reader["attendance_status"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Returns attendance count per day for the last 7 days.
        /// Returns list of (DateLabel, PresentCount).
        /// </summary>
        public List<(string Day, int Present)> GetLast7DaysTrend()
        {
            var result = new List<(string, int)>();
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT attendance_date, COUNT(DISTINCT employee_id) as present_count
                    FROM attendance
                    WHERE attendance_date >= DATE_SUB(CURDATE(), INTERVAL 6 DAY)
                    GROUP BY attendance_date
                    ORDER BY attendance_date ASC";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    // Pre-fill all 7 days with 0
                    var days = new Dictionary<string, int>();
                    for (int i = 6; i >= 0; i--)
                    {
                        string dayKey = DateTime.Now.AddDays(-i).ToString("yyyy-MM-dd");
                        days[dayKey] = 0;
                    }
                    while (reader.Read())
                    {
                        string key = Convert.ToDateTime(reader["attendance_date"]).ToString("yyyy-MM-dd");
                        if (days.ContainsKey(key))
                            days[key] = Convert.ToInt32(reader["present_count"]);
                    }
                    foreach (var kv in days)
                        result.Add((DateTime.Parse(kv.Key).ToString("ddd dd"), kv.Value));
                }
            }
            return result;
        }

        /// <summary>
        /// Returns monthly attendance score for each employee for the given month/year.
        /// Score = (Present Days / Working Days in month) * 100
        /// Grade: A >= 90%, B >= 75%, C >= 60%, D below
        /// </summary>
        public List<AttendanceScore> GetMonthlyScores(int month, int year)
        {
            var scores = new List<AttendanceScore>();
            int workingDays = GetWorkingDaysInMonth(month, year);

            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT e.employee_id, e.full_name, e.department, e.email,
                           COUNT(a.id) as present_days
                    FROM employees e
                    LEFT JOIN attendance a ON e.employee_id = a.employee_id
                        AND MONTH(a.attendance_date) = @month
                        AND YEAR(a.attendance_date) = @year
                    GROUP BY e.employee_id, e.full_name, e.department, e.email
                    ORDER BY present_days DESC";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@year", year);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int presentDays = Convert.ToInt32(reader["present_days"]);
                            double pct = workingDays > 0 ? (presentDays * 100.0 / workingDays) : 0;
                            string grade = pct >= 90 ? "A" : pct >= 75 ? "B" : pct >= 60 ? "C" : "D";
                            scores.Add(new AttendanceScore
                            {
                                EmployeeId = reader["employee_id"].ToString(),
                                EmployeeName = reader["full_name"].ToString(),
                                Department = reader["department"].ToString(),
                                Email = reader["email"].ToString(),
                                PresentDays = presentDays,
                                WorkingDays = workingDays,
                                AttendancePercent = Math.Round(pct, 1),
                                Grade = grade
                            });
                        }
                    }
                }
            }
            return scores;
        }

        private int GetWorkingDaysInMonth(int month, int year)
        {
            int days = 0;
            int totalDays = DateTime.DaysInMonth(year, month);
            for (int d = 1; d <= totalDays; d++)
            {
                var dt = new DateTime(year, month, d);
                if (dt.DayOfWeek != DayOfWeek.Saturday && dt.DayOfWeek != DayOfWeek.Sunday)
                    days++;
            }
            return days;
        }
    }
}

