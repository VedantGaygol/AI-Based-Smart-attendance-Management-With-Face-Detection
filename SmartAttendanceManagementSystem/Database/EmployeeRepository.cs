using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartAttendanceManagementSystem.Models;

namespace SmartAttendanceManagementSystem.Database
{
    public class EmployeeRepository
    {
        private DbConnection dbConnection = new DbConnection();

        public void AddEmployee(Employee emp)
        {
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO employees (employee_id, full_name, department, phone_number, email, address, joining_date, employee_photo) " +
                               "VALUES (@id, @name, @dept, @phone, @email, @address, @joining, @photo)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", emp.EmployeeId);
                    cmd.Parameters.AddWithValue("@name", emp.FullName);
                    cmd.Parameters.AddWithValue("@dept", emp.Department);
                    cmd.Parameters.AddWithValue("@phone", emp.PhoneNumber);
                    cmd.Parameters.AddWithValue("@email", emp.Email);
                    cmd.Parameters.AddWithValue("@address", emp.Address);
                    cmd.Parameters.AddWithValue("@joining", emp.JoiningDate);
                    cmd.Parameters.AddWithValue("@photo", emp.EmployeePhoto);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Employee GetEmployee(string id)
        {
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM employees WHERE employee_id = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Employee
                            {
                                EmployeeId = reader["employee_id"].ToString(),
                                FullName = reader["full_name"].ToString(),
                                Department = reader["department"].ToString(),
                                PhoneNumber = reader["phone_number"].ToString(),
                                Email = reader["email"].ToString(),
                                Address = reader["address"].ToString(),
                                JoiningDate = Convert.ToDateTime(reader["joining_date"]),
                                EmployeePhoto = reader["employee_photo"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Employee> GetAllEmployees()
        {
            var list = new List<Employee>();
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM employees";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Employee
                            {
                                EmployeeId = reader["employee_id"].ToString(),
                                FullName = reader["full_name"].ToString(),
                                Department = reader["department"].ToString(),
                                PhoneNumber = reader["phone_number"].ToString(),
                                Email = reader["email"].ToString(),
                                Address = reader["address"].ToString(),
                                JoiningDate = Convert.ToDateTime(reader["joining_date"]),
                                EmployeePhoto = reader["employee_photo"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void DeleteEmployee(string id)
        {
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM employees WHERE employee_id = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
