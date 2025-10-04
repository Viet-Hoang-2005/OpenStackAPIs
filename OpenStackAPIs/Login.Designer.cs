namespace OpenStackAPIs
{
    partial class Login
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tbNameUser = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnLogin = new Guna.UI2.WinForms.Guna2Button();
            this.lblName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblLogin = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.tbDomain = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbViewPassword = new System.Windows.Forms.Label();
            this.btnViewPass = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // tbNameUser
            // 
            this.tbNameUser.BorderColor = System.Drawing.Color.Gray;
            this.tbNameUser.BorderRadius = 30;
            this.tbNameUser.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbNameUser.DefaultText = "";
            this.tbNameUser.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbNameUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbNameUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNameUser.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNameUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNameUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNameUser.ForeColor = System.Drawing.Color.Black;
            this.tbNameUser.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNameUser.Location = new System.Drawing.Point(52, 113);
            this.tbNameUser.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbNameUser.Name = "tbNameUser";
            this.tbNameUser.PlaceholderText = "Please enter your name here";
            this.tbNameUser.SelectedText = "";
            this.tbNameUser.Size = new System.Drawing.Size(437, 60);
            this.tbNameUser.TabIndex = 0;
            this.tbNameUser.TextOffset = new System.Drawing.Point(15, 0);
            this.tbNameUser.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbNameUser_KeyDown);
            // 
            // tbPassword
            // 
            this.tbPassword.BorderColor = System.Drawing.Color.Gray;
            this.tbPassword.BorderRadius = 30;
            this.tbPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbPassword.DefaultText = "";
            this.tbPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbPassword.ForeColor = System.Drawing.Color.Black;
            this.tbPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPassword.Location = new System.Drawing.Point(52, 217);
            this.tbPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.PlaceholderText = "";
            this.tbPassword.SelectedText = "";
            this.tbPassword.Size = new System.Drawing.Size(437, 60);
            this.tbPassword.TabIndex = 1;
            this.tbPassword.TextOffset = new System.Drawing.Point(15, 0);
            this.tbPassword.UseSystemPasswordChar = true;
            this.tbPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbPassword_KeyDown);
            // 
            // btnLogin
            // 
            this.btnLogin.Animated = true;
            this.btnLogin.BorderRadius = 30;
            this.btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogin.FillColor = System.Drawing.Color.Black;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnLogin.Location = new System.Drawing.Point(52, 440);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(437, 60);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.TabStop = false;
            this.btnLogin.Text = "Login";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblName
            // 
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblName.Location = new System.Drawing.Point(52, 81);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(84, 25);
            this.lblName.TabIndex = 4;
            this.lblName.TabStop = false;
            this.lblName.Text = "Username:";
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(52, 185);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(78, 25);
            this.guna2HtmlLabel1.TabIndex = 5;
            this.guna2HtmlLabel1.TabStop = false;
            this.guna2HtmlLabel1.Text = "Password:";
            // 
            // lblLogin
            // 
            this.lblLogin.BackColor = System.Drawing.Color.Transparent;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblLogin.Location = new System.Drawing.Point(211, 22);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(126, 56);
            this.lblLogin.TabIndex = 3;
            this.lblLogin.TabStop = false;
            this.lblLogin.Text = "LOGIN";
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(52, 324);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(67, 25);
            this.guna2HtmlLabel2.TabIndex = 7;
            this.guna2HtmlLabel2.TabStop = false;
            this.guna2HtmlLabel2.Text = "Domain:";
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.FillColor = System.Drawing.Color.Black;
            this.guna2Separator1.FillThickness = 2;
            this.guna2Separator1.Location = new System.Drawing.Point(175, 300);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(183, 10);
            this.guna2Separator1.TabIndex = 6;
            this.guna2Separator1.TabStop = false;
            // 
            // tbDomain
            // 
            this.tbDomain.BorderColor = System.Drawing.Color.Gray;
            this.tbDomain.BorderRadius = 30;
            this.tbDomain.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbDomain.DefaultText = "Default";
            this.tbDomain.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbDomain.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbDomain.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbDomain.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbDomain.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbDomain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbDomain.ForeColor = System.Drawing.Color.Black;
            this.tbDomain.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbDomain.Location = new System.Drawing.Point(52, 356);
            this.tbDomain.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbDomain.Name = "tbDomain";
            this.tbDomain.PlaceholderText = "";
            this.tbDomain.SelectedText = "";
            this.tbDomain.Size = new System.Drawing.Size(437, 60);
            this.tbDomain.TabIndex = 2;
            this.tbDomain.TextOffset = new System.Drawing.Point(15, 0);
            this.tbDomain.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbPassword_KeyDown);
            // 
            // lbViewPassword
            // 
            this.lbViewPassword.AutoSize = true;
            this.lbViewPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbViewPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Underline);
            this.lbViewPassword.ForeColor = System.Drawing.Color.Black;
            this.lbViewPassword.Location = new System.Drawing.Point(444, 187);
            this.lbViewPassword.Name = "lbViewPassword";
            this.lbViewPassword.Size = new System.Drawing.Size(45, 23);
            this.lbViewPassword.TabIndex = 14;
            this.lbViewPassword.Text = "Hiện";
            this.lbViewPassword.Click += new System.EventHandler(this.btnViewPass_Click);
            // 
            // btnViewPass
            // 
            this.btnViewPass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnViewPass.CheckedState.FillColor = System.Drawing.Color.Transparent;
            this.btnViewPass.CheckedState.Image = global::OpenStackAPIs.Properties.Resources.Show;
            this.btnViewPass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewPass.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnViewPass.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnViewPass.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnViewPass.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnViewPass.FillColor = System.Drawing.Color.Transparent;
            this.btnViewPass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnViewPass.ForeColor = System.Drawing.Color.White;
            this.btnViewPass.HoverState.FillColor = System.Drawing.Color.White;
            this.btnViewPass.Image = global::OpenStackAPIs.Properties.Resources.icons8_hide_30;
            this.btnViewPass.Location = new System.Drawing.Point(417, 186);
            this.btnViewPass.Name = "btnViewPass";
            this.btnViewPass.Size = new System.Drawing.Size(24, 24);
            this.btnViewPass.TabIndex = 15;
            this.btnViewPass.Click += new System.EventHandler(this.btnViewPass_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnViewPass);
            this.Controls.Add(this.lbViewPassword);
            this.Controls.Add(this.guna2Separator1);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.tbDomain);
            this.Controls.Add(this.tbPassword);
            this.Controls.Add(this.tbNameUser);
            this.Name = "Login";
            this.Size = new System.Drawing.Size(550, 550);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox tbNameUser;
        private Guna.UI2.WinForms.Guna2TextBox tbPassword;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblName;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblLogin;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2TextBox tbDomain;
        private System.Windows.Forms.Label lbViewPassword;
        private Guna.UI2.WinForms.Guna2Button btnViewPass;
    }
}
