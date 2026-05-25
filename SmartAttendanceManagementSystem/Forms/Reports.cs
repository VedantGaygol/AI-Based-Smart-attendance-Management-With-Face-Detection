using System;
using System.IO;
using System.Windows.Forms;
using SmartAttendanceManagementSystem.Database;
using SmartAttendanceManagementSystem.Services;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class Reports : Form
    {
        private AttendanceRepository attendanceRepo;
        private ExportService exportService;

        public Reports()
        {
            InitializeComponent();
            attendanceRepo = new AttendanceRepository();
            exportService = new ExportService();
            LoadData();
        }

        private void LoadData()
        {
            dgvReports.DataSource = attendanceRepo.GetTodaysAttendance();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                exportService.ExportToCsv(attendanceRepo.GetTodaysAttendance(), sfd.FileName);
            }
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF files (*.pdf)|*.pdf";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                exportService.ExportToPdf(attendanceRepo.GetTodaysAttendance(), sfd.FileName);
            }
        }
    }
}
