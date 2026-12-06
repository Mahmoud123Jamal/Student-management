using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class AssistantLoginForm : Form
    {
        public AssistantLoginForm()
        {
            InitializeComponent();
        }

        private void AssistantLoginForm_Load(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string assistantName = txtAssistantName.Text.Trim();
            string password = txtPassword.Text;

            if (assistantName.Length == 0 || password.Length == 0)
            {
                lblMessage.Text = "Enter the assistant name and the password.";
                return;
            }

            try
            {
                DataTable assistant = database_queries.ExecuteTable(
                    "SELECT AssistantId, FullName FROM dbo.Assistants WHERE FullName = @FullName AND PasswordHash = @PasswordHash",
                    database_queries.Parameter("@FullName", assistantName),
                    database_queries.Parameter("@PasswordHash", security_helper.HashPassword(password)));

                if (assistant.Rows.Count == 0)
                {
                    lblMessage.Text = "Wrong assistant name or password.";
                    txtPassword.Clear();
                    return;
                }

                int assistantId = Convert.ToInt32(assistant.Rows[0]["AssistantId"]);
                lblMessage.Text = string.Empty;

                using (AssistantDataForm assistantData = new AssistantDataForm(assistantId))
                {
                    Hide();
                    assistantData.ShowDialog();
                    Show();
                }

                txtPassword.Clear();
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not open the assistant data: " + error.Message;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
