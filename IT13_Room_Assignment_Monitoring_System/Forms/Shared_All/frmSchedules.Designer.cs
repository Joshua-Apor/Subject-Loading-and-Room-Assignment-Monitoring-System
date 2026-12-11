namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmSchedules
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel cardMain;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.ComboBox cmbDay;
        private System.Windows.Forms.Button btnNewSched;
        private System.Windows.Forms.Label lblScheduleTerm;
        private System.Windows.Forms.TextBox txtScheduleSearch;
        private System.Windows.Forms.ComboBox cmbBlockFilter;
        private System.Windows.Forms.Button btnAddBlockSlots;
        private System.Windows.Forms.Button btnEditSchedule;
        private System.Windows.Forms.Button btnDeleteSchedule;
        private System.Windows.Forms.DataGridView dgvSchedules;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedSubj;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedSec;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedFac;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSchedRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConflict;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvSchedules = new System.Windows.Forms.DataGridView();
            this.colDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedSubj = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedSec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedFac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSchedRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConflict = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardMain = new System.Windows.Forms.Panel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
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
            this.cmbDay = new System.Windows.Forms.ComboBox();
            this.lblScheduleTerm = new System.Windows.Forms.Label();
            this.txtScheduleSearch = new System.Windows.Forms.TextBox();
            this.cmbBlockFilter = new System.Windows.Forms.ComboBox();
            this.btnAddBlockSlots = new System.Windows.Forms.Button();
            this.btnEditSchedule = new System.Windows.Forms.Button();
            this.btnDeleteSchedule = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).BeginInit();
            this.cardMain.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSchedules
            // 
            this.dgvSchedules.AllowUserToAddRows = false;
            this.dgvSchedules.AllowUserToDeleteRows = false;
            this.dgvSchedules.AllowUserToResizeRows = false;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(250)))));
            this.dgvSchedules.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedules.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedules.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSchedules.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSchedules.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.dgvSchedules.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.dgvSchedules.ColumnHeadersHeight = 40;
            this.dgvSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSchedules.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDay,
            this.colSchedTime,
            this.colSchedSubj,
            this.colSchedSec,
            this.colSchedFac,
            this.colSchedRoom,
            this.colConflict});
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle18.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSchedules.DefaultCellStyle = dataGridViewCellStyle18;
            this.dgvSchedules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSchedules.EnableHeadersVisualStyles = false;
            this.dgvSchedules.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(231)))), ((int)(((byte)(226)))));
            this.dgvSchedules.Location = new System.Drawing.Point(24, 179);
            this.dgvSchedules.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSchedules.MultiSelect = false;
            this.dgvSchedules.Name = "dgvSchedules";
            this.dgvSchedules.ReadOnly = true;
            this.dgvSchedules.RowHeadersVisible = false;
            this.dgvSchedules.RowHeadersWidth = 51;
            this.dgvSchedules.RowTemplate.Height = 36;
            this.dgvSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedules.Size = new System.Drawing.Size(1186, 637);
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
            this.colSchedTime.HeaderText = "Time Slot";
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
            // colSchedSec
            // 
            this.colSchedSec.HeaderText = "Block / Section";
            this.colSchedSec.MinimumWidth = 6;
            this.colSchedSec.Name = "colSchedSec";
            this.colSchedSec.ReadOnly = true;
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
            this.cardMain.Controls.Add(this.pnlToolbar);
            this.cardMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardMain.Location = new System.Drawing.Point(32, 30);
            this.cardMain.Margin = new System.Windows.Forms.Padding(4);
            this.cardMain.Name = "cardMain";
            this.cardMain.Padding = new System.Windows.Forms.Padding(24, 22, 24, 22);
            this.cardMain.Size = new System.Drawing.Size(1236, 840);
            this.cardMain.TabIndex = 0;
            // 
            // pnlToolbar
            // 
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
            this.pnlToolbar.Controls.Add(this.cmbDay);
            this.pnlToolbar.Controls.Add(this.lblScheduleTerm);
            this.pnlToolbar.Controls.Add(this.txtScheduleSearch);
            this.pnlToolbar.Controls.Add(this.cmbBlockFilter);
            this.pnlToolbar.Controls.Add(this.btnAddBlockSlots);
            this.pnlToolbar.Controls.Add(this.btnEditSchedule);
            this.pnlToolbar.Controls.Add(this.btnDeleteSchedule);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(24, 22);
            this.pnlToolbar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1186, 157);
            this.pnlToolbar.TabIndex = 1;
            // 
            // cmbMeridiem
            // 
            this.cmbMeridiem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMeridiem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbMeridiem.Items.AddRange(new object[] {
            "All Blocks"});
            this.cmbMeridiem.Location = new System.Drawing.Point(564, 62);
            this.cmbMeridiem.Margin = new System.Windows.Forms.Padding(4);
            this.cmbMeridiem.Name = "cmbMeridiem";
            this.cmbMeridiem.Size = new System.Drawing.Size(85, 28);
            this.cmbMeridiem.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.label2.Location = new System.Drawing.Point(387, 66);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 20);
            this.label2.TabIndex = 15;
            this.label2.Text = "Time:";
            // 
            // txtTime
            // 
            this.txtTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTime.Location = new System.Drawing.Point(439, 62);
            this.txtTime.Margin = new System.Windows.Forms.Padding(4);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(104, 27);
            this.txtTime.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.label1.Location = new System.Drawing.Point(13, 65);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.Location = new System.Drawing.Point(80, 62);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(279, 27);
            this.txtSearch.TabIndex = 12;
            // 
            // btnSaturday
            // 
            this.btnSaturday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnSaturday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaturday.FlatAppearance.BorderSize = 0;
            this.btnSaturday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaturday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaturday.ForeColor = System.Drawing.Color.White;
            this.btnSaturday.Location = new System.Drawing.Point(640, 106);
            this.btnSaturday.Margin = new System.Windows.Forms.Padding(4);
            this.btnSaturday.Name = "btnSaturday";
            this.btnSaturday.Size = new System.Drawing.Size(118, 43);
            this.btnSaturday.TabIndex = 11;
            this.btnSaturday.Text = "Saturday";
            this.btnSaturday.UseVisualStyleBackColor = false;
            // 
            // btnFriday
            // 
            this.btnFriday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnFriday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFriday.FlatAppearance.BorderSize = 0;
            this.btnFriday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFriday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFriday.ForeColor = System.Drawing.Color.White;
            this.btnFriday.Location = new System.Drawing.Point(514, 106);
            this.btnFriday.Margin = new System.Windows.Forms.Padding(4);
            this.btnFriday.Name = "btnFriday";
            this.btnFriday.Size = new System.Drawing.Size(118, 43);
            this.btnFriday.TabIndex = 10;
            this.btnFriday.Text = "Friday";
            this.btnFriday.UseVisualStyleBackColor = false;
            // 
            // btnThursday
            // 
            this.btnThursday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnThursday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThursday.FlatAppearance.BorderSize = 0;
            this.btnThursday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThursday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThursday.ForeColor = System.Drawing.Color.White;
            this.btnThursday.Location = new System.Drawing.Point(388, 106);
            this.btnThursday.Margin = new System.Windows.Forms.Padding(4);
            this.btnThursday.Name = "btnThursday";
            this.btnThursday.Size = new System.Drawing.Size(118, 43);
            this.btnThursday.TabIndex = 9;
            this.btnThursday.Text = "Thursday";
            this.btnThursday.UseVisualStyleBackColor = false;
            // 
            // btnWednesday
            // 
            this.btnWednesday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnWednesday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWednesday.FlatAppearance.BorderSize = 0;
            this.btnWednesday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWednesday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnWednesday.ForeColor = System.Drawing.Color.White;
            this.btnWednesday.Location = new System.Drawing.Point(262, 106);
            this.btnWednesday.Margin = new System.Windows.Forms.Padding(4);
            this.btnWednesday.Name = "btnWednesday";
            this.btnWednesday.Size = new System.Drawing.Size(118, 43);
            this.btnWednesday.TabIndex = 8;
            this.btnWednesday.Text = "Wednesday";
            this.btnWednesday.UseVisualStyleBackColor = false;
            // 
            // btnTuesday
            // 
            this.btnTuesday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnTuesday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTuesday.FlatAppearance.BorderSize = 0;
            this.btnTuesday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTuesday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTuesday.ForeColor = System.Drawing.Color.White;
            this.btnTuesday.Location = new System.Drawing.Point(136, 106);
            this.btnTuesday.Margin = new System.Windows.Forms.Padding(4);
            this.btnTuesday.Name = "btnTuesday";
            this.btnTuesday.Size = new System.Drawing.Size(118, 43);
            this.btnTuesday.TabIndex = 7;
            this.btnTuesday.Text = "Tuesday";
            this.btnTuesday.UseVisualStyleBackColor = false;
            // 
            // btnMonday
            // 
            this.btnMonday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(179)))), ((int)(((byte)(121)))));
            this.btnMonday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMonday.FlatAppearance.BorderSize = 0;
            this.btnMonday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMonday.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMonday.ForeColor = System.Drawing.Color.White;
            this.btnMonday.Location = new System.Drawing.Point(10, 106);
            this.btnMonday.Margin = new System.Windows.Forms.Padding(4);
            this.btnMonday.Name = "btnMonday";
            this.btnMonday.Size = new System.Drawing.Size(118, 43);
            this.btnMonday.TabIndex = 6;
            this.btnMonday.Text = "Monday";
            this.btnMonday.UseVisualStyleBackColor = false;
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
            this.btnNewSched.Location = new System.Drawing.Point(997, 53);
            this.btnNewSched.Margin = new System.Windows.Forms.Padding(4);
            this.btnNewSched.Name = "btnNewSched";
            this.btnNewSched.Size = new System.Drawing.Size(180, 42);
            this.btnNewSched.TabIndex = 0;
            this.btnNewSched.Text = "+ Create Schedule";
            this.btnNewSched.UseVisualStyleBackColor = false;
            this.btnNewSched.Click += new System.EventHandler(this.btnNewSched_Click);
            // 
            // cmbDay
            // 
            this.cmbDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDay.Items.AddRange(new object[] {
            "All Days"});
            this.cmbDay.Location = new System.Drawing.Point(17, 10);
            this.cmbDay.Margin = new System.Windows.Forms.Padding(4);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(199, 29);
            this.cmbDay.TabIndex = 0;
            // 
            // lblScheduleTerm
            // 
            this.lblScheduleTerm.AutoSize = true;
            this.lblScheduleTerm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblScheduleTerm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblScheduleTerm.Location = new System.Drawing.Point(227, 14);
            this.lblScheduleTerm.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblScheduleTerm.Name = "lblScheduleTerm";
            this.lblScheduleTerm.Size = new System.Drawing.Size(182, 20);
            this.lblScheduleTerm.TabIndex = 1;
            this.lblScheduleTerm.Text = "No active academic term";
            // 
            // txtScheduleSearch
            // 
            this.txtScheduleSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtScheduleSearch.Location = new System.Drawing.Point(530, 11);
            this.txtScheduleSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtScheduleSearch.Name = "txtScheduleSearch";
            this.txtScheduleSearch.Size = new System.Drawing.Size(279, 27);
            this.txtScheduleSearch.TabIndex = 1;
            // 
            // cmbBlockFilter
            // 
            this.cmbBlockFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBlockFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBlockFilter.Items.AddRange(new object[] {
            "All Blocks"});
            this.cmbBlockFilter.Location = new System.Drawing.Point(835, 11);
            this.cmbBlockFilter.Margin = new System.Windows.Forms.Padding(4);
            this.cmbBlockFilter.Name = "cmbBlockFilter";
            this.cmbBlockFilter.Size = new System.Drawing.Size(212, 28);
            this.cmbBlockFilter.TabIndex = 2;
            // 
            // btnAddBlockSlots
            // 
            this.btnAddBlockSlots.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddBlockSlots.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnAddBlockSlots.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnAddBlockSlots.Enabled = false;
            this.btnAddBlockSlots.FlatAppearance.BorderSize = 0;
            this.btnAddBlockSlots.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBlockSlots.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddBlockSlots.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnAddBlockSlots.Location = new System.Drawing.Point(869, 107);
            this.btnAddBlockSlots.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddBlockSlots.Name = "btnAddBlockSlots";
            this.btnAddBlockSlots.Size = new System.Drawing.Size(113, 42);
            this.btnAddBlockSlots.TabIndex = 3;
            this.btnAddBlockSlots.Text = "Add Slots";
            this.btnAddBlockSlots.UseVisualStyleBackColor = false;
            // 
            // btnEditSchedule
            // 
            this.btnEditSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnEditSchedule.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnEditSchedule.Enabled = false;
            this.btnEditSchedule.FlatAppearance.BorderSize = 0;
            this.btnEditSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditSchedule.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditSchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnEditSchedule.Location = new System.Drawing.Point(993, 107);
            this.btnEditSchedule.Margin = new System.Windows.Forms.Padding(4);
            this.btnEditSchedule.Name = "btnEditSchedule";
            this.btnEditSchedule.Size = new System.Drawing.Size(80, 42);
            this.btnEditSchedule.TabIndex = 4;
            this.btnEditSchedule.Text = "Edit";
            this.btnEditSchedule.UseVisualStyleBackColor = false;
            // 
            // btnDeleteSchedule
            // 
            this.btnDeleteSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(233)))), ((int)(((byte)(231)))));
            this.btnDeleteSchedule.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnDeleteSchedule.Enabled = false;
            this.btnDeleteSchedule.FlatAppearance.BorderSize = 0;
            this.btnDeleteSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSchedule.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteSchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.btnDeleteSchedule.Location = new System.Drawing.Point(1084, 107);
            this.btnDeleteSchedule.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteSchedule.Name = "btnDeleteSchedule";
            this.btnDeleteSchedule.Size = new System.Drawing.Size(93, 42);
            this.btnDeleteSchedule.TabIndex = 5;
            this.btnDeleteSchedule.Text = "Delete";
            this.btnDeleteSchedule.UseVisualStyleBackColor = false;
            // 
            // frmSchedules
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.cardMain);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1200, 900);
            this.Name = "frmSchedules";
            this.Padding = new System.Windows.Forms.Padding(32, 30, 32, 30);
            this.Size = new System.Drawing.Size(1300, 900);
            this.Load += new System.EventHandler(this.frmSchedules_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            this.cardMain.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnMonday;
        private System.Windows.Forms.Button btnTuesday;
        private System.Windows.Forms.ComboBox cmbMeridiem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSaturday;
        private System.Windows.Forms.Button btnFriday;
        private System.Windows.Forms.Button btnThursday;
        private System.Windows.Forms.Button btnWednesday;
    }
}
