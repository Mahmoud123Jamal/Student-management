using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            lblMessage.Text = string.Empty;
            LoadCounts();
        }

        private void LoadCounts()
        {
            lblSubjectsCount.Text = Count("SELECT COUNT(*) FROM dbo.Subjects");
            lblDoctorsCount.Text = Count("SELECT COUNT(*) FROM dbo.Doctors");
            lblStudentsCount.Text = Count("SELECT COUNT(*) FROM dbo.Students");
            lblAssistantsCount.Text = Count("SELECT COUNT(*) FROM dbo.Assistants");
        }

        private string Count(string sql)
        {
            object value = database_queries.ExecuteScalar(sql);
            return value == null ? "0" : Convert.ToInt32(value).ToString();
        }

        private void OpenScreen(Form screen)
        {
            Hide();
            screen.ShowDialog();
            Show();
            LoadCounts();
        }

        private void btnManageStudents_Click(object sender, EventArgs e)
        {
            OpenScreen(new ManageStudentsForm());
        }

        private void btnManageDoctors_Click(object sender, EventArgs e)
        {
            OpenScreen(new ManageDoctorsForm());
        }

        private void btnManageAssistants_Click(object sender, EventArgs e)
        {
            OpenScreen(new ManageAssistantsForm());
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            OpenScreen(new StatisticsForm());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCounts();
            lblMessage.Text = "Counts refreshed.";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnReturnToStart_Click(object sender, EventArgs e)
        {
            Hide();

            using (StartForm startForm = new StartForm())
            {
                startForm.ShowDialog();
            }

            if (!IsDisposed)
            {
                Close();
            }
        }
    }
}
