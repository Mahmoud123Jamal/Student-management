using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class StatisticsForm : Form
    {
        public StatisticsForm()
        {
            InitializeComponent();
        }

        private void StatisticsForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            lblMessage.Text = string.Empty;
            LoadGeneralCounts();
            LoadDoctors();
            LoadStudentsPerYear();
            LoadYearThreeAndFour();
        }

        private string Count(string sql)
        {
            object value = database_queries.ExecuteScalar(sql);
            return value == null ? "0" : Convert.ToInt32(value).ToString();
        }

        private void LoadGeneralCounts()
        {
            lblSubjectsCount.Text = Count("SELECT COUNT(*) FROM dbo.Subjects");
            lblDoctorsCount.Text = Count("SELECT COUNT(*) FROM dbo.Doctors");
            lblAssistantsCount.Text = Count("SELECT COUNT(*) FROM dbo.Assistants");
            lblStudentsCount.Text = Count("SELECT COUNT(*) FROM dbo.Students");
        }

        private void LoadDoctors()
        {
            lblCsDoctorsCount.Text = Count("SELECT COUNT(*) FROM dbo.Doctors WHERE Department = N'" + Departments.ComputerScience + "'");
            lblIsDoctorsCount.Text = Count("SELECT COUNT(*) FROM dbo.Doctors WHERE Department = N'" + Departments.InformationSystems + "'");
            lblSeDoctorsCount.Text = Count("SELECT COUNT(*) FROM dbo.Doctors WHERE Department = N'" + Departments.SoftwareEngineering + "'");
            lblItDoctorsCount.Text = Count("SELECT COUNT(*) FROM dbo.Doctors WHERE Department = N'" + Departments.InformationTechnology + "'");

            DataTable doctors = database_queries.ExecuteTable(
                "SELECT FullName, Department FROM dbo.Doctors ORDER BY Department, FullName");

            dgvDoctors.AutoGenerateColumns = false;
            dgvDoctors.Columns["colDoctors1"].DataPropertyName = "FullName";
            dgvDoctors.Columns["colDoctors2"].DataPropertyName = "Department";
            dgvDoctors.DataSource = doctors;
        }

        private void LoadStudentsPerYear()
        {
            lblFirstYearCount.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 1");
            lblSecondYearCount.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 2");
            lblThirdYearCount.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 3");
            lblFourthYearCount.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 4");
        }

        private void LoadYearThreeAndFour()
        {
            lblBreakCsThird.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 3 AND Department = N'" + Departments.ComputerScience + "'");
            lblBreakCsFourth.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 4 AND Department = N'" + Departments.ComputerScience + "'");
            lblBreakIsThird.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 3 AND Department = N'" + Departments.InformationSystems + "'");
            lblBreakIsFourth.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 4 AND Department = N'" + Departments.InformationSystems + "'");
            lblBreakSeThird.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 3 AND Department = N'" + Departments.SoftwareEngineering + "'");
            lblBreakSeFourth.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 4 AND Department = N'" + Departments.SoftwareEngineering + "'");
            lblBreakItThird.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 3 AND Department = N'" + Departments.InformationTechnology + "'");
            lblBreakItFourth.Text = Count("SELECT COUNT(*) FROM dbo.Students WHERE AcademicYear = 4 AND Department = N'" + Departments.InformationTechnology + "'");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
