using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class ManageAssistantsForm : Form
    {
        public ManageAssistantsForm()
        {
            InitializeComponent();
        }

        /// <summary>A doctor in the supervisor list, so the id travels with the name.</summary>
        private class DoctorOption
        {
            public int DoctorId;
            public string DoctorName;

            public override string ToString()
            {
                return DoctorName;
            }
        }

        private void ManageAssistantsForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            cmbDepartment.Items.AddRange(Departments.All);
            lblMessage.Text = string.Empty;

            dgvAssistants.AutoGenerateColumns = false;
            dgvAssistants.Columns["colAssistants1"].DataPropertyName = "FullName";
            dgvAssistants.Columns["colAssistants2"].DataPropertyName = "Department";
            dgvAssistants.Columns["colAssistants3"].DataPropertyName = "Supervisor";

            LoadDoctorList();
            LoadAssistants(string.Empty);
        }

        private void LoadDoctorList()
        {
            try
            {
                cmbDoctor.Items.Clear();
                cmbDoctor.Items.Add("No supervisor");

                DataTable doctors = database_queries.ExecuteTable(
                    "SELECT DoctorId, FullName FROM dbo.Doctors ORDER BY FullName");

                foreach (DataRow row in doctors.Rows)
                {
                    DoctorOption option = new DoctorOption();
                    option.DoctorId = Convert.ToInt32(row["DoctorId"]);
                    option.DoctorName = row["FullName"].ToString();
                    cmbDoctor.Items.Add(option);
                }

                cmbDoctor.SelectedIndex = 0;
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not read the doctors: " + error.Message;
            }
        }

        private void LoadAssistants(string search)
        {
            try
            {
                DataTable assistants = database_queries.ExecuteTable(
                    "SELECT a.AssistantId, a.FullName, a.Department, COALESCE(d.FullName, N'-') AS Supervisor " +
                    "FROM dbo.Assistants AS a " +
                    "LEFT JOIN dbo.Doctors AS d ON d.DoctorId = a.DoctorId " +
                    "WHERE (@Search = N'' OR a.FullName LIKE N'%' + @Search + N'%') " +
                    "ORDER BY a.FullName",
                    database_queries.Parameter("@Search", search));

                dgvAssistants.DataSource = assistants;
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not read the assistants: " + error.Message;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAssistants(txtSearch.Text.Trim());
            lblMessage.Text = string.Empty;
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAssistants(string.Empty);
            lblMessage.Text = string.Empty;
        }

        private void dgvAssistants_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvAssistants.Rows[e.RowIndex];
            txtAssistantName.Text = row.Cells["colAssistants1"].Value.ToString();
            cmbDepartment.SelectedItem = row.Cells["colAssistants2"].Value.ToString();

            string supervisor = row.Cells["colAssistants3"].Value.ToString();
            cmbDoctor.SelectedIndex = 0;

            for (int index = 0; index < cmbDoctor.Items.Count; index++)
            {
                DoctorOption option = cmbDoctor.Items[index] as DoctorOption;
                if (option != null && option.DoctorName == supervisor)
                {
                    cmbDoctor.SelectedIndex = index;
                    break;
                }
            }

            txtPassword.Clear();
            lblMessage.Text = string.Empty;
        }

        private object SelectedDoctorId()
        {
            DoctorOption option = cmbDoctor.SelectedItem as DoctorOption;
            return option == null ? (object)DBNull.Value : option.DoctorId;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string assistantName = txtAssistantName.Text.Trim();
            string department = cmbDepartment.SelectedItem == null ? string.Empty : cmbDepartment.SelectedItem.ToString();

            if (assistantName.Length == 0)
            {
                lblMessage.Text = "Type the assistant name first.";
                return;
            }

            if (department.Length == 0)
            {
                lblMessage.Text = "Choose the department.";
                return;
            }

            string password = txtPassword.Text.Length == 0 ? "assistant123" : txtPassword.Text;

            try
            {
                object exists = database_queries.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Assistants WHERE FullName = @FullName",
                    database_queries.Parameter("@FullName", assistantName));

                if (Convert.ToInt32(exists) > 0)
                {
                    lblMessage.Text = "An assistant with this name already exists. Use Update to change him.";
                    return;
                }

                database_queries.ExecuteNonQuery(
                    "INSERT INTO dbo.Assistants (FullName, Department, DoctorId, PasswordHash) " +
                    "VALUES (@FullName, @Department, @DoctorId, @PasswordHash)",
                    database_queries.Parameter("@FullName", assistantName),
                    database_queries.Parameter("@Department", department),
                    database_queries.Parameter("@DoctorId", SelectedDoctorId()),
                    database_queries.Parameter("@PasswordHash", security_helper.HashPassword(password)));

                lblMessage.Text = "Assistant " + assistantName + " added. His saved password is " + password + ".";
                LoadAssistants(txtSearch.Text.Trim());
                ClearFields();
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not add the assistant: " + error.Message;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string assistantName = txtAssistantName.Text.Trim();
            string department = cmbDepartment.SelectedItem == null ? string.Empty : cmbDepartment.SelectedItem.ToString();

            if (assistantName.Length == 0 || department.Length == 0)
            {
                lblMessage.Text = "Choose an assistant from the grid, then choose the department.";
                return;
            }

            try
            {
                int changed = database_queries.ExecuteNonQuery(
                    "UPDATE dbo.Assistants SET Department = @Department, DoctorId = @DoctorId WHERE FullName = @FullName",
                    database_queries.Parameter("@Department", department),
                    database_queries.Parameter("@DoctorId", SelectedDoctorId()),
                    database_queries.Parameter("@FullName", assistantName));

                if (changed == 0)
                {
                    lblMessage.Text = "No assistant with this name.";
                    return;
                }

                if (txtPassword.Text.Length > 0)
                {
                    database_queries.ExecuteNonQuery(
                        "UPDATE dbo.Assistants SET PasswordHash = @PasswordHash WHERE FullName = @FullName",
                        database_queries.Parameter("@PasswordHash", security_helper.HashPassword(txtPassword.Text)),
                        database_queries.Parameter("@FullName", assistantName));

                    lblMessage.Text = "Assistant " + assistantName + " updated. His new password is " + txtPassword.Text + ".";
                }
                else
                {
                    lblMessage.Text = "Assistant " + assistantName + " updated. His password did not change.";
                }

                LoadAssistants(txtSearch.Text.Trim());
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not update the assistant: " + error.Message;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string assistantName = txtAssistantName.Text.Trim();

            if (assistantName.Length == 0)
            {
                lblMessage.Text = "Choose an assistant from the grid first.";
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete assistant " + assistantName + "?",
                "Delete assistant", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int deleted = database_queries.ExecuteNonQuery(
                    "DELETE FROM dbo.Assistants WHERE FullName = @FullName",
                    database_queries.Parameter("@FullName", assistantName));

                lblMessage.Text = deleted == 0 ? "No assistant with this name." : "Assistant " + assistantName + " deleted.";
                LoadAssistants(txtSearch.Text.Trim());
                ClearFields();
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not delete the assistant: " + error.Message;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMessage.Text = "The boxes are empty. Nothing was deleted from the database.";
        }

        private void ClearFields()
        {
            txtAssistantName.Clear();
            txtPassword.Clear();
            cmbDepartment.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
