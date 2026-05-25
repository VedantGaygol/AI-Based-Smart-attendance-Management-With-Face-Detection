using System;
using System.Drawing;
using System.Windows.Forms;
using SmartAttendanceManagementSystem.Database;
using SmartAttendanceManagementSystem.Models;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class EmployeeManagement : Form
    {
        private EmployeeRepository employeeRepo;

        public EmployeeManagement()
        {
            InitializeComponent();
            employeeRepo = new EmployeeRepository();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            dgvEmployees.DataSource = employeeRepo.GetAllEmployees();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var emp = new Employee
            {
                EmployeeId = txtEmployeeId.Text,
                FullName = txtFullName.Text,
                Department = txtDepartment.Text,
                PhoneNumber = txtPhone.Text,
                Email = txtEmail.Text,
                Address = txtAddress.Text,
                JoiningDate = dtpJoiningDate.Value,
                EmployeePhoto = "default.jpg" // Placeholder until file selection is added
            };

            employeeRepo.AddEmployee(emp);
            MessageBox.Show("Employee added successfully!");
            LoadEmployees();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEmployeeId.Text))
            {
                employeeRepo.DeleteEmployee(txtEmployeeId.Text);
                MessageBox.Show("Employee deleted successfully!");
                LoadEmployees();
                ClearFields();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnGenerateQR_Click(object sender, EventArgs e)
        {
            var qrForm = new QRGeneratorForm();
            qrForm.ShowDialog();
        }

        private void btnCaptureFace_Click(object sender, EventArgs e)
        {
            var captureForm = new DatasetCapture();
            captureForm.ShowDialog();
        }

        private void btnTrainModel_Click(object sender, EventArgs e)
        {
            var trainForm = new ModelTraining();
            trainForm.ShowDialog();
        }

        private void ClearFields()
        {
            txtEmployeeId.Clear();
            txtFullName.Clear();
            txtDepartment.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            dtpJoiningDate.Value = DateTime.Now;
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];
                txtEmployeeId.Text = row.Cells["EmployeeId"].Value?.ToString();
                txtFullName.Text = row.Cells["FullName"].Value?.ToString();
                txtDepartment.Text = row.Cells["Department"].Value?.ToString();
                txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
                if (row.Cells["JoiningDate"].Value != null)
                {
                    dtpJoiningDate.Value = Convert.ToDateTime(row.Cells["JoiningDate"].Value);
                }
            }
        }
    }
}
