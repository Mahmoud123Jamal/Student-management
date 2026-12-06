using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class StartForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnAdmin;
        private Button btnDoctor;
        private Button btnStudent;
        private Button btnAssistant;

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
            this.lblTitle.Location = new Point(150, 110);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(600, 60);
            this.lblTitle.Text = "Student Management System";
            this.lblTitle.ForeColor = Color.FromArgb(245, 124, 0);
            this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle = new Label();
            this.lblSubtitle.Location = new Point(150, 178);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(600, 28);
            this.lblSubtitle.Text = "Choose the role you want to sign in with";
            this.lblSubtitle.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.btnAdmin = new Button();
            this.btnAdmin.Location = new Point(250, 240);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new Size(400, 80);
            this.btnAdmin.Text = "Admin";
            this.btnAdmin.BackColor = Color.FromArgb(245, 124, 0);
            this.btnAdmin.ForeColor = Color.White;
            this.btnAdmin.FlatStyle = FlatStyle.Flat;
            this.btnAdmin.FlatAppearance.BorderSize = 0;
            this.btnAdmin.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnAdmin.Cursor = Cursors.Hand;
            this.btnAdmin.Click += new EventHandler(this.btnAdmin_Click);
            this.btnDoctor = new Button();
            this.btnDoctor.Location = new Point(250, 345);
            this.btnDoctor.Name = "btnDoctor";
            this.btnDoctor.Size = new Size(400, 80);
            this.btnDoctor.Text = "Doctor";
            this.btnDoctor.BackColor = Color.FromArgb(245, 124, 0);
            this.btnDoctor.ForeColor = Color.White;
            this.btnDoctor.FlatStyle = FlatStyle.Flat;
            this.btnDoctor.FlatAppearance.BorderSize = 0;
            this.btnDoctor.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnDoctor.Cursor = Cursors.Hand;
            this.btnDoctor.Click += new EventHandler(this.btnDoctor_Click);
            this.btnStudent = new Button();
            this.btnStudent.Location = new Point(250, 450);
            this.btnStudent.Name = "btnStudent";
            this.btnStudent.Size = new Size(400, 80);
            this.btnStudent.Text = "Student";
            this.btnStudent.BackColor = Color.FromArgb(245, 124, 0);
            this.btnStudent.ForeColor = Color.White;
            this.btnStudent.FlatStyle = FlatStyle.Flat;
            this.btnStudent.FlatAppearance.BorderSize = 0;
            this.btnStudent.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnStudent.Cursor = Cursors.Hand;
            this.btnStudent.Click += new EventHandler(this.btnStudent_Click);
            this.btnAssistant = new Button();
            this.btnAssistant.Location = new Point(250, 555);
            this.btnAssistant.Name = "btnAssistant";
            this.btnAssistant.Size = new Size(400, 80);
            this.btnAssistant.Text = "Assistant";
            this.btnAssistant.BackColor = Color.FromArgb(245, 124, 0);
            this.btnAssistant.ForeColor = Color.White;
            this.btnAssistant.FlatStyle = FlatStyle.Flat;
            this.btnAssistant.FlatAppearance.BorderSize = 0;
            this.btnAssistant.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnAssistant.Cursor = Cursors.Hand;
            this.btnAssistant.Click += new EventHandler(this.btnAssistant_Click);
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(255, 243, 224);
            this.ClientSize = new Size(900, 655);

            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "StartForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Student Management System";
            this.Load += new EventHandler(this.StartForm_Load);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnAdmin);
            this.Controls.Add(this.btnDoctor);
            this.Controls.Add(this.btnStudent);
            this.Controls.Add(this.btnAssistant);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
