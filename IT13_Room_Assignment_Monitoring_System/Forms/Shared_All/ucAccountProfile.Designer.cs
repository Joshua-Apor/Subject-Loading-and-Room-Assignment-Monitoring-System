namespace IT13_Room_Assignment_Monitoring_System.Forms.Shared_All
{
    partial class ucAccountProfile
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlLeftCard;
        private System.Windows.Forms.Panel pnlCardAccent;
        private System.Windows.Forms.Label lblUserIdBadge;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblEmailSub;
        private System.Windows.Forms.Label lblRolePill;
        private System.Windows.Forms.Label lblStatusPill;
        private System.Windows.Forms.Panel pnlSummaryDivider;
        private System.Windows.Forms.Panel pnlQuickStatBox;
        private System.Windows.Forms.Label lblQuickStatTitle;
        private System.Windows.Forms.Label lblQuickStatValue;
        private System.Windows.Forms.Label lblQuickStatSub;
        private System.Windows.Forms.Button btnEditProfile;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnViewSchedule;

        private System.Windows.Forms.Panel pnlRightColumn;
        private System.Windows.Forms.Panel pnlPersonalCard;
        private System.Windows.Forms.Label lblPersonalHeader;
        private System.Windows.Forms.Label lblFirstNameCaption;
        private System.Windows.Forms.Label lblFirstNameVal;
        private System.Windows.Forms.Label lblMiddleNameCaption;
        private System.Windows.Forms.Label lblMiddleNameVal;
        private System.Windows.Forms.Label lblLastNameCaption;
        private System.Windows.Forms.Label lblLastNameVal;
        private System.Windows.Forms.Label lblEmailCaption;
        private System.Windows.Forms.Label lblEmailVal;
        private System.Windows.Forms.Label lblRoleCaption;
        private System.Windows.Forms.Label lblRoleVal;
        private System.Windows.Forms.Label lblJoinedCaption;
        private System.Windows.Forms.Label lblJoinedVal;

        private System.Windows.Forms.Panel pnlAcademicCard;
        private System.Windows.Forms.Label lblAcademicHeader;
        private System.Windows.Forms.Label lblDeptCaption;
        private System.Windows.Forms.Label lblDeptVal;
        private System.Windows.Forms.Label lblEmpTypeCaption;
        private System.Windows.Forms.Label lblEmpTypeVal;
        private System.Windows.Forms.Label lblCapacityCaption;
        private System.Windows.Forms.Label lblCapacityVal;
        private System.Windows.Forms.Label lblAssignedCaption;
        private System.Windows.Forms.Label lblAssignedVal;
        private System.Windows.Forms.Panel pnlLoadTrack;
        private System.Windows.Forms.Panel pnlLoadFill;
        private System.Windows.Forms.Label lblLoadSubtext;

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
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.pnlLeftCard = new System.Windows.Forms.Panel();
            this.pnlCardAccent = new System.Windows.Forms.Panel();
            this.lblUserIdBadge = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblEmailSub = new System.Windows.Forms.Label();
            this.lblRolePill = new System.Windows.Forms.Label();
            this.lblStatusPill = new System.Windows.Forms.Label();
            this.pnlSummaryDivider = new System.Windows.Forms.Panel();
            this.pnlQuickStatBox = new System.Windows.Forms.Panel();
            this.lblQuickStatTitle = new System.Windows.Forms.Label();
            this.lblQuickStatValue = new System.Windows.Forms.Label();
            this.lblQuickStatSub = new System.Windows.Forms.Label();
            this.btnEditProfile = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnViewSchedule = new System.Windows.Forms.Button();

            this.pnlRightColumn = new System.Windows.Forms.Panel();
            this.pnlPersonalCard = new System.Windows.Forms.Panel();
            this.lblPersonalHeader = new System.Windows.Forms.Label();
            this.lblFirstNameCaption = new System.Windows.Forms.Label();
            this.lblFirstNameVal = new System.Windows.Forms.Label();
            this.lblMiddleNameCaption = new System.Windows.Forms.Label();
            this.lblMiddleNameVal = new System.Windows.Forms.Label();
            this.lblLastNameCaption = new System.Windows.Forms.Label();
            this.lblLastNameVal = new System.Windows.Forms.Label();
            this.lblEmailCaption = new System.Windows.Forms.Label();
            this.lblEmailVal = new System.Windows.Forms.Label();
            this.lblRoleCaption = new System.Windows.Forms.Label();
            this.lblRoleVal = new System.Windows.Forms.Label();
            this.lblJoinedCaption = new System.Windows.Forms.Label();
            this.lblJoinedVal = new System.Windows.Forms.Label();

            this.pnlAcademicCard = new System.Windows.Forms.Panel();
            this.lblAcademicHeader = new System.Windows.Forms.Label();
            this.lblDeptCaption = new System.Windows.Forms.Label();
            this.lblDeptVal = new System.Windows.Forms.Label();
            this.lblEmpTypeCaption = new System.Windows.Forms.Label();
            this.lblEmpTypeVal = new System.Windows.Forms.Label();
            this.lblCapacityCaption = new System.Windows.Forms.Label();
            this.lblCapacityVal = new System.Windows.Forms.Label();
            this.lblAssignedCaption = new System.Windows.Forms.Label();
            this.lblAssignedVal = new System.Windows.Forms.Label();
            this.pnlLoadTrack = new System.Windows.Forms.Panel();
            this.pnlLoadFill = new System.Windows.Forms.Panel();
            this.lblLoadSubtext = new System.Windows.Forms.Label();

            this.pnlRoot.SuspendLayout();
            this.pnlLeftCard.SuspendLayout();
            this.pnlQuickStatBox.SuspendLayout();
            this.pnlRightColumn.SuspendLayout();
            this.pnlPersonalCard.SuspendLayout();
            this.pnlAcademicCard.SuspendLayout();
            this.pnlLoadTrack.SuspendLayout();
            this.SuspendLayout();

            // pnlRoot
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(244, 247, 245);
            this.pnlRoot.Controls.Add(this.pnlRightColumn);
            this.pnlRoot.Controls.Add(this.pnlLeftCard);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(24);
            this.pnlRoot.Name = "pnlRoot";

            // pnlLeftCard
            this.pnlLeftCard.BackColor = System.Drawing.Color.White;
            this.pnlLeftCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeftCard.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftCard.Width = 360;
            this.pnlLeftCard.Controls.Add(this.btnViewSchedule);
            this.pnlLeftCard.Controls.Add(this.btnChangePassword);
            this.pnlLeftCard.Controls.Add(this.btnEditProfile);
            this.pnlLeftCard.Controls.Add(this.pnlQuickStatBox);
            this.pnlLeftCard.Controls.Add(this.pnlSummaryDivider);
            this.pnlLeftCard.Controls.Add(this.lblStatusPill);
            this.pnlLeftCard.Controls.Add(this.lblRolePill);
            this.pnlLeftCard.Controls.Add(this.lblEmailSub);
            this.pnlLeftCard.Controls.Add(this.lblFullName);
            this.pnlLeftCard.Controls.Add(this.lblUserIdBadge);
            this.pnlLeftCard.Controls.Add(this.pnlCardAccent);

            // pnlCardAccent
            this.pnlCardAccent.BackColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.pnlCardAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCardAccent.Height = 10;

            // lblUserIdBadge
            this.lblUserIdBadge.AutoSize = true;
            this.lblUserIdBadge.BackColor = System.Drawing.Color.FromArgb(240, 245, 242);
            this.lblUserIdBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblUserIdBadge.ForeColor = System.Drawing.Color.FromArgb(75, 98, 87);
            this.lblUserIdBadge.Location = new System.Drawing.Point(28, 32);
            this.lblUserIdBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblUserIdBadge.Text = "ACCOUNT ID #0";

            // lblFullName
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblFullName.Location = new System.Drawing.Point(26, 70);
            this.lblFullName.Size = new System.Drawing.Size(306, 56);
            this.lblFullName.Text = "User Name";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.TopLeft;

            // lblEmailSub
            this.lblEmailSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmailSub.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblEmailSub.Location = new System.Drawing.Point(28, 128);
            this.lblEmailSub.Size = new System.Drawing.Size(304, 24);
            this.lblEmailSub.Text = "user@umindanao.edu.ph";
            this.lblEmailSub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblRolePill
            this.lblRolePill.BackColor = System.Drawing.Color.FromArgb(220, 240, 225);
            this.lblRolePill.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRolePill.ForeColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.lblRolePill.Location = new System.Drawing.Point(28, 166);
            this.lblRolePill.Size = new System.Drawing.Size(104, 28);
            this.lblRolePill.Text = "Faculty";
            this.lblRolePill.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblStatusPill
            this.lblStatusPill.BackColor = System.Drawing.Color.FromArgb(209, 250, 229);
            this.lblStatusPill.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusPill.ForeColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.lblStatusPill.Location = new System.Drawing.Point(142, 166);
            this.lblStatusPill.Size = new System.Drawing.Size(130, 28);
            this.lblStatusPill.Text = "Active Account";
            this.lblStatusPill.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlSummaryDivider
            this.pnlSummaryDivider.BackColor = System.Drawing.Color.FromArgb(232, 239, 235);
            this.pnlSummaryDivider.Location = new System.Drawing.Point(28, 214);
            this.pnlSummaryDivider.Size = new System.Drawing.Size(302, 1);

            // pnlQuickStatBox
            this.pnlQuickStatBox.BackColor = System.Drawing.Color.FromArgb(247, 250, 248);
            this.pnlQuickStatBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuickStatBox.Location = new System.Drawing.Point(28, 234);
            this.pnlQuickStatBox.Size = new System.Drawing.Size(302, 114);
            this.pnlQuickStatBox.Controls.Add(this.lblQuickStatSub);
            this.pnlQuickStatBox.Controls.Add(this.lblQuickStatValue);
            this.pnlQuickStatBox.Controls.Add(this.lblQuickStatTitle);

            // lblQuickStatTitle
            this.lblQuickStatTitle.AutoSize = true;
            this.lblQuickStatTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblQuickStatTitle.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblQuickStatTitle.Location = new System.Drawing.Point(14, 12);
            this.lblQuickStatTitle.Text = "ACTIVE TERM SUMMARY";

            // lblQuickStatValue
            this.lblQuickStatValue.AutoSize = true;
            this.lblQuickStatValue.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblQuickStatValue.ForeColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.lblQuickStatValue.Location = new System.Drawing.Point(14, 38);
            this.lblQuickStatValue.Text = "0 / 24 Units";

            // lblQuickStatSub
            this.lblQuickStatSub.AutoSize = true;
            this.lblQuickStatSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblQuickStatSub.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblQuickStatSub.Location = new System.Drawing.Point(14, 74);
            this.lblQuickStatSub.Text = "Department: Not Assigned";

            // btnEditProfile
            this.btnEditProfile.BackColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.btnEditProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditProfile.FlatAppearance.BorderSize = 0;
            this.btnEditProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditProfile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEditProfile.ForeColor = System.Drawing.Color.White;
            this.btnEditProfile.Location = new System.Drawing.Point(28, 366);
            this.btnEditProfile.Name = "btnEditProfile";
            this.btnEditProfile.Size = new System.Drawing.Size(302, 42);
            this.btnEditProfile.Text = "Edit Profile Details";
            this.btnEditProfile.UseVisualStyleBackColor = false;
            this.btnEditProfile.Click += new System.EventHandler(this.BtnEditProfile_Click);

            // btnChangePassword
            this.btnChangePassword.BackColor = System.Drawing.Color.White;
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 214, 207);
            this.btnChangePassword.FlatAppearance.BorderSize = 1;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.btnChangePassword.Location = new System.Drawing.Point(28, 418);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(302, 42);
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.BtnChangePassword_Click);

            // btnViewSchedule
            this.btnViewSchedule.BackColor = System.Drawing.Color.FromArgb(240, 249, 244);
            this.btnViewSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewSchedule.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.btnViewSchedule.FlatAppearance.BorderSize = 1;
            this.btnViewSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewSchedule.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewSchedule.ForeColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.btnViewSchedule.Location = new System.Drawing.Point(28, 470);
            this.btnViewSchedule.Name = "btnViewSchedule";
            this.btnViewSchedule.Size = new System.Drawing.Size(302, 42);
            this.btnViewSchedule.Text = "View Schedule";
            this.btnViewSchedule.UseVisualStyleBackColor = false;
            this.btnViewSchedule.Click += new System.EventHandler(this.BtnViewSchedule_Click);

            // pnlRightColumn
            this.pnlRightColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightColumn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnlRightColumn.Controls.Add(this.pnlAcademicCard);
            this.pnlRightColumn.Controls.Add(this.pnlPersonalCard);

            // pnlPersonalCard
            this.pnlPersonalCard.BackColor = System.Drawing.Color.White;
            this.pnlPersonalCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPersonalCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPersonalCard.Height = 290;
            this.pnlPersonalCard.Padding = new System.Windows.Forms.Padding(28);
            this.pnlPersonalCard.Controls.Add(this.lblJoinedVal);
            this.pnlPersonalCard.Controls.Add(this.lblJoinedCaption);
            this.pnlPersonalCard.Controls.Add(this.lblRoleVal);
            this.pnlPersonalCard.Controls.Add(this.lblRoleCaption);
            this.pnlPersonalCard.Controls.Add(this.lblEmailVal);
            this.pnlPersonalCard.Controls.Add(this.lblEmailCaption);
            this.pnlPersonalCard.Controls.Add(this.lblLastNameVal);
            this.pnlPersonalCard.Controls.Add(this.lblLastNameCaption);
            this.pnlPersonalCard.Controls.Add(this.lblMiddleNameVal);
            this.pnlPersonalCard.Controls.Add(this.lblMiddleNameCaption);
            this.pnlPersonalCard.Controls.Add(this.lblFirstNameVal);
            this.pnlPersonalCard.Controls.Add(this.lblFirstNameCaption);
            this.pnlPersonalCard.Controls.Add(this.lblPersonalHeader);

            // lblPersonalHeader
            this.lblPersonalHeader.AutoSize = true;
            this.lblPersonalHeader.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblPersonalHeader.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblPersonalHeader.Location = new System.Drawing.Point(28, 22);
            this.lblPersonalHeader.Text = "Personal & Account Information";

            // Row 1: First Name / Middle Name
            this.lblFirstNameCaption.AutoSize = true;
            this.lblFirstNameCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFirstNameCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblFirstNameCaption.Location = new System.Drawing.Point(28, 68);
            this.lblFirstNameCaption.Text = "First Name";

            this.lblFirstNameVal.AutoSize = true;
            this.lblFirstNameVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblFirstNameVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblFirstNameVal.Location = new System.Drawing.Point(28, 88);
            this.lblFirstNameVal.Text = "-";

            this.lblMiddleNameCaption.AutoSize = true;
            this.lblMiddleNameCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMiddleNameCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblMiddleNameCaption.Location = new System.Drawing.Point(380, 68);
            this.lblMiddleNameCaption.Text = "Middle Name";

            this.lblMiddleNameVal.AutoSize = true;
            this.lblMiddleNameVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMiddleNameVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblMiddleNameVal.Location = new System.Drawing.Point(380, 88);
            this.lblMiddleNameVal.Text = "-";

            // Row 2: Last Name / Email
            this.lblLastNameCaption.AutoSize = true;
            this.lblLastNameCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLastNameCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblLastNameCaption.Location = new System.Drawing.Point(28, 136);
            this.lblLastNameCaption.Text = "Last Name";

            this.lblLastNameVal.AutoSize = true;
            this.lblLastNameVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLastNameVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblLastNameVal.Location = new System.Drawing.Point(28, 156);
            this.lblLastNameVal.Text = "-";

            this.lblEmailCaption.AutoSize = true;
            this.lblEmailCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEmailCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblEmailCaption.Location = new System.Drawing.Point(380, 136);
            this.lblEmailCaption.Text = "Institutional Email";

            this.lblEmailVal.AutoSize = true;
            this.lblEmailVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblEmailVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblEmailVal.Location = new System.Drawing.Point(380, 156);
            this.lblEmailVal.Text = "-";

            // Row 3: Role / Account Status
            this.lblRoleCaption.AutoSize = true;
            this.lblRoleCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRoleCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblRoleCaption.Location = new System.Drawing.Point(28, 204);
            this.lblRoleCaption.Text = "System Role";

            this.lblRoleVal.AutoSize = true;
            this.lblRoleVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRoleVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblRoleVal.Location = new System.Drawing.Point(28, 224);
            this.lblRoleVal.Text = "-";

            this.lblJoinedCaption.AutoSize = true;
            this.lblJoinedCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblJoinedCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblJoinedCaption.Location = new System.Drawing.Point(380, 204);
            this.lblJoinedCaption.Text = "Account Status";

            this.lblJoinedVal.AutoSize = true;
            this.lblJoinedVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblJoinedVal.ForeColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.lblJoinedVal.Location = new System.Drawing.Point(380, 224);
            this.lblJoinedVal.Text = "Active";

            // pnlAcademicCard
            this.pnlAcademicCard.BackColor = System.Drawing.Color.White;
            this.pnlAcademicCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAcademicCard.Location = new System.Drawing.Point(20, 308);
            this.pnlAcademicCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAcademicCard.Size = new System.Drawing.Size(740, 250);
            this.pnlAcademicCard.Padding = new System.Windows.Forms.Padding(28);
            this.pnlAcademicCard.Controls.Add(this.lblLoadSubtext);
            this.pnlAcademicCard.Controls.Add(this.pnlLoadTrack);
            this.pnlAcademicCard.Controls.Add(this.lblAssignedVal);
            this.pnlAcademicCard.Controls.Add(this.lblAssignedCaption);
            this.pnlAcademicCard.Controls.Add(this.lblCapacityVal);
            this.pnlAcademicCard.Controls.Add(this.lblCapacityCaption);
            this.pnlAcademicCard.Controls.Add(this.lblEmpTypeVal);
            this.pnlAcademicCard.Controls.Add(this.lblEmpTypeCaption);
            this.pnlAcademicCard.Controls.Add(this.lblDeptVal);
            this.pnlAcademicCard.Controls.Add(this.lblDeptCaption);
            this.pnlAcademicCard.Controls.Add(this.lblAcademicHeader);

            // lblAcademicHeader
            this.lblAcademicHeader.AutoSize = true;
            this.lblAcademicHeader.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblAcademicHeader.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblAcademicHeader.Location = new System.Drawing.Point(28, 22);
            this.lblAcademicHeader.Text = "Academic & Teaching Load Profile";

            // Dept / Employment Type
            this.lblDeptCaption.AutoSize = true;
            this.lblDeptCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDeptCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblDeptCaption.Location = new System.Drawing.Point(28, 68);
            this.lblDeptCaption.Text = "Department";

            this.lblDeptVal.AutoSize = true;
            this.lblDeptVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDeptVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblDeptVal.Location = new System.Drawing.Point(28, 88);
            this.lblDeptVal.Text = "-";

            this.lblEmpTypeCaption.AutoSize = true;
            this.lblEmpTypeCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEmpTypeCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblEmpTypeCaption.Location = new System.Drawing.Point(380, 68);
            this.lblEmpTypeCaption.Text = "Employment Type";

            this.lblEmpTypeVal.AutoSize = true;
            this.lblEmpTypeVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblEmpTypeVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblEmpTypeVal.Location = new System.Drawing.Point(380, 88);
            this.lblEmpTypeVal.Text = "-";

            // Capacity / Current Assigned Load
            this.lblCapacityCaption.AutoSize = true;
            this.lblCapacityCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCapacityCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblCapacityCaption.Location = new System.Drawing.Point(28, 136);
            this.lblCapacityCaption.Text = "Teaching Load Capacity";

            this.lblCapacityVal.AutoSize = true;
            this.lblCapacityVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCapacityVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblCapacityVal.Location = new System.Drawing.Point(28, 156);
            this.lblCapacityVal.Text = "24 Units Maximum";

            this.lblAssignedCaption.AutoSize = true;
            this.lblAssignedCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAssignedCaption.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblAssignedCaption.Location = new System.Drawing.Point(380, 136);
            this.lblAssignedCaption.Text = "Current Assigned Load";

            this.lblAssignedVal.AutoSize = true;
            this.lblAssignedVal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblAssignedVal.ForeColor = System.Drawing.Color.FromArgb(20, 38, 30);
            this.lblAssignedVal.Location = new System.Drawing.Point(380, 156);
            this.lblAssignedVal.Text = "0 / 24 Units (0%)";

            // pnlLoadTrack & pnlLoadFill
            this.pnlLoadTrack.BackColor = System.Drawing.Color.FromArgb(228, 236, 232);
            this.pnlLoadTrack.Location = new System.Drawing.Point(380, 184);
            this.pnlLoadTrack.Size = new System.Drawing.Size(300, 10);
            this.pnlLoadTrack.Controls.Add(this.pnlLoadFill);

            this.pnlLoadFill.BackColor = System.Drawing.Color.FromArgb(22, 101, 69);
            this.pnlLoadFill.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLoadFill.Width = 0;

            // lblLoadSubtext
            this.lblLoadSubtext.AutoSize = true;
            this.lblLoadSubtext.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLoadSubtext.ForeColor = System.Drawing.Color.FromArgb(95, 118, 107);
            this.lblLoadSubtext.Location = new System.Drawing.Point(380, 200);
            this.lblLoadSubtext.Text = "0 Units Assigned • 24 Units Available";

            // ucAccountProfile
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 245);
            this.Controls.Add(this.pnlRoot);
            this.Name = "ucAccountProfile";
            this.Size = new System.Drawing.Size(1160, 620);

            this.pnlRoot.ResumeLayout(false);
            this.pnlLeftCard.ResumeLayout(false);
            this.pnlLeftCard.PerformLayout();
            this.pnlQuickStatBox.ResumeLayout(false);
            this.pnlQuickStatBox.PerformLayout();
            this.pnlRightColumn.ResumeLayout(false);
            this.pnlPersonalCard.ResumeLayout(false);
            this.pnlPersonalCard.PerformLayout();
            this.pnlAcademicCard.ResumeLayout(false);
            this.pnlAcademicCard.PerformLayout();
            this.pnlLoadTrack.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}