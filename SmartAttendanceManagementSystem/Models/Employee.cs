using System;

namespace SmartAttendanceManagementSystem.Models
{
    public class Employee
    {
        public string EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime JoiningDate { get; set; }
        public string EmployeePhoto { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
