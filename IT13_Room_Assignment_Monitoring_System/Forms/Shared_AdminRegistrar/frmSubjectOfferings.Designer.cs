
namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmSubjectOfferings
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel cardMain;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblTerm;
        private System.Windows.Forms.ComboBox cmbTerm;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.ComboBox cmbSubject;
        private System.Windows.Forms.Button btnAddOffering;
        private System.Windows.Forms.Button btnRemoveOffering;
        private System.Windows.Forms.DataGridView dgvOfferings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOfferID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubjectCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubjectTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchoolYear;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSemester;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cardMain = new System.Windows.Forms.Panel();
            this.dgvOfferings = new System.Windows.Forms.DataGridView();
            this.offerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subjectCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subjectTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.schoolYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.semester = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.lblTerm = new System.Windows.Forms.Label();
            this.cmbTerm = new System.Windows.Forms.ComboBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.cmbSubject = new System.Windows.Forms.ComboBox();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnRemoveOffering = new System.Windows.Forms.Button();
            this.btnAddOffering = new System.Windows.Forms.Button();
            this.cardMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOfferings)).BeginInit();
            this.pnlFilters.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardMain
            // 
            this.cardMain.BackColor = System.Drawing.Color.White;
            this.cardMain.Controls.Add(this.dgvOfferings);
            this.cardMain.Controls.Add(this.pnlFilters);
            this.cardMain.Controls.Add(this.pnlToolbar);
            this.cardMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardMain.Location = new System.Drawing.Point(0, 0);
            this.cardMain.Name = "cardMain";
            this.cardMain.Padding = new System.Windows.Forms.Padding(20);
            this.cardMain.Size = new System.Drawing.Size(900, 600);
            this.cardMain.TabIndex = 0;
            // 
            // dgvOfferings
            // 
            this.dgvOfferings.AllowUserToAddRows = false;
            this.dgvOfferings.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.dgvOfferings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvOfferings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOfferings.BackgroundColor = System.Drawing.Color.White;
            this.dgvOfferings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOfferings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOfferings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(65)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(65)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOfferings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvOfferings.ColumnHeadersHeight = 40;
            this.dgvOfferings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.offerID,
            this.subjectCode,
            this.subjectTitle,
            this.schoolYear,
            this.semester});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOfferings.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvOfferings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOfferings.EnableHeadersVisualStyles = false;
            this.dgvOfferings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(230)))));
            this.dgvOfferings.Location = new System.Drawing.Point(20, 180);
            this.dgvOfferings.MultiSelect = false;
            this.dgvOfferings.Name = "dgvOfferings";
            this.dgvOfferings.ReadOnly = true;
            this.dgvOfferings.RowHeadersVisible = false;
            this.dgvOfferings.RowHeadersWidth = 62;
            this.dgvOfferings.RowTemplate.Height = 38;
            this.dgvOfferings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOfferings.Size = new System.Drawing.Size(860, 400);
            this.dgvOfferings.TabIndex = 0;
            // 
            // offerID
            // 
            this.offerID.HeaderText = "Offering ID";
            this.offerID.MinimumWidth = 8;
            this.offerID.Name = "offerID";
            this.offerID.ReadOnly = true;
            this.offerID.Visible = false;
            // 
            // subjectCode
            // 
            this.subjectCode.HeaderText = "Subject Code";
            this.subjectCode.MinimumWidth = 8;
            this.subjectCode.Name = "subjectCode";
            this.subjectCode.ReadOnly = true;
            // 
            // subjectTitle
            // 
            this.subjectTitle.HeaderText = "Subject Title";
            this.subjectTitle.MinimumWidth = 8;
            this.subjectTitle.Name = "subjectTitle";
            this.subjectTitle.ReadOnly = true;
            // 
            // schoolYear
            // 
            this.schoolYear.HeaderText = "School Year";
            this.schoolYear.MinimumWidth = 8;
            this.schoolYear.Name = "schoolYear";
            this.schoolYear.ReadOnly = true;
            // 
            // semester
            // 
            this.semester.HeaderText = "Semester";
            this.semester.MinimumWidth = 8;
            this.semester.Name = "semester";
            this.semester.ReadOnly = true;
            // 
            // pnlFilters
            // 
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Controls.Add(this.lblTerm);
            this.pnlFilters.Controls.Add(this.cmbTerm);
            this.pnlFilters.Controls.Add(this.lblSubject);
            this.pnlFilters.Controls.Add(this.cmbSubject);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Location = new System.Drawing.Point(20, 95);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(860, 85);
            this.pnlFilters.TabIndex = 1;
            // 
            // lblTerm
            // 
            this.lblTerm.AutoSize = true;
            this.lblTerm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTerm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(45)))));
            this.lblTerm.Location = new System.Drawing.Point(0, 2);
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Size = new System.Drawing.Size(142, 25);
            this.lblTerm.TabIndex = 0;
            this.lblTerm.Text = "Academic Term";
            // 
            // cmbTerm
            // 
            this.cmbTerm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTerm.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbTerm.Location = new System.Drawing.Point(3, 27);
            this.cmbTerm.Name = "cmbTerm";
            this.cmbTerm.Size = new System.Drawing.Size(250, 33);
            this.cmbTerm.TabIndex = 1;
            this.cmbTerm.SelectedIndexChanged += new System.EventHandler(this.cmbTerm_SelectedIndexChanged);
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(45)))));
            this.lblSubject.Location = new System.Drawing.Point(270, 2);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(75, 25);
            this.lblSubject.TabIndex = 2;
            this.lblSubject.Text = "Subject";
            // 
            // cmbSubject
            // 
            this.cmbSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubject.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSubject.Location = new System.Drawing.Point(273, 27);
            this.cmbSubject.Name = "cmbSubject";
            this.cmbSubject.Size = new System.Drawing.Size(400, 33);
            this.cmbSubject.TabIndex = 3;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.lblTitle);
            this.pnlToolbar.Controls.Add(this.lblSubtitle);
            this.pnlToolbar.Controls.Add(this.btnRemoveOffering);
            this.pnlToolbar.Controls.Add(this.btnAddOffering);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(20, 20);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(860, 75);
            this.pnlToolbar.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(55)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(279, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Subject Offerings";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(3, 43);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(382, 23);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Manage subjects offered for each academic term";
            // 
            // btnRemoveOffering
            // 
            this.btnRemoveOffering.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.btnRemoveOffering.FlatAppearance.BorderSize = 0;
            this.btnRemoveOffering.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveOffering.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveOffering.ForeColor = System.Drawing.Color.White;
            this.btnRemoveOffering.Location = new System.Drawing.Point(756, 13);
            this.btnRemoveOffering.Name = "btnRemoveOffering";
            this.btnRemoveOffering.Size = new System.Drawing.Size(90, 34);
            this.btnRemoveOffering.TabIndex = 2;
            this.btnRemoveOffering.Text = "Remove";
            this.btnRemoveOffering.UseVisualStyleBackColor = false;
            this.btnRemoveOffering.Click += new System.EventHandler(this.btnRemoveOffering_Click);
            // 
            // btnAddOffering
            // 
            this.btnAddOffering.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(125)))), ((int)(((byte)(75)))));
            this.btnAddOffering.FlatAppearance.BorderSize = 0;
            this.btnAddOffering.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddOffering.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddOffering.ForeColor = System.Drawing.Color.White;
            this.btnAddOffering.Location = new System.Drawing.Point(650, 13);
            this.btnAddOffering.Name = "btnAddOffering";
            this.btnAddOffering.Size = new System.Drawing.Size(100, 34);
            this.btnAddOffering.TabIndex = 3;
            this.btnAddOffering.Text = "Add";
            this.btnAddOffering.UseVisualStyleBackColor = false;
            this.btnAddOffering.Click += new System.EventHandler(this.btnAddOffering_Click);
            // 
            // frmSubjectOfferings
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.cardMain);
            this.Name = "frmSubjectOfferings";
            this.Size = new System.Drawing.Size(900, 600);
            this.cardMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOfferings)).EndInit();
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridViewTextBoxColumn offerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn subjectCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn subjectTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn schoolYear;
        private System.Windows.Forms.DataGridViewTextBoxColumn semester;
    }
}
