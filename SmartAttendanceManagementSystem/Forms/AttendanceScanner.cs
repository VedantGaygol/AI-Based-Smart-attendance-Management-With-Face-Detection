using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using SmartAttendanceManagementSystem.Database;
using SmartAttendanceManagementSystem.Models;
using SmartAttendanceManagementSystem.Services;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class AttendanceScanner : Form
    {
        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;
        private SettingsRepository settingsRepo;
        private EmployeeRepository employeeRepo;
        private AttendanceRepository attendanceRepo;
        private UnauthorizedLogRepository unauthorizedRepo;
        private FaceRecognitionService faceService;
        private QRService qrService;
        private VoiceService voiceService;

        private enum ScanState { WaitingForQR, WaitingForBlink, VerifyingFace, Completed }
        private ScanState currentState = ScanState.WaitingForQR;
        private string scannedEmployeeId = null;
        private Employee scannedEmployee = null;

        // Track whether we are scanning IN or OUT
        private bool isScanningIn = true;

        public AttendanceScanner()
        {
            InitializeComponent();
            settingsRepo = new SettingsRepository();
            employeeRepo = new EmployeeRepository();
            attendanceRepo = new AttendanceRepository();
            unauthorizedRepo = new UnauthorizedLogRepository();
            faceService = new FaceRecognitionService();
            qrService = new QRService();
            voiceService = new VoiceService();

            SetupLogGrid();
            LoadCamera();
            RefreshLog();
        }

        // ──────────────────────────────────────────
        //  UI Setup
        // ──────────────────────────────────────────

        private void SetupLogGrid()
        {
            dgvLog.Columns.Clear();
            dgvLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEmpId",   HeaderText = "Employee ID",   Width = 110 });
            dgvLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName",    HeaderText = "Name",          Width = 160 });
            dgvLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "colIn",      HeaderText = "In Time",       Width = 90  });
            dgvLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "colOut",     HeaderText = "Out Time",      Width = 90  });
            dgvLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHours",   HeaderText = "Hours Worked",  Width = 110 });
            dgvLog.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus",  HeaderText = "Status",        Width = 90  });
        }

        private void rbScanMode_CheckedChanged(object sender, EventArgs e)
        {
            isScanningIn = rbInTime.Checked;
            ResetScanUI();
        }

        private void ResetScanUI()
        {
            string mode = isScanningIn ? "IN" : "OUT";
            lblStatus.Text = $"[{mode} MODE] Please show your QR Code";
            lblStatus.ForeColor = isScanningIn ? Color.LimeGreen : Color.OrangeRed;
            lblEmployeeName.Text = "---";
            lblDepartment.Text = "---";
            lblInTimeVal.Text = "---";
            lblOutTimeVal.Text = "---";
            lblHoursVal.Text = "---";
            scannedEmployeeId = null;
            scannedEmployee = null;
        }

        // ──────────────────────────────────────────
        //  Camera
        // ──────────────────────────────────────────

        private void LoadCamera()
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (videoDevices.Count > 0)
            {
                var settings = settingsRepo.GetSettings();
                int camIndex = settings.CameraIndex < videoDevices.Count ? settings.CameraIndex : 0;
                videoSource = new VideoCaptureDevice(videoDevices[camIndex].MonikerString);
                videoSource.NewFrame += VideoSource_NewFrame;
                videoSource.Start();
                ResetScanUI();
            }
            else
            {
                MessageBox.Show("No camera found!");
            }
        }

        // ──────────────────────────────────────────
        //  Frame Processing
        // ──────────────────────────────────────────

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();

            if (currentState == ScanState.WaitingForQR)
            {
                string qrText = qrService.ReadQR(frame);
                if (!string.IsNullOrEmpty(qrText))
                {
                    scannedEmployeeId = qrText;
                    scannedEmployee = employeeRepo.GetEmployee(scannedEmployeeId);

                    if (scannedEmployee != null)
                    {
                        currentState = ScanState.WaitingForBlink;
                        string mode = isScanningIn ? "IN" : "OUT";
                        voiceService.Speak($"QR code detected. Please blink your eyes to mark {mode}.");
                        this.Invoke(new Action(() =>
                        {
                            lblStatus.Text = $"Welcome {scannedEmployee.FullName}. Please blink.";
                            lblStatus.ForeColor = Color.Yellow;
                            lblEmployeeName.Text = scannedEmployee.FullName;
                            lblDepartment.Text = scannedEmployee.Department;
                        }));
                    }
                }
            }
            else if (currentState == ScanState.WaitingForBlink)
            {
                using (Mat matFrame = BitmapConverter.ToMat(frame))
                {
                    if (faceService.DetectBlink(matFrame))
                    {
                        currentState = ScanState.VerifyingFace;
                        voiceService.Speak("Blink detected. Verifying face.");
                        this.Invoke(new Action(() =>
                        {
                            lblStatus.Text = "Verifying Face...";
                            lblStatus.ForeColor = Color.Yellow;
                        }));
                    }
                }
            }
            else if (currentState == ScanState.VerifyingFace)
            {
                using (Mat matFrame = BitmapConverter.ToMat(frame))
                using (Mat grayFrame = new Mat())
                {
                    Cv2.CvtColor(matFrame, grayFrame, ColorConversionCodes.BGR2GRAY);
                    string modelPath = Path.Combine(Application.StartupPath, "trained_models", "face_model.xml");

                    string recognizedEmployeeId = faceService.RecognizeFaceById(grayFrame, modelPath, out double confidence);

                    bool isVerified = !string.IsNullOrEmpty(recognizedEmployeeId)
                                     && recognizedEmployeeId.Trim().Equals(scannedEmployeeId.Trim(), StringComparison.OrdinalIgnoreCase);

                    string resultMsg;
                    if (isVerified)
                    {
                        // Mark IN or OUT depending on mode
                        resultMsg = isScanningIn
                            ? attendanceRepo.MarkInTime(scannedEmployeeId)
                            : attendanceRepo.MarkOutTime(scannedEmployeeId);

                        voiceService.Speak(isScanningIn ? "Entry time marked successfully." : "Exit time marked successfully.");

                        this.Invoke(new Action(() =>
                        {
                            lblStatus.Text = resultMsg;
                            lblStatus.ForeColor = Color.LimeGreen;

                            // Update in-panel time display from DB
                            UpdateEmployeeTimePanel(scannedEmployeeId);

                            // Refresh the log grid (update existing row, don't add duplicate)
                            RefreshLog();
                        }));
                    }
                    else
                    {
                        resultMsg = "Unauthorized Access!";
                        voiceService.Speak("Unauthorized access detected.");

                        this.Invoke(new Action(() =>
                        {
                            lblStatus.Text = resultMsg;
                            lblStatus.ForeColor = Color.Crimson;
                        }));

                        string unauthDir = Path.Combine(Application.StartupPath, "unauthorized");
                        if (!Directory.Exists(unauthDir)) Directory.CreateDirectory(unauthDir);
                        string imgPath = Path.Combine(unauthDir, $"{DateTime.Now.Ticks}.jpg");
                        frame.Save(imgPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                        unauthorizedRepo.LogUnauthorizedAttempt(imgPath, "Face Mismatch after QR");
                    }

                    currentState = ScanState.Completed;

                    // Auto-reset after 3 seconds for next scan
                    Task.Delay(3000).ContinueWith(t =>
                    {
                        currentState = ScanState.WaitingForQR;
                        this.Invoke(new Action(ResetScanUI));
                    });
                }
            }

            if (picScanner.IsHandleCreated)
            {
                try { picScanner.Image = frame; } catch { }
            }
        }

        // ──────────────────────────────────────────
        //  Log Grid — ONE row per employee, updated in-place
        // ──────────────────────────────────────────

        private void RefreshLog()
        {
            List<Attendance> records = attendanceRepo.GetTodaysAttendance();

            // Build a dictionary keyed by EmployeeId so each appears once
            Dictionary<string, Attendance> byEmployee = new Dictionary<string, Attendance>();
            foreach (var rec in records)
            {
                // GetTodaysAttendance orders by id DESC, so first hit is latest; keep it
                if (!byEmployee.ContainsKey(rec.EmployeeId))
                    byEmployee[rec.EmployeeId] = rec;
            }

            dgvLog.Rows.Clear();

            foreach (var rec in byEmployee.Values)
            {
                string inDisplay  = rec.InTime.HasValue  ? DateTime.Today.Add(rec.InTime.Value).ToString("hh:mm tt")  : "---";
                string outDisplay = rec.OutTime.HasValue ? DateTime.Today.Add(rec.OutTime.Value).ToString("hh:mm tt") : "---";

                dgvLog.Rows.Add(
                    rec.EmployeeId,
                    rec.EmployeeName,
                    inDisplay,
                    outDisplay,
                    rec.HoursWorked,
                    rec.AttendanceStatus
                );

                // Color the row based on whether checkout is done
                int rowIdx = dgvLog.Rows.Count - 1;
                if (rec.OutTime.HasValue)
                    dgvLog.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.LightGreen;
            }
        }

        private void UpdateEmployeeTimePanel(string employeeId)
        {
            // Fetch latest record for this employee from DB and update sidebar labels
            var records = attendanceRepo.GetTodaysAttendance();
            foreach (var rec in records)
            {
                if (rec.EmployeeId == employeeId)
                {
                    lblInTimeVal.Text  = rec.InTime.HasValue  ? DateTime.Today.Add(rec.InTime.Value).ToString("hh:mm tt")  : "---";
                    lblOutTimeVal.Text = rec.OutTime.HasValue ? DateTime.Today.Add(rec.OutTime.Value).ToString("hh:mm tt") : "---";
                    lblHoursVal.Text   = rec.HoursWorked;
                    break;
                }
            }
        }

        // ──────────────────────────────────────────
        //  Cleanup
        // ──────────────────────────────────────────

        private void AttendanceScanner_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }
        }
    }
}
