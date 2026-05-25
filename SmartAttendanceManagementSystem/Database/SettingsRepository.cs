using System;
using MySql.Data.MySqlClient;
using SmartAttendanceManagementSystem.Models;

namespace SmartAttendanceManagementSystem.Database
{
    public class SettingsRepository
    {
        private DbConnection dbConnection = new DbConnection();

        public Settings GetSettings()
        {
            try
            {
                using (var conn = dbConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM settings LIMIT 1";
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Settings
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                CameraIndex = Convert.ToInt32(reader["camera_index"]),
                                VoiceEnabled = Convert.ToBoolean(reader["voice_enabled"]),
                                ThemeMode = reader["theme_mode"].ToString(),
                                EmailNotificationsEnabled = HasColumn(reader, "email_enabled") && Convert.ToBoolean(reader["email_enabled"]),
                                SmtpHost = HasColumn(reader, "smtp_host") ? reader["smtp_host"].ToString() : "smtp.gmail.com",
                                SmtpPort = HasColumn(reader, "smtp_port") ? Convert.ToInt32(reader["smtp_port"]) : 587,
                                SmtpUser = HasColumn(reader, "smtp_user") ? reader["smtp_user"].ToString() : "",
                                SmtpPassword = HasColumn(reader, "smtp_password") ? reader["smtp_password"].ToString() : "",
                                ManagerEmail = HasColumn(reader, "manager_email") ? reader["manager_email"].ToString() : "",
                                WorkStartTime = HasColumn(reader, "work_start_time") ? reader["work_start_time"].ToString() : "09:00"
                            };
                        }
                    }
                }
            }
            catch { }
            return new Settings { CameraIndex = 0, VoiceEnabled = true, ThemeMode = "Dark", SmtpPort = 587, WorkStartTime = "09:00" };
        }

        public void UpdateSettings(Settings settings)
        {
            using (var conn = dbConnection.GetConnection())
            {
                conn.Open();

                // Ensure new columns exist (safe migration)
                EnsureEmailColumns(conn);

                string query = @"UPDATE settings SET 
                    camera_index = @cam, voice_enabled = @voice, theme_mode = @theme,
                    email_enabled = @emailEnabled, smtp_host = @smtpHost, smtp_port = @smtpPort,
                    smtp_user = @smtpUser, smtp_password = @smtpPass,
                    manager_email = @managerEmail, work_start_time = @workStart";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@cam", settings.CameraIndex);
                    cmd.Parameters.AddWithValue("@voice", settings.VoiceEnabled);
                    cmd.Parameters.AddWithValue("@theme", settings.ThemeMode);
                    cmd.Parameters.AddWithValue("@emailEnabled", settings.EmailNotificationsEnabled);
                    cmd.Parameters.AddWithValue("@smtpHost", settings.SmtpHost ?? "");
                    cmd.Parameters.AddWithValue("@smtpPort", settings.SmtpPort);
                    cmd.Parameters.AddWithValue("@smtpUser", settings.SmtpUser ?? "");
                    cmd.Parameters.AddWithValue("@smtpPass", settings.SmtpPassword ?? "");
                    cmd.Parameters.AddWithValue("@managerEmail", settings.ManagerEmail ?? "");
                    cmd.Parameters.AddWithValue("@workStart", settings.WorkStartTime ?? "09:00");

                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        // Insert if no existing row
                        string insertQ = @"INSERT INTO settings 
                            (camera_index, voice_enabled, theme_mode, email_enabled, smtp_host, smtp_port,
                             smtp_user, smtp_password, manager_email, work_start_time)
                            VALUES (@cam, @voice, @theme, @emailEnabled, @smtpHost, @smtpPort,
                             @smtpUser, @smtpPass, @managerEmail, @workStart)";
                        using (var insCmd = new MySqlCommand(insertQ, conn))
                        {
                            insCmd.Parameters.AddWithValue("@cam", settings.CameraIndex);
                            insCmd.Parameters.AddWithValue("@voice", settings.VoiceEnabled);
                            insCmd.Parameters.AddWithValue("@theme", settings.ThemeMode);
                            insCmd.Parameters.AddWithValue("@emailEnabled", settings.EmailNotificationsEnabled);
                            insCmd.Parameters.AddWithValue("@smtpHost", settings.SmtpHost ?? "");
                            insCmd.Parameters.AddWithValue("@smtpPort", settings.SmtpPort);
                            insCmd.Parameters.AddWithValue("@smtpUser", settings.SmtpUser ?? "");
                            insCmd.Parameters.AddWithValue("@smtpPass", settings.SmtpPassword ?? "");
                            insCmd.Parameters.AddWithValue("@managerEmail", settings.ManagerEmail ?? "");
                            insCmd.Parameters.AddWithValue("@workStart", settings.WorkStartTime ?? "09:00");
                            insCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void EnsureEmailColumns(MySqlConnection conn)
        {
            var columns = new System.Collections.Generic.HashSet<string>();
            using (var cmd = new MySqlCommand("SHOW COLUMNS FROM settings", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    columns.Add(reader["Field"].ToString().ToLower());
                }
            }

            string[] columnNames = new[] { "email_enabled", "smtp_host", "smtp_port", "smtp_user", "smtp_password", "manager_email", "work_start_time" };
            string[] columnTypes = new[] { "TINYINT(1) DEFAULT 0", "VARCHAR(200) DEFAULT 'smtp.gmail.com'", "INT DEFAULT 587", "VARCHAR(200) DEFAULT ''", "VARCHAR(500) DEFAULT ''", "VARCHAR(200) DEFAULT ''", "VARCHAR(10) DEFAULT '09:00'" };

            for (int i = 0; i < columnNames.Length; i++)
            {
                if (!columns.Contains(columnNames[i].ToLower()))
                {
                    string sql = $"ALTER TABLE settings ADD COLUMN {columnNames[i]} {columnTypes[i]}";
                    using (var cmd = new MySqlCommand(sql, conn))
                        cmd.ExecuteNonQuery();
                }
            }
        }

        private bool HasColumn(MySqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }
    }
}
