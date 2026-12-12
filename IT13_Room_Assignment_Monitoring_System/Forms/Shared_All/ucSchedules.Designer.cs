namespace IT13_Room_Assignment_Monitoring_System
{
    partial class ucSchedules
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel cardMain;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlArchiveBannerHost;
        private System.Windows.Forms.Panel pnlArchiveBanner;
        private System.Windows.Forms.Label lblArchiveBanner;
        private System.Windows.Forms.Button btnSwitchCurrent;
        private System.Windows.Forms.Button btnNewSched;
        private System.Windows.Forms.Label lblScheduleSemester;
        private System.Windows.Forms.ComboBox cmbSubjectCodeFilter;
        private System.Windows.Forms.Button btnAddSlots;
        private System.Windows.Forms.Button btnEditSchedule;
        private System.Windows.Forms.Button btnDeleteSchedule;
        private System.Windows.Forms.DataGridView dgvSchedules;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedSubj;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedFac;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConflict;
        private System.Windows.Forms.Button btnMonday;
        private System.Windows.Forms.Button btnTuesday;
        private System.Windows.Forms.Button btnWednesday;
        private System.Windows.Forms.Button btnThursday;
        private System.Windows.Forms.Button btnFriday;
        private System.Windows.Forms.Button btnSaturday;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.ComboBox cmbMeridiem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvSchedules = new System.Windows.Forms.DataGridView();
            this.colDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedSubj = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedFac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConflict = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardMain = new System.Windows.Forms.Panel();
            this.pnlArchiveBannerHost = new System.Windows.Forms.Panel();
            this.pnlArchiveBanner = new System.Windows.Forms.Panel();
            this.btnSwitchCurrent = new System.Windows.Forms.Button();
            this.lblArchiveBanner = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.cmbMeridiem = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSaturday = new System.Windows.Forms.Button();
            this.btnFriday = new System.Windows.Forms.Button();
            this.btnThursday = new System.Windows.Forms.Button();
            this.btnWednesday = new System.Windows.Forms.Button();
            this.btnTuesday = new System.Windows.Forms.Button();
            this.btnMonday = new System.Windows.Forms.Button();
            this.btnNewSched = new System.Windows.Forms.Button();
            this.lblScheduleSemester = new System.Windows.Forms.Label();
            this.cmbSubjectCodeFilter = new System.Windows.Forms.ComboBox();
            this.btnAddSlots = new System.Windows.Forms.Button();
            this.btnEditSchedule = new System.Windows.Forms.Button();
            this.btnDeleteSchedule = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).BeginInit();
            this.cardMain.SuspendLayout();
            this.pnlArchiveBannerHost.SuspendLayout();
            this.pnlArchiveBanner.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSchedules
            // 
            this.dgvSchedules.AllowUserToAddRows = false;
            this.dgvSchedules.AllowUserToDeleteRows = false;
            this.dgvSchedules.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.dgvSchedules.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedules.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedules.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSchedules.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSchedules.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.dgvSchedules.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSchedules.ColumnHeadersHeight = 40;
            this.dgvSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSchedules.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDay,
            this.colSchedTime,
            this.colSchedSubj,
            this.colSchedCode,
            this.colSchedFac,
            this.colSchedRoom,
            this.colConflict});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSchedules.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSchedules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSchedules.EnableHeadersVisualStyles = false;
            this.dgvSchedules.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(231)))), ((int)(((byte)(226)))));
            this.dgvSchedules.Location = new System.Drawing.Point(24, 188);
            this.dgvSchedules.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSchedules.MultiSelect = false;
            this.dgvSchedules.Name = "dgvSchedules";
            this.dgvSchedules.ReadOnly = true;
            this.dgvSchedules.RowHeadersVisible = false;
            this.dgvSchedules.RowHeadersWidth = 51;
            this.dgvSchedules.RowTemplate.Height = 36;
            this.dgvSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedules.Size = new System.Drawing.Size(1186, 628);
            this.dgvSchedules.TabIndex = 0;
            // 
            // colDay
            // 
            this.colDay.HeaderText = "Day(s)";
            this.colDay.MinimumWidth = 6;
            this.colDay.Name = "colDay";
            this.colDay.ReadOnly = true;
            // 
            // colSchedTime
            // 
            this.colSchedTime.HeaderText = "Time";
            this.colSchedTime.MinimumWidth = 6;
            this.colSchedTime.Name = "colSchedTime";
            this.colSchedTime.ReadOnly = true;
            // 
            // colSchedSubj
            // 
            this.colSchedSubj.HeaderText = "Subject";
            this.colSchedSubj.MinimumWidth = 6;
            this.colSchedSubj.Name = "colSchedSubj";
            this.colSchedSubj.ReadOnly = true;
            // 
            // colSchedCode
            // 
            this.colSchedCode.HeaderText = "Subject Code";
            this.colSchedCode.MinimumWidth = 6;
            this.colSchedCode.Name = "colSchedCode";
            this.colSchedCode.ReadOnly = true;
            // 
            // colSchedFac
            // 
            this.colSchedFac.HeaderText = "Instructor";
            this.colSchedFac.MinimumWidth = 6;
            this.colSchedFac.Name = "colSchedFac";
            this.colSchedFac.ReadOnly = true;
            // 
            // colSchedRoom
            // 
            this.colSchedRoom.HeaderText = "Assigned Room";
            this.colSchedRoom.MinimumWidth = 6;
            this.colSchedRoom.Name = "colSchedRoom";
            this.colSchedRoom.ReadOnly = true;
            // 
            // colConflict
            // 
            this.colConflict.HeaderText = "Conflict Check";
            this.colConflict.MinimumWidth = 6;
            this.colConflict.Name = "colConflict";
            this.colConflict.ReadOnly = true;
            // 
            // cardMain
            // 
            this.cardMain.BackColor = System.Drawing.Color.White;
            this.cardMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardMain.Controls.Add(this.dgvSchedules);
            this.cardMain.Controls.Add(this.pnlArchiveBannerHost);
            this.cardMain.Controls.Add(this.pnlToolbar);
            this.cardMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardMain.Location = new System.Drawing.Point(28, 24);
            this.cardMain.Margin = new System.Windows.Forms.Padding(4);
            this.cardMain.Name = "cardMain";
            this.cardMain.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.cardMain.Size = new System.Drawing.Size(1244, 852);
            this.cardMain.TabIndex = 0;
            // 
            // pnlArchiveBannerHost
            // 
            this.pnlArchiveBannerHost.BackColor = System.Drawing.Color.White;
            this.pnlArchiveBannerHost.Controls.Add(this.pnlArchiveBanner);
            this.pnlArchiveBannerHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlArchiveBannerHost.Location = new System.Drawing.Point(24, 134);
            this.pnlArchiveBannerHost.Name = "pnlArchiveBannerHost";
            this.pnlArchiveBannerHost.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlArchiveBannerHost.Size = new System.Drawing.Size(1194, 54);
            this.pnlArchiveBannerHost.TabIndex = 2;
            this.pnlArchiveBannerHost.Visible = false;
            // 
            // pnlArchiveBanner
            // 
            this.pnlArchiveBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(235)))));
            this.pnlArchiveBanner.Controls.Add(this.btnSwitchCurrent);
            this.pnlArchiveBanner.Controls.Add(this.lblArchiveBanner);
            this.pnlArchiveBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlArchiveBanner.Location = new System.Drawing.Point(0, 0);
            this.pnlArchiveBanner.Name = "pnlArchiveBanner";
            this.pnlArchiveBanner.Size = new System.Drawing.Size(1194, 44);
            this.pnlArchiveBanner.TabIndex = 0;
            // 
            // btnSwitchCurrent
            // 
            this.btnSwitchCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSwitchCurrent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.btnSwitchCurrent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwitchCurrent.FlatAppearance.BorderSize = 0;
            this.btnSwitchCurrent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwitchCurrent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSwitchCurrent.ForeColor = System.Drawing.Color.White;
            this.btnSwitchCurrent.Location = new System.Drawing.Point(984, 7);
            this.btnSwitchCurrent.Name = "btnSwitchCurrent";
            this.btnSwitchCurrent.Size = new System.Drawing.Size(196, 30);
            this.btnSwitchCurrent.TabIndex = 1;
            this.btnSwitchCurrent.Text = "Switch to Current Semester";
            this.btnSwitchCurrent.UseVisualStyleBackColor = false;
            // 
            // lblArchiveBanner
            // 
            this.lblArchiveBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblArchiveBanner.AutoEllipsis = true;
            this.lblArchiveBanner.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblArchiveBanner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblArchiveBanner.Location = new System.Drawing.Point(14, 7);
            this.lblArchiveBanner.Name = "lblArchiveBanner";
            this.lblArchiveBanner.Size = new System.Drawing.Size(956, 30);
            this.lblArchiveBanner.TabIndex = 0;
            this.lblArchiveBanner.Text = "Viewing Old Semester — Displaying historical class schedules.";
            this.lblArchiveBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Controls.Add(this.btnClearFilters);
            this.pnlToolbar.Controls.Add(this.cmbMeridiem);
            this.pnlToolbar.Controls.Add(this.label2);
            this.pnlToolbar.Controls.Add(this.txtTime);
            this.pnlToolbar.Controls.Add(this.label1);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.btnSaturday);
            this.pnlToolbar.Controls.Add(this.btnFriday);
            this.pnlToolbar.Controls.Add(this.btnThursday);
            this.pnlToolbar.Controls.Add(this.btnWednesday);
            this.pnlToolbar.Controls.Add(this.btnTuesday);
            this.pnlToolbar.Controls.Add(this.btnMonday);
            this.pnlToolbar.Controls.Add(this.btnNewSched);
            this.pnlToolbar.Controls.Add(this.lblScheduleSemester);
            this.pnlToolbar.Controls.Add(this.cmbSubjectCodeFilter);
            this.pnlToolbar.Controls.Add(this.btnAddSlots);
            this.pnlToolbar.Controls.Add(this.btnEditSchedule);
            this.pnlToolbar.Controls.Add(this.btnDeleteSchedule);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(24, 20);
            this.pnlToolbar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1194, 114);
            this.pnlToolbar.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.label1.Location = new System.Drawing.Point(6, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(72, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(270, 29);
            this.txtSearch.TabIndex = 1;
            // 
            // cmbSubjectCodeFilter
            // 
            this.cmbSubjectCodeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubjectCodeFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSubjectCodeFilter.Items.AddRange(new object[] {
            "All Subject Codes"});
            this.cmbSubjectCodeFilter.Location = new System.Drawing.Point(354, 10);
            this.cmbSubjectCodeFilter.Name = "cmbSubjectCodeFilter";
            this.cmbSubjectCodeFilter.Size = new System.Drawing.Size(185, 29);
            this.cmbSubjectCodeFilter.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.label2.Location = new System.Drawing.Point(552, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Time:";
            // 
            // txtTime
            // 
            this.txtTime.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTime.Location = new System.Drawing.Point(606, 10);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(84, 29);
            this.txtTime.TabIndex = 4;
            // 
            // cmbMeridiem
            // 
            this.cmbMeridiem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMeridiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbMeridiem.Items.AddRange(new object[] {
            "All",
            "AM",
            "PM"});
            this.cmbMeridiem.Location = new System.Drawing.Point(698, 10);
            this.cmbMeridiem.Name = "cmbMeridiem";
            this.cmbMeridiem.Size = new System.Drawing.Size(72, 29);
            this.cmbMeridiem.TabIndex = 5;
            // 
            // lblScheduleSemester
            // 
            this.lblScheduleSemester.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScheduleSemester.AutoEllipsis = true;
            this.lblScheduleSemester.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblScheduleSemester.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblScheduleSemester.Location = new System.Drawing.Point(784, 10);
            this.lblScheduleSemester.Name = "lblScheduleSemester";
            this.lblScheduleSemester.Size = new System.Drawing.Size(402, 29);
            this.lblScheduleSemester.TabIndex = 6;
            this.lblScheduleSemester.Text = "Semester: AY 2026-2027 • 1st Semester";
            this.lblScheduleSemester.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnMonday
            // 
            this.btnMonday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnMonday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMonday.FlatAppearance.BorderSize = 0;
            this.btnMonday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMonday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMonday.ForeColor = System.Drawing.Color.White;
            this.btnMonday.Location = new System.Drawing.Point(6, 56);
            this.btnMonday.Name = "btnMonday";
            this.btnMonday.Size = new System.Drawing.Size(118, 42);
            this.btnMonday.TabIndex = 7;
            this.btnMonday.Text = "Monday";
            this.btnMonday.UseVisualStyleBackColor = false;
            // 
            // btnTuesday
            // 
            this.btnTuesday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnTuesday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTuesday.FlatAppearance.BorderSize = 0;
            this.btnTuesday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTuesday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTuesday.ForeColor = System.Drawing.Color.White;
            this.btnTuesday.Location = new System.Drawing.Point(132, 56);
            this.btnTuesday.Name = "btnTuesday";
            this.btnTuesday.Size = new System.Drawing.Size(118, 42);
            this.btnTuesday.TabIndex = 8;
            this.btnTuesday.Text = "Tuesday";
            this.btnTuesday.UseVisualStyleBackColor = false;
            // 
            // btnWednesday
            // 
            this.btnWednesday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnWednesday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWednesday.FlatAppearance.BorderSize = 0;
            this.btnWednesday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWednesday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnWednesday.ForeColor = System.Drawing.Color.White;
            this.btnWednesday.Location = new System.Drawing.Point(258, 56);
            this.btnWednesday.Name = "btnWednesday";
            this.btnWednesday.Size = new System.Drawing.Size(118, 42);
            this.btnWednesday.TabIndex = 9;
            this.btnWednesday.Text = "Wednesday";
            this.btnWednesday.UseVisualStyleBackColor = false;
            // 
            // btnThursday
            // 
            this.btnThursday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnThursday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThursday.FlatAppearance.BorderSize = 0;
            this.btnThursday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThursday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThursday.ForeColor = System.Drawing.Color.White;
            this.btnThursday.Location = new System.Drawing.Point(384, 56);
            this.btnThursday.Name = "btnThursday";
            this.btnThursday.Size = new System.Drawing.Size(118, 42);
            this.btnThursday.TabIndex = 10;
            this.btnThursday.Text = "Thursday";
            this.btnThursday.UseVisualStyleBackColor = false;
            // 
            // btnFriday
            // 
            this.btnFriday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnFriday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFriday.FlatAppearance.BorderSize = 0;
            this.btnFriday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFriday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFriday.ForeColor = System.Drawing.Color.White;
            this.btnFriday.Location = new System.Drawing.Point(510, 56);
            this.btnFriday.Name = "btnFriday";
            this.btnFriday.Size = new System.Drawing.Size(118, 42);
            this.btnFriday.TabIndex = 11;
            this.btnFriday.Text = "Friday";
            this.btnFriday.UseVisualStyleBackColor = false;
            // 
            // btnSaturday
            // 
            this.btnSaturday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnSaturday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaturday.FlatAppearance.BorderSize = 0;
            this.btnSaturday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaturday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaturday.ForeColor = System.Drawing.Color.White;
            this.btnSaturday.Location = new System.Drawing.Point(636, 56);
            this.btnSaturday.Name = "btnSaturday";
            this.btnSaturday.Size = new System.Drawing.Size(118, 42);
            this.btnSaturday.TabIndex = 12;
            this.btnSaturday.Text = "Saturday";
            this.btnSaturday.UseVisualStyleBackColor = false;
            // 
            // btnClearFilters
            // 
            this.btnClearFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnClearFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilters.FlatAppearance.BorderSize = 0;
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClearFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnClearFilters.Location = new System.Drawing.Point(766, 56);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(92, 42);
            this.btnClearFilters.TabIndex = 13;
            this.btnClearFilters.Text = "Reset";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            // 
            // btnNewSched
            // 
            this.btnNewSched.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewSched.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.btnNewSched.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewSched.FlatAppearance.BorderSize = 0;
            this.btnNewSched.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewSched.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNewSched.ForeColor = System.Drawing.Color.White;
            this.btnNewSched.Location = new System.Drawing.Point(1006, 56);
            this.btnNewSched.Name = "btnNewSched";
            this.btnNewSched.Size = new System.Drawing.Size(180, 42);
            this.btnNewSched.TabIndex = 14;
            this.btnNewSched.Text = "+ Create Schedule";
            this.btnNewSched.UseVisualStyleBackColor = false;
            this.btnNewSched.Visible = false;
            this.btnNewSched.Click += new System.EventHandler(this.btnNewSched_Click);
            // 
            // btnAddSlots
            // 
            this.btnAddSlots.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddSlots.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnAddSlots.Enabled = false;
            this.btnAddSlots.FlatAppearance.BorderSize = 0;
            this.btnAddSlots.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSlots.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddSlots.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnAddSlots.Location = new System.Drawing.Point(878, 56);
            this.btnAddSlots.Name = "btnAddSlots";
            this.btnAddSlots.Size = new System.Drawing.Size(113, 42);
            this.btnAddSlots.TabIndex = 15;
            this.btnAddSlots.Text = "Add Slots";
            this.btnAddSlots.UseVisualStyleBackColor = false;
            this.btnAddSlots.Visible = false;
            // 
            // btnEditSchedule
            // 
            this.btnEditSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnEditSchedule.Enabled = false;
            this.btnEditSchedule.FlatAppearance.BorderSize = 0;
            this.btnEditSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditSchedule.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditSchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnEditSchedule.Location = new System.Drawing.Point(1002, 56);
            this.btnEditSchedule.Name = "btnEditSchedule";
            this.btnEditSchedule.Size = new System.Drawing.Size(80, 42);
            this.btnEditSchedule.TabIndex = 16;
            this.btnEditSchedule.Text = "Edit";
            this.btnEditSchedule.UseVisualStyleBackColor = false;
            this.btnEditSchedule.Visible = false;
            // 
            // btnDeleteSchedule
            // 
            this.btnDeleteSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnDeleteSchedule.Enabled = false;
            this.btnDeleteSchedule.FlatAppearance.BorderSize = 0;
            this.btnDeleteSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSchedule.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteSchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnDeleteSchedule.Location = new System.Drawing.Point(1093, 56);
            this.btnDeleteSchedule.Name = "btnDeleteSchedule";
            this.btnDeleteSchedule.Size = new System.Drawing.Size(93, 42);
            this.btnDeleteSchedule.TabIndex = 17;
            this.btnDeleteSchedule.Text = "Delete";
            this.btnDeleteSchedule.UseVisualStyleBackColor = false;
            this.btnDeleteSchedule.Visible = false;
            // 
            // ucSchedules
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.cardMain);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1100, 750);
            this.Name = "ucSchedules";
            this.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
            this.Size = new System.Drawing.Size(1300, 900);
            this.Load += new System.EventHandler(this.frmSchedules_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            this.cardMain.ResumeLayout(false);
            this.pnlArchiveBannerHost.ResumeLayout(false);
            this.pnlArchiveBanner.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}