using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class ManageDoctorsForm : Form
    {
        public ManageDoctorsForm()
        {
            InitializeComponent();
        }

        /// <summary>A subject in the list, so the id travels with the text.</summary>
        private class SubjectOption
        {
            public int SubjectId;
            public string DisplayText;

            public override string ToString()
            {
                return DisplayText;
            }
        }

        private void ManageDoctorsForm_Load(object sender, EventArgs e)
        {
            ScreenLayout.Attach(this);

            cmbDepartment.Items.AddRange(Departments.All);
            lblMessage.Text = string.Empty;

            dgvDoctors.AutoGenerateColumns = false;
            dgvDoctors.Columns["colDoctors1"].DataPropertyName = "FullName";
            dgvDoctors.Columns["colDoctors2"].DataPropertyName = "Department";
            dgvDoctors.Columns["colDoctors3"].DataPropertyName = "Courses";

            LoadDoctors(string.Empty);
            LoadSubjects();
        }

        private void LoadDoctors(string search)
        {
            try
            {
                DataTable doctors = database_queries.ExecuteTable(
                    "SELECT d.DoctorId, d.FullName, d.Department, COUNT(sub.SubjectId) AS Courses " +
                    "FROM dbo.Doctors AS d " +
                    "LEFT JOIN dbo.Subjects AS sub ON sub.DoctorId = d.DoctorId " +
                    "WHERE (@Search = N'' OR d.FullName LIKE N'%' + @Search + N'%') " +
                    "GROUP BY d.DoctorId, d.FullName, d.Department " +
                    "ORDER BY d.FullName",
                    database_queries.Parameter("@Search", search));

                dgvDoctors.DataSource = doctors;
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not read the doctors: " + error.Message;
            }
        }

        private void LoadSubjects()
        {
            try
            {
                DataTable subjects = database_queries.ExecuteTable(
                    "SELECT sub.SubjectId, sub.SubjectName, sub.Department, sub.AcademicYear, sub.TermNumber, " +
                    "COALESCE(d.FullName, N'-') AS DoctorName " +
                    "FROM dbo.Subjects AS sub " +
                    "LEFT JOIN dbo.Doctors AS d ON d.DoctorId = sub.DoctorId " +
                    "ORDER BY sub.Department, sub.AcademicYear, sub.TermNumber, sub.SubjectName");

                cmbSubject.Items.Clear();

                foreach (DataRow row in subjects.Rows)
                {
                    SubjectOption option = new SubjectOption();
                    option.SubjectId = Convert.ToInt32(row["SubjectId"]);
                    option.DisplayText = row["SubjectName"] +
                        " (" + row["Department"] +
                        ", year " + row["AcademicYear"] +
                        ", term " + row["TermNumber"] + ") - Dr. " + row["DoctorName"];
                    cmbSubject.Items.Add(option);
                }
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not read the subjects: " + error.Message;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDoctors(txtSearch.Text.Trim());
            lblMessage.Text = string.Empty;
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadDoctors(string.Empty);
            lblMessage.Text = string.Empty;
        }

        private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvDoctors.Rows[e.RowIndex];
            txtDoctorName.Text = row.Cells["colDoctors1"].Value.ToString();
            cmbDepartment.SelectedItem = row.Cells["colDoctors2"].Value.ToString();
            txtPassword.Clear();
            lblMessage.Text = string.Empty;
        }

        private int FindDoctorId(string doctorName)
        {
            object found = database_queries.ExecuteScalar(
                "SELECT DoctorId FROM dbo.Doctors WHERE FullName = @FullName",
                database_queries.Parameter("@FullName", doctorName));

            return found == null ? 0 : Convert.ToInt32(found);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string doctorName = txtDoctorName.Text.Trim();
            string department = cmbDepartment.SelectedItem == null ? string.Empty : cmbDepartment.SelectedItem.ToString();

            if (doctorName.Length == 0 || department.Length == 0)
            {
                lblMessage.Text = "Enter the doctor name and choose the specialization.";
                return;
            }

            string password = txtPassword.Text.Length == 0 ? "doctor123" : txtPassword.Text;

            try
            {
                object exists = database_queries.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Doctors WHERE FullName = @FullName",
                    database_queries.Parameter("@FullName", doctorName));

                if (Convert.ToInt32(exists) > 0)
                {
                    lblMessage.Text = "A doctor with this name already exists.";
                    return;
                }

                database_queries.ExecuteNonQuery(
                    "INSERT INTO dbo.Doctors (FullName, Department, PasswordHash) " +
                    "VALUES (@FullName, @Department, @PasswordHash)",
                    database_queries.Parameter("@FullName", doctorName),
                    database_queries.Parameter("@Department", department),
                    database_queries.Parameter("@PasswordHash", security_helper.HashPassword(password)));

                lblMessage.Text = "Doctor " + doctorName + " added. He teaches 0 subjects until you assign some below. His password is " + password + ".";
                LoadDoctors(txtSearch.Text.Trim());
                LoadSubjects();
                ClearFields();
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not add the doctor: " + error.Message;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string doctorName = txtDoctorName.Text.Trim();
            string department = cmbDepartment.SelectedItem == null ? string.Empty : cmbDepartment.SelectedItem.ToString();

            if (doctorName.Length == 0 || department.Length == 0)
            {
                lblMessage.Text = "Choose a doctor from the grid, then choose the specialization.";
                return;
            }

            try
            {
                int doctorId = FindDoctorId(doctorName);
                if (doctorId == 0)
                {
                    lblMessage.Text = "No doctor with this name.";
                    return;
                }

                database_queries.ExecuteNonQuery(
                    "UPDATE dbo.Doctors SET Department = @Department WHERE DoctorId = @DoctorId",
                    database_queries.Parameter("@Department", department),
                    database_queries.Parameter("@DoctorId", doctorId));

                if (txtPassword.Text.Length > 0)
                {
                    database_queries.ExecuteNonQuery(
                        "UPDATE dbo.Doctors SET PasswordHash = @PasswordHash WHERE DoctorId = @DoctorId",
                        database_queries.Parameter("@PasswordHash", security_helper.HashPassword(txtPassword.Text)),
                        database_queries.Parameter("@DoctorId", doctorId));
                }

                lblMessage.Text = "Doctor " + doctorName + " updated.";
                LoadDoctors(txtSearch.Text.Trim());
                LoadSubjects();
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not update the doctor: " + error.Message;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string doctorName = txtDoctorName.Text.Trim();

            if (doctorName.Length == 0)
            {
                lblMessage.Text = "Choose a doctor from the grid first.";
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete doctor " + doctorName + "? The subjects he teaches stay in the database but lose their doctor.",
                "Delete doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int deleted = database_queries.ExecuteNonQuery(
                    "DELETE FROM dbo.Doctors WHERE FullName = @FullName",
                    database_queries.Parameter("@FullName", doctorName));

                lblMessage.Text = deleted == 0 ? "No doctor with this name." : "Doctor " + doctorName + " deleted.";
                LoadDoctors(txtSearch.Text.Trim());
                LoadSubjects();
                ClearFields();
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not delete the doctor: " + error.Message;
            }
        }

        private void btnAssignSubject_Click(object sender, EventArgs e)
        {
            SubjectOption subject = cmbSubject.SelectedItem as SubjectOption;
            string doctorName = txtDoctorName.Text.Trim();

            if (doctorName.Length == 0)
            {
                lblMessage.Text = "Choose a doctor from the grid first.";
                return;
            }

            if (subject == null)
            {
                lblMessage.Text = "Choose a subject from the list.";
                return;
            }

            try
            {
                int doctorId = FindDoctorId(doctorName);
                if (doctorId == 0)
                {
                    lblMessage.Text = "No doctor with this name.";
                    return;
                }

                database_queries.ExecuteNonQuery(
                    "UPDATE dbo.Subjects SET DoctorId = @DoctorId WHERE SubjectId = @SubjectId",
                    database_queries.Parameter("@DoctorId", doctorId),
                    database_queries.Parameter("@SubjectId", subject.SubjectId));

                LoadDoctors(txtSearch.Text.Trim());
                LoadSubjects();
                lblMessage.Text = "Subject assigned to " + doctorName + ". The Courses column now counts it.";
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not assign the subject: " + error.Message;
            }
        }

        private void btnRemoveSubject_Click(object sender, EventArgs e)
        {
            SubjectOption subject = cmbSubject.SelectedItem as SubjectOption;
            string doctorName = txtDoctorName.Text.Trim();

            if (doctorName.Length == 0 || subject == null)
            {
                lblMessage.Text = "Choose a doctor from the grid and a subject from the list.";
                return;
            }

            try
            {
                int doctorId = FindDoctorId(doctorName);
                if (doctorId == 0)
                {
                    lblMessage.Text = "No doctor with this name.";
                    return;
                }

                int changed = database_queries.ExecuteNonQuery(
                    "UPDATE dbo.Subjects SET DoctorId = NULL WHERE SubjectId = @SubjectId AND DoctorId = @DoctorId",
                    database_queries.Parameter("@SubjectId", subject.SubjectId),
                    database_queries.Parameter("@DoctorId", doctorId));

                LoadDoctors(txtSearch.Text.Trim());
                LoadSubjects();
                lblMessage.Text = changed == 0
                    ? "This subject was not assigned to " + doctorName + "."
                    : "Subject removed from " + doctorName + ".";
            }
            catch (Exception error)
            {
                lblMessage.Text = "Could not remove the subject: " + error.Message;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMessage.Text = "The boxes are empty. Nothing was deleted from the database.";
        }

        private void ClearFields()
        {
            txtDoctorName.Clear();
            txtPassword.Clear();
            cmbDepartment.SelectedIndex = -1;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
