using System;
using System.Drawing;
using System.Windows.Forms;
using SmartAttendanceManagementSystem.Database;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class UnauthorizedLogs : Form
    {
        private UnauthorizedLogRepository logRepo;

        public UnauthorizedLogs()
        {
            InitializeComponent();
            logRepo = new UnauthorizedLogRepository();
            LoadLogs();
        }

        private void LoadLogs()
        {
            dgvLogs.DataSource = logRepo.GetLogs();
        }

        private void dgvLogs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLogs.Rows[e.RowIndex];
                string imagePath = row.Cells["ImagePath"].Value?.ToString();
                
                if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                {
                    picScreenshot.ImageLocation = imagePath;
                }
                else
                {
                    picScreenshot.Image = null;
                }
            }
        }
    }
}
