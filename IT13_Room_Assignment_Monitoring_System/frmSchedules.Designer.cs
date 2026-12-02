namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmSchedules
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel cardMain;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.ComboBox cmbDay;
        private System.Windows.Forms.Button btnNewSched;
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
            this.pnlToolbar.Size = new System.Drawing.Size(989, 52);

            this.cmbDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDay.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDay.Items.AddRange(new object[] { "All Days", "MWF", "TTh", "Wednesday", "Saturday" });
            this.cmbDay.Location = new System.Drawing.Point(0, 6);
            this.cmbDay.Name = "cmbDay";
            this.cmbDay.Size = new System.Drawing.Size(160, 25);

            this.btnNewSched.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewSched.BackColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.btnNewSched.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewSched.FlatAppearance.BorderSize = 0;
            this.btnNewSched.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewSched.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNewSched.ForeColor = System.Drawing.Color.White;
            this.btnNewSched.Location = new System.Drawing.Point(830, 4);
            this.btnNewSched.Name = "btnNewSched";
            this.btnNewSched.Size = new System.Drawing.Size(155, 34);
            this.btnNewSched.Text = "+ Create Schedule";
            this.btnNewSched.UseVisualStyleBackColor = false;
            this.btnNewSched.Click += new System.EventHandler(this.btnNewSched_Click);

            this.pnlToolbar.Controls.Add(this.btnNewSched);
            this.pnlToolbar.Controls.Add(this.cmbDay);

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
