    namespace IT13_Room_Assignment_Monitoring_System
    {
        partial class ucFacultyLoading
        {
            private System.ComponentModel.IContainer components = null;
            private System.Windows.Forms.Panel cardMain;
            private System.Windows.Forms.Panel pnlToolbar;
            private System.Windows.Forms.Label lblInfo;
            private System.Windows.Forms.Button btnAssignSubject;
            private System.Windows.Forms.DataGridView dgvFacultyLoad;
            private System.Windows.Forms.DataGridViewTextBoxColumn colFaculty;
            private System.Windows.Forms.DataGridViewTextBoxColumn colDept;
            private System.Windows.Forms.DataGridViewTextBoxColumn colMax;
            private System.Windows.Forms.DataGridViewTextBoxColumn colAssigned;
            private System.Windows.Forms.DataGridViewTextBoxColumn colSubjects;
            private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null)) components.Dispose();
                base.Dispose(disposing);
            }

            private void InitializeComponent()
            {
                System.Windows.Forms.DataGridViewCellStyle dgvFacultyLoadAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
                System.Windows.Forms.DataGridViewCellStyle dgvFacultyLoadHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
                System.Windows.Forms.DataGridViewCellStyle dgvFacultyLoadCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
                this.dgvFacultyLoad = new System.Windows.Forms.DataGridView();
                this.colFaculty = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.colDept = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.colMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.colAssigned = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.colSubjects = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.cardMain = new System.Windows.Forms.Panel();
                this.pnlToolbar = new System.Windows.Forms.Panel();
                this.lblInfo = new System.Windows.Forms.Label();
                this.btnAssignSubject = new System.Windows.Forms.Button();
                ((System.ComponentModel.ISupportInitialize)(this.dgvFacultyLoad)).BeginInit();
                this.cardMain.SuspendLayout();
                this.pnlToolbar.SuspendLayout();
                this.SuspendLayout();

                this.cardMain.BackColor = System.Drawing.Color.White;
                this.cardMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.cardMain.Controls.Add(this.dgvFacultyLoad);
                this.cardMain.Controls.Add(this.pnlToolbar);
                this.cardMain.Dock = System.Windows.Forms.DockStyle.Fill;
                this.cardMain.Padding = new System.Windows.Forms.Padding(18);

                this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
                this.pnlToolbar.Size = new System.Drawing.Size(989, 52);

                this.lblInfo.AutoSize = true;
                this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
                this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
                this.lblInfo.Location = new System.Drawing.Point(0, 8);
                this.lblInfo.Text = "Faculty Teaching Load Summary (Standard Regular Load: 18 Units)";

                this.btnAssignSubject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
                this.btnAssignSubject.BackColor = System.Drawing.Color.FromArgb(22, 101, 69);
                this.btnAssignSubject.Cursor = System.Windows.Forms.Cursors.Hand;
                this.btnAssignSubject.FlatAppearance.BorderSize = 0;
                this.btnAssignSubject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnAssignSubject.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.btnAssignSubject.ForeColor = System.Drawing.Color.White;
                this.btnAssignSubject.Location = new System.Drawing.Point(840, 4);
                this.btnAssignSubject.Name = "btnAssignSubject";
                this.btnAssignSubject.Size = new System.Drawing.Size(145, 34);
                this.btnAssignSubject.Text = "Assign Subject";
                this.btnAssignSubject.UseVisualStyleBackColor = false;
                this.btnAssignSubject.Click += new System.EventHandler(this.btnAssignSubject_Click);

                this.pnlToolbar.Controls.Add(this.btnAssignSubject);
                this.pnlToolbar.Controls.Add(this.lblInfo);

                this.dgvFacultyLoad.AllowUserToAddRows = false;
                this.dgvFacultyLoad.AllowUserToDeleteRows = false;
                this.dgvFacultyLoad.AllowUserToResizeRows = false;
                dgvFacultyLoadAltStyle.BackColor = System.Drawing.Color.FromArgb(249, 252, 250);
                this.dgvFacultyLoad.AlternatingRowsDefaultCellStyle = dgvFacultyLoadAltStyle;
                this.dgvFacultyLoad.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                this.dgvFacultyLoad.BackgroundColor = System.Drawing.Color.White;
                this.dgvFacultyLoad.BorderStyle = System.Windows.Forms.BorderStyle.None;
                this.dgvFacultyLoad.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
                this.dgvFacultyLoad.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
                dgvFacultyLoadHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
                dgvFacultyLoadHeaderStyle.BackColor = System.Drawing.Color.FromArgb(16, 61, 44);
                dgvFacultyLoadHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                dgvFacultyLoadHeaderStyle.ForeColor = System.Drawing.Color.White;
                dgvFacultyLoadHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
                this.dgvFacultyLoad.ColumnHeadersDefaultCellStyle = dgvFacultyLoadHeaderStyle;
                this.dgvFacultyLoad.ColumnHeadersHeight = 40;
                this.dgvFacultyLoad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                this.dgvFacultyLoad.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colFaculty, this.colDept, this.colMax, this.colAssigned, this.colSubjects, this.colStatus });
                dgvFacultyLoadCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
                dgvFacultyLoadCellStyle.BackColor = System.Drawing.Color.White;
                dgvFacultyLoadCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
                dgvFacultyLoadCellStyle.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
                dgvFacultyLoadCellStyle.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
                dgvFacultyLoadCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(209, 250, 229);
                dgvFacultyLoadCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(16, 61, 44);
                this.dgvFacultyLoad.DefaultCellStyle = dgvFacultyLoadCellStyle;
                this.dgvFacultyLoad.Dock = System.Windows.Forms.DockStyle.Fill;
                this.dgvFacultyLoad.EnableHeadersVisualStyles = false;
                this.dgvFacultyLoad.GridColor = System.Drawing.Color.FromArgb(222, 231, 226);
                this.dgvFacultyLoad.MultiSelect = false;
                this.dgvFacultyLoad.Name = "dgvFacultyLoad";
                this.dgvFacultyLoad.ReadOnly = true;
                this.dgvFacultyLoad.RowHeadersVisible = false;
                this.dgvFacultyLoad.RowTemplate.Height = 36;
                this.dgvFacultyLoad.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
                this.colFaculty.HeaderText = "Faculty Name";
                this.colFaculty.Name = "colFaculty";
                this.colFaculty.ReadOnly = true;
                this.colDept.HeaderText = "Department";
                this.colDept.Name = "colDept";
                this.colDept.ReadOnly = true;
                this.colMax.HeaderText = "Max Load";
                this.colMax.Name = "colMax";
                this.colMax.ReadOnly = true;
                this.colAssigned.HeaderText = "Assigned Units";
                this.colAssigned.Name = "colAssigned";
                this.colAssigned.ReadOnly = true;
                this.colSubjects.HeaderText = "Assigned Subjects";
                this.colSubjects.Name = "colSubjects";
                this.colSubjects.ReadOnly = true;
                this.colStatus.HeaderText = "Load Status";
                this.colStatus.Name = "colStatus";
                this.colStatus.ReadOnly = true;

                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.BackColor = System.Drawing.Color.FromArgb(244, 247, 245);
                this.Controls.Add(this.cardMain);
                this.Name = "frmFacultyLoading";
                this.Padding = new System.Windows.Forms.Padding(24);
                this.Size = new System.Drawing.Size(1075, 704);
                ((System.ComponentModel.ISupportInitialize)(this.dgvFacultyLoad)).EndInit();
                this.cardMain.ResumeLayout(false);
                this.pnlToolbar.ResumeLayout(false);
                this.pnlToolbar.PerformLayout();
                this.ResumeLayout(false);
            }
        }
    }
