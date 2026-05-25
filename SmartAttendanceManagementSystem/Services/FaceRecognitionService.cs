using System;
using System.Collections.Generic;
using System.IO;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace SmartAttendanceManagementSystem.Services
{
    public class FaceRecognitionService
    {
        private LBPHFaceRecognizer faceRecognizer;
        private CascadeClassifier faceCascade;

        public FaceRecognitionService()
        {
            string cascadePath = "haarcascade_frontalface_default.xml";
            faceCascade = new CascadeClassifier(cascadePath);
            faceRecognizer = LBPHFaceRecognizer.Create();
        }

        public void TrainModel(string datasetPath, string modelSavePath)
        {
            List<Mat> images = new List<Mat>();
            List<int> labels = new List<int>();

            Dictionary<string, int> employeeToLabel = new Dictionary<string, int>();
            Dictionary<int, string> labelToEmployee = new Dictionary<int, string>();
            int nextLabel = 1;

            string[] imageFiles = Directory.GetFiles(datasetPath, "*.jpg", SearchOption.AllDirectories);

            foreach (var file in imageFiles)
            {
                Mat img = Cv2.ImRead(file, ImreadModes.Grayscale);
                string folderName = new DirectoryInfo(Path.GetDirectoryName(file)).Name;

                if (!employeeToLabel.ContainsKey(folderName))
                {
                    employeeToLabel[folderName] = nextLabel;
                    labelToEmployee[nextLabel] = folderName;
                    nextLabel++;
                }

                images.Add(img);
                labels.Add(employeeToLabel[folderName]);
            }

            if (images.Count > 0)
            {
                faceRecognizer.Train(images, labels);
                faceRecognizer.Save(modelSavePath);

                // Persist the label map so RecognizeFace can reverse-lookup EmployeeId
                string mapPath = Path.ChangeExtension(modelSavePath, ".map.txt");
                var lines = new List<string>();
                foreach (var kv in labelToEmployee)
                    lines.Add($"{kv.Key}={kv.Value}");
                File.WriteAllLines(mapPath, lines);
            }
        }

       <summary>
       </summary>


        public string RecognizeFaceById(Mat grayscaleFrame, string modelPath, out double confidence)
        {
            confidence = double.MaxValue;

            if (!File.Exists(modelPath))
                return null;

            // Load label -> EmployeeId map
            string mapPath = Path.ChangeExtension(modelPath, ".map.txt");
            Dictionary<int, string> labelMap = new Dictionary<int, string>();
            if (File.Exists(mapPath))
            {
                foreach (var line in File.ReadAllLines(mapPath))
                {
                    var parts = line.Split('=');
                    if (parts.Length == 2 && int.TryParse(parts[0], out int numLabel))
                        labelMap[numLabel] = parts[1];
                }
            }

            faceRecognizer.Read(modelPath);

            Rect[] faces = faceCascade.DetectMultiScale(grayscaleFrame, 1.2, 5);
            if (faces.Length > 0)
            {
                Mat faceRegion = new Mat(grayscaleFrame, faces[0]);
                Cv2.Resize(faceRegion, faceRegion, new OpenCvSharp.Size(200, 200));

                int label;
                faceRecognizer.Predict(faceRegion, out label, out confidence);

                // LBPH: lower confidence = better match. <= 80 is a good threshold.
                if (confidence <= 80.0 && labelMap.ContainsKey(label))
                    return labelMap[label];
            }

            return null;
        }

        // Legacy stub kept to avoid breaking any other references
        public int RecognizeFace(Mat grayscaleFrame, string modelPath, out double confidence)
        {
            RecognizeFaceById(grayscaleFrame, modelPath, out confidence);
            return -1;
        }

        public bool DetectBlink(Mat frame)
        {
            
            return true;
        }
    }
}
