namespace SmartAttendanceManagementSystem.Models
{
    public class AttendanceScore
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public int PresentDays { get; set; }
        public int WorkingDays { get; set; }
        public double AttendancePercent { get; set; }
        public string Grade { get; set; }

        public string GradeDisplay => Grade switch
        {
            "A" => "A — Excellent",
            "B" => "B — Good",
            "C" => "C — Average",
            _   => "D — Poor"
        };
    }
}
