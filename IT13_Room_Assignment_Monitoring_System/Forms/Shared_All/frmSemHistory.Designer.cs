namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmSemHistory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbSems = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAddAcadTerm = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cardStat1 = new System.Windows.Forms.Panel();
            this.btnView = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblSemester = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.barStat1 = new System.Windows.Forms.Panel();
            this.groupBox1.SuspendLayout();
            this.cardStat1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.cmbSems);
            this.groupBox1.Controls.Add(this.txtSearch);
            this.groupBox1.Controls.Add(this.btnAddAcadTerm);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1159, 96);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // cmbSems
            // 
            this.cmbSems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSems.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSems.Items.AddRange(new object[] {
            "All Blocks"});
            this.cmbSems.Location = new System.Drawing.Point(514, 36);
            this.cmbSems.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSems.Name = "cmbSems";
            this.cmbSems.Size = new System.Drawing.Size(132, 28);
            this.cmbSems.TabIndex = 14;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(81, 36);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 27);
            this.txtSearch.TabIndex = 13;
            // 
            // btnAddAcadTerm
            // 
            this.btnAddAcadTerm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddAcadTerm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.btnAddAcadTerm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddAcadTerm.FlatAppearance.BorderSize = 0;
            this.btnAddAcadTerm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAcadTerm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddAcadTerm.ForeColor = System.Drawing.Color.White;
            this.btnAddAcadTerm.Location = new System.Drawing.Point(905, 27);
            this.btnAddAcadTerm.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddAcadTerm.Name = "btnAddAcadTerm";
            this.btnAddAcadTerm.Size = new System.Drawing.Size(228, 42);
            this.btnAddAcadTerm.TabIndex = 4;
            this.btnAddAcadTerm.Text = "+ Add Academic Term";
            this.btnAddAcadTerm.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(439, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Semester:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search: ";
            // 
            // cardStat1
            // 
            this.cardStat1.BackColor = System.Drawing.Color.White;
            this.cardStat1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardStat1.Controls.Add(this.btnView);
            this.cardStat1.Controls.Add(this.lblStatus);
            this.cardStat1.Controls.Add(this.lblSemester);
            this.cardStat1.Controls.Add(this.lblYear);
            this.cardStat1.Controls.Add(this.barStat1);
            this.cardStat1.Location = new System.Drawing.Point(4, 118);
            this.cardStat1.Margin = new System.Windows.Forms.Padding(4);
            this.cardStat1.Name = "cardStat1";
            this.cardStat1.Size = new System.Drawing.Size(266, 172);
            this.cardStat1.TabIndex = 1;
            // 
            // btnView
            // 
            this.btnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.White;
            this.btnView.Location = new System.Drawing.Point(178, 134);
            this.btnView.Margin = new System.Windows.Forms.Padding(4);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(82, 32);
            this.btnView.TabIndex = 15;
            this.btnView.Text = "View";
            this.btnView.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.lblStatus.Location = new System.Drawing.Point(21, 101);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(224, 20);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Status";
            // 
            // lblSemester
            // 
            this.lblSemester.AutoSize = true;
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblSemester.Location = new System.Drawing.Point(19, 47);
            this.lblSemester.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Size = new System.Drawing.Size(166, 46);
            this.lblSemester.TabIndex = 2;
            this.lblSemester.Text = "Semester";
            // 
            // lblYear
            // 
            this.lblYear.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblYear.AutoEllipsis = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblYear.Location = new System.Drawing.Point(21, 20);
            this.lblYear.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(224, 20);
            this.lblYear.TabIndex = 1;
            this.lblYear.Text = "Year";
            // 
            // barStat1
            // 
            this.barStat1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.barStat1.Dock = System.Windows.Forms.DockStyle.Top;
            this.barStat1.Location = new System.Drawing.Point(0, 0);
            this.barStat1.Margin = new System.Windows.Forms.Padding(4);
            this.barStat1.Name = "barStat1";
            this.barStat1.Size = new System.Drawing.Size(264, 5);
            this.barStat1.TabIndex = 0;
            // 
            // frmSemHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cardStat1);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmSemHistory";
            this.Size = new System.Drawing.Size(1165, 662);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.cardStat1.ResumeLayout(false);
            this.cardStat1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddAcadTerm;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbSems;
        private System.Windows.Forms.Panel cardStat1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Panel barStat1;
        private System.Windows.Forms.Button btnView;
    }
}