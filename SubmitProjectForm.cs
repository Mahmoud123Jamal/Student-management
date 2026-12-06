using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class SubmitProjectForm : Form
    {
        private readonly int studentId;

        public SubmitProjectForm(int studentId)
        {
            InitializeComponent();
            this.studentId = studentId;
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

        private void SubmitProjectForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            lblMessage.Text = string.Empty;
            LoadSubjects();
            LoadSubmissions();
        }

        private void LoadSubjects()
        {
            cmbSubject.Items.Clear();

            DataTable subjects = database_queries.ExecuteTable(
                "SELECT DISTINCT sub.SubjectId, sub.SubjectName " +
                "FROM dbo.Registrations AS rg " +
                "INNER JOIN dbo.Subjects AS sub ON sub.SubjectId = rg.SubjectId " +
                "WHERE rg.StudentId = @StudentId AND rg.TermNumber = @TermNumber " +
                "UNION " +
                "SELECT sub.SubjectId, sub.SubjectName FROM dbo.Subjects AS sub " +
                "INNER JOIN dbo.Students AS st ON st.Department = sub.Department AND st.AcademicYear = sub.AcademicYear " +
                "WHERE st.StudentId = @StudentId AND sub.TermNumber = @TermNumber " +
                "ORDER BY SubjectName",
                database_queries.Parameter("@StudentId", studentId),
                database_queries.Parameter("@TermNumber", AcademicTerm.CurrentTermNumber));

            foreach (DataRow row in subjects.Rows)
            {
                SubjectOption option = new SubjectOption();
                option.SubjectId = Convert.ToInt32(row["SubjectId"]);
                option.SubjectName = row["SubjectName"].ToString();
                cmbSubject.Items.Add(option);
            }

            if (cmbSubject.Items.Count > 0)
            {
                cmbSubject.SelectedIndex = 0;
            }
        }

        private void LoadSubmissions()
        {
            DataTable submissions = database_queries.ExecuteTable(
                "SELECT sub.SubjectName, s.ProjectTitle, CONVERT(NVARCHAR(10), s.SubmittedAt, 120) AS Submitted, " +
                "COALESCE(CAST(s.Grade AS NVARCHAR(5)), N'-') AS Grade " +
                "FROM dbo.Submissions AS s " +
                "INNER JOIN dbo.Subjects AS sub ON sub.SubjectId = s.SubjectId " +
                "WHERE s.StudentId = @StudentId ORDER BY s.SubmittedAt DESC",
                database_queries.Parameter("@StudentId", studentId));

            dgvMySubmissions.AutoGenerateColumns = false;
            dgvMySubmissions.Columns["colMySubmissions1"].DataPropertyName = "SubjectName";
            dgvMySubmissions.Columns["colMySubmissions2"].DataPropertyName = "ProjectTitle";
            dgvMySubmissions.Columns["colMySubmissions3"].DataPropertyName = "Submitted";
            dgvMySubmissions.Columns["colMySubmissions4"].DataPropertyName = "Grade";
            dgvMySubmissions.DataSource = submissions;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose the project file";
                dialog.Filter = "All files (*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = dialog.FileName;
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SubjectOption subject = cmbSubject.SelectedItem as SubjectOption;
            string projectTitle = txtProjectTitle.Text.Trim();
            string filePath = txtFilePath.Text.Trim();

            if (subject == null)
            {
                lblMessage.Text = "Choose the subject.";
                return;
            }

            if (projectTitle.Length == 0)
            {
                lblMessage.Text = "Write the project title.";
                return;
            }

            if (filePath.Length == 0)
            {
                lblMessage.Text = "Choose the project file.";
                return;
            }

            database_queries.ExecuteNonQuery(
                "INSERT INTO dbo.Submissions (StudentId, SubjectId, ProjectTitle, FilePath) " +
                "VALUES (@StudentId, @SubjectId, @ProjectTitle, @FilePath)",
                database_queries.Parameter("@StudentId", studentId),
                database_queries.Parameter("@SubjectId", subject.SubjectId),
                database_queries.Parameter("@ProjectTitle", projectTitle),
                database_queries.Parameter("@FilePath", filePath));

            lblMessage.Text = "Project sent. The doctor will grade it.";
            txtProjectTitle.Clear();
            txtFilePath.Clear();
            LoadSubmissions();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
