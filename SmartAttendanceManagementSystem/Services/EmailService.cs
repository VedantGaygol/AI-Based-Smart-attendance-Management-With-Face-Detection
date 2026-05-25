using System;
using System.Net;
using System.Net.Mail;
using SmartAttendanceManagementSystem.Models;

namespace SmartAttendanceManagementSystem.Services
{
    public class EmailService
    {
        private readonly Settings _settings;

        public EmailService(Settings settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// Sends an email alert to the manager when an employee is absent.
        /// </summary>
        public void SendAbsenceAlert(string employeeName, string employeeId)
        {
            if (!_settings.EmailNotificationsEnabled) return;
            string subject = $"Absence Alert: {employeeName} is Absent Today";
            string body = $@"
<html><body style='font-family:Segoe UI;'>
  <h2 style='color:#8B5CF6;'>Smart Attendance System — Absence Alert</h2>
  <p>This is an automated notification.</p>
  <table style='border-collapse:collapse;'>
    <tr><td style='padding:6px;font-weight:bold;'>Employee Name:</td><td style='padding:6px;'>{employeeName}</td></tr>
    <tr><td style='padding:6px;font-weight:bold;'>Employee ID:</td><td style='padding:6px;'>{employeeId}</td></tr>
    <tr><td style='padding:6px;font-weight:bold;'>Date:</td><td style='padding:6px;'>{DateTime.Now:dddd, MMMM dd yyyy}</td></tr>
    <tr><td style='padding:6px;font-weight:bold;'>Status:</td><td style='padding:6px;color:crimson;font-weight:bold;'>ABSENT</td></tr>
  </table>
  <p style='color:gray;font-size:12px;'>Sent by Smart Attendance Management System</p>
</body></html>";
            SendEmail(subject, body);
        }

        /// <summary>
        /// Sends a late-arrival alert to the manager.
        /// </summary>
        public void SendLateAlert(string employeeName, string employeeId, string arrivalTime)
        {
            if (!_settings.EmailNotificationsEnabled) return;
            string subject = $"Late Arrival: {employeeName}";
            string body = $@"
<html><body style='font-family:Segoe UI;'>
  <h2 style='color:#8B5CF6;'>Smart Attendance System — Late Arrival Alert</h2>
  <p>This is an automated notification.</p>
  <table style='border-collapse:collapse;'>
    <tr><td style='padding:6px;font-weight:bold;'>Employee Name:</td><td style='padding:6px;'>{employeeName}</td></tr>
    <tr><td style='padding:6px;font-weight:bold;'>Employee ID:</td><td style='padding:6px;'>{employeeId}</td></tr>
    <tr><td style='padding:6px;font-weight:bold;'>Arrived At:</td><td style='padding:6px;color:orange;font-weight:bold;'>{arrivalTime}</td></tr>
    <tr><td style='padding:6px;font-weight:bold;'>Expected By:</td><td style='padding:6px;'>{_settings.WorkStartTime}</td></tr>
    <tr><td style='padding:6px;font-weight:bold;'>Date:</td><td style='padding:6px;'>{DateTime.Now:dddd, MMMM dd yyyy}</td></tr>
  </table>
  <p style='color:gray;font-size:12px;'>Sent by Smart Attendance Management System</p>
</body></html>";
            SendEmail(subject, body);
        }

        /// <summary>
        /// Sends monthly attendance score report to manager.
        /// </summary>
        public void SendMonthlyScoreReport(string reportHtml)
        {
            if (!_settings.EmailNotificationsEnabled) return;
            string subject = $"Monthly Attendance Score Report — {DateTime.Now:MMMM yyyy}";
            SendEmail(subject, reportHtml);
        }

        private void SendEmail(string subject, string htmlBody)
        {
            try
            {
                using (var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword);
                    client.Timeout = 10000;

                    var mail = new MailMessage
                    {
                        From = new MailAddress(_settings.SmtpUser, "Smart Attendance System"),
                        Subject = subject,
                        Body = htmlBody,
                        IsBodyHtml = true
                    };
                    mail.To.Add(_settings.ManagerEmail);
                    client.Send(mail);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email send failed: " + ex.Message);
            }
        }
    }
}
