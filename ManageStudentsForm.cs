using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class ManageStudentsForm : Form
    {
        public ManageStudentsForm()
        {
            InitializeComponent();
        }

        private void ManageStudentsForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            cmbDepartment.Items.AddRange(Departments.All);
            cmbYear.Items.AddRange(new object[] { "1", "2", "3", "4" });
            lblMessage.Text = string.Empty;

            dgvStudents.AutoGenerateColumns = false;
            dgvStudents.Columns["colStudents1"].DataPropertyName = "StudentId";
            dgvStudents.Columns["colStudents2"].DataPropertyName = "FullName";
            dgvStudents.Columns["colStudents3"].DataPropertyName = "Department";
            dgvStudents.Columns["colStudents4"].DataPropertyName = "YearName";
            dgvStudents.Columns["colStudents5"].DataPropertyName = "Gpa";

            LoadStudents(string.Empty);
        }

        private void LoadStudents(string search)
        {
            DataTable students = database_queries.ExecuteTable(
                "SELECT StudentId, FullName, Department, " +
                "CASE AcademicYear WHEN 1 THEN 'First' WHEN 2 THEN 'Second' WHEN 3 THEN 'Third' ELSE 'Fourth' END AS YearName, " +
                "Gpa FROM dbo.StudentGradeSummary " +
                "WHERE (@Search = N'' OR FullName LIKE N'%' + @Search + N'%' OR CAST(StudentId AS NVARCHAR(20)) LIKE N'%' + @Search + N'%') " +
                "ORDER BY StudentId",
                database_queries.Parameter("@Search", search));

            dgvStudents.DataSource = students;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadStudents(txtSearch.Text.Trim());
            lblMessage.Text = string.Empty;
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadStudents(string.Empty);
            lblMessage.Text = string.Empty;
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
            txtStudentNumber.Text = row.Cells["colStudents1"].Value.ToString();
            txtFullName.Text = row.Cells["colStudents2"].Value.ToString();
            cmbDepartment.SelectedItem = row.Cells["colStudents3"].Value.ToString();

            string yearName = row.Cells["colStudents4"].Value.ToString();
            switch (yearName)
            {
                case "First": cmbYear.SelectedItem = "1"; break;
                case "Second": cmbYear.SelectedItem = "2"; break;
                case "Third": cmbYear.SelectedItem = "3"; break;
                default: cmbYear.SelectedItem = "4"; break;
            }

            txtPassword.Clear();
            lblMessage.Text = string.Empty;
        }

        private bool ReadFields(out int studentNumber, out string fullName, out string department, out int academicYear)
        {
            fullName = txtFullName.Text.Trim();
            department = cmbDepartment.SelectedItem == null ? string.Empty : cmbDepartment.SelectedItem.ToString();
            academicYear = cmbYear.SelectedItem == null ? 0 : Convert.ToInt32(cmbYear.SelectedItem.ToString());

            if (!int.TryParse(txtStudentNumber.Text.Trim(), out studentNumber) || studentNumber <= 0)
            {
                lblMessage.Text = "The student number must be a number, for example 2024001.";
                return false;
            }

            if (fullName.Length == 0)
            {
                lblMessage.Text = "Enter the student name.";
                return false;
            }

            if (department.Length == 0)
            {
                lblMessage.Text = "Choose the department.";
                return false;
            }

            if (academicYear == 0)
            {
                lblMessage.Text = "Choose the year.";
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int studentNumber;
            string fullName;
            string department;
            int academicYear;

            if (!ReadFields(out studentNumber, out fullName, out department, out academicYear))
            {
                return;
            }

            object exists = database_queries.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Students WHERE StudentId = @StudentId",
                database_queries.Parameter("@StudentId", studentNumber));

            if (Convert.ToInt32(exists) > 0)
            {
                lblMessage.Text = "This student number already exists.";
                return;
            }

            string password = txtPassword.Text.Length == 0 ? "123456" : txtPassword.Text;

            database_queries.ExecuteNonQuery(
                "INSERT INTO dbo.Students (StudentId, FullName, Department, AcademicYear, PasswordHash) " +
                "VALUES (@StudentId, @FullName, @Department, @AcademicYear, @PasswordHash)",
                database_queries.Parameter("@StudentId", studentNumber),
                database_queries.Parameter("@FullName", fullName),
                database_queries.Parameter("@Department", department),
                database_queries.Parameter("@AcademicYear", academicYear),
                database_queries.Parameter("@PasswordHash", security_helper.HashPassword(password)));

            lblMessage.Text = "Student " + studentNumber + " added.";
            LoadStudents(txtSearch.Text.Trim());
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int studentNumber;
            string fullName;
            string department;
            int academicYear;

            if (!ReadFields(out studentNumber, out fullName, out department, out academicYear))
            {
                return;
            }

            int changed = database_queries.ExecuteNonQuery(
                "UPDATE dbo.Students SET FullName = @FullName, Department = @Department, AcademicYear = @AcademicYear " +
                "WHERE StudentId = @StudentId",
                database_queries.Parameter("@FullName", fullName),
                database_queries.Parameter("@Department", department),
                database_queries.Parameter("@AcademicYear", academicYear),
                database_queries.Parameter("@StudentId", studentNumber));

            if (changed == 0)
            {
                lblMessage.Text = "No student with this number.";
                return;
            }

            if (txtPassword.Text.Length > 0)
            {
                database_queries.ExecuteNonQuery(
                    "UPDATE dbo.Students SET PasswordHash = @PasswordHash WHERE StudentId = @StudentId",
                    database_queries.Parameter("@PasswordHash", security_helper.HashPassword(txtPassword.Text)),
                    database_queries.Parameter("@StudentId", studentNumber));
            }

            lblMessage.Text = "Student " + studentNumber + " updated.";
            LoadStudents(txtSearch.Text.Trim());
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int studentNumber;
            if (!int.TryParse(txtStudentNumber.Text.Trim(), out studentNumber))
            {
                lblMessage.Text = "Choose a student from the list first.";
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete student " + studentNumber + " and all his registrations and results?",
                "Delete student", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            int deleted = database_queries.ExecuteNonQuery(
                "DELETE FROM dbo.Students WHERE StudentId = @StudentId",
                database_queries.Parameter("@StudentId", studentNumber));

            lblMessage.Text = deleted == 0 ? "No student with this number." : "Student " + studentNumber + " deleted.";
            LoadStudents(txtSearch.Text.Trim());
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtStudentNumber.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cmbDepartment.SelectedIndex = -1;
            cmbYear.SelectedIndex = -1;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
