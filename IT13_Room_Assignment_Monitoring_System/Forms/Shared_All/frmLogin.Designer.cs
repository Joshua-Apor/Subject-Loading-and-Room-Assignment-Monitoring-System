
namespace IT13_Room_Assignment_Monitoring_System
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlLeftBrand;
        private System.Windows.Forms.Label lblBadge;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.PictureBox picLogo;

        private System.Windows.Forms.Panel pnlRightForm;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.PictureBox picTogglePass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblSub;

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
            this.pnlLeftBrand = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblBadge = new System.Windows.Forms.Label();
            this.pnlRightForm = new System.Windows.Forms.Panel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.picTogglePass = new System.Windows.Forms.PictureBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlLeftBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlRightForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTogglePass)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeftBrand
            // 
            this.pnlLeftBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(61)))), ((int)(((byte)(44)))));
            this.pnlLeftBrand.Controls.Add(this.picLogo);
            this.pnlLeftBrand.Controls.Add(this.lblAppTitle);
            this.pnlLeftBrand.Controls.Add(this.lblBadge);
            this.pnlLeftBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftBrand.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlLeftBrand.Name = "pnlLeftBrand";
            this.pnlLeftBrand.Size = new System.Drawing.Size(493, 554);
            this.pnlLeftBrand.TabIndex = 1;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::IT13_Room_Assignment_Monitoring_System.Properties.Resources.Classify_Logo;
            this.picLogo.Location = new System.Drawing.Point(52, 54);
            this.picLogo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(365, 190);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(44, 315);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(354, 138);
            this.lblAppTitle.TabIndex = 1;
            this.lblAppTitle.Text = "Subject Loading and \r\nRoom Assignment\r\nMonitoring System";
            // 
            // lblBadge
            // 
            this.lblBadge.AutoSize = true;
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblBadge.Location = new System.Drawing.Point(48, 285);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(148, 20);
            this.lblBadge.TabIndex = 2;
            this.lblBadge.Text = "ACADEMIC PORTAL";
            // 
            // pnlRightForm
            // 
            this.pnlRightForm.BackColor = System.Drawing.Color.White;
            this.pnlRightForm.Controls.Add(this.btnLogin);
            this.pnlRightForm.Controls.Add(this.picTogglePass);
            this.pnlRightForm.Controls.Add(this.txtPass);
            this.pnlRightForm.Controls.Add(this.lblPass);
            this.pnlRightForm.Controls.Add(this.txtUser);
            this.pnlRightForm.Controls.Add(this.lblUser);
            this.pnlRightForm.Controls.Add(this.lblSub);
            this.pnlRightForm.Controls.Add(this.lblWelcome);
            this.pnlRightForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightForm.Location = new System.Drawing.Point(493, 0);
            this.pnlRightForm.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlRightForm.Name = "pnlRightForm";
            this.pnlRightForm.Size = new System.Drawing.Size(654, 554);
            this.pnlRightForm.TabIndex = 0;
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
            this.btnLogin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(467, 52);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Sign In";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // picTogglePass
            // 
            this.picTogglePass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picTogglePass.Location = new System.Drawing.Point(514, 345);
            this.picTogglePass.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.picTogglePass.Name = "picTogglePass";
            this.picTogglePass.Size = new System.Drawing.Size(27, 26);
            this.picTogglePass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTogglePass.TabIndex = 3;
            this.picTogglePass.TabStop = false;
            // 
            // txtPass
            // 
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPass.Location = new System.Drawing.Point(76, 345);
            this.txtPass.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(465, 29);
            this.txtPass.TabIndex = 1;
            this.txtPass.UseSystemPasswordChar = true;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblPass.Location = new System.Drawing.Point(76, 322);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(82, 21);
            this.lblPass.TabIndex = 4;
            this.lblPass.Text = "Password";
            // 
            // txtUser
            // 
            this.txtUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUser.Location = new System.Drawing.Point(76, 246);
            this.txtUser.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(465, 29);
            this.txtUser.TabIndex = 0;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblUser.Location = new System.Drawing.Point(76, 223);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(145, 21);
            this.lblUser.TabIndex = 6;
            this.lblUser.Text = "Username / Email";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(118)))), ((int)(((byte)(107)))));
            this.lblSub.Location = new System.Drawing.Point(76, 126);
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
            this.lblWelcome.Location = new System.Drawing.Point(73, 85);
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
            this.ClientSize = new System.Drawing.Size(1147, 554);
            this.Controls.Add(this.pnlRightForm);
            this.Controls.Add(this.pnlLeftBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sign In - Subject Loading & Room Monitoring";
            this.pnlLeftBrand.ResumeLayout(false);
            this.pnlLeftBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlRightForm.ResumeLayout(false);
            this.pnlRightForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTogglePass)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
