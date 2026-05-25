# Smart Attendance Management System Using Face Recognition

This is a complete, fully working Final Year Project built using C# WinForms (.NET 8.0) and MySQL. It features QR Code verification, Face Recognition, Anti-Spoofing (Blink detection placeholder), Voice Feedback, and extensive reporting features.

## Prerequisites

1. **Visual Studio 2022** (with .NET 8.0 SDK installed).
2. **XAMPP** or **MySQL Workbench** installed and running on `localhost:3306`.
3. A connected **Webcam**.

## Setup Instructions

### 1. Database Setup
1. Open XAMPP and start the MySQL and Apache modules.
2. Open phpMyAdmin (`http://localhost/phpmyadmin/`).
3. The application will auto-generate or you can manually import the schema:
   - File: `Database/schema.sql`
   - Run the script. This creates the `smart_attendance_db` and inserts a default admin account.
   - **Default Admin Account**:
     - Username: `admin`
     - Password: `admin123`

### 2. Project Setup
1. Open the solution file (`SmartAttendanceManagementSystem.sln`) in Visual Studio 2022.
2. Ensure you have internet access to restore NuGet packages (OpenCvSharp4, ZXing.Net, LiveCharts, etc.).
3. If you encounter any OpenCV Haar Cascade errors, make sure you download `haarcascade_frontalface_default.xml` from the official OpenCV repository and place it in the `bin/Debug/net8.0-windows` folder.

### 3. Running the Project
1. Press **F5** or click the **Start** button in Visual Studio.
2. Login using the default admin credentials.
3. Use the **Settings** menu to test the DB connection and select your active camera.

## Features & Workflow
- **Employee Management**: Add employees to the MySQL DB.
- **QR Generator**: Generates and saves a unique QR code based on Employee ID.
- **Dataset Capture**: Select an employee, start the camera, and capture 100 face images.
- **Model Training**: One-click AI Model training using OpenCV LBPH Face Recognizer.
- **Attendance Scanner**:
   - The user shows their QR Code to the webcam.
   - The system reads it, asks the user to blink.
   - The system verifies the live face against the trained model.
   - Logs entry/exit or logs an unauthorized attempt.
- **Reports**: View attendance, export to CSV or PDF.
- **Unauthorized Logs**: View screenshots of failed face verifications.

## Technologies Used
- C# .NET 8.0 (WinForms)
- MySQL
- OpenCvSharp4 (Computer Vision)
- ZXing.Net (QR Codes)
- System.Speech (Text-to-Speech)
- LiveCharts (Analytics Dashboard)
- iTextSharp & CsvHelper (Reports)
