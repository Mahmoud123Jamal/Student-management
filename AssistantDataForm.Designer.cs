using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class AssistantDataForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblNameCaption;
        private Label lblName;
        private Label lblDepartmentCaption;
        private Label lblDepartment;
        private Label lblSupervisorCaption;
        private Label lblSupervisor;
        private Label lblStudentsCaption;
        private Label lblStudents;
        private Label lblMessage;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblTitle.Location = new Point(40, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(540, 40);
            this.lblTitle.Text = "Assistant Data";
            this.lblTitle.ForeColor = Color.FromArgb(245, 124, 0);
            this.lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblNameCaption = new Label();
            this.lblNameCaption.Location = new Point(40, 70);
            this.lblNameCaption.Name = "lblNameCaption";
            this.lblNameCaption.Size = new Size(150, 24);
            this.lblNameCaption.Text = "Name";
            this.lblNameCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblNameCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblNameCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.lblName = new Label();
            this.lblName.Location = new Point(210, 70);
            this.lblName.Name = "lblName";
            this.lblName.Size = new Size(310, 24);
            this.lblName.Text = "Yasmin Samy";
            this.lblName.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblName.TextAlign = ContentAlignment.MiddleCenter;
            this.lblDepartmentCaption = new Label();
            this.lblDepartmentCaption.Location = new Point(40, 100);
            this.lblDepartmentCaption.Name = "lblDepartmentCaption";
            this.lblDepartmentCaption.Size = new Size(150, 24);
            this.lblDepartmentCaption.Text = "Department";
            this.lblDepartmentCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblDepartmentCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblDepartmentCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.lblDepartment = new Label();
            this.lblDepartment.Location = new Point(210, 100);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new Size(310, 24);
            this.lblDepartment.Text = "Software Engineering";
            this.lblDepartment.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblDepartment.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblDepartment.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSupervisorCaption = new Label();
            this.lblSupervisorCaption.Location = new Point(40, 130);
            this.lblSupervisorCaption.Name = "lblSupervisorCaption";
            this.lblSupervisorCaption.Size = new Size(150, 24);
            this.lblSupervisorCaption.Text = "Supervisor";
            this.lblSupervisorCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblSupervisorCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblSupervisorCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSupervisor = new Label();
            this.lblSupervisor.Location = new Point(210, 130);
            this.lblSupervisor.Name = "lblSupervisor";
            this.lblSupervisor.Size = new Size(310, 24);
            this.lblSupervisor.Text = "Khaled Fouad";
            this.lblSupervisor.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblSupervisor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblSupervisor.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStudentsCaption = new Label();
            this.lblStudentsCaption.Location = new Point(40, 160);
            this.lblStudentsCaption.Name = "lblStudentsCaption";
            this.lblStudentsCaption.Size = new Size(150, 24);
            this.lblStudentsCaption.Text = "Students in department";
            this.lblStudentsCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblStudentsCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblStudentsCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStudents = new Label();
            this.lblStudents.Location = new Point(210, 160);
            this.lblStudents.Name = "lblStudents";
            this.lblStudents.Size = new Size(310, 24);
            this.lblStudents.Text = "52";
            this.lblStudents.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblStudents.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblStudents.TextAlign = ContentAlignment.MiddleCenter;
            this.lblMessage = new Label();
            this.lblMessage.Location = new Point(40, 200);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new Size(540, 26);
            this.lblMessage.Text = "";
            this.lblMessage.ForeColor = Color.Firebrick;
            this.lblMessage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            this.btnBack = new Button();
            this.btnBack.Location = new Point(220, 250);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(180, 45);
            this.btnBack.Text = "Back";
            this.btnBack.BackColor = Color.FromArgb(245, 124, 0);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.Click += new EventHandler(this.btnBack_Click);
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(255, 243, 224);
            this.ClientSize = new Size(620, 330);

            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AssistantDataForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Assistant Data";
            this.Load += new EventHandler(this.AssistantDataForm_Load);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblNameCaption);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblDepartmentCaption);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.lblSupervisorCaption);
            this.Controls.Add(this.lblSupervisor);
            this.Controls.Add(this.lblStudentsCaption);
            this.Controls.Add(this.lblStudents);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnBack);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
