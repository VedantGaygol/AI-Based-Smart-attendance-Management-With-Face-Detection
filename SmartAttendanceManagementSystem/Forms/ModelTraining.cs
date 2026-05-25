using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartAttendanceManagementSystem.Services;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class ModelTraining : Form
    {
        private FaceRecognitionService faceService;

        public ModelTraining()
        {
            InitializeComponent();
            faceService = new FaceRecognitionService();
        }

        private async void btnTrain_Click(object sender, EventArgs e)
        {
            string datasetPath = Path.Combine(Application.StartupPath, "datasets");
            string modelDir = Path.Combine(Application.StartupPath, "trained_models");
            
            if (!Directory.Exists(datasetPath) || Directory.GetDirectories(datasetPath).Length == 0)
            {
                MessageBox.Show("No dataset found! Please capture employee images first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Directory.Exists(modelDir))
            {
                Directory.CreateDirectory(modelDir);
            }

            string modelSavePath = Path.Combine(modelDir, "face_model.xml");

            btnTrain.Enabled = false;
            lblStatus.Text = "Training in progress... Please wait.";
            progressBar.Style = ProgressBarStyle.Marquee;

            await Task.Run(() =>
            {
                try
                {
                    faceService.TrainModel(datasetPath, modelSavePath);
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() => MessageBox.Show("Error during training: " + ex.Message)));
                }
            });

            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Value = 100;
            lblStatus.Text = "Training Complete!";
            btnTrain.Enabled = true;

            MessageBox.Show("Model trained and saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
