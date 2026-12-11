namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlLeftBrand;
        private System.Windows.Forms.Label lblBadge;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Panel pnlRightForm;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.LinkLabel lnkSignUp;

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
            this.picTogglePass = new System.Windows.Forms.PictureBox();
            this.lnkSignUp = new System.Windows.Forms.LinkLabel();
            this.lblNoAccount = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlLeftBrand.SuspendLayout();
            this.pnlRightForm.SuspendLayout();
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
            this.pnlLeftBrand.Size = new System.Drawing.Size(493, 615);
            this.pnlLeftBrand.TabIndex = 1;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(45, 28);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(300, 182);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 3;
            this.picLogo.TabStop = false;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(45, 272);
            this.lblAppTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(354, 138);
            this.lblAppTitle.TabIndex = 1;
            this.lblAppTitle.Text = "Subject Loading and \r\nRoom Assignment\r\nMonitoring System";
            // 
            // lblBadge
            // 
            this.lblBadge.AutoSize = true;
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblBadge.Location = new System.Drawing.Point(48, 235);
            this.lblBadge.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(148, 20);
            this.lblBadge.TabIndex = 2;
            this.lblBadge.Text = "ACADEMIC PORTAL";
            // 
            // pnlRightForm
            // 
            this.pnlRightForm.BackColor = System.Drawing.Color.White;
            this.pnlRightForm.Controls.Add(this.lblStatusDB);
            this.pnlRightForm.Controls.Add(this.picTogglePass);
            this.pnlRightForm.Controls.Add(this.lnkSignUp);
            this.pnlRightForm.Controls.Add(this.lblNoAccount);
            this.pnlRightForm.Controls.Add(this.btnLogin);
            this.pnlRightForm.Controls.Add(this.txtPass);
            this.pnlRightForm.Controls.Add(this.lblPass);
            this.pnlRightForm.Controls.Add(this.txtEmail);
            this.pnlRightForm.Controls.Add(this.lblUser);
            this.pnlRightForm.Controls.Add(this.cmbRole);
            this.pnlRightForm.Controls.Add(this.lblRole);
            this.pnlRightForm.Controls.Add(this.lblSub);
            this.pnlRightForm.Controls.Add(this.lblWelcome);
            this.pnlRightForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightForm.Location = new System.Drawing.Point(493, 0);
            this.pnlRightForm.Margin = new System.Windows.Forms.Padding(4);
            this.pnlRightForm.Name = "pnlRightForm";
            this.pnlRightForm.Size = new System.Drawing.Size(654, 615);
            this.pnlRightForm.TabIndex = 0;
            // 
            // lblStatusDB
            // 
            this.lblStatusDB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusDB.AutoSize = true;
            this.lblStatusDB.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusDB.ForeColor = System.Drawing.Color.Gray;
            this.lblStatusDB.Location = new System.Drawing.Point(426, 20);
            this.lblStatusDB.Name = "lblStatusDB";
            this.lblStatusDB.Size = new System.Drawing.Size(109, 20);
            this.lblStatusDB.TabIndex = 19;
            this.lblStatusDB.Text = "Checking DB...";
            // 
            // picTogglePass
            // 
            this.picTogglePass.Location = new System.Drawing.Point(500, 343);
            this.picTogglePass.Name = "picTogglePass";
            this.picTogglePass.Size = new System.Drawing.Size(29, 22);
            this.picTogglePass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTogglePass.TabIndex = 18;
            this.picTogglePass.TabStop = false;
            // 
            // lnkSignUp
            // 
            this.lnkSignUp.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.lnkSignUp.AutoSize = true;
            this.lnkSignUp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lnkSignUp.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkSignUp.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.lnkSignUp.Location = new System.Drawing.Point(349, 480);
            this.lnkSignUp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lnkSignUp.Name = "lnkSignUp";
            this.lnkSignUp.Size = new System.Drawing.Size(110, 21);
            this.lnkSignUp.TabIndex = 4;
            this.lnkSignUp.TabStop = true;
            this.lnkSignUp.Text = "Sign Up Here";
            this.lnkSignUp.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkSignUp_LinkClicked);
            // 
            // lblNoAccount
            // 
            this.lblNoAccount.AutoSize = true;
            this.lblNoAccount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNoAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblNoAccount.Location = new System.Drawing.Point(147, 480);
            this.lblNoAccount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNoAccount.Name = "lblNoAccount";
            this.lblNoAccount.Size = new System.Drawing.Size(171, 21);
            this.lblNoAccount.TabIndex = 1;
            this.lblNoAccount.Text = "Don\'t have an account?";
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(69)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(126)))), ((int)(((byte)(87)))));
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(76, 401);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(467, 52);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Sign In";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtPass
            // 
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPass.Location = new System.Drawing.Point(76, 340);
            this.txtPass.Margin = new System.Windows.Forms.Padding(4);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(465, 29);
            this.txtPass.TabIndex = 2;
            this.txtPass.UseSystemPasswordChar = true;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblPass.Location = new System.Drawing.Point(76, 313);
            this.lblPass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(82, 21);
            this.lblPass.TabIndex = 4;
            this.lblPass.Text = "Password";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(76, 261);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(465, 29);
            this.txtEmail.TabIndex = 1;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblUser.Location = new System.Drawing.Point(76, 234);
            this.lblUser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(53, 21);
            this.lblUser.TabIndex = 6;
            this.lblUser.Text = "Email";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(76, 181);
            this.cmbRole.Margin = new System.Windows.Forms.Padding(4);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(465, 29);
            this.cmbRole.TabIndex = 0;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblRole.Location = new System.Drawing.Point(76, 154);
            this.lblRole.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(44, 21);
            this.lblRole.TabIndex = 8;
            this.lblRole.Text = "Role";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblSub.Location = new System.Drawing.Point(76, 101);
            this.lblSub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(58, 21);
            this.lblSub.TabIndex = 9;
            this.lblSub.Text = "Sign in";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblWelcome.Location = new System.Drawing.Point(73, 55);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(221, 41);
            this.lblWelcome.TabIndex = 10;
            this.lblWelcome.Text = "Welcome Back";
            // 
            // frmLogin
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1147, 615);
            this.Controls.Add(this.pnlRightForm);
            this.Controls.Add(this.pnlLeftBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sign In - Subject Loading & Room Monitoring";
            this.pnlLeftBrand.ResumeLayout(false);
            this.pnlLeftBrand.PerformLayout();
            this.pnlRightForm.ResumeLayout(false);
            this.pnlRightForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTogglePass)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.PictureBox picTogglePass;
        private System.Windows.Forms.Label lblStatusDB;
        private System.Windows.Forms.PictureBox picLogo;
    }
}
