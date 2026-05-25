namespace SmartAttendanceManagementSystem.Forms
{
    partial class DashboardHome
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Stat panels
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalEmployees = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPresent = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblAbsent = new System.Windows.Forms.Label();
            // Charts
            this.pieChartAttendance = new LiveCharts.WinForms.PieChart();
            this.barChart = new LiveCharts.WinForms.CartesianChart();
            this.lblPieTitle = new System.Windows.Forms.Label();
            this.lblBarTitle = new System.Windows.Forms.Label();
            // Score tab controls
            this.lblScoreTitle = new System.Windows.Forms.Label();
            this.dtpScoreMonth = new System.Windows.Forms.DateTimePicker();
            this.btnLoadScores = new System.Windows.Forms.Button();
            this.btnSendScoreEmail = new System.Windows.Forms.Button();
            this.dgvScores = new System.Windows.Forms.DataGridView();
            // Init
            ((System.ComponentModel.ISupportInitialize)(this.dgvScores)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();

            // ── Stat Panel 1 — Total Employees ──
            this.panel1.BackColor = System.Drawing.Color.FromArgb(50, 40, 70);
            this.panel1.Controls.Add(this.lblTotalEmployees);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(20, 15);
            this.panel1.Size = new System.Drawing.Size(185, 90);
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.Gainsboro;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Text = "Total Employees";
            this.lblTotalEmployees.AutoSize = true;
            this.lblTotalEmployees.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotalEmployees.ForeColor = System.Drawing.Color.White;
            this.lblTotalEmployees.Location = new System.Drawing.Point(12, 38);
            this.lblTotalEmployees.Text = "0";

            // ── Stat Panel 2 — Present ──
            this.panel2.BackColor = System.Drawing.Color.FromArgb(30, 100, 60);
            this.panel2.Controls.Add(this.lblPresent);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(215, 15);
            this.panel2.Size = new System.Drawing.Size(185, 90);
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.Gainsboro;
            this.label2.Location = new System.Drawing.Point(12, 12);
            this.label2.Text = "Present Today";
            this.lblPresent.AutoSize = true;
            this.lblPresent.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblPresent.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblPresent.Location = new System.Drawing.Point(12, 38);
            this.lblPresent.Text = "0";

            // ── Stat Panel 3 — Absent ──
            this.panel3.BackColor = System.Drawing.Color.FromArgb(110, 30, 40);
            this.panel3.Controls.Add(this.lblAbsent);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(410, 15);
            this.panel3.Size = new System.Drawing.Size(185, 90);
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.Gainsboro;
            this.label3.Location = new System.Drawing.Point(12, 12);
            this.label3.Text = "Absent Today";
            this.lblAbsent.AutoSize = true;
            this.lblAbsent.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblAbsent.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblAbsent.Location = new System.Drawing.Point(12, 38);
            this.lblAbsent.Text = "0";

            // ── Pie Chart ──
            this.lblPieTitle.AutoSize = true;
            this.lblPieTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPieTitle.ForeColor = System.Drawing.Color.MediumPurple;
            this.lblPieTitle.Location = new System.Drawing.Point(20, 118);
            this.lblPieTitle.Text = "Today's Attendance";
            this.pieChartAttendance.Location = new System.Drawing.Point(20, 140);
            this.pieChartAttendance.Name = "pieChartAttendance";
            this.pieChartAttendance.Size = new System.Drawing.Size(300, 240);

            // ── Bar Chart (7-day trend) ──
            this.lblBarTitle.AutoSize = true;
            this.lblBarTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBarTitle.ForeColor = System.Drawing.Color.MediumPurple;
            this.lblBarTitle.Location = new System.Drawing.Point(330, 118);
            this.lblBarTitle.Text = "Last 7 Days Attendance Trend";
            this.barChart.Location = new System.Drawing.Point(330, 140);
            this.barChart.Name = "barChart";
            this.barChart.Size = new System.Drawing.Size(545, 240);

            // ── Score Section ──
            this.lblScoreTitle.AutoSize = true;
            this.lblScoreTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblScoreTitle.ForeColor = System.Drawing.Color.MediumPurple;
            this.lblScoreTitle.Location = new System.Drawing.Point(20, 395);
            this.lblScoreTitle.Text = "Monthly Attendance Score";

            this.dtpScoreMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpScoreMonth.CustomFormat = "MMMM yyyy";
            this.dtpScoreMonth.ShowUpDown = true;
            this.dtpScoreMonth.Location = new System.Drawing.Point(20, 422);
            this.dtpScoreMonth.Size = new System.Drawing.Size(180, 23);
            this.dtpScoreMonth.Value = System.DateTime.Now;

            this.btnLoadScores.BackColor = System.Drawing.Color.FromArgb(80, 60, 120);
            this.btnLoadScores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadScores.ForeColor = System.Drawing.Color.White;
            this.btnLoadScores.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadScores.Location = new System.Drawing.Point(210, 420);
            this.btnLoadScores.Size = new System.Drawing.Size(100, 27);
            this.btnLoadScores.Text = "Load";
            this.btnLoadScores.Click += new System.EventHandler(this.btnLoadScores_Click);

            this.btnSendScoreEmail.BackColor = System.Drawing.Color.FromArgb(30, 100, 60);
            this.btnSendScoreEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendScoreEmail.ForeColor = System.Drawing.Color.White;
            this.btnSendScoreEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSendScoreEmail.Location = new System.Drawing.Point(320, 420);
            this.btnSendScoreEmail.Size = new System.Drawing.Size(130, 27);
            this.btnSendScoreEmail.Text = "Email Report";
            this.btnSendScoreEmail.Click += new System.EventHandler(this.btnSendScoreEmail_Click);

            // ── Score Grid ──
            this.dgvScores.AllowUserToAddRows = false;
            this.dgvScores.AllowUserToDeleteRows = false;
            this.dgvScores.BackgroundColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.dgvScores.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvScores.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(60, 50, 80);
            this.dgvScores.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvScores.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvScores.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(60, 50, 80);
            this.dgvScores.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvScores.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.dgvScores.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 20, 45);
            this.dgvScores.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(140, 100, 200);
            this.dgvScores.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvScores.EnableHeadersVisualStyles = false;
            this.dgvScores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvScores.GridColor = System.Drawing.Color.FromArgb(200, 195, 215);
            this.dgvScores.ReadOnly = true;
            this.dgvScores.RowTemplate.Height = 27;
            this.dgvScores.Location = new System.Drawing.Point(20, 458);
            this.dgvScores.Size = new System.Drawing.Size(855, 190);
            this.dgvScores.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "colId",      HeaderText = "Employee ID",   Width = 100 });
            this.dgvScores.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "colName",   HeaderText = "Name",          Width = 160 });
            this.dgvScores.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "colDept",   HeaderText = "Department",    Width = 120 });
            this.dgvScores.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "colDays",   HeaderText = "Present/Total", Width = 110 });
            this.dgvScores.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "colPct",    HeaderText = "Score %",       Width = 80  });
            this.dgvScores.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "colGrade",  HeaderText = "Grade",         Width = 140 });

            // ── Form ──
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(40, 30, 50);
            this.ClientSize = new System.Drawing.Size(895, 660);
            this.Controls.Add(this.dgvScores);
            this.Controls.Add(this.btnSendScoreEmail);
            this.Controls.Add(this.btnLoadScores);
            this.Controls.Add(this.dtpScoreMonth);
            this.Controls.Add(this.lblScoreTitle);
            this.Controls.Add(this.barChart);
            this.Controls.Add(this.lblBarTitle);
            this.Controls.Add(this.pieChartAttendance);
            this.Controls.Add(this.lblPieTitle);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DashboardHome";
            this.Text = "Dashboard Home";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalEmployees;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPresent;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblAbsent;
        private LiveCharts.WinForms.PieChart pieChartAttendance;
        private LiveCharts.WinForms.CartesianChart barChart;
        private System.Windows.Forms.Label lblPieTitle;
        private System.Windows.Forms.Label lblBarTitle;
        private System.Windows.Forms.Label lblScoreTitle;
        private System.Windows.Forms.DateTimePicker dtpScoreMonth;
        private System.Windows.Forms.Button btnLoadScores;
        private System.Windows.Forms.Button btnSendScoreEmail;
        private System.Windows.Forms.DataGridView dgvScores;
    }
}
