using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class StudentLoginForm : Form
    {
        public StudentLoginForm()
        {
            InitializeComponent();
        }

        private void StudentLoginForm_Load(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string studentNumber = txtStudentNumber.Text.Trim();
            string password = txtPassword.Text;

            if (studentNumber.Length == 0 || password.Length == 0)
            {
                lblMessage.Text = "Enter the student number and the password.";
                return;
            }

            int studentId;

            if (!int.TryParse(studentNumber, out studentId))
            {
                lblMessage.Text = "The student number must be a number, for example 2024001.";
                txtPassword.Clear();
                return;
            }

            try
            {
                DataTable student = database_queries.ExecuteTable(
                    "SELECT StudentId, FullName FROM dbo.Students WHERE StudentId = @StudentId AND PasswordHash = @PasswordHash",
                    database_queries.Parameter("@StudentId", studentId),
                    database_queries.Parameter("@PasswordHash", security_helper.HashPassword(password)));

                if (student.Rows.Count == 0)
                {
                    lblMessage.Text = "Wrong student number or password.";
                    txtPassword.Clear();
                    return;
                }

                studentId = Convert.ToInt32(student.Rows[0]["StudentId"]);
                lblMessage.Text = string.Empty;

                using (StudentDataForm studentData = new StudentDataForm(studentId))
                {
                    Hide();
                    studentData.ShowDialog();
                    Show();
                }

                txtPassword.Clear();
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not open the student data: " + error.Message;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
