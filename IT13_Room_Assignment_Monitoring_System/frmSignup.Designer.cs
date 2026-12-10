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
        private System.Windows.Forms.TextBox txtFirstName;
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
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblBadge = new System.Windows.Forms.Label();
            this.pnlRightForm = new System.Windows.Forms.Panel();
            this.lblStatusDB = new System.Windows.Forms.Label();
            this.picToggleConfirmPass = new System.Windows.Forms.PictureBox();
            this.picTogglePass = new System.Windows.Forms.PictureBox();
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
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlLeftBrand.SuspendLayout();
            this.pnlRightForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picToggleConfirmPass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTogglePass)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeftBrand
            // 
            this.pnlLeftBrand.BackColor = System.Drawing.Color.FromArgb(16, 61, 44);
            this.pnlLeftBrand.Controls.Add(this.picLogo);
            this.pnlLeftBrand.Controls.Add(this.lblAppTitle);
            this.pnlLeftBrand.Controls.Add(this.lblBadge);
            this.pnlLeftBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftBrand.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLeftBrand.Name = "pnlLeftBrand";
            this.pnlLeftBrand.Size = new System.Drawing.Size(453, 750);
            this.pnlLeftBrand.TabIndex = 1;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(40, 40);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(300, 182);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 3;
            this.picLogo.TabStop = false;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(40, 287);
            this.lblAppTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(334, 225);
            this.lblAppTitle.TabIndex = 1;
            this.lblAppTitle.Text = "Subject Loading and \r\nRoom Assignment\r\nMonitoring System\r\n\r\n\r\n";
            // 
            // lblBadge
            // 
            this.lblBadge.AutoSize = true;
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblBadge.Location = new System.Drawing.Point(43, 250);
            this.lblBadge.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(148, 20);
            this.lblBadge.TabIndex = 2;
            this.lblBadge.Text = "ACADEMIC PORTAL";
            // 
            // pnlRightForm
            // 
            this.pnlRightForm.BackColor = System.Drawing.Color.White;
            this.pnlRightForm.Controls.Add(this.label2);
            this.pnlRightForm.Controls.Add(this.txtLastName);
            this.pnlRightForm.Controls.Add(this.txtMiddleName);
            this.pnlRightForm.Controls.Add(this.label1);
            this.pnlRightForm.Controls.Add(this.lblStatusDB);
            this.pnlRightForm.Controls.Add(this.picToggleConfirmPass);
            this.pnlRightForm.Controls.Add(this.picTogglePass);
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
            this.pnlRightForm.Controls.Add(this.txtFirstName);
            this.pnlRightForm.Controls.Add(this.lblFullName);
            this.pnlRightForm.Controls.Add(this.lblSub);
            this.pnlRightForm.Controls.Add(this.lblHeader);
            this.pnlRightForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightForm.Location = new System.Drawing.Point(453, 0);
            this.pnlRightForm.Margin = new System.Windows.Forms.Padding(4);
            this.pnlRightForm.Name = "pnlRightForm";
            this.pnlRightForm.Size = new System.Drawing.Size(694, 750);
            this.pnlRightForm.TabIndex = 0;
            // 
            // lblStatusDB
            // 
            this.lblStatusDB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusDB.AutoSize = true;
            this.lblStatusDB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusDB.ForeColor = System.Drawing.Color.Gray;
            this.lblStatusDB.Location = new System.Drawing.Point(460, 22);
            this.lblStatusDB.Name = "lblStatusDB";
            this.lblStatusDB.Size = new System.Drawing.Size(109, 20);
            this.lblStatusDB.TabIndex = 20;
            this.lblStatusDB.Text = "Checking DB...";
            // 
            // picToggleConfirmPass
            // 
            this.picToggleConfirmPass.Location = new System.Drawing.Point(574, 517);
            this.picToggleConfirmPass.Name = "picToggleConfirmPass";
            this.picToggleConfirmPass.Size = new System.Drawing.Size(29, 22);
            this.picToggleConfirmPass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picToggleConfirmPass.TabIndex = 18;
            this.picToggleConfirmPass.TabStop = false;
            // 
            // picTogglePass
            // 
            this.picTogglePass.Location = new System.Drawing.Point(574, 443);
            this.picTogglePass.Name = "picTogglePass";
            this.picTogglePass.Size = new System.Drawing.Size(29, 22);
            this.picTogglePass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTogglePass.TabIndex = 17;
            this.picTogglePass.TabStop = false;
            // 
            // lnkBackToLogin
            // 
            this.lnkBackToLogin.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.lnkBackToLogin.AutoSize = true;
            this.lnkBackToLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lnkBackToLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkBackToLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.lnkBackToLogin.Location = new System.Drawing.Point(401, 648);
            this.lnkBackToLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lnkBackToLogin.Name = "lnkBackToLogin";
            this.lnkBackToLogin.Size = new System.Drawing.Size(63, 21);
            this.lnkBackToLogin.TabIndex = 7;
            this.lnkBackToLogin.TabStop = true;
            this.lnkBackToLogin.Text = "Sign In";
            this.lnkBackToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBackToLogin_LinkClicked);
            // 
            // lblHaveAccount
            // 
            this.lblHaveAccount.AutoSize = true;
            this.lblHaveAccount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHaveAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblHaveAccount.Location = new System.Drawing.Point(177, 648);
            this.lblHaveAccount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHaveAccount.Name = "lblHaveAccount";
            this.lblHaveAccount.Size = new System.Drawing.Size(186, 21);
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
            this.btnRegister.Location = new System.Drawing.Point(71, 573);
            this.btnRegister.Margin = new System.Windows.Forms.Padding(4);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(547, 52);
            this.btnRegister.TabIndex = 6;
            this.btnRegister.Text = "Create Account";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(71, 514);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(545, 29);
            this.txtConfirmPassword.TabIndex = 5;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(71, 488);
            this.lblConfirmPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(148, 21);
            this.lblConfirmPassword.TabIndex = 4;
            this.lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(71, 440);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(545, 29);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblPassword.Location = new System.Drawing.Point(71, 414);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(82, 21);
            this.lblPassword.TabIndex = 6;
            this.lblPassword.Text = "Password";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Location = new System.Drawing.Point(351, 364);
            this.cmbDepartment.Margin = new System.Windows.Forms.Padding(4);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(265, 29);
            this.cmbDepartment.TabIndex = 3;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblDepartment.Location = new System.Drawing.Point(351, 338);
            this.lblDepartment.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(102, 21);
            this.lblDepartment.TabIndex = 8;
            this.lblDepartment.Text = "Department";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(71, 364);
            this.cmbRole.Margin = new System.Windows.Forms.Padding(4);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(259, 29);
            this.cmbRole.TabIndex = 2;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblRole.Location = new System.Drawing.Point(71, 338);
            this.lblRole.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(44, 21);
            this.lblRole.TabIndex = 10;
            this.lblRole.Text = "Role";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(71, 290);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(545, 29);
            this.txtEmail.TabIndex = 1;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblEmail.Location = new System.Drawing.Point(71, 264);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(151, 21);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "Institutional Email";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFirstName.Location = new System.Drawing.Point(71, 145);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(4);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(259, 29);
            this.txtFirstName.TabIndex = 0;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblFullName.Location = new System.Drawing.Point(71, 120);
            this.lblFullName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(92, 21);
            this.lblFullName.TabIndex = 14;
            this.lblFullName.Text = "First Name";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblSub.Location = new System.Drawing.Point(63, 66);
            this.lblSub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(65, 21);
            this.lblSub.TabIndex = 15;
            this.lblSub.Text = "Sign Up";
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblHeader.Location = new System.Drawing.Point(60, 22);
            this.lblHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(232, 41);
            this.lblHeader.TabIndex = 16;
            this.lblHeader.Text = "Create Account";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.label1.Location = new System.Drawing.Point(351, 120);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 21);
            this.label1.TabIndex = 21;
            this.label1.Text = "Middle Name";
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMiddleName.Location = new System.Drawing.Point(351, 145);
            this.txtMiddleName.Margin = new System.Windows.Forms.Padding(4);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(263, 29);
            this.txtMiddleName.TabIndex = 22;
            // 
            // txtLastName
            // 
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtLastName.Location = new System.Drawing.Point(71, 216);
            this.txtLastName.Margin = new System.Windows.Forms.Padding(4);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(259, 29);
            this.txtLastName.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.label2.Location = new System.Drawing.Point(71, 190);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 21);
            this.label2.TabIndex = 24;
            this.label2.Text = "LastName";
            // 
            // frmSignup
            // 
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1147, 750);
            this.Controls.Add(this.pnlRightForm);
            this.Controls.Add(this.pnlLeftBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmSignup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create Account - Subject Loading & Room Monitoring";
            this.pnlLeftBrand.ResumeLayout(false);
            this.pnlLeftBrand.PerformLayout();
            this.pnlRightForm.ResumeLayout(false);
            this.pnlRightForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picToggleConfirmPass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTogglePass)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.PictureBox picTogglePass;
        private System.Windows.Forms.PictureBox picToggleConfirmPass;
        private System.Windows.Forms.Label lblStatusDB;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtMiddleName;
    }
}
