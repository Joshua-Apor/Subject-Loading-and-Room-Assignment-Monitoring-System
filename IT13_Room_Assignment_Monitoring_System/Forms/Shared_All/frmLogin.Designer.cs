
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

            // pnlLeftBrand
            this.pnlLeftBrand.BackColor =
                System.Drawing.Color.FromArgb(16, 61, 44);

            this.pnlLeftBrand.Controls.Add(this.picLogo);
            this.pnlLeftBrand.Controls.Add(this.lblAppTitle);
            this.pnlLeftBrand.Controls.Add(this.lblBadge);

            this.pnlLeftBrand.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlLeftBrand.Location =
                new System.Drawing.Point(0, 0);

            this.pnlLeftBrand.Name = "pnlLeftBrand";
            this.pnlLeftBrand.Size =
                new System.Drawing.Size(555, 769);

            this.pnlLeftBrand.TabIndex = 1;

            // picLogo
            this.picLogo.Image =
                global::IT13_Room_Assignment_Monitoring_System.Properties.Resources.Classify_Logo;

            this.picLogo.Location =
                new System.Drawing.Point(55, 25);

            this.picLogo.Name = "picLogo";

            this.picLogo.Size =
                new System.Drawing.Size(411, 237);

            this.picLogo.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;

            // lblAppTitle
            this.lblAppTitle.AutoSize = true;

            this.lblAppTitle.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    20F,
                    System.Drawing.FontStyle.Bold);

            this.lblAppTitle.ForeColor =
                System.Drawing.Color.White;

            this.lblAppTitle.Location =
                new System.Drawing.Point(49, 326);

            this.lblAppTitle.Name = "lblAppTitle";

            this.lblAppTitle.Size =
                new System.Drawing.Size(417, 162);

            this.lblAppTitle.TabIndex = 1;

            this.lblAppTitle.Text =
                "Subject Loading and \r\nRoom Assignment\r\nMonitoring System";

            // lblBadge
            this.lblBadge.AutoSize = true;

            this.lblBadge.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblBadge.ForeColor =
                System.Drawing.Color.FromArgb(16, 185, 129);

            this.lblBadge.Location =
                new System.Drawing.Point(54, 292);

            this.lblBadge.Name = "lblBadge";

            this.lblBadge.Size =
                new System.Drawing.Size(168, 23);

            this.lblBadge.TabIndex = 2;
            this.lblBadge.Text = "ACADEMIC PORTAL";

            // pnlRightForm
            this.pnlRightForm.BackColor =
                System.Drawing.Color.White;

            this.pnlRightForm.Controls.Add(this.btnLogin);
            this.pnlRightForm.Controls.Add(this.picTogglePass);
            this.pnlRightForm.Controls.Add(this.txtPass);
            this.pnlRightForm.Controls.Add(this.lblPass);
            this.pnlRightForm.Controls.Add(this.txtUser);
            this.pnlRightForm.Controls.Add(this.lblUser);
            this.pnlRightForm.Controls.Add(this.lblSub);
            this.pnlRightForm.Controls.Add(this.lblWelcome);

            this.pnlRightForm.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlRightForm.Location =
                new System.Drawing.Point(555, 0);

            this.pnlRightForm.Name = "pnlRightForm";

            this.pnlRightForm.Size =
                new System.Drawing.Size(735, 769);

            this.pnlRightForm.TabIndex = 0;

            // btnLogin
            this.btnLogin.BackColor =
                System.Drawing.Color.FromArgb(22, 101, 69);

            this.btnLogin.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnLogin.FlatAppearance.BorderSize = 0;

            this.btnLogin.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(30, 126, 87);

            this.btnLogin.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnLogin.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10F,
                    System.Drawing.FontStyle.Bold);

            this.btnLogin.ForeColor =
                System.Drawing.Color.White;

            this.btnLogin.Location =
                new System.Drawing.Point(86, 425);

            this.btnLogin.Name = "btnLogin";

            this.btnLogin.Size =
                new System.Drawing.Size(525, 65);

            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "Sign In";
            this.btnLogin.UseVisualStyleBackColor = false;

            this.btnLogin.Click +=
                new System.EventHandler(this.btnLogin_Click);

            // picTogglePass
            this.picTogglePass.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.picTogglePass.Location =
                new System.Drawing.Point(579, 329);

            this.picTogglePass.Name = "picTogglePass";

            this.picTogglePass.Size =
                new System.Drawing.Size(30, 30);

            this.picTogglePass.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.picTogglePass.TabIndex = 3;
            this.picTogglePass.TabStop = false;

            // txtPass
            this.txtPass.Font =
                new System.Drawing.Font("Segoe UI", 9.5F);

            this.txtPass.Location =
                new System.Drawing.Point(86, 326);

            this.txtPass.Name = "txtPass";

            this.txtPass.Size =
                new System.Drawing.Size(523, 33);

            this.txtPass.TabIndex = 1;
            this.txtPass.UseSystemPasswordChar = true;

            // lblPass
            this.lblPass.AutoSize = true;

            this.lblPass.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblPass.ForeColor =
                System.Drawing.Color.FromArgb(20, 38, 30);

            this.lblPass.Location =
                new System.Drawing.Point(86, 292);

            this.lblPass.Name = "lblPass";

            this.lblPass.Size =
                new System.Drawing.Size(97, 25);

            this.lblPass.TabIndex = 4;
            this.lblPass.Text = "Password";

            // txtUser
            this.txtUser.Font =
                new System.Drawing.Font("Segoe UI", 9.5F);

            this.txtUser.Location =
                new System.Drawing.Point(86, 226);

            this.txtUser.Name = "txtUser";

            this.txtUser.Size =
                new System.Drawing.Size(523, 33);

            this.txtUser.TabIndex = 0;

            // lblUser
            this.lblUser.AutoSize = true;

            this.lblUser.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F,
                    System.Drawing.FontStyle.Bold);

            this.lblUser.ForeColor =
                System.Drawing.Color.FromArgb(20, 38, 30);

            this.lblUser.Location =
                new System.Drawing.Point(86, 192);

            this.lblUser.Name = "lblUser";

            this.lblUser.Size =
                new System.Drawing.Size(166, 25);

            this.lblUser.TabIndex = 6;
            this.lblUser.Text = "Username / Email";

            // lblSub
            this.lblSub.AutoSize = true;

            this.lblSub.Font =
                new System.Drawing.Font("Segoe UI", 9.5F);

            this.lblSub.ForeColor =
                System.Drawing.Color.FromArgb(95, 118, 107);

            this.lblSub.Location =
                new System.Drawing.Point(86, 126);

            this.lblSub.Name = "lblSub";

            this.lblSub.Size =
                new System.Drawing.Size(70, 25);

            this.lblSub.TabIndex = 9;
            this.lblSub.Text = "Sign in";

            // lblWelcome
            this.lblWelcome.AutoSize = true;

            this.lblWelcome.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    18F,
                    System.Drawing.FontStyle.Bold);

            this.lblWelcome.ForeColor =
                System.Drawing.Color.FromArgb(20, 38, 30);

            this.lblWelcome.Location =
                new System.Drawing.Point(82, 69);

            this.lblWelcome.Name = "lblWelcome";

            this.lblWelcome.Size =
                new System.Drawing.Size(264, 48);

            this.lblWelcome.TabIndex = 10;
            this.lblWelcome.Text = "Welcome Back";

            // frmLogin
            this.AcceptButton = this.btnLogin;

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(9F, 20F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.White;

            this.ClientSize =
                new System.Drawing.Size(1290, 769);

            this.Controls.Add(this.pnlRightForm);
            this.Controls.Add(this.pnlLeftBrand);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;
            this.Name = "frmLogin";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text =
                "Sign In - Subject Loading & Room Monitoring";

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
