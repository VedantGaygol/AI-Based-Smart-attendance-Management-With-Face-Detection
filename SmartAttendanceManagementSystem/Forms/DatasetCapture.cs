using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using SmartAttendanceManagementSystem.Database;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class DatasetCapture : Form
    {
        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;
        private EmployeeRepository employeeRepo;
        private CascadeClassifier faceCascade;

        private bool isCapturing = false;
        private int captureCount = 0;
        private string currentEmployeeId = "";
        private string saveDirectory = "";

        public DatasetCapture()
        {
            InitializeComponent();
            employeeRepo = new EmployeeRepository();
            faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");
            LoadEmployees();
            LoadCameras();
        }

        private void LoadEmployees()
        {
            cmbEmployees.DataSource = employeeRepo.GetAllEmployees();
            cmbEmployees.DisplayMember = "FullName";
            cmbEmployees.ValueMember = "EmployeeId";
        }

        private void LoadCameras()
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            foreach (FilterInfo device in videoDevices)
            {
                cmbCameras.Items.Add(device.Name);
            }
            if (cmbCameras.Items.Count > 0)
                cmbCameras.SelectedIndex = 0;
        }

        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            if (cmbCameras.SelectedIndex >= 0)
            {
                videoSource = new VideoCaptureDevice(videoDevices[cmbCameras.SelectedIndex].MonikerString);
                videoSource.NewFrame += VideoSource_NewFrame;
                videoSource.Start();
            }
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();
            
            if (isCapturing && captureCount < 100)
            {
                // Detect Face and Save
                using (Mat matFrame = BitmapConverter.ToMat(frame))
                using (Mat grayFrame = new Mat())
                {
                    Cv2.CvtColor(matFrame, grayFrame, ColorConversionCodes.BGR2GRAY);
                    Rect[] faces = faceCascade.DetectMultiScale(grayFrame, 1.2, 5);
                    
                    if (faces.Length > 0)
                    {
                        Rect faceRect = faces[0];
                        Mat faceMat = new Mat(grayFrame, faceRect);
                        Cv2.Resize(faceMat, faceMat, new OpenCvSharp.Size(200, 200));

                        string filename = Path.Combine(saveDirectory, $"{captureCount + 1}.jpg");
                        faceMat.SaveImage(filename);
                        
                        captureCount++;
                        
                        this.Invoke(new MethodInvoker(delegate {
                            lblProgress.Text = $"Captured: {captureCount}/100";
                            progressBar.Value = captureCount;
                            
                            if (captureCount >= 100)
                            {
                                isCapturing = false;
                                MessageBox.Show("Dataset Captured Successfully!");
                            }
                        }));
                    }
                    
                    // Draw rectangle around face
                    foreach (var face in faces)
                    {
                        Cv2.Rectangle(matFrame, face, Scalar.Green, 2);
                    }
                    
                    Bitmap displayFrame = BitmapConverter.ToBitmap(matFrame);
                    picCamera.Image = displayFrame;
                    return;
                }
            }

            picCamera.Image = frame;
        }

        private void btnCaptureDataset_Click(object sender, EventArgs e)
        {
            if (cmbEmployees.SelectedValue != null)
            {
                currentEmployeeId = cmbEmployees.SelectedValue.ToString();
                saveDirectory = Path.Combine(Application.StartupPath, "datasets", currentEmployeeId);
                
                if (!Directory.Exists(saveDirectory))
                {
                    Directory.CreateDirectory(saveDirectory);
                }

                captureCount = 0;
                progressBar.Value = 0;
                isCapturing = true;
            }
            else
            {
                MessageBox.Show("Please select an employee.");
            }
        }

        private void DatasetCapture_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
            }
        }
    }
}
