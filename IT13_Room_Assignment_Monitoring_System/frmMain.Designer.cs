namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrandBox;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Panel pnlSidebarFooter;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.LinkLabel lnkSignOut;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavSubjects;
        private System.Windows.Forms.Button btnNavFaculty;
        private System.Windows.Forms.Button btnNavRooms;
        private System.Windows.Forms.Button btnNavSchedules;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSub;
        private System.Windows.Forms.Label lblTermBadge;
        private System.Windows.Forms.Panel pnlContentHost;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.btnNavSchedules = new System.Windows.Forms.Button();
            this.btnNavRooms = new System.Windows.Forms.Button();
            this.btnNavFaculty = new System.Windows.Forms.Button();
            this.btnNavSubjects = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.pnlSidebarFooter = new System.Windows.Forms.Panel();
            this.lnkSignOut = new System.Windows.Forms.LinkLabel();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.pnlBrandBox = new System.Windows.Forms.Panel();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblTermBadge = new System.Windows.Forms.Label();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlContentHost = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarFooter.SuspendLayout();
            this.pnlBrandBox.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.pnlSidebar.Controls.Add(this.btnNavUsers);
            this.pnlSidebar.Controls.Add(this.btnNavReports);
            this.pnlSidebar.Controls.Add(this.btnNavSchedules);
            this.pnlSidebar.Controls.Add(this.btnNavRooms);
            this.pnlSidebar.Controls.Add(this.btnNavFaculty);
            this.pnlSidebar.Controls.Add(this.btnNavSubjects);
            this.pnlSidebar.Controls.Add(this.btnNavDashboard);
            this.pnlSidebar.Controls.Add(this.pnlSidebarFooter);
            this.pnlSidebar.Controls.Add(this.pnlBrandBox);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(245, 749);
            this.pnlSidebar.TabIndex = 2;
            // 
            // btnNavUsers
            // 
            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.btnNavUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavUsers.FlatAppearance.BorderSize = 0;
            this.btnNavUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavUsers.Location = new System.Drawing.Point(12, 396);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavUsers.Size = new System.Drawing.Size(220, 44);
            this.btnNavUsers.TabIndex = 0;
            this.btnNavUsers.Text = "  User Accounts";
            this.btnNavUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavUsers.UseVisualStyleBackColor = false;
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);
            // 
            // btnNavReports
            // 
            this.btnNavReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavReports.Location = new System.Drawing.Point(12, 346);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavReports.Size = new System.Drawing.Size(220, 44);
            this.btnNavReports.TabIndex = 1;
            this.btnNavReports.Text = "  Reports";
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.UseVisualStyleBackColor = false;
            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);
            // 
            // btnNavSchedules
            // 
            this.btnNavSchedules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.btnNavSchedules.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSchedules.FlatAppearance.BorderSize = 0;
            this.btnNavSchedules.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnNavSchedules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSchedules.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavSchedules.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavSchedules.Location = new System.Drawing.Point(12, 296);
            this.btnNavSchedules.Name = "btnNavSchedules";
            this.btnNavSchedules.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavSchedules.Size = new System.Drawing.Size(220, 44);
            this.btnNavSchedules.TabIndex = 2;
            this.btnNavSchedules.Text = "  Class Schedules";
            this.btnNavSchedules.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSchedules.UseVisualStyleBackColor = false;
            this.btnNavSchedules.Click += new System.EventHandler(this.btnNavSchedules_Click);
            // 
            // btnNavRooms
            // 
            this.btnNavRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.btnNavRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRooms.FlatAppearance.BorderSize = 0;
            this.btnNavRooms.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnNavRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRooms.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavRooms.Location = new System.Drawing.Point(12, 246);
            this.btnNavRooms.Name = "btnNavRooms";
            this.btnNavRooms.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavRooms.Size = new System.Drawing.Size(220, 44);
            this.btnNavRooms.TabIndex = 3;
            this.btnNavRooms.Text = "  Rooms & Availability";
            this.btnNavRooms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRooms.UseVisualStyleBackColor = false;
            this.btnNavRooms.Click += new System.EventHandler(this.btnNavRooms_Click);
            // 
            // btnNavFaculty
            // 
            this.btnNavFaculty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.btnNavFaculty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavFaculty.FlatAppearance.BorderSize = 0;
            this.btnNavFaculty.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnNavFaculty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavFaculty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavFaculty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavFaculty.Location = new System.Drawing.Point(12, 196);
            this.btnNavFaculty.Name = "btnNavFaculty";
            this.btnNavFaculty.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavFaculty.Size = new System.Drawing.Size(220, 44);
            this.btnNavFaculty.TabIndex = 4;
            this.btnNavFaculty.Text = "  Faculty Loading";
            this.btnNavFaculty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavFaculty.UseVisualStyleBackColor = false;
            this.btnNavFaculty.Click += new System.EventHandler(this.btnNavFaculty_Click);
            // 
            // btnNavSubjects
            // 
            this.btnNavSubjects.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.btnNavSubjects.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavSubjects.FlatAppearance.BorderSize = 0;
            this.btnNavSubjects.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnNavSubjects.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSubjects.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavSubjects.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.btnNavSubjects.Location = new System.Drawing.Point(12, 146);
            this.btnNavSubjects.Name = "btnNavSubjects";
            this.btnNavSubjects.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavSubjects.Size = new System.Drawing.Size(220, 44);
            this.btnNavSubjects.TabIndex = 5;
            this.btnNavSubjects.Text = "  Subjects";
            this.btnNavSubjects.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSubjects.UseVisualStyleBackColor = false;
            this.btnNavSubjects.Click += new System.EventHandler(this.btnNavSubjects_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 96);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(220, 44);
            this.btnNavDashboard.TabIndex = 6;
            this.btnNavDashboard.Text = "  Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlSidebarFooter
            // 
            this.pnlSidebarFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(48)))), ((int)(((byte)(35)))));
            this.pnlSidebarFooter.Controls.Add(this.lnkSignOut);
            this.pnlSidebarFooter.Controls.Add(this.lblUserInfo);
            this.pnlSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarFooter.Location = new System.Drawing.Point(0, 667);
            this.pnlSidebarFooter.Name = "pnlSidebarFooter";
            this.pnlSidebarFooter.Size = new System.Drawing.Size(245, 82);
            this.pnlSidebarFooter.TabIndex = 7;
            // 
            // lnkSignOut
            // 
            this.lnkSignOut.ActiveLinkColor = System.Drawing.Color.White;
            this.lnkSignOut.AutoSize = true;
            this.lnkSignOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lnkSignOut.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lnkSignOut.Location = new System.Drawing.Point(16, 52);
            this.lnkSignOut.Name = "lnkSignOut";
            this.lnkSignOut.Size = new System.Drawing.Size(62, 17);
            this.lnkSignOut.TabIndex = 0;
            this.lnkSignOut.TabStop = true;
            this.lnkSignOut.Text = "Sign Out";
            this.lnkSignOut.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkSignOut_LinkClicked);
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblUserInfo.Location = new System.Drawing.Point(16, 10);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(110, 30);
            this.lblUserInfo.TabIndex = 1;
            this.lblUserInfo.Text = "admin@school.edu\r\nRole: Admin";
            // 
            // pnlBrandBox
            // 
            this.pnlBrandBox.Controls.Add(this.lblBrandSub);
            this.pnlBrandBox.Controls.Add(this.lblBrand);
            this.pnlBrandBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrandBox.Location = new System.Drawing.Point(0, 0);
            this.pnlBrandBox.Name = "pnlBrandBox";
            this.pnlBrandBox.Size = new System.Drawing.Size(245, 84);
            this.pnlBrandBox.TabIndex = 8;
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.AutoSize = true;
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblBrandSub.Location = new System.Drawing.Point(21, 46);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(115, 15);
            this.lblBrandSub.TabIndex = 0;
            this.lblBrandSub.Text = "Academic Scheduler";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(20, 16);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(166, 30);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "PLACEHOLDER";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.lblTermBadge);
            this.pnlTopBar.Controls.Add(this.lblPageSub);
            this.pnlTopBar.Controls.Add(this.lblPageTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(245, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1075, 76);
            this.pnlTopBar.TabIndex = 1;
            // 
            // lblTermBadge
            // 
            this.lblTermBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTermBadge.AutoSize = true;
            this.lblTermBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            this.lblTermBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTermBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.lblTermBadge.Location = new System.Drawing.Point(855, 22);
            this.lblTermBadge.Name = "lblTermBadge";
            this.lblTermBadge.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.lblTermBadge.Size = new System.Drawing.Size(204, 29);
            this.lblTermBadge.TabIndex = 0;
            this.lblTermBadge.Text = "AY 2026-2027 • 1st Semester";
            // 
            // lblPageSub
            // 
            this.lblPageSub.AutoSize = true;
            this.lblPageSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPageSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblPageSub.Location = new System.Drawing.Point(25, 44);
            this.lblPageSub.Name = "lblPageSub";
            this.lblPageSub.Size = new System.Drawing.Size(387, 17);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "Live overview of active classes, room occupancy, and faculty load";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblPageTitle.Location = new System.Drawing.Point(24, 12);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(126, 30);
            this.lblPageTitle.TabIndex = 2;
            this.lblPageTitle.Text = "Dashboard";
            // 
            // pnlContentHost
            // 
            this.pnlContentHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.pnlContentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContentHost.Location = new System.Drawing.Point(245, 76);
            this.pnlContentHost.Name = "pnlContentHost";
            this.pnlContentHost.Size = new System.Drawing.Size(1075, 673);
            this.pnlContentHost.TabIndex = 0;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1320, 749);
            this.Controls.Add(this.pnlContentHost);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Subject Loading & Room Assignment Monitoring System";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarFooter.ResumeLayout(false);
            this.pnlSidebarFooter.PerformLayout();
            this.pnlBrandBox.ResumeLayout(false);
            this.pnlBrandBox.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
