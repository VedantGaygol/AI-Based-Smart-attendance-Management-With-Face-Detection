namespace SmartAttendanceManagementSystem.Models
{
    public class Settings
    {
        public int Id { get; set; }
        public int CameraIndex { get; set; }
        public bool VoiceEnabled { get; set; }
        public string ThemeMode { get; set; }

        // Email notification settings
        public string SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUser { get; set; }
        public string SmtpPassword { get; set; }
        public string ManagerEmail { get; set; }
        public bool EmailNotificationsEnabled { get; set; }

        // Work hours config (for late detection)
        public string WorkStartTime { get; set; }  // e.g. "09:00"
    }
}
