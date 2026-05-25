using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class Dashboard : Form
    {
        private Form activeForm = null;

        public Dashboard()
        {
            InitializeComponent();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.BackColor = Color.FromArgb(30, 20, 40); // Dark Purple background
            this.ForeColor = Color.White;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.BackColor = Color.FromArgb(40, 30, 50); // Lighter purple for child forms
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblTitle.Text = childForm.Text;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DashboardHome());
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            OpenChildForm(new EmployeeManagement());
        }

        private void btnScanAttendance_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AttendanceScanner());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Reports());
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SettingsForm());
        }
    }
}
