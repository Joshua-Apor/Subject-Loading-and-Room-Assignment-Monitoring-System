namespace IT13_Room_Assignment_Monitoring_System.Forms.Shared_All
{
    partial class ucFacultySchedule
    {
        private void InitializeComponent()
        {
            this._heading = new System.Windows.Forms.Label();
            this._grid = new IT13_Room_Assignment_Monitoring_System.ScheduleCalendarDialog.MergedCalendarGrid();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            //
            // _heading
            //
            this._heading.BackColor = System.Drawing.Color.White;
            this._heading.Dock = System.Windows.Forms.DockStyle.Top;
            this._heading.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._heading.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this._heading.Name = "_heading";
            this._heading.Padding = new System.Windows.Forms.Padding(20, 12, 370, 8);
            this._heading.Size = new System.Drawing.Size(1200, 76);
            this._heading.TabIndex = 0;
            this._heading.Text = "Faculty Schedule";
            this._heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _grid
            //
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this._grid.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this._grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(16, 61, 44);
            this._grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this._grid.ColumnHeadersHeight = 42;
            this._grid.Columns.Add("time", "Time");
            this._grid.Columns[0].FillWeight = 65F;
            this._grid.Columns.Add("Monday", "Monday");
            this._grid.Columns.Add("Tuesday", "Tuesday");
            this._grid.Columns.Add("Wednesday", "Wednesday");
            this._grid.Columns.Add("Thursday", "Thursday");
            this._grid.Columns.Add("Friday", "Friday");
            this._grid.Columns.Add("Saturday", "Saturday");
            this._grid.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this._grid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._grid.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(2);
            this._grid.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.RowTemplate.Height = 32;
            this._grid.TabIndex = 1;
            //
            // ucFacultySchedule
            //
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 245);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._heading);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(640, 420);
            this.Name = "ucFacultySchedule";
            this.Size = new System.Drawing.Size(1200, 800);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
