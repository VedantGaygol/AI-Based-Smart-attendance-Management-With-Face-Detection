CREATE DATABASE IF NOT EXISTS smart_attendance_db;
USE smart_attendance_db;

CREATE TABLE admins (
    admin_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE employees (
    employee_id VARCHAR(50) PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    department VARCHAR(50),
    phone_number VARCHAR(20),
    email VARCHAR(100),
    address TEXT,
    joining_date DATE,
    employee_photo VARCHAR(255),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE attendance (
    id INT AUTO_INCREMENT PRIMARY KEY,
    employee_id VARCHAR(50) NOT NULL,
    attendance_date DATE NOT NULL,
    in_time TIME,
    out_time TIME,
    attendance_status ENUM('Present', 'Absent', 'Late', 'Half Day') DEFAULT 'Present',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (employee_id) REFERENCES employees(employee_id) ON DELETE CASCADE
);

CREATE TABLE unauthorized_logs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    image_path VARCHAR(255) NOT NULL,
    reason VARCHAR(255) NOT NULL,
    detected_time TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE settings (
    id INT AUTO_INCREMENT PRIMARY KEY,
    camera_index INT DEFAULT 0,
    voice_enabled BOOLEAN DEFAULT TRUE,
    theme_mode VARCHAR(20) DEFAULT 'Dark'
);

-- Insert default admin (password: admin123, remember to hash in production)
INSERT INTO admins (username, password) VALUES ('admin', 'admin123');

-- Insert default settings
INSERT INTO settings (camera_index, voice_enabled, theme_mode) VALUES (0, TRUE, 'Dark');
