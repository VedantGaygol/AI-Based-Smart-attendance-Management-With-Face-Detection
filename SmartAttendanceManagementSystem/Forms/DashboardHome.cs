using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using LiveCharts;
using LiveCharts.Wpf;
using SmartAttendanceManagementSystem.Database;
using SmartAttendanceManagementSystem.Models;
using SmartAttendanceManagementSystem.Services;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class DashboardHome : Form
    {
        private EmployeeRepository employeeRepo;
        private AttendanceRepository attendanceRepo;
        private SettingsRepository settingsRepo;

        public DashboardHome()
        {
            InitializeComponent();
            employeeRepo = new EmployeeRepository();
            attendanceRepo = new AttendanceRepository();
            settingsRepo = new SettingsRepository();
            LoadDashboardData();
            LoadScores();
        }

        // ─────────────────────────────────────────
        //  Stat Cards + Charts
        // ─────────────────────────────────────────
        private void LoadDashboardData()
        {
            try
            {
                var employees = employeeRepo.GetAllEmployees();
                var todaysAttendance = attendanceRepo.GetTodaysAttendance();
                int totalEmployees = employees.Count;
                int presentToday = todaysAttendance.Count;
                int absentToday = totalEmployees - presentToday;

                lblTotalEmployees.Text = totalEmployees.ToString();
                lblPresent.Text = presentToday.ToString();
                lblAbsent.Text = absentToday.ToString();

                // Pie chart — today's presence
                pieChartAttendance.Series = new SeriesCollection
                {
                    new PieSeries
                    {
                        Title = "Present",
                        Values = new ChartValues<double> { presentToday },
                        DataLabels = true,
                        Fill = new System.Windows.Media.SolidColorBrush(
                            System.Windows.Media.Color.FromRgb(50, 205, 50))
                    },
                    new PieSeries
                    {
                        Title = "Absent",
                        Values = new ChartValues<double> { absentToday > 0 ? absentToday : 0 },
                        DataLabels = true,
                        Fill = new System.Windows.Media.SolidColorBrush(
                            System.Windows.Media.Color.FromRgb(220, 20, 60))
                    }
                };

                // Bar chart — last 7 days trend
                var trend = attendanceRepo.GetLast7DaysTrend();
                var values = new ChartValues<double>();
                var labels = new List<string>();
                foreach (var (Day, Present) in trend)
                {
                    labels.Add(Day);
                    values.Add(Present);
                }

                barChart.Series = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Title = "Present",
                        Values = values,
                        Fill = new System.Windows.Media.SolidColorBrush(
                            System.Windows.Media.Color.FromRgb(139, 92, 246)),
                        DataLabels = true,
                        Foreground = new System.Windows.Media.SolidColorBrush(
                            System.Windows.Media.Colors.White)
                    }
                };
                barChart.AxisX[0].Labels = labels;
                barChart.AxisY[0].Title = "Employees";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dashboard error: " + ex.Message);
            }
        }

        // ─────────────────────────────────────────
        //  Monthly Score Tab
        // ─────────────────────────────────────────
        private void LoadScores()
        {
            try
            {
                int month = dtpScoreMonth.Value.Month;
                int year = dtpScoreMonth.Value.Year;
                var scores = attendanceRepo.GetMonthlyScores(month, year);

                dgvScores.Rows.Clear();
                foreach (var s in scores)
                {
                    int row = dgvScores.Rows.Add(
                        s.EmployeeId, s.EmployeeName, s.Department,
                        $"{s.PresentDays}/{s.WorkingDays}",
                        $"{s.AttendancePercent}%",
                        s.GradeDisplay
                    );
                    // Colour by grade
                    Color rowColor = s.Grade switch
                    {
                        "A" => Color.FromArgb(220, 255, 220),
                        "B" => Color.FromArgb(220, 240, 255),
                        "C" => Color.FromArgb(255, 248, 210),
                        _   => Color.FromArgb(255, 220, 220)
                    };
                    dgvScores.Rows[row].DefaultCellStyle.BackColor = rowColor;
                    dgvScores.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(30, 20, 45);
                    dgvScores.Rows[row].DefaultCellStyle.SelectionBackColor = Color.FromArgb(140, 100, 200);
                    dgvScores.Rows[row].DefaultCellStyle.SelectionForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Score load error: " + ex.Message);
            }
        }

        private void btnLoadScores_Click(object sender, EventArgs e)
        {
            LoadScores();
        }

        // ─────────────────────────────────────────
        //  Email Notifications
        // ─────────────────────────────────────────
        private void btnSendScoreEmail_Click(object sender, EventArgs e)
        {
            try
            {
                var settings = settingsRepo.GetSettings();
                if (!settings.EmailNotificationsEnabled || string.IsNullOrEmpty(settings.ManagerEmail))
                {
                    MessageBox.Show("Email notifications are not configured. Please go to Settings and fill in SMTP details.",
                        "Email Not Configured", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int month = dtpScoreMonth.Value.Month;
                int year = dtpScoreMonth.Value.Year;
                var scores = attendanceRepo.GetMonthlyScores(month, year);

                string html = BuildScoreEmailHtml(scores, month, year);
                var emailService = new EmailService(settings);

                btnSendScoreEmail.Enabled = false;
                btnSendScoreEmail.Text = "Sending...";

                Task.Run(() =>
                {
                    emailService.SendMonthlyScoreReport(html);
                    this.Invoke(new Action(() =>
                    {
                        btnSendScoreEmail.Enabled = true;
                        btnSendScoreEmail.Text = "Email Report";
                        MessageBox.Show("Monthly score report sent to " + settings.ManagerEmail,
                            "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private string BuildScoreEmailHtml(List<AttendanceScore> scores, int month, int year)
        {
            string monthName = new DateTime(year, month, 1).ToString("MMMM yyyy");
            string rows = "";
            foreach (var s in scores)
            {
                string color = s.Grade == "A" ? "#d4edda" : s.Grade == "B" ? "#d1ecf1" : s.Grade == "C" ? "#fff3cd" : "#f8d7da";
                rows += $"<tr style='background:{color};'><td>{s.EmployeeId}</td><td>{s.EmployeeName}</td><td>{s.Department}</td>" +
                        $"<td>{s.PresentDays}/{s.WorkingDays}</td><td>{s.AttendancePercent}%</td><td><b>{s.GradeDisplay}</b></td></tr>";
            }
            return $@"
<html><body style='font-family:Segoe UI;max-width:800px;margin:auto;'>
  <h2 style='color:#8B5CF6;'>📊 Monthly Attendance Score — {monthName}</h2>
  <table border='1' cellpadding='8' cellspacing='0' style='border-collapse:collapse;width:100%;'>
    <tr style='background:#3C3250;color:white;'>
      <th>ID</th><th>Name</th><th>Department</th><th>Present/Working</th><th>Score</th><th>Grade</th>
    </tr>{rows}
  </table>
  <p style='color:gray;font-size:12px;margin-top:20px;'>Generated by Smart Attendance Management System</p>
</body></html>";
        }
    }
}
