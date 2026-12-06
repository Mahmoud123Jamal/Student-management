using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class CourseRegistrationForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblStudent;
        private Label lblLimit;
        private CheckedListBox lstSubjects;
        private Label lblHours;
        private Label lblMessage;
        private Button btnSave;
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
            this.lblTitle.Size = new Size(580, 40);
            this.lblTitle.Text = "Course Registration";
            this.lblTitle.ForeColor = Color.FromArgb(245, 124, 0);
            this.lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblStudent = new Label();
            this.lblStudent.Location = new Point(40, 62);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new Size(580, 26);
            this.lblStudent.Text = "Sara Ibrahim - 2024003";
            this.lblStudent.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblStudent.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblStudent.TextAlign = ContentAlignment.MiddleCenter;
            this.lblLimit = new Label();
            this.lblLimit.Location = new Point(40, 92);
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Size = new Size(580, 26);
            this.lblLimit.Text = "Maximum 18 hours this term (Fall 2026)";
            this.lblLimit.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblLimit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblLimit.TextAlign = ContentAlignment.MiddleCenter;
            this.lstSubjects = new CheckedListBox();
            this.lstSubjects.BorderStyle = BorderStyle.FixedSingle;
            this.lstSubjects.CheckOnClick = true;
            this.lstSubjects.Font = new Font("Segoe UI", 11F);
            this.lstSubjects.FormattingEnabled = true;
            this.lstSubjects.IntegralHeight = false;
            this.lstSubjects.Location = new Point(40, 125);
            this.lstSubjects.Name = "lstSubjects";
            this.lstSubjects.Size = new Size(580, 210);
            this.lstSubjects.ItemCheck += new ItemCheckEventHandler(this.lstSubjects_ItemCheck);
            this.lblHours = new Label();
            this.lblHours.Location = new Point(40, 350);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new Size(580, 26);
            this.lblHours.Text = "Selected: 18 hours of 18";
            this.lblHours.ForeColor = Color.FromArgb(60, 60, 60);
            this.lblHours.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblHours.TextAlign = ContentAlignment.MiddleCenter;
            this.lblMessage = new Label();
            this.lblMessage.Location = new Point(40, 382);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new Size(580, 26);
            this.lblMessage.Text = "";
            this.lblMessage.ForeColor = Color.Firebrick;
            this.lblMessage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            this.btnSave = new Button();
            this.btnSave.Location = new Point(40, 420);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(260, 45);
            this.btnSave.Text = "Register Selected";
            this.btnSave.BackColor = Color.FromArgb(245, 124, 0);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            this.btnBack = new Button();
            this.btnBack.Location = new Point(340, 420);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(280, 45);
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
            this.ClientSize = new Size(660, 520);
            this.AutoScroll = true;

            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CourseRegistrationForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Course Registration";
            this.Load += new EventHandler(this.CourseRegistrationForm_Load);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblStudent);
            this.Controls.Add(this.lblLimit);
            this.Controls.Add(this.lstSubjects);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnBack);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
