using System;
using System.Drawing;
using System.Windows.Forms;
using SmartAttendanceManagementSystem.Database;

namespace SmartAttendanceManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private AdminRepository adminRepo;

        public LoginForm()
        {
            InitializeComponent();
            adminRepo = new AdminRepository();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.BackColor = Color.FromArgb(30, 20, 40); // Dark Purple
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.None; // Modern borderless
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (adminRepo.ValidateLogin(username, password))
            {
                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
        
        // Allow dragging the borderless form
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        private void LoginForm_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void LoginForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void LoginForm_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
    }
}
