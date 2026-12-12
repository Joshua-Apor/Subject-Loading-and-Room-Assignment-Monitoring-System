namespace IT13_Room_Assignment_Monitoring_System
{
    partial class ucSemHistory
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlViewingBanner;
        private System.Windows.Forms.Label lblBannerTitle;
        private System.Windows.Forms.Label lblBannerSub;
        private System.Windows.Forms.Button btnReturnCurrent;

        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbSems;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Button btnAddAcadSem;

        private System.Windows.Forms.Label lblEmptyState;
        private System.Windows.Forms.FlowLayoutPanel flowCards;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlViewingBanner = new System.Windows.Forms.Panel();
            this.btnReturnCurrent = new System.Windows.Forms.Button();
            this.lblBannerSub = new System.Windows.Forms.Label();
            this.lblBannerTitle = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnAddAcadSem = new System.Windows.Forms.Button();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbSems = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblEmptyState = new System.Windows.Forms.Label();
            this.flowCards = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlViewingBanner.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlViewingBanner
            // 
            this.pnlViewingBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.pnlViewingBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlViewingBanner.Controls.Add(this.btnReturnCurrent);
            this.pnlViewingBanner.Controls.Add(this.lblBannerSub);
            this.pnlViewingBanner.Controls.Add(this.lblBannerTitle);
            this.pnlViewingBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlViewingBanner.Location = new System.Drawing.Point(24, 20);
            this.pnlViewingBanner.Name = "pnlViewingBanner";
            this.pnlViewingBanner.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlViewingBanner.Size = new System.Drawing.Size(1117, 68);
            this.pnlViewingBanner.TabIndex = 0;
            // 
            // btnReturnCurrent
            // 
            this.btnReturnCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReturnCurrent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.btnReturnCurrent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturnCurrent.FlatAppearance.BorderSize = 0;
            this.btnReturnCurrent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnCurrent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReturnCurrent.ForeColor = System.Drawing.Color.White;
            this.btnReturnCurrent.Location = new System.Drawing.Point(886, 15);
            this.btnReturnCurrent.Name = "btnReturnCurrent";
            this.btnReturnCurrent.Size = new System.Drawing.Size(210, 36);
            this.btnReturnCurrent.TabIndex = 2;
            this.btnReturnCurrent.Text = "Return to Current Term";
            this.btnReturnCurrent.UseVisualStyleBackColor = false;
            this.btnReturnCurrent.Visible = false;
            // 
            // lblBannerSub
            // 
            this.lblBannerSub.AutoSize = true;
            this.lblBannerSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBannerSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.lblBannerSub.Location = new System.Drawing.Point(16, 37);
            this.lblBannerSub.Name = "lblBannerSub";
            this.lblBannerSub.Size = new System.Drawing.Size(442, 20);
            this.lblBannerSub.TabIndex = 1;
            this.lblBannerSub.Text = "All schedules, offerings, and faculty loads reflect the active academic term.";
            // 
            // lblBannerTitle
            // 
            this.lblBannerTitle.AutoSize = true;
            this.lblBannerTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblBannerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.lblBannerTitle.Location = new System.Drawing.Point(16, 11);
            this.lblBannerTitle.Name = "lblBannerTitle";
            this.lblBannerTitle.Size = new System.Drawing.Size(268, 25);
            this.lblBannerTitle.TabIndex = 0;
            this.lblBannerTitle.Text = "Viewing Current Active Semester";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlToolbar.Controls.Add(this.btnAddAcadSem);
            this.pnlToolbar.Controls.Add(this.cmbStatusFilter);
            this.pnlToolbar.Controls.Add(this.lblStatusFilter);
            this.pnlToolbar.Controls.Add(this.cmbSems);
            this.pnlToolbar.Controls.Add(this.label2);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.label1);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(24, 88);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1117, 74);
            this.pnlToolbar.TabIndex = 1;
            // 
            // btnAddAcadSem
            // 
            this.btnAddAcadSem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddAcadSem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.btnAddAcadSem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddAcadSem.FlatAppearance.BorderSize = 0;
            this.btnAddAcadSem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAcadSem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddAcadSem.ForeColor = System.Drawing.Color.White;
            this.btnAddAcadSem.Location = new System.Drawing.Point(858, 16);
            this.btnAddAcadSem.Name = "btnAddAcadSem";
            this.btnAddAcadSem.Size = new System.Drawing.Size(238, 40);
            this.btnAddAcadSem.TabIndex = 6;
            this.btnAddAcadSem.Text = "+ Add Academic Semester";
            this.btnAddAcadSem.UseVisualStyleBackColor = false;
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatusFilter.Items.AddRange(new object[] {
            "All Statuses",
            "Active (Current)",
            "Archived"});
            this.cmbStatusFilter.Location = new System.Drawing.Point(634, 22);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(156, 29);
            this.cmbStatusFilter.TabIndex = 5;
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblStatusFilter.Location = new System.Drawing.Point(574, 26);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(54, 20);
            this.lblStatusFilter.TabIndex = 4;
            this.lblStatusFilter.Text = "Status:";
            // 
            // cmbSems
            // 
            this.cmbSems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSems.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSems.Items.AddRange(new object[] {
            "All Semesters"});
            this.cmbSems.Location = new System.Drawing.Point(404, 22);
            this.cmbSems.Name = "cmbSems";
            this.cmbSems.Size = new System.Drawing.Size(152, 29);
            this.cmbSems.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.label2.Location = new System.Drawing.Point(324, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Semester:";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(82, 22);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(222, 29);
            this.txtSearch.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.label1.Location = new System.Drawing.Point(18, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search:";
            // 
            // lblEmptyState
            // 
            this.lblEmptyState.AutoSize = true;
            this.lblEmptyState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblEmptyState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblEmptyState.Location = new System.Drawing.Point(28, 182);
            this.lblEmptyState.Name = "lblEmptyState";
            this.lblEmptyState.Size = new System.Drawing.Size(418, 25);
            this.lblEmptyState.TabIndex = 3;
            this.lblEmptyState.Text = "No academic semesters match your filter criteria.";
            this.lblEmptyState.Visible = false;
            // 
            // flowCards
            // 
            this.flowCards.AutoScroll = true;
            this.flowCards.BackColor = System.Drawing.Color.Transparent;
            this.flowCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCards.Location = new System.Drawing.Point(24, 162);
            this.flowCards.Name = "flowCards";
            this.flowCards.Padding = new System.Windows.Forms.Padding(0, 22, 0, 16);
            this.flowCards.Size = new System.Drawing.Size(1117, 480);
            this.flowCards.TabIndex = 2;
            // 
            // ucSemHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.lblEmptyState);
            this.Controls.Add(this.flowCards);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlViewingBanner);
            this.Name = "ucSemHistory";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.Size = new System.Drawing.Size(1165, 662);
            this.pnlViewingBanner.ResumeLayout(false);
            this.pnlViewingBanner.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}