using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            lblMessage.Text = string.Empty;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                lblMessage.Text = "Enter the username and the password.";
                return;
            }

            DataTable account = database_queries.ExecuteTable(
                "SELECT UserId, FullName FROM dbo.Users WHERE Username = @Username AND PasswordHash = @PasswordHash",
                database_queries.Parameter("@Username", username),
                database_queries.Parameter("@PasswordHash", security_helper.HashPassword(password)));

            if (account.Rows.Count == 0)
            {
                lblMessage.Text = "Wrong username or password.";
                txtPassword.Clear();
                return;
            }

            lblMessage.Text = string.Empty;

            using (DashboardForm dashboard = new DashboardForm())
            {
                Hide();
                dashboard.ShowDialog();
                Show();
            }

            txtPassword.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
