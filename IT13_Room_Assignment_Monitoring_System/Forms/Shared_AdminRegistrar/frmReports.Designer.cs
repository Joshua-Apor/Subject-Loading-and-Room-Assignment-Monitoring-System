namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmReports
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel cardMain;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbReport;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.DataGridView dgvReports;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRep1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRep2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRep3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRep4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRep5;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dgvReportsAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvReportsHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvReportsCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvReports = new System.Windows.Forms.DataGridView();
            this.colRep1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRep2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRep3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRep4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRep5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardMain = new System.Windows.Forms.Panel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbReport = new System.Windows.Forms.ComboBox();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.cardMain.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();

            this.cardMain.BackColor = System.Drawing.Color.White;
            this.cardMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardMain.Controls.Add(this.dgvReports);
            this.cardMain.Controls.Add(this.pnlToolbar);
            this.cardMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardMain.Padding = new System.Windows.Forms.Padding(18);

            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Size = new System.Drawing.Size(989, 52);

            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblType.Location = new System.Drawing.Point(0, 11);
            this.lblType.Text = "Report Type:";

            this.cmbReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReport.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbReport.Items.AddRange(new object[] { "Faculty Loading Report", "Room Utilization Report", "Master Class Schedule", "Schedule Conflict Audit" });
            this.cmbReport.Location = new System.Drawing.Point(95, 7);
            this.cmbReport.Name = "cmbReport";
            this.cmbReport.Size = new System.Drawing.Size(250, 25);

            this.btnPdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPdf.BackColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.btnPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPdf.FlatAppearance.BorderSize = 0;
            this.btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdf.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPdf.ForeColor = System.Drawing.Color.White;
            this.btnPdf.Location = new System.Drawing.Point(725, 5);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(125, 34);
            this.btnPdf.Text = "Export PDF";
            this.btnPdf.UseVisualStyleBackColor = false;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);

            this.btnExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExcel.BackColor = System.Drawing.Color.White;
            this.btnExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(222, 231, 226);
            this.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExcel.ForeColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.btnExcel.Location = new System.Drawing.Point(860, 5);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(125, 34);
            this.btnExcel.Text = "Export Excel";
            this.btnExcel.UseVisualStyleBackColor = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);

            this.pnlToolbar.Controls.Add(this.btnExcel);
            this.pnlToolbar.Controls.Add(this.btnPdf);
            this.pnlToolbar.Controls.Add(this.cmbReport);
            this.pnlToolbar.Controls.Add(this.lblType);

            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.AllowUserToDeleteRows = false;
            this.dgvReports.AllowUserToResizeRows = false;
            dgvReportsAltStyle.BackColor = System.Drawing.Color.FromArgb(249, 252, 250);
            this.dgvReports.AlternatingRowsDefaultCellStyle = dgvReportsAltStyle;
            this.dgvReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReports.BackgroundColor = System.Drawing.Color.White;
            this.dgvReports.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReports.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReports.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvReportsHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvReportsHeaderStyle.BackColor = System.Drawing.Color.FromArgb(16, 61, 44);
            dgvReportsHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dgvReportsHeaderStyle.ForeColor = System.Drawing.Color.White;
            dgvReportsHeaderStyle.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.dgvReports.ColumnHeadersDefaultCellStyle = dgvReportsHeaderStyle;
            this.dgvReports.ColumnHeadersHeight = 40;
            this.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReports.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colRep1, this.colRep2, this.colRep3, this.colRep4, this.colRep5 });
            dgvReportsCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvReportsCellStyle.BackColor = System.Drawing.Color.White;
            dgvReportsCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dgvReportsCellStyle.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            dgvReportsCellStyle.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            dgvReportsCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(209, 250, 229);
            dgvReportsCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(16, 61, 44);
            this.dgvReports.DefaultCellStyle = dgvReportsCellStyle;
            this.dgvReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReports.EnableHeadersVisualStyles = false;
            this.dgvReports.GridColor = System.Drawing.Color.FromArgb(222, 231, 226);
            this.dgvReports.MultiSelect = false;
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.ReadOnly = true;
            this.dgvReports.RowHeadersVisible = false;
            this.dgvReports.RowTemplate.Height = 36;
            this.dgvReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.colRep1.HeaderText = "Faculty / Resource";
            this.colRep1.Name = "colRep1";
            this.colRep1.ReadOnly = true;
            this.colRep2.HeaderText = "Department";
            this.colRep2.Name = "colRep2";
            this.colRep2.ReadOnly = true;
            this.colRep3.HeaderText = "Assigned Units / Hours";
            this.colRep3.Name = "colRep3";
            this.colRep3.ReadOnly = true;
            this.colRep4.HeaderText = "Utilization %";
            this.colRep4.Name = "colRep4";
            this.colRep4.ReadOnly = true;
            this.colRep5.HeaderText = "Remarks";
            this.colRep5.Name = "colRep5";
            this.colRep5.ReadOnly = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 245);
            this.Controls.Add(this.cardMain);
            this.Name = "frmReports";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.Size = new System.Drawing.Size(1075, 704);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.cardMain.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
