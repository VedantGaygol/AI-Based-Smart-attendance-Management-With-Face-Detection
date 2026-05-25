using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SmartAttendanceManagementSystem.Database;
using SmartAttendanceManagementSystem.Services;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class QRGeneratorForm : Form
    {
        private EmployeeRepository employeeRepo;
        private QRService qrService;

        public QRGeneratorForm()
        {
            InitializeComponent();
            employeeRepo = new EmployeeRepository();
            qrService = new QRService();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            cmbEmployees.DataSource = employeeRepo.GetAllEmployees();
            cmbEmployees.DisplayMember = "FullName";
            cmbEmployees.ValueMember = "EmployeeId";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbEmployees.SelectedValue != null)
            {
                string employeeId = cmbEmployees.SelectedValue.ToString();
                string saveDir = Path.Combine(Application.StartupPath, "qrcodes");
                if (!Directory.Exists(saveDir))
                {
                    Directory.CreateDirectory(saveDir);
                }

                string savePath = Path.Combine(saveDir, $"{employeeId}.png");
                qrService.GenerateQR(employeeId, savePath);

                picQRCode.ImageLocation = savePath;
                MessageBox.Show("QR Code Generated and Saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
