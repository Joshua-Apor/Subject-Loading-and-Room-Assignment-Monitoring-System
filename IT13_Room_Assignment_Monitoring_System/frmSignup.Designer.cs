namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmSignup
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlLeftBrand;
        private System.Windows.Forms.Label lblBadge;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Panel pnlRightForm;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblHaveAccount;
        private System.Windows.Forms.LinkLabel lnkBackToLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLeftBrand = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblBadge = new System.Windows.Forms.Label();
            this.pnlRightForm = new System.Windows.Forms.Panel();
            this.lnkBackToLogin = new System.Windows.Forms.LinkLabel();
            this.lblHaveAccount = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlLeftBrand.SuspendLayout();
            this.pnlRightForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeftBrand
            // 
            this.pnlLeftBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.pnlLeftBrand.Controls.Add(this.lblAppTitle);
            this.pnlLeftBrand.Controls.Add(this.lblBadge);
            this.pnlLeftBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftBrand.Name = "pnlLeftBrand";
            this.pnlLeftBrand.Size = new System.Drawing.Size(340, 560);
            this.pnlLeftBrand.TabIndex = 1;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(30, 140);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(270, 180);
            this.lblAppTitle.TabIndex = 1;
            this.lblAppTitle.Text = "Subject Loading and \r\nRoom Assignment\r\nMonitoring System\r\n\r\n\r\n";
            // 
            // lblBadge
            // 
            this.lblBadge.AutoSize = true;
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblBadge.Location = new System.Drawing.Point(32, 110);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(114, 15);
            this.lblBadge.TabIndex = 2;
            this.lblBadge.Text = "ACADEMIC PORTAL";
            // 
            // pnlRightForm
            // 
            this.pnlRightForm.BackColor = System.Drawing.Color.White;
            this.pnlRightForm.Controls.Add(this.lnkBackToLogin);
            this.pnlRightForm.Controls.Add(this.lblHaveAccount);
            this.pnlRightForm.Controls.Add(this.btnRegister);
            this.pnlRightForm.Controls.Add(this.txtConfirmPassword);
            this.pnlRightForm.Controls.Add(this.lblConfirmPassword);
            this.pnlRightForm.Controls.Add(this.txtPassword);
            this.pnlRightForm.Controls.Add(this.lblPassword);
            this.pnlRightForm.Controls.Add(this.cmbDepartment);
            this.pnlRightForm.Controls.Add(this.lblDepartment);
            this.pnlRightForm.Controls.Add(this.cmbRole);
            this.pnlRightForm.Controls.Add(this.lblRole);
            this.pnlRightForm.Controls.Add(this.txtEmail);
            this.pnlRightForm.Controls.Add(this.lblEmail);
            this.pnlRightForm.Controls.Add(this.txtFullName);
            this.pnlRightForm.Controls.Add(this.lblFullName);
            this.pnlRightForm.Controls.Add(this.lblSub);
            this.pnlRightForm.Controls.Add(this.lblHeader);
            this.pnlRightForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightForm.Location = new System.Drawing.Point(340, 0);
            this.pnlRightForm.Name = "pnlRightForm";
            this.pnlRightForm.Size = new System.Drawing.Size(520, 560);
            this.pnlRightForm.TabIndex = 0;
            // 
            // lnkBackToLogin
            // 
            this.lnkBackToLogin.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.lnkBackToLogin.AutoSize = true;
            this.lnkBackToLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lnkBackToLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkBackToLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.lnkBackToLogin.Location = new System.Drawing.Point(298, 476);
            this.lnkBackToLogin.Name = "lnkBackToLogin";
            this.lnkBackToLogin.Size = new System.Drawing.Size(51, 17);
            this.lnkBackToLogin.TabIndex = 0;
            this.lnkBackToLogin.TabStop = true;
            this.lnkBackToLogin.Text = "Sign In";
            this.lnkBackToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBackToLogin_LinkClicked);
            // 
            // lblHaveAccount
            // 
            this.lblHaveAccount.AutoSize = true;
            this.lblHaveAccount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHaveAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblHaveAccount.Location = new System.Drawing.Point(130, 476);
            this.lblHaveAccount.Name = "lblHaveAccount";
            this.lblHaveAccount.Size = new System.Drawing.Size(156, 17);
            this.lblHaveAccount.TabIndex = 1;
            this.lblHaveAccount.Text = "Already have an account?";
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(50, 415);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(410, 42);
            this.btnRegister.TabIndex = 2;
            this.btnRegister.Text = "Create Account";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(50, 367);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(410, 24);
            this.txtConfirmPassword.TabIndex = 3;
            this.txtConfirmPassword.Text = "password123";
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(50, 346);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(120, 17);
            this.lblConfirmPassword.TabIndex = 4;
            this.lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(50, 307);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(410, 24);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.Text = "password123";
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblPassword.Location = new System.Drawing.Point(50, 286);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(66, 17);
            this.lblPassword.TabIndex = 6;
            this.lblPassword.Text = "Password";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Items.AddRange(new object[] {
            "IT Department",
            "CS Department",
            "General Education",
            "Registrar Office"});
            this.cmbDepartment.Location = new System.Drawing.Point(260, 245);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(200, 25);
            this.cmbDepartment.TabIndex = 7;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblDepartment.Location = new System.Drawing.Point(260, 224);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(82, 17);
            this.lblDepartment.TabIndex = 8;
            this.lblDepartment.Text = "Department";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "Admin",
            "Registrar",
            "Faculty"});
            this.cmbRole.Location = new System.Drawing.Point(50, 245);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(195, 25);
            this.cmbRole.TabIndex = 9;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblRole.Location = new System.Drawing.Point(50, 224);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(35, 17);
            this.lblRole.TabIndex = 10;
            this.lblRole.Text = "Role";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(50, 185);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(410, 24);
            this.txtEmail.TabIndex = 11;
            this.txtEmail.Text = "cdizon@school.edu";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblEmail.Location = new System.Drawing.Point(50, 164);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(122, 17);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "Institutional Email";
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFullName.Location = new System.Drawing.Point(50, 126);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(410, 24);
            this.txtFullName.TabIndex = 13;
            this.txtFullName.Text = "Prof. Carlo Dizon";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblFullName.Location = new System.Drawing.Point(50, 105);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(71, 17);
            this.lblFullName.TabIndex = 14;
            this.lblFullName.Text = "Full Name";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblSub.Location = new System.Drawing.Point(50, 66);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(54, 17);
            this.lblSub.TabIndex = 15;
            this.lblSub.Text = "Sign Up";
            this.lblSub.Click += new System.EventHandler(this.lblSub_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblHeader.Location = new System.Drawing.Point(48, 30);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(189, 32);
            this.lblHeader.TabIndex = 16;
            this.lblHeader.Text = "Create Account";
            // 
            // frmSignup
            // 
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(860, 560);
            this.Controls.Add(this.pnlRightForm);
            this.Controls.Add(this.pnlLeftBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmSignup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create Account - Subject Loading & Room Monitoring";
            this.pnlLeftBrand.ResumeLayout(false);
            this.pnlLeftBrand.PerformLayout();
            this.pnlRightForm.ResumeLayout(false);
            this.pnlRightForm.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
