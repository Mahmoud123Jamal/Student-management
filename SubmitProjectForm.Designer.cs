using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class SubmitProjectForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblSubjectCaption;
        private ComboBox cmbSubject;
        private Label lblTitleCaption;
        private TextBox txtProjectTitle;
        private Label lblFileCaption;
        private TextBox txtFilePath;
        private Button btnBrowse;
        private DataGridView dgvMySubmissions;
        private DataGridViewTextBoxColumn colMySubmissions1;
        private DataGridViewTextBoxColumn colMySubmissions2;
        private DataGridViewTextBoxColumn colMySubmissions3;
        private DataGridViewTextBoxColumn colMySubmissions4;
        private Label lblMessage;
        private Button btnSubmit;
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
            this.lblTitle.Size = new Size(600, 40);
            this.lblTitle.Text = "Submit Project";
            this.lblTitle.ForeColor = Color.FromArgb(245, 124, 0);
            this.lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubjectCaption = new Label();
            this.lblSubjectCaption.Location = new Point(40, 62);
            this.lblSubjectCaption.Name = "lblSubjectCaption";
            this.lblSubjectCaption.Size = new Size(120, 24);
            this.lblSubjectCaption.Text = "Subject";
            this.lblSubjectCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblSubjectCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblSubjectCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.cmbSubject = new ComboBox();
            this.cmbSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbSubject.Font = new Font("Segoe UI", 11F);
            this.cmbSubject.FormattingEnabled = true;
            this.cmbSubject.Location = new Point(170, 62);
            this.cmbSubject.Name = "cmbSubject";
            this.cmbSubject.Size = new Size(300, 28);
            this.lblTitleCaption = new Label();
            this.lblTitleCaption.Location = new Point(40, 102);
            this.lblTitleCaption.Name = "lblTitleCaption";
            this.lblTitleCaption.Size = new Size(120, 24);
            this.lblTitleCaption.Text = "Project title";
            this.lblTitleCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblTitleCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTitleCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.txtProjectTitle = new TextBox();
            this.txtProjectTitle.Font = new Font("Segoe UI", 12F);
            this.txtProjectTitle.Location = new Point(170, 102);
            this.txtProjectTitle.Name = "txtProjectTitle";
            this.txtProjectTitle.Size = new Size(470, 27);
            this.lblFileCaption = new Label();
            this.lblFileCaption.Location = new Point(40, 142);
            this.lblFileCaption.Name = "lblFileCaption";
            this.lblFileCaption.Size = new Size(120, 24);
            this.lblFileCaption.Text = "File";
            this.lblFileCaption.ForeColor = Color.FromArgb(120, 60, 0);
            this.lblFileCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblFileCaption.TextAlign = ContentAlignment.MiddleCenter;
            this.txtFilePath = new TextBox();
            this.txtFilePath.Font = new Font("Segoe UI", 12F);
            this.txtFilePath.Location = new Point(170, 142);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Size = new Size(370, 27);
            this.btnBrowse = new Button();
            this.btnBrowse.Location = new Point(550, 142);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new Size(100, 30);
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.BackColor = Color.FromArgb(245, 124, 0);
            this.btnBrowse.ForeColor = Color.White;
            this.btnBrowse.FlatStyle = FlatStyle.Flat;
            this.btnBrowse.FlatAppearance.BorderSize = 0;
            this.btnBrowse.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnBrowse.Cursor = Cursors.Hand;
            this.btnBrowse.Click += new EventHandler(this.btnBrowse_Click);
            this.dgvMySubmissions = new DataGridView();
            this.colMySubmissions1 = new DataGridViewTextBoxColumn();
            this.colMySubmissions1.HeaderText = "Subject";
            this.colMySubmissions1.Name = "colMySubmissions1";
            this.colMySubmissions1.ReadOnly = true;
            this.colMySubmissions1.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colMySubmissions2 = new DataGridViewTextBoxColumn();
            this.colMySubmissions2.HeaderText = "Title";
            this.colMySubmissions2.Name = "colMySubmissions2";
            this.colMySubmissions2.ReadOnly = true;
            this.colMySubmissions2.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colMySubmissions3 = new DataGridViewTextBoxColumn();
            this.colMySubmissions3.HeaderText = "Submitted";
            this.colMySubmissions3.Name = "colMySubmissions3";
            this.colMySubmissions3.ReadOnly = true;
            this.colMySubmissions3.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.colMySubmissions4 = new DataGridViewTextBoxColumn();
            this.colMySubmissions4.HeaderText = "Grade";
            this.colMySubmissions4.Name = "colMySubmissions4";
            this.colMySubmissions4.ReadOnly = true;
            this.colMySubmissions4.SortMode = DataGridViewColumnSortMode.NotSortable;
            this.dgvMySubmissions.AllowUserToAddRows = false;
            this.dgvMySubmissions.AllowUserToDeleteRows = false;
            this.dgvMySubmissions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMySubmissions.BackgroundColor = Color.White;
            this.dgvMySubmissions.BorderStyle = BorderStyle.FixedSingle;
            this.dgvMySubmissions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 124, 0);
            this.dgvMySubmissions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvMySubmissions.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvMySubmissions.ColumnHeadersHeight = 30;
            this.dgvMySubmissions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMySubmissions.EnableHeadersVisualStyles = false;
            this.dgvMySubmissions.MultiSelect = false;
            this.dgvMySubmissions.ReadOnly = true;
            this.dgvMySubmissions.RowHeadersVisible = false;
            this.dgvMySubmissions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMySubmissions.Location = new Point(40, 185);
            this.dgvMySubmissions.Name = "dgvMySubmissions";
            this.dgvMySubmissions.Size = new Size(600, 200);
            this.dgvMySubmissions.Columns.AddRange(new DataGridViewColumn[] { this.colMySubmissions1, this.colMySubmissions2, this.colMySubmissions3, this.colMySubmissions4 });
            this.lblMessage = new Label();
            this.lblMessage.Location = new Point(40, 400);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new Size(600, 26);
            this.lblMessage.Text = "";
            this.lblMessage.ForeColor = Color.Firebrick;
            this.lblMessage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            this.btnSubmit = new Button();
            this.btnSubmit.Location = new Point(40, 440);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new Size(200, 45);
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.BackColor = Color.FromArgb(245, 124, 0);
            this.btnSubmit.ForeColor = Color.White;
            this.btnSubmit.FlatStyle = FlatStyle.Flat;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSubmit.Cursor = Cursors.Hand;
            this.btnSubmit.Click += new EventHandler(this.btnSubmit_Click);
            this.btnBack = new Button();
            this.btnBack.Location = new Point(250, 440);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(160, 45);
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
            this.ClientSize = new Size(680, 520);
            this.AutoScroll = true;

            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SubmitProjectForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Submit Project";
            this.Load += new EventHandler(this.SubmitProjectForm_Load);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubjectCaption);
            this.Controls.Add(this.cmbSubject);
            this.Controls.Add(this.lblTitleCaption);
            this.Controls.Add(this.txtProjectTitle);
            this.Controls.Add(this.lblFileCaption);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.dgvMySubmissions);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnBack);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
