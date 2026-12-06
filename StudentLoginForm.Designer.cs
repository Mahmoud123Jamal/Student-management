using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class StudentLoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblNumberCaption;
        private TextBox txtStudentNumber;
        private Label lblPasswordCaption;
        private TextBox txtPassword;
        private Label lblMessage;
        private Button btnLogin;
        private Button btnClose;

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
            this.lblTitle.Size = new Size(340, 40);
            this.lblTitle.Text = "Student Login";
            this.lblTitle.ForeColor = Color.FromArgb(245, 124, 0);
            this.lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblNumberCaption = new Label();
            this.lblNumberCaption.Location = new Point(40, 80);
            this.lblNumberCaption.Name = "lblNumberCaption";
            this.lblNumberCaption.Size = new Size(150, 24);
            this.lblNumberCaption.Text = "Student number";
            this.lblNumberCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblNumberCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblNumberCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.txtStudentNumber = new TextBox();
            this.txtStudentNumber.Font = new Font("Segoe UI", 12F);
            this.txtStudentNumber.Location = new Point(200, 80);
            this.txtStudentNumber.Name = "txtStudentNumber";
            this.txtStudentNumber.Size = new Size(180, 27);
            this.lblPasswordCaption = new Label();
            this.lblPasswordCaption.Location = new Point(40, 120);
            this.lblPasswordCaption.Name = "lblPasswordCaption";
            this.lblPasswordCaption.Size = new Size(150, 24);
            this.lblPasswordCaption.Text = "Password";
            this.lblPasswordCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblPasswordCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblPasswordCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.txtPassword = new TextBox();
            this.txtPassword.Font = new Font("Segoe UI", 12F);
            this.txtPassword.Location = new Point(200, 120);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(180, 27);
            this.txtPassword.UseSystemPasswordChar = true;
            this.lblMessage = new Label();
            this.lblMessage.Location = new Point(40, 160);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new Size(340, 26);
            this.lblMessage.Text = "";
            this.lblMessage.ForeColor = Color.Firebrick;
            this.lblMessage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            this.btnLogin = new Button();
            this.btnLogin.Location = new Point(40, 200);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(150, 45);
            this.btnLogin.Text = "Login";
            this.btnLogin.BackColor = Color.FromArgb(245, 124, 0);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            this.btnClose = new Button();
            this.btnClose.Location = new Point(210, 200);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(170, 45);
            this.btnClose.Text = "Close";
            this.btnClose.BackColor = Color.FromArgb(245, 124, 0);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnClose.Cursor = Cursors.Hand;
            this.btnClose.Click += new EventHandler(this.btnClose_Click);
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(255, 243, 224);
            this.ClientSize = new Size(420, 280);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "StudentLoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Student Login";
            this.Load += new EventHandler(this.StudentLoginForm_Load);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblNumberCaption);
            this.Controls.Add(this.txtStudentNumber);
            this.Controls.Add(this.lblPasswordCaption);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnClose);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
