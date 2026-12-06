using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class AssistantDataForm : Form
    {
        private readonly int assistantId;

        public AssistantDataForm(int assistantId)
        {
            InitializeComponent();
            this.assistantId = assistantId;
        }

        private void AssistantDataForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            lblMessage.Text = string.Empty;
            LoadAssistant();
        }

        private void LoadAssistant()
        {
            try
            {
                DataTable assistant = database_queries.ExecuteTable(
                    "SELECT a.FullName, a.Department, COALESCE(d.FullName, N'-') AS Supervisor " +
                    "FROM dbo.Assistants AS a " +
                    "LEFT JOIN dbo.Doctors AS d ON d.DoctorId = a.DoctorId " +
                    "WHERE a.AssistantId = @AssistantId",
                    database_queries.Parameter("@AssistantId", assistantId));

                if (assistant.Rows.Count == 0)
                {
                    lblMessage.Text = "Assistant not found.";
                    return;
                }

                DataRow row = assistant.Rows[0];
                string department = row["Department"].ToString();

                lblName.Text = row["FullName"].ToString();
                lblDepartment.Text = department;
                lblSupervisor.Text = row["Supervisor"].ToString();
                lblStudents.Text = StudentsInDepartment(department).ToString();
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not read the assistant data: " + error.Message;
            }
        }

        private int StudentsInDepartment(string department)
        {
            object count = database_queries.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Students WHERE Department = @Department",
                database_queries.Parameter("@Department", department));

            return Convert.ToInt32(count);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
