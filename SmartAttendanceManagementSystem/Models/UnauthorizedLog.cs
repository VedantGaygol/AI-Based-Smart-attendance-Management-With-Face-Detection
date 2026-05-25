using System;

namespace SmartAttendanceManagementSystem.Models
{
    public class UnauthorizedLog
    {
        public int Id { get; set; }
        public string ImagePath { get; set; }
        public string Reason { get; set; }
        public DateTime DetectedTime { get; set; }
    }
}
