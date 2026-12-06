using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class StudentDataForm : Form
    {
        private readonly int studentId;

        public StudentDataForm(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
        }

        private void StudentDataForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            lblMessage.Text = string.Empty;
            LoadStudent();
        }

        private void LoadStudent()
        {
            DataTable summary = database_queries.ExecuteTable(
                "SELECT * FROM dbo.StudentGradeSummary WHERE StudentId = @StudentId",
                database_queries.Parameter("@StudentId", studentId));

            if (summary.Rows.Count == 0)
            {
                lblMessage.Text = "Student not found.";
                return;
            }

            DataRow row = summary.Rows[0];
            int academicYear = Convert.ToInt32(row["AcademicYear"]);
            string department = row["Department"].ToString();
            decimal gpa = Convert.ToDecimal(row["Gpa"]);

            lblName.Text = row["FullName"].ToString();
            lblNumber.Text = row["StudentId"].ToString();
            lblDepartment.Text = department;
            lblYear.Text = YearName(academicYear);
            lblGpa.Text = gpa.ToString("0.00");
            lblGrade.Text = GradeName(gpa);
            lblPassed.Text = row["PassedCourses"].ToString();
            lblFailed.Text = row["FailedCourses"].ToString();
            lblRemaining.Text = RemainingCourses(department, Convert.ToInt32(row["GradedCourses"])).ToString();
            lblHours.Text = RegisteredHours() + " of " + HourLimit(gpa) + " hours";
        }

        private int RemainingCourses(string department, int gradedCourses)
        {
            object total = database_queries.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Subjects WHERE Department = @Department",
                database_queries.Parameter("@Department", department));

            int plannedCourses = Convert.ToInt32(total);
            int remaining = plannedCourses - gradedCourses;
            return remaining < 0 ? 0 : remaining;
        }

        private int RegisteredHours()
        {
            object hours = database_queries.ExecuteScalar(
                "SELECT COALESCE(SUM(sub.CreditHours), 0) " +
                "FROM dbo.Registrations AS rg " +
                "INNER JOIN dbo.Subjects AS sub ON sub.SubjectId = rg.SubjectId " +
                "WHERE rg.StudentId = @StudentId AND rg.TermNumber = @TermNumber",
                database_queries.Parameter("@StudentId", studentId),
                database_queries.Parameter("@TermNumber", AcademicTerm.CurrentTermNumber));

            return Convert.ToInt32(hours);
        }

        private static int HourLimit(decimal gpa)
        {
            return gpa < AcademicTerm.LowGpaThreshold
                ? AcademicTerm.ReducedHourLimit
                : AcademicTerm.NormalHourLimit;
        }

        private static string YearName(int academicYear)
        {
            switch (academicYear)
            {
                case 1: return "First year";
                case 2: return "Second year";
                case 3: return "Third year";
                case 4: return "Fourth year";
                default: return academicYear.ToString();
            }
        }

        private static string GradeName(decimal gpa)
        {
            if (gpa >= 3.5m) return "Excellent";
            if (gpa >= 3.0m) return "Very Good";
            if (gpa >= 2.0m) return "Good";
            if (gpa >= 1.0m) return "Pass";
            return "Weak";
        }

        private void btnRegisterCourses_Click(object sender, EventArgs e)
        {
            using (CourseRegistrationForm registration = new CourseRegistrationForm(studentId))
            {
                Hide();
                registration.ShowDialog();
                Show();
            }

            LoadStudent();
        }

        private void btnSubmitProject_Click(object sender, EventArgs e)
        {
            using (SubmitProjectForm submission = new SubmitProjectForm(studentId))
            {
                Hide();
                submission.ShowDialog();
                Show();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
