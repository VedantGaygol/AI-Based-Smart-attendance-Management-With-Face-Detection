namespace SmartAttendanceManagementSystem.Forms
{
    partial class AttendanceScanner
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picScanner = new System.Windows.Forms.PictureBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.lblScanMode = new System.Windows.Forms.Label();
            this.rbInTime = new System.Windows.Forms.RadioButton();
            this.rbOutTime = new System.Windows.Forms.RadioButton();
            this.lblEmployeeName = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblInTimeVal = new System.Windows.Forms.Label();
            this.lblOutTimeVal = new System.Windows.Forms.Label();
            this.lblHoursVal = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.lblLogTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picScanner)).BeginInit();
            this.panelInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.SuspendLayout();
            // 
            // picScanner
            // 
            this.picScanner.BackColor = System.Drawing.Color.Black;
            this.picScanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picScanner.Location = new System.Drawing.Point(20, 20);
            this.picScanner.Name = "picScanner";
            this.picScanner.Size = new System.Drawing.Size(480, 360);
            this.picScanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picScanner.TabIndex = 0;
            this.picScanner.TabStop = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStatus.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblStatus.Location = new System.Drawing.Point(20, 392);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(480, 36);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Please show your QR Code";
            // 
            // panelInfo
            // 
            this.panelInfo.BackColor = System.Drawing.Color.FromArgb(50, 40, 65);
            this.panelInfo.Controls.Add(this.lblScanMode);
            this.panelInfo.Controls.Add(this.rbInTime);
            this.panelInfo.Controls.Add(this.rbOutTime);
            this.panelInfo.Controls.Add(this.label1);
            this.panelInfo.Controls.Add(this.lblEmployeeName);
            this.panelInfo.Controls.Add(this.label2);
            this.panelInfo.Controls.Add(this.lblDepartment);
            this.panelInfo.Controls.Add(this.label3);
            this.panelInfo.Controls.Add(this.lblInTimeVal);
            this.panelInfo.Controls.Add(this.label4);
            this.panelInfo.Controls.Add(this.lblOutTimeVal);
            this.panelInfo.Controls.Add(this.label5);
            this.panelInfo.Controls.Add(this.lblHoursVal);
            this.panelInfo.Location = new System.Drawing.Point(515, 20);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Size = new System.Drawing.Size(360, 408);
            this.panelInfo.TabIndex = 2;
            // 
            // lblScanMode
            // 
            this.lblScanMode.AutoSize = true;
            this.lblScanMode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblScanMode.ForeColor = System.Drawing.Color.MediumPurple;
            this.lblScanMode.Location = new System.Drawing.Point(15, 15);
            this.lblScanMode.Name = "lblScanMode";
            this.lblScanMode.Text = "Scan Mode:";
            // 
            // rbInTime
            // 
            this.rbInTime.AutoSize = true;
            this.rbInTime.Checked = true;
            this.rbInTime.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.rbInTime.ForeColor = System.Drawing.Color.LimeGreen;
            this.rbInTime.Location = new System.Drawing.Point(15, 40);
            this.rbInTime.Name = "rbInTime";
            this.rbInTime.Size = new System.Drawing.Size(130, 24);
            this.rbInTime.TabIndex = 10;
            this.rbInTime.TabStop = true;
            this.rbInTime.Text = "🟢  IN Time Scan";
            this.rbInTime.UseVisualStyleBackColor = true;
            this.rbInTime.CheckedChanged += new System.EventHandler(this.rbScanMode_CheckedChanged);
            // 
            // rbOutTime
            // 
            this.rbOutTime.AutoSize = true;
            this.rbOutTime.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.rbOutTime.ForeColor = System.Drawing.Color.OrangeRed;
            this.rbOutTime.Location = new System.Drawing.Point(200, 40);
            this.rbOutTime.Name = "rbOutTime";
            this.rbOutTime.Size = new System.Drawing.Size(135, 24);
            this.rbOutTime.TabIndex = 11;
            this.rbOutTime.Text = "🔴  OUT Time Scan";
            this.rbOutTime.UseVisualStyleBackColor = true;
            this.rbOutTime.CheckedChanged += new System.EventHandler(this.rbScanMode_CheckedChanged);
            // 
            // label1 (Name heading)
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.MediumPurple;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.Location = new System.Drawing.Point(15, 90);
            this.label1.Name = "label1";
            this.label1.Text = "EMPLOYEE";
            // 
            // lblEmployeeName
            // 
            this.lblEmployeeName.AutoSize = true;
            this.lblEmployeeName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblEmployeeName.ForeColor = System.Drawing.Color.White;
            this.lblEmployeeName.Location = new System.Drawing.Point(15, 110);
            this.lblEmployeeName.Name = "lblEmployeeName";
            this.lblEmployeeName.Size = new System.Drawing.Size(36, 27);
            this.lblEmployeeName.Text = "---";
            // 
            // label2 (Department heading)
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.MediumPurple;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.Location = new System.Drawing.Point(15, 150);
            this.label2.Name = "label2";
            this.label2.Text = "DEPARTMENT";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDepartment.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblDepartment.Location = new System.Drawing.Point(15, 170);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Text = "---";
            // 
            // label3 (In Time heading)
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.MediumPurple;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.Location = new System.Drawing.Point(15, 215);
            this.label3.Name = "label3";
            this.label3.Text = "IN TIME";
            // 
            // lblInTimeVal
            // 
            this.lblInTimeVal.AutoSize = true;
            this.lblInTimeVal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblInTimeVal.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblInTimeVal.Location = new System.Drawing.Point(15, 235);
            this.lblInTimeVal.Name = "lblInTimeVal";
            this.lblInTimeVal.Text = "---";
            // 
            // label4 (Out Time heading)
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.MediumPurple;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label4.Location = new System.Drawing.Point(15, 275);
            this.label4.Name = "label4";
            this.label4.Text = "OUT TIME";
            // 
            // lblOutTimeVal
            // 
            this.lblOutTimeVal.AutoSize = true;
            this.lblOutTimeVal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblOutTimeVal.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblOutTimeVal.Location = new System.Drawing.Point(15, 295);
            this.lblOutTimeVal.Name = "lblOutTimeVal";
            this.lblOutTimeVal.Text = "---";
            // 
            // label5 (Hours Worked heading)
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.MediumPurple;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label5.Location = new System.Drawing.Point(15, 335);
            this.label5.Name = "label5";
            this.label5.Text = "HOURS WORKED";
            // 
            // lblHoursVal
            // 
            this.lblHoursVal.AutoSize = true;
            this.lblHoursVal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHoursVal.ForeColor = System.Drawing.Color.Gold;
            this.lblHoursVal.Location = new System.Drawing.Point(15, 355);
            this.lblHoursVal.Name = "lblHoursVal";
            this.lblHoursVal.Text = "---";
            // 
            // lblLogTitle
            // 
            this.lblLogTitle.AutoSize = true;
            this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLogTitle.ForeColor = System.Drawing.Color.MediumPurple;
            this.lblLogTitle.Location = new System.Drawing.Point(20, 442);
            this.lblLogTitle.Name = "lblLogTitle";
            this.lblLogTitle.Text = "Today's Attendance Log";
            // 
            // dgvLog
            // 
            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.AllowUserToDeleteRows = false;
            this.dgvLog.BackgroundColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.dgvLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLog.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(60, 50, 80);
            this.dgvLog.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLog.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvLog.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(60, 50, 80);
            this.dgvLog.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLog.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.dgvLog.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 20, 45);
            this.dgvLog.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(140, 100, 200);
            this.dgvLog.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvLog.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(230, 228, 240);
            this.dgvLog.AlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 20, 45);
            this.dgvLog.AlternatingRowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(140, 100, 200);
            this.dgvLog.AlternatingRowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvLog.GridColor = System.Drawing.Color.FromArgb(200, 195, 215);
            this.dgvLog.EnableHeadersVisualStyles = false;
            this.dgvLog.Location = new System.Drawing.Point(20, 468);
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.ReadOnly = true;
            this.dgvLog.RowTemplate.Height = 26;
            this.dgvLog.Size = new System.Drawing.Size(855, 200);
            this.dgvLog.TabIndex = 5;
            // 
            // AttendanceScanner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(40, 30, 50);
            this.ClientSize = new System.Drawing.Size(895, 685);
            this.Controls.Add(this.lblLogTitle);
            this.Controls.Add(this.dgvLog);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.picScanner);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AttendanceScanner";
            this.Text = "Scan Attendance";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AttendanceScanner_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.picScanner)).EndInit();
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox picScanner;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label lblScanMode;
        private System.Windows.Forms.RadioButton rbInTime;
        private System.Windows.Forms.RadioButton rbOutTime;
        private System.Windows.Forms.Label lblEmployeeName;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblInTimeVal;
        private System.Windows.Forms.Label lblOutTimeVal;
        private System.Windows.Forms.Label lblHoursVal;
        private System.Windows.Forms.Label lblLogTitle;
        private System.Windows.Forms.DataGridView dgvLog;
    }
}
