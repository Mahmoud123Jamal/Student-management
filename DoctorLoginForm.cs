
using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class DoctorLoginForm : Form
    {
        public DoctorLoginForm()
        {
            InitializeComponent();
        }

        private void DoctorLoginForm_Load(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string doctorName = txtDoctorName.Text.Trim();
            string password = txtPassword.Text;

            if (doctorName.Length == 0 || password.Length == 0)
            {
                lblMessage.Text = "Enter the doctor name and the password.";
                return;
            }

            DataTable doctor = database_queries.ExecuteTable(
                "SELECT DoctorId, FullName FROM dbo.Doctors WHERE FullName = @FullName AND PasswordHash = @PasswordHash",
                database_queries.Parameter("@FullName", doctorName),
                database_queries.Parameter("@PasswordHash", security_helper.HashPassword(password)));

            if (doctor.Rows.Count == 0)
            {
                lblMessage.Text = "Wrong doctor name or password.";
                txtPassword.Clear();
                return;
            }

            int doctorId = Convert.ToInt32(doctor.Rows[0]["DoctorId"]);
            lblMessage.Text = string.Empty;

            using (SubmissionsGradingForm submissions = new SubmissionsGradingForm(doctorId))
            {
                Hide();
                submissions.ShowDialog();
                Show();
            }

            txtPassword.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
