// StartForm.cs
using System;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            OpenLogin(new LoginForm());
        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            OpenLogin(new DoctorLoginForm());
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            OpenLogin(new StudentLoginForm());
        }

        private void btnAssistant_Click(object sender, EventArgs e)
        {
            OpenLogin(new AssistantLoginForm());
        }

        private void OpenLogin(Form loginScreen)
        {
            Hide();

            using (loginScreen)
            {
                loginScreen.ShowDialog();
            }

            if (!IsDisposed)
            {
                Show();
            }
        }
    }
}
