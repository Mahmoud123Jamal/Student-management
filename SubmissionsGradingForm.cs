using System;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class SubmissionsGradingForm : Form
    {
        private readonly int doctorId;
        private DataTable submissionRows = new DataTable();
        private int selectedStudentId;

        public SubmissionsGradingForm(int doctorId)
        {
            InitializeComponent();
            this.doctorId = doctorId;
        }

        private class SubjectOption
        {
            public int SubjectId;
            public string SubjectName;

            public override string ToString()
            {
                return SubjectName;
            }
        }

        private void SubmissionsGradingForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            lblMessage.Text = string.Empty;
            LoadSubjects();
        }

        private void LoadSubjects()
        {
            cmbSubject.Items.Clear();

            DataTable subjects = database_queries.ExecuteTable(
                "SELECT SubjectId, SubjectName FROM dbo.Subjects WHERE DoctorId = @DoctorId ORDER BY SubjectName",
                database_queries.Parameter("@DoctorId", doctorId));

            foreach (DataRow row in subjects.Rows)
            {
                SubjectOption option = new SubjectOption();
                option.SubjectId = Convert.ToInt32(row["SubjectId"]);
                option.SubjectName = row["SubjectName"].ToString();
                cmbSubject.Items.Add(option);
            }

            if (cmbSubject.Items.Count == 0)
            {
                lblMessage.Text = "You have no subjects yet. The admin can give you one from Manage Doctors.";
                return;
            }

            cmbSubject.SelectedIndex = 0;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            SubjectOption subject = cmbSubject.SelectedItem as SubjectOption;
            if (subject == null)
            {
                lblMessage.Text = "Choose the subject first.";
                return;
            }

            submissionRows = database_queries.ExecuteTable(
                "SELECT s.SubmissionId, s.StudentId, st.FullName, sub.SubjectName, s.ProjectTitle, " +
                "CONVERT(NVARCHAR(10), s.SubmittedAt, 120) AS Submitted, " +
                "COALESCE(CAST(s.Grade AS NVARCHAR(5)), N'-') AS Grade, s.FilePath " +
                "FROM dbo.Submissions AS s " +
                "INNER JOIN dbo.Students AS st ON st.StudentId = s.StudentId " +
                "INNER JOIN dbo.Subjects AS sub ON sub.SubjectId = s.SubjectId " +
                "WHERE s.SubjectId = @SubjectId ORDER BY s.SubmittedAt DESC",
                database_queries.Parameter("@SubjectId", subject.SubjectId));

            dgvSubmissions.AutoGenerateColumns = false;
            dgvSubmissions.Columns["colSubmissions1"].DataPropertyName = "FullName";
            dgvSubmissions.Columns["colSubmissions2"].DataPropertyName = "SubjectName";
            dgvSubmissions.Columns["colSubmissions3"].DataPropertyName = "ProjectTitle";
            dgvSubmissions.Columns["colSubmissions4"].DataPropertyName = "Submitted";
            dgvSubmissions.Columns["colSubmissions5"].DataPropertyName = "Grade";
            dgvSubmissions.DataSource = submissionRows;

            lblMessage.Text = submissionRows.Rows.Count == 0
                ? "No submissions for this subject yet."
                : submissionRows.Rows.Count + " submissions loaded.";
        }

        private void dgvSubmissions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= submissionRows.Rows.Count)
            {
                return;
            }

            DataRow row = submissionRows.Rows[e.RowIndex];
            selectedStudentId = Convert.ToInt32(row["StudentId"]);

            string grade = row["Grade"].ToString();
            txtGrade.Text = grade == "-" ? string.Empty : grade;

            LoadMarks();
        }

        private void LoadMarks()
        {
            SubjectOption subject = cmbSubject.SelectedItem as SubjectOption;
            if (subject == null || selectedStudentId == 0)
            {
                return;
            }

            DataTable marks = database_queries.ExecuteTable(
                "SELECT MidtermScore, PracticalScore, FinalScore FROM dbo.Results " +
                "WHERE StudentId = @StudentId AND SubjectId = @SubjectId",
                database_queries.Parameter("@StudentId", selectedStudentId),
                database_queries.Parameter("@SubjectId", subject.SubjectId));

            if (marks.Rows.Count == 0)
            {
                txtMidterm.Clear();
                txtPractical.Clear();
                txtFinal.Clear();
                return;
            }

            DataRow row = marks.Rows[0];
            txtMidterm.Text = row["MidtermScore"].ToString();
            txtPractical.Text = row["PracticalScore"].ToString();
            txtFinal.Text = row["FinalScore"].ToString();
        }

        private void btnSaveGrade_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                lblMessage.Text = "Choose a submission from the list first.";
                return;
            }

            int grade;
            if (!int.TryParse(txtGrade.Text.Trim(), out grade) || grade < 0 || grade > 100)
            {
                lblMessage.Text = "The project grade must be a number from 0 to 100.";
                return;
            }

            database_queries.ExecuteNonQuery(
                "UPDATE dbo.Submissions SET Grade = @Grade, GradedAt = GETDATE(), GradedByDoctorId = @DoctorId " +
                "WHERE StudentId = @StudentId AND SubjectId = @SubjectId AND Grade IS NULL",
                database_queries.Parameter("@Grade", grade),
                database_queries.Parameter("@DoctorId", doctorId),
                database_queries.Parameter("@StudentId", selectedStudentId),
                database_queries.Parameter("@SubjectId", ((SubjectOption)cmbSubject.SelectedItem).SubjectId));

            lblMessage.Text = "Project grade saved: " + grade + ".";
            btnLoad_Click(sender, e);
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                lblMessage.Text = "Choose a submission from the list first.";
                return;
            }

            DataGridViewRow row = dgvSubmissions.CurrentRow;
            if (row == null)
            {
                return;
            }

            string filePath = submissionRows.Rows[row.Index]["FilePath"].ToString();

            try
            {
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (Exception)
            {
                lblMessage.Text = "The file was not found on this computer: " + filePath;
            }
        }

        private void btnSaveMarks_Click(object sender, EventArgs e)
        {
            SubjectOption subject = cmbSubject.SelectedItem as SubjectOption;

            if (subject == null || selectedStudentId == 0)
            {
                lblMessage.Text = "Choose a submission from the list first.";
                return;
            }

            int midterm;
            int practical;
            int final;

            if (!int.TryParse(txtMidterm.Text.Trim(), out midterm) || midterm < 0 || midterm > 20)
            {
                lblMessage.Text = "The midterm mark must be a number from 0 to 20.";
                return;
            }

            if (!int.TryParse(txtPractical.Text.Trim(), out practical) || practical < 0 || practical > 20)
            {
                lblMessage.Text = "The practical mark must be a number from 0 to 20.";
                return;
            }

            if (!int.TryParse(txtFinal.Text.Trim(), out final) || final < 0 || final > 60)
            {
                lblMessage.Text = "The final mark must be a number from 0 to 60.";
                return;
            }

            DataTable subjectRow = database_queries.ExecuteTable(
                "SELECT AcademicYear, TermNumber FROM dbo.Subjects WHERE SubjectId = @SubjectId",
                database_queries.Parameter("@SubjectId", subject.SubjectId));

            int academicYear = Convert.ToInt32(subjectRow.Rows[0]["AcademicYear"]);
            int termNumber = Convert.ToInt32(subjectRow.Rows[0]["TermNumber"]);

            database_queries.ExecuteNonQuery(
                "IF EXISTS (SELECT 1 FROM dbo.Results WHERE StudentId = @StudentId AND SubjectId = @SubjectId) " +
                "    UPDATE dbo.Results SET MidtermScore = @Midterm, PracticalScore = @Practical, " +
                "           FinalScore = @Final, RecordedAt = GETDATE() " +
                "    WHERE StudentId = @StudentId AND SubjectId = @SubjectId " +
                "ELSE " +
                "    INSERT INTO dbo.Results (StudentId, SubjectId, AcademicYear, TermNumber, MidtermScore, PracticalScore, FinalScore) " +
                "    VALUES (@StudentId, @SubjectId, @AcademicYear, @TermNumber, @Midterm, @Practical, @Final)",
                database_queries.Parameter("@StudentId", selectedStudentId),
                database_queries.Parameter("@SubjectId", subject.SubjectId),
                database_queries.Parameter("@AcademicYear", academicYear),
                database_queries.Parameter("@TermNumber", termNumber),
                database_queries.Parameter("@Midterm", midterm),
                database_queries.Parameter("@Practical", practical),
                database_queries.Parameter("@Final", final));

            int total = midterm + practical + final;
            string passed = final >= 30 && total >= 50 ? "passed" : "failed";
            lblMessage.Text = "Marks saved. Total " + total + " of 100, " + passed + ".";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
