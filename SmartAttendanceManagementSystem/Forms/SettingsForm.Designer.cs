namespace SmartAttendanceManagementSystem.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.numCameraIndex = new System.Windows.Forms.NumericUpDown();
            this.chkVoice = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbTheme = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnTestDb = new System.Windows.Forms.Button();
            this.btnTestEmail = new System.Windows.Forms.Button();
            // Email section
            this.lblEmailSection = new System.Windows.Forms.Label();
            this.chkEmailEnabled = new System.Windows.Forms.CheckBox();
            this.lblSmtpHost = new System.Windows.Forms.Label();
            this.txtSmtpHost = new System.Windows.Forms.TextBox();
            this.lblSmtpPort = new System.Windows.Forms.Label();
            this.numSmtpPort = new System.Windows.Forms.NumericUpDown();
            this.lblSmtpUser = new System.Windows.Forms.Label();
            this.txtSmtpUser = new System.Windows.Forms.TextBox();
            this.lblSmtpPass = new System.Windows.Forms.Label();
            this.txtSmtpPass = new System.Windows.Forms.TextBox();
            this.lblManagerEmail = new System.Windows.Forms.Label();
            this.txtManagerEmail = new System.Windows.Forms.TextBox();
            this.lblWorkStart = new System.Windows.Forms.Label();
            this.txtWorkStart = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numCameraIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSmtpPort)).BeginInit();
            this.SuspendLayout();

            // ── label1 (Camera) ──
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Text = "Camera Index";

            this.numCameraIndex.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.numCameraIndex.Location = new System.Drawing.Point(200, 18);
            this.numCameraIndex.Size = new System.Drawing.Size(100, 27);

            // ── chkVoice ──
            this.chkVoice.AutoSize = true;
            this.chkVoice.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.chkVoice.ForeColor = System.Drawing.Color.White;
            this.chkVoice.Location = new System.Drawing.Point(20, 58);
            this.chkVoice.Text = "Enable Voice Output";

            // ── label2 (Theme) ──
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(20, 95);
            this.label2.Text = "Theme";

            this.cmbTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTheme.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbTheme.Items.AddRange(new object[] { "Dark", "Light" });
            this.cmbTheme.Location = new System.Drawing.Point(200, 93);
            this.cmbTheme.Size = new System.Drawing.Size(120, 27);

            // ── Email Section Divider ──
            this.lblEmailSection.AutoSize = true;
            this.lblEmailSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblEmailSection.ForeColor = System.Drawing.Color.MediumPurple;
            this.lblEmailSection.Location = new System.Drawing.Point(20, 138);
            this.lblEmailSection.Text = "─── Email Notification Settings ───────────────────";

            this.chkEmailEnabled.AutoSize = true;
            this.chkEmailEnabled.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.chkEmailEnabled.ForeColor = System.Drawing.Color.White;
            this.chkEmailEnabled.Location = new System.Drawing.Point(20, 168);
            this.chkEmailEnabled.Text = "Enable Email Notifications";

            // Row: SMTP Host
            this.lblSmtpHost.AutoSize = true;
            this.lblSmtpHost.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblSmtpHost.Location = new System.Drawing.Point(20, 205);
            this.lblSmtpHost.Text = "SMTP Host (e.g. smtp.gmail.com)";
            this.txtSmtpHost.Location = new System.Drawing.Point(250, 202);
            this.txtSmtpHost.Size = new System.Drawing.Size(230, 23);

            // Row: SMTP Port
            this.lblSmtpPort.AutoSize = true;
            this.lblSmtpPort.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblSmtpPort.Location = new System.Drawing.Point(20, 240);
            this.lblSmtpPort.Text = "SMTP Port (Gmail = 587)";
            this.numSmtpPort.Location = new System.Drawing.Point(250, 237);
            this.numSmtpPort.Size = new System.Drawing.Size(100, 23);
            this.numSmtpPort.Maximum = 65535;
            this.numSmtpPort.Value = 587;

            // Row: SMTP Username/Email
            this.lblSmtpUser.AutoSize = true;
            this.lblSmtpUser.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblSmtpUser.Location = new System.Drawing.Point(20, 275);
            this.lblSmtpUser.Text = "Sender Email (Gmail address)";
            this.txtSmtpUser.Location = new System.Drawing.Point(250, 272);
            this.txtSmtpUser.Size = new System.Drawing.Size(230, 23);

            // Row: App Password
            this.lblSmtpPass.AutoSize = true;
            this.lblSmtpPass.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblSmtpPass.Location = new System.Drawing.Point(20, 310);
            this.lblSmtpPass.Text = "App Password (Gmail App Password)";
            this.txtSmtpPass.Location = new System.Drawing.Point(250, 307);
            this.txtSmtpPass.Size = new System.Drawing.Size(230, 23);
            this.txtSmtpPass.PasswordChar = '●';

            // Row: Manager Email
            this.lblManagerEmail.AutoSize = true;
            this.lblManagerEmail.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblManagerEmail.Location = new System.Drawing.Point(20, 345);
            this.lblManagerEmail.Text = "Manager Email (receives alerts)";
            this.txtManagerEmail.Location = new System.Drawing.Point(250, 342);
            this.txtManagerEmail.Size = new System.Drawing.Size(230, 23);

            // Row: Work Start Time
            this.lblWorkStart.AutoSize = true;
            this.lblWorkStart.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblWorkStart.Location = new System.Drawing.Point(20, 380);
            this.lblWorkStart.Text = "Work Start Time (HH:mm, for late detection)";
            this.txtWorkStart.Location = new System.Drawing.Point(250, 377);
            this.txtWorkStart.Size = new System.Drawing.Size(80, 23);
            this.txtWorkStart.Text = "09:00";

            // ── Buttons ──
            this.btnSave.BackColor = System.Drawing.Color.MediumPurple;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 415);
            this.btnSave.Size = new System.Drawing.Size(150, 38);
            this.btnSave.Text = "💾 Save Settings";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnTestDb.BackColor = System.Drawing.Color.FromArgb(30, 100, 60);
            this.btnTestDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestDb.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTestDb.ForeColor = System.Drawing.Color.White;
            this.btnTestDb.Location = new System.Drawing.Point(185, 415);
            this.btnTestDb.Size = new System.Drawing.Size(130, 38);
            this.btnTestDb.Text = "Test DB";
            this.btnTestDb.Click += new System.EventHandler(this.btnTestDb_Click);

            this.btnTestEmail.BackColor = System.Drawing.Color.SteelBlue;
            this.btnTestEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTestEmail.ForeColor = System.Drawing.Color.White;
            this.btnTestEmail.Location = new System.Drawing.Point(330, 415);
            this.btnTestEmail.Size = new System.Drawing.Size(150, 38);
            this.btnTestEmail.Text = "Test Email";
            this.btnTestEmail.Click += new System.EventHandler(this.btnTestEmail_Click);

            // ── Form ──
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(40, 30, 50);
            this.ClientSize = new System.Drawing.Size(900, 470);
            this.Controls.Add(this.btnTestEmail);
            this.Controls.Add(this.btnTestDb);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtWorkStart);
            this.Controls.Add(this.lblWorkStart);
            this.Controls.Add(this.txtManagerEmail);
            this.Controls.Add(this.lblManagerEmail);
            this.Controls.Add(this.txtSmtpPass);
            this.Controls.Add(this.lblSmtpPass);
            this.Controls.Add(this.txtSmtpUser);
            this.Controls.Add(this.lblSmtpUser);
            this.Controls.Add(this.numSmtpPort);
            this.Controls.Add(this.lblSmtpPort);
            this.Controls.Add(this.txtSmtpHost);
            this.Controls.Add(this.lblSmtpHost);
            this.Controls.Add(this.chkEmailEnabled);
            this.Controls.Add(this.lblEmailSection);
            this.Controls.Add(this.cmbTheme);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.chkVoice);
            this.Controls.Add(this.numCameraIndex);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SettingsForm";
            this.Text = "Settings";
            ((System.ComponentModel.ISupportInitialize)(this.numCameraIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSmtpPort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numCameraIndex;
        private System.Windows.Forms.CheckBox chkVoice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTheme;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnTestDb;
        private System.Windows.Forms.Button btnTestEmail;
        private System.Windows.Forms.Label lblEmailSection;
        private System.Windows.Forms.CheckBox chkEmailEnabled;
        private System.Windows.Forms.Label lblSmtpHost;
        private System.Windows.Forms.TextBox txtSmtpHost;
        private System.Windows.Forms.Label lblSmtpPort;
        private System.Windows.Forms.NumericUpDown numSmtpPort;
        private System.Windows.Forms.Label lblSmtpUser;
        private System.Windows.Forms.TextBox txtSmtpUser;
        private System.Windows.Forms.Label lblSmtpPass;
        private System.Windows.Forms.TextBox txtSmtpPass;
        private System.Windows.Forms.Label lblManagerEmail;
        private System.Windows.Forms.TextBox txtManagerEmail;
        private System.Windows.Forms.Label lblWorkStart;
        private System.Windows.Forms.TextBox txtWorkStart;
    }
}
