namespace IT13_Room_Assignment_Monitoring_System
{
    partial class ucSubjectOfferings
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel cardMain;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Button btnAddOffering;
        private System.Windows.Forms.Button btnRemoveOffering;
        private System.Windows.Forms.Button btnAssignFaculty;
        private System.Windows.Forms.ComboBox cmbAssignmentStatus;
        private System.Windows.Forms.Label lblAssignmentStatus;
        private System.Windows.Forms.DataGridView dgvOfferings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOfferID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubjectCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubjectTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cardMain = new System.Windows.Forms.Panel();
            this.dgvOfferings = new System.Windows.Forms.DataGridView();
            this.offerID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subjectCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subjectTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.room = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.faculty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnRemoveOffering = new System.Windows.Forms.Button();
            this.btnAddOffering = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnAssignFaculty = new System.Windows.Forms.Button();
            this.cmbAssignmentStatus = new System.Windows.Forms.ComboBox();
            this.lblAssignmentStatus = new System.Windows.Forms.Label();
            this.cardMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOfferings)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardMain
            // 
            this.cardMain.BackColor = System.Drawing.Color.White;
            this.cardMain.Controls.Add(this.dgvOfferings);
            this.cardMain.Controls.Add(this.pnlToolbar);
            this.cardMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardMain.Location = new System.Drawing.Point(0, 0);
            this.cardMain.Name = "cardMain";
            this.cardMain.Padding = new System.Windows.Forms.Padding(20);
            this.cardMain.Size = new System.Drawing.Size(1222, 600);
            this.cardMain.TabIndex = 0;
            // 
            // dgvOfferings
            // 
            this.dgvOfferings.AllowUserToAddRows = false;
            this.dgvOfferings.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.dgvOfferings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOfferings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOfferings.BackgroundColor = System.Drawing.Color.White;
            this.dgvOfferings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOfferings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOfferings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(65)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(105)))), ((int)(((byte)(65)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOfferings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOfferings.ColumnHeadersHeight = 40;
            this.dgvOfferings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.offerID,
            this.subjectCode,
            this.subjectTitle,
            this.room,
            this.faculty});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(240)))), ((int)(((byte)(225)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(75)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOfferings.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOfferings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOfferings.EnableHeadersVisualStyles = false;
            this.dgvOfferings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(230)))));
            this.dgvOfferings.Location = new System.Drawing.Point(20, 64);
            this.dgvOfferings.MultiSelect = false;
            this.dgvOfferings.Name = "dgvOfferings";
            this.dgvOfferings.ReadOnly = true;
            this.dgvOfferings.RowHeadersVisible = false;
            this.dgvOfferings.RowHeadersWidth = 62;
            this.dgvOfferings.RowTemplate.Height = 38;
            this.dgvOfferings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOfferings.Size = new System.Drawing.Size(1182, 516);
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
            // room
            // 
            this.room.HeaderText = "Room";
            this.room.MinimumWidth = 8;
            this.room.Name = "room";
            this.room.ReadOnly = true;
            // 
            // faculty
            // 
            this.faculty.HeaderText = "Faculty";
            this.faculty.MinimumWidth = 8;
            this.faculty.Name = "faculty";
            this.faculty.ReadOnly = true;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.btnView);
            this.pnlToolbar.Controls.Add(this.btnEdit);
            this.pnlToolbar.Controls.Add(this.btnAssignFaculty);
            this.pnlToolbar.Controls.Add(this.cmbAssignmentStatus);
            this.pnlToolbar.Controls.Add(this.lblAssignmentStatus);
            this.pnlToolbar.Controls.Add(this.label1);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.btnRemoveOffering);
            this.pnlToolbar.Controls.Add(this.btnAddOffering);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(20, 20);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1182, 44);
            this.pnlToolbar.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Search: ";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.txtSearch.Location = new System.Drawing.Point(64, 8);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(442, 29);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.Text = "Search title, faculty, or room...";
            // 
            // lblAssignmentStatus
            // 
            this.lblAssignmentStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAssignmentStatus.AutoSize = true;
            this.lblAssignmentStatus.Location = new System.Drawing.Point(516, 14);
            this.lblAssignmentStatus.Name = "lblAssignmentStatus";
            this.lblAssignmentStatus.Size = new System.Drawing.Size(65, 16);
            this.lblAssignmentStatus.TabIndex = 8;
            this.lblAssignmentStatus.Text = "Faculty: ";
            // 
            // cmbAssignmentStatus
            // 
            this.cmbAssignmentStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbAssignmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssignmentStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbAssignmentStatus.FormattingEnabled = true;
            this.cmbAssignmentStatus.Location = new System.Drawing.Point(574, 8);
            this.cmbAssignmentStatus.Name = "cmbAssignmentStatus";
            this.cmbAssignmentStatus.Size = new System.Drawing.Size(130, 28);
            this.cmbAssignmentStatus.TabIndex = 9;
            // 
            // btnView
            // 
            this.btnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(125)))), ((int)(((byte)(75)))));
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.White;
            this.btnView.Location = new System.Drawing.Point(714, 5);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(74, 34);
            this.btnView.TabIndex = 7;
            this.btnView.Text = "View";
            this.btnView.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(125)))), ((int)(((byte)(75)))));
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(794, 5);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(74, 34);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            // 
            // btnAssignFaculty
            // 
            this.btnAssignFaculty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAssignFaculty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(125)))), ((int)(((byte)(75)))));
            this.btnAssignFaculty.Enabled = false;
            this.btnAssignFaculty.FlatAppearance.BorderSize = 0;
            this.btnAssignFaculty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignFaculty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAssignFaculty.ForeColor = System.Drawing.Color.White;
            this.btnAssignFaculty.Location = new System.Drawing.Point(874, 5);
            this.btnAssignFaculty.Name = "btnAssignFaculty";
            this.btnAssignFaculty.Size = new System.Drawing.Size(124, 34);
            this.btnAssignFaculty.TabIndex = 10;
            this.btnAssignFaculty.Text = "Assign Faculty";
            this.btnAssignFaculty.UseVisualStyleBackColor = false;
            // 
            // btnAddOffering
            // 
            this.btnAddOffering.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddOffering.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(125)))), ((int)(((byte)(75)))));
            this.btnAddOffering.FlatAppearance.BorderSize = 0;
            this.btnAddOffering.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddOffering.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddOffering.ForeColor = System.Drawing.Color.White;
            this.btnAddOffering.Location = new System.Drawing.Point(1004, 5);
            this.btnAddOffering.Name = "btnAddOffering";
            this.btnAddOffering.Size = new System.Drawing.Size(82, 34);
            this.btnAddOffering.TabIndex = 3;
            this.btnAddOffering.Text = "Add";
            this.btnAddOffering.UseVisualStyleBackColor = false;
            // 
            // btnRemoveOffering
            // 
            this.btnRemoveOffering.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRemoveOffering.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.btnRemoveOffering.FlatAppearance.BorderSize = 0;
            this.btnRemoveOffering.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveOffering.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRemoveOffering.ForeColor = System.Drawing.Color.White;
            this.btnRemoveOffering.Location = new System.Drawing.Point(1092, 5);
            this.btnRemoveOffering.Name = "btnRemoveOffering";
            this.btnRemoveOffering.Size = new System.Drawing.Size(86, 34);
            this.btnRemoveOffering.TabIndex = 2;
            this.btnRemoveOffering.Text = "Remove";
            this.btnRemoveOffering.UseVisualStyleBackColor = false;
            this.btnRemoveOffering.Click += new System.EventHandler(this.btnRemoveOffering_Click);
            // 
            // frmSubjectOfferings
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.cardMain);
            this.Name = "frmSubjectOfferings";
            this.Size = new System.Drawing.Size(1222, 600);
            this.cardMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOfferings)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.DataGridViewTextBoxColumn offerID;
        private System.Windows.Forms.DataGridViewTextBoxColumn subjectCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn subjectTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn room;
        private System.Windows.Forms.DataGridViewTextBoxColumn faculty;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;
    }
}