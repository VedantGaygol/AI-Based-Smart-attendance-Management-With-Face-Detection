using System;

namespace SmartAttendanceManagementSystem.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public TimeSpan? InTime { get; set; }
        public TimeSpan? OutTime { get; set; }
        public string AttendanceStatus { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property mapping
        public string EmployeeName { get; set; }

        /// <summary>
        /// Computed hours worked. Returns "N/A" if OutTime not yet recorded.
        /// </summary>
        public string HoursWorked
        {
            get
            {
                if (InTime.HasValue && OutTime.HasValue)
                {
                    TimeSpan diff = OutTime.Value - InTime.Value;
                    return $"{(int)diff.TotalHours}h {diff.Minutes}m";
                }
                return "N/A";
            }
        }
    }
}
