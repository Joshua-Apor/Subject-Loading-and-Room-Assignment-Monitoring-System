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
            System.Windows.Forms.DataGridViewCellStyle dgvSchedulesAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvSchedulesHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvSchedulesCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.cmbDay = new System.Windows.Forms.ComboBox();
            this.btnNewSched = new System.Windows.Forms.Button();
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

            this.cardMain.BackColor = System.Drawing.Color.White;
            this.cardMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardMain.Controls.Add(this.dgvSchedules);
            this.cardMain.Controls.Add(this.pnlToolbar);
            this.cardMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardMain.Padding = new System.Windows.Forms.Padding(18);

            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Size = new System.Drawing.Size(989, 92);

            this.cmbDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDay.Items.Add("All Days");
            this.cmbDay.Location = new System.Drawing.Point(0, 6);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(150, 25);
            this.cmbDay.TabIndex = 0;

            this.btnNewSched.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewSched.BackColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.btnNewSched.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewSched.FlatAppearance.BorderSize = 0;
            this.btnNewSched.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewSched.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNewSched.ForeColor = System.Drawing.Color.White;
            this.btnNewSched.Location = new System.Drawing.Point(850, 4);
            this.btnNewSched.Name = "btnNewSched";
            this.btnNewSched.Size = new System.Drawing.Size(135, 34);
            this.btnNewSched.Text = "+ Create Schedule";
            this.btnNewSched.UseVisualStyleBackColor = false;
            this.btnNewSched.Click += new System.EventHandler(this.btnNewSched_Click);

            this.lblScheduleTerm.AutoSize = true;
            this.lblScheduleTerm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblScheduleTerm.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblScheduleTerm.Location = new System.Drawing.Point(170, 11);
            this.lblScheduleTerm.Name = "lblScheduleTerm";
            this.lblScheduleTerm.Size = new System.Drawing.Size(150, 15);
            this.lblScheduleTerm.Text = "No active academic term";

            this.txtScheduleSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtScheduleSearch.Location = new System.Drawing.Point(360, 6);
            this.txtScheduleSearch.Name = "txtScheduleSearch";
            this.txtScheduleSearch.Size = new System.Drawing.Size(210, 23);
            this.txtScheduleSearch.TabIndex = 1;

            this.cmbBlockFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBlockFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbBlockFilter.Items.Add("All Blocks");
            this.cmbBlockFilter.Location = new System.Drawing.Point(585, 6);
            this.cmbBlockFilter.Name = "cmbBlockFilter";
            this.cmbBlockFilter.Size = new System.Drawing.Size(160, 25);
            this.cmbBlockFilter.TabIndex = 2;

            this.btnAddBlockSlots.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddBlockSlots.BackColor = System.Drawing.Color.FromArgb(229, 233, 231);
            this.btnAddBlockSlots.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnAddBlockSlots.Enabled = false;
            this.btnAddBlockSlots.FlatAppearance.BorderSize = 0;
            this.btnAddBlockSlots.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBlockSlots.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddBlockSlots.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.btnAddBlockSlots.Location = new System.Drawing.Point(750, 50);
            this.btnAddBlockSlots.Name = "btnAddBlockSlots";
            this.btnAddBlockSlots.Size = new System.Drawing.Size(85, 34);
            this.btnAddBlockSlots.Text = "Add Slots";
            this.btnAddBlockSlots.UseVisualStyleBackColor = false;

            this.btnEditSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEditSchedule.BackColor = System.Drawing.Color.FromArgb(229, 233, 231);
            this.btnEditSchedule.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnEditSchedule.Enabled = false;
            this.btnEditSchedule.FlatAppearance.BorderSize = 0;
            this.btnEditSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditSchedule.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditSchedule.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.btnEditSchedule.Location = new System.Drawing.Point(843, 50);
            this.btnEditSchedule.Name = "btnEditSchedule";
            this.btnEditSchedule.Size = new System.Drawing.Size(60, 34);
            this.btnEditSchedule.Text = "Edit";
            this.btnEditSchedule.UseVisualStyleBackColor = false;

            this.btnDeleteSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteSchedule.BackColor = System.Drawing.Color.FromArgb(229, 233, 231);
            this.btnDeleteSchedule.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnDeleteSchedule.Enabled = false;
            this.btnDeleteSchedule.FlatAppearance.BorderSize = 0;
            this.btnDeleteSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSchedule.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteSchedule.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.btnDeleteSchedule.Location = new System.Drawing.Point(911, 50);
            this.btnDeleteSchedule.Name = "btnDeleteSchedule";
            this.btnDeleteSchedule.Size = new System.Drawing.Size(70, 34);
            this.btnDeleteSchedule.Text = "Delete";
            this.btnDeleteSchedule.UseVisualStyleBackColor = false;
            this.pnlToolbar.Controls.Add(this.btnNewSched);
            this.pnlToolbar.Controls.Add(this.cmbDay);
            this.pnlToolbar.Controls.Add(this.lblScheduleTerm);
            this.pnlToolbar.Controls.Add(this.txtScheduleSearch);
            this.pnlToolbar.Controls.Add(this.cmbBlockFilter);
            this.pnlToolbar.Controls.Add(this.btnAddBlockSlots);
            this.pnlToolbar.Controls.Add(this.btnEditSchedule);
            this.pnlToolbar.Controls.Add(this.btnDeleteSchedule);

            this.dgvSchedules.AllowUserToAddRows = false;
            this.dgvSchedules.AllowUserToDeleteRows = false;
            this.dgvSchedules.AllowUserToResizeRows = false;
            dgvSchedulesAltStyle.BackColor = System.Drawing.Color.FromArgb(249, 252, 250);
            this.dgvSchedules.AlternatingRowsDefaultCellStyle = dgvSchedulesAltStyle;
            this.dgvSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedules.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedules.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSchedules.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSchedules.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvSchedulesHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvSchedulesHeaderStyle.BackColor = System.Drawing.Color.FromArgb(16, 61, 44);
            dgvSchedulesHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dgvSchedulesHeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvSchedulesHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.dgvSchedules.ColumnHeadersDefaultCellStyle = dgvSchedulesHeaderStyle;
            this.dgvSchedules.ColumnHeadersHeight = 40;
            this.dgvSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSchedules.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colDay, this.colSchedTime, this.colSchedSubj, this.colSchedSec, this.colSchedFac, this.colSchedRoom, this.colConflict });
            dgvSchedulesCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvSchedulesCellStyle.BackColor = System.Drawing.Color.White;
            dgvSchedulesCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvSchedulesCellStyle.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            dgvSchedulesCellStyle.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            dgvSchedulesCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(209, 250, 229);
            dgvSchedulesCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(16, 61, 44);
            this.dgvSchedules.DefaultCellStyle = dgvSchedulesCellStyle;
            this.dgvSchedules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSchedules.EnableHeadersVisualStyles = false;
            this.dgvSchedules.GridColor = System.Drawing.Color.FromArgb(222, 231, 226);
            this.dgvSchedules.MultiSelect = false;
            this.dgvSchedules.Name = "dgvSchedules";
            this.dgvSchedules.ReadOnly = true;
            this.dgvSchedules.RowHeadersVisible = false;
            this.dgvSchedules.RowTemplate.Height = 36;
            this.dgvSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.colDay.HeaderText = "Day(s)";
            this.colDay.Name = "colDay";
            this.colDay.ReadOnly = true;
            this.colSchedTime.HeaderText = "Time Slot";
            this.colSchedTime.Name = "colSchedTime";
            this.colSchedTime.ReadOnly = true;
            this.colSchedSubj.HeaderText = "Subject";
            this.colSchedSubj.Name = "colSchedSubj";
            this.colSchedSubj.ReadOnly = true;
            this.colSchedSec.HeaderText = "Block / Section";
            this.colSchedSec.Name = "colSchedSec";
            this.colSchedSec.ReadOnly = true;
            this.colSchedFac.HeaderText = "Instructor";
            this.colSchedFac.Name = "colSchedFac";
            this.colSchedFac.ReadOnly = true;
            this.colSchedRoom.HeaderText = "Assigned Room";
            this.colSchedRoom.Name = "colSchedRoom";
            this.colSchedRoom.ReadOnly = true;
            this.colConflict.HeaderText = "Conflict Check";
            this.colConflict.Name = "colConflict";
            this.colConflict.ReadOnly = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 245);
            this.Controls.Add(this.cardMain);
            this.Name = "frmSchedules";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.Size = new System.Drawing.Size(1075, 704);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            this.cardMain.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
