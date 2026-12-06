using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class CourseRegistrationForm : Form
    {
        private readonly int studentId;
        private string department = string.Empty;
        private int academicYear;
        private decimal hourLimit = AcademicTerm.NormalHourLimit;

        public CourseRegistrationForm(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
        }

        /// <summary>One subject in the list, so the hours travel with the row.</summary>
        private class SubjectOption
        {
            public int SubjectId;
            public string SubjectName;
            public int CreditHours;
            public string DoctorName;

            public override string ToString()
            {
                string doctor = DoctorName.Length == 0 ? "no doctor yet" : "Dr. " + DoctorName;
                return SubjectName + " (" + CreditHours + " hours) - " + doctor;
            }
        }

        private void CourseRegistrationForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            lblMessage.Text = string.Empty;
            LoadStudent();
            LoadSubjects();
            UpdateSelectedHours();
        }

        private void LoadStudent()
        {
            DataTable student = database_queries.ExecuteTable(
                "SELECT s.StudentId, s.FullName, s.Department, s.AcademicYear, g.Gpa " +
                "FROM dbo.Students AS s " +
                "LEFT JOIN dbo.StudentGradeSummary AS g ON g.StudentId = s.StudentId " +
                "WHERE s.StudentId = @StudentId",
                database_queries.Parameter("@StudentId", studentId));

            if (student.Rows.Count == 0)
            {
                lblMessage.Text = "Student not found.";
                btnSave.Enabled = false;
                return;
            }

            DataRow row = student.Rows[0];
            department = row["Department"].ToString();
            academicYear = Convert.ToInt32(row["AcademicYear"]);
            decimal gpa = row["Gpa"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Gpa"]);

            hourLimit = gpa < AcademicTerm.LowGpaThreshold
                ? AcademicTerm.ReducedHourLimit
                : AcademicTerm.NormalHourLimit;

            lblStudent.Text = row["FullName"] + " - " + row["StudentId"];
            lblLimit.Text = "Maximum " + hourLimit + " hours this term (" + AcademicTerm.CurrentTermName + ")";
        }

        private void LoadSubjects()
        {
            lstSubjects.Items.Clear();

            DataTable subjects = database_queries.ExecuteTable(
                "SELECT sub.SubjectId, sub.SubjectName, sub.CreditHours, d.FullName AS DoctorName " +
                "FROM dbo.Subjects AS sub " +
                "LEFT JOIN dbo.Doctors AS d ON d.DoctorId = sub.DoctorId " +
                "WHERE sub.Department = @Department AND sub.AcademicYear = @AcademicYear AND sub.TermNumber = @TermNumber " +
                "AND NOT EXISTS (SELECT 1 FROM dbo.Results AS r WHERE r.StudentId = @StudentId AND r.SubjectId = sub.SubjectId AND r.IsPassed = 1) " +
                "AND NOT EXISTS (SELECT 1 FROM dbo.Registrations AS rg WHERE rg.StudentId = @StudentId AND rg.SubjectId = sub.SubjectId " +
                "                AND rg.AcademicYear = @AcademicYear AND rg.TermNumber = @TermNumber) " +
                "ORDER BY sub.SubjectName",
                database_queries.Parameter("@Department", department),
                database_queries.Parameter("@AcademicYear", academicYear),
                database_queries.Parameter("@TermNumber", AcademicTerm.CurrentTermNumber),
                database_queries.Parameter("@StudentId", studentId));

            foreach (DataRow row in subjects.Rows)
            {
                SubjectOption option = new SubjectOption();
                option.SubjectId = Convert.ToInt32(row["SubjectId"]);
                option.SubjectName = row["SubjectName"].ToString();
                option.CreditHours = Convert.ToInt32(row["CreditHours"]);
                option.DoctorName = row["DoctorName"] == DBNull.Value ? string.Empty : row["DoctorName"].ToString();
                lstSubjects.Items.Add(option);
            }

            if (lstSubjects.Items.Count == 0)
            {
                lblMessage.Text = "No subjects left to register in " + AcademicTerm.CurrentTermName + ".";
            }
        }

        private int SelectedHours()
        {
            int hours = 0;

            foreach (object item in lstSubjects.CheckedItems)
            {
                SubjectOption option = item as SubjectOption;
                if (option != null)
                {
                    hours += option.CreditHours;
                }
            }

            return hours;
        }

        private void UpdateSelectedHours()
        {
            lblHours.Text = "Selected: " + SelectedHours() + " hours of " + hourLimit;
        }

        private void lstSubjects_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            SubjectOption option = lstSubjects.Items[e.Index] as SubjectOption;
            if (option == null)
            {
                return;
            }

            int hours = SelectedHours();
            hours += e.NewValue == CheckState.Checked ? option.CreditHours : -option.CreditHours;
            lblHours.Text = "Selected: " + hours + " hours of " + hourLimit;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            List<SubjectOption> chosen = new List<SubjectOption>();

            foreach (object item in lstSubjects.CheckedItems)
            {
                SubjectOption option = item as SubjectOption;
                if (option != null)
                {
                    chosen.Add(option);
                }
            }

            if (chosen.Count == 0)
            {
                lblMessage.Text = "Tick at least one subject.";
                return;
            }

            int hours = SelectedHours();
            if (hours > hourLimit)
            {
                lblMessage.Text = "You chose " + hours + " hours. The limit is " + hourLimit + " hours.";
                return;
            }

            List<int> subjectIds = new List<int>();
            foreach (SubjectOption option in chosen)
            {
                subjectIds.Add(option.SubjectId);
            }

            database_queries.InsertRegistrations(studentId, academicYear, AcademicTerm.CurrentTermNumber, subjectIds);

            lblMessage.Text = "Registered " + chosen.Count + " subjects (" + hours + " hours).";
            LoadSubjects();
            UpdateSelectedHours();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
