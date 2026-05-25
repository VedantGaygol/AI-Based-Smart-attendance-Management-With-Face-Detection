using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartAttendanceManagementSystem.Database;
using SmartAttendanceManagementSystem.Models;
using SmartAttendanceManagementSystem.Services;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class SettingsForm : Form
    {
        private SettingsRepository settingsRepo;
        private DbConnection dbConnection;

        public SettingsForm()
        {
            InitializeComponent();
            settingsRepo = new SettingsRepository();
            dbConnection = new DbConnection();
            LoadSettings();
        }

        private void LoadSettings()
        {
            var s = settingsRepo.GetSettings();
            numCameraIndex.Value = s.CameraIndex;
            chkVoice.Checked = s.VoiceEnabled;
            cmbTheme.Text = s.ThemeMode;

            chkEmailEnabled.Checked = s.EmailNotificationsEnabled;
            txtSmtpHost.Text = s.SmtpHost ?? "smtp.gmail.com";
            numSmtpPort.Value = s.SmtpPort > 0 ? s.SmtpPort : 587;
            txtSmtpUser.Text = s.SmtpUser ?? "";
            txtSmtpPass.Text = s.SmtpPassword ?? "";
            txtManagerEmail.Text = s.ManagerEmail ?? "";
            txtWorkStart.Text = string.IsNullOrEmpty(s.WorkStartTime) ? "09:00" : s.WorkStartTime;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var settings = new Settings
            {
                CameraIndex = (int)numCameraIndex.Value,
                VoiceEnabled = chkVoice.Checked,
                ThemeMode = cmbTheme.Text,
                EmailNotificationsEnabled = chkEmailEnabled.Checked,
                SmtpHost = txtSmtpHost.Text.Trim(),
                SmtpPort = (int)numSmtpPort.Value,
                SmtpUser = txtSmtpUser.Text.Trim(),
                SmtpPassword = txtSmtpPass.Text,
                ManagerEmail = txtManagerEmail.Text.Trim(),
                WorkStartTime = txtWorkStart.Text.Trim()
            };

            settingsRepo.UpdateSettings(settings);
            MessageBox.Show("Settings saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTestDb_Click(object sender, EventArgs e)
        {
            if (dbConnection.TestConnection())
                MessageBox.Show("Database connected successfully!", "Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Database connection failed. Check XAMPP/MySQL.", "Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnTestEmail_Click(object sender, EventArgs e)
        {
            var settings = new Settings
            {
                EmailNotificationsEnabled = true,
                SmtpHost = txtSmtpHost.Text.Trim(),
                SmtpPort = (int)numSmtpPort.Value,
                SmtpUser = txtSmtpUser.Text.Trim(),
                SmtpPassword = txtSmtpPass.Text,
                ManagerEmail = txtManagerEmail.Text.Trim(),
                WorkStartTime = txtWorkStart.Text.Trim()
            };

            if (string.IsNullOrEmpty(settings.SmtpHost) || string.IsNullOrEmpty(settings.SmtpUser)
                || string.IsNullOrEmpty(settings.ManagerEmail))
            {
                MessageBox.Show("Please fill in SMTP Host, Sender Email, and Manager Email before testing.",
                    "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnTestEmail.Enabled = false;
            btnTestEmail.Text = "Sending...";

            Task.Run(() =>
            {
                var svc = new EmailService(settings);
                svc.SendAbsenceAlert("Test Employee", "TEST001");
                this.Invoke(new Action(() =>
                {
                    btnTestEmail.Enabled = true;
                    btnTestEmail.Text = "Test Email";
                    MessageBox.Show($"Test email sent to {settings.ManagerEmail}!\n\nIf you don't receive it, check:\n• Gmail App Password (not your login password)\n• Less secure apps / 2FA settings",
                        "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }));
            });
        }
    }
}
