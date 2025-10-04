namespace OpenStackAPIs
{
    partial class Home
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
            this.pnHome = new Guna.UI2.WinForms.Guna2Panel();
            this.pnContent = new Guna.UI2.WinForms.Guna2Panel();
            this.pnSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.btnInstance = new Guna.UI2.WinForms.Guna2Button();
            this.btnNetwork = new Guna.UI2.WinForms.Guna2Button();
            this.lblLog = new System.Windows.Forms.Label();
            this.pnHome.SuspendLayout();
            this.pnSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnHome
            // 
            this.pnHome.Controls.Add(this.pnContent);
            this.pnHome.Controls.Add(this.pnSidebar);
            this.pnHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnHome.Location = new System.Drawing.Point(0, 0);
            this.pnHome.Name = "pnHome";
            this.pnHome.Size = new System.Drawing.Size(1553, 883);
            this.pnHome.TabIndex = 0;
            // 
            // pnContent
            // 
            this.pnContent.Location = new System.Drawing.Point(286, 0);
            this.pnContent.Name = "pnContent";
            this.pnContent.Size = new System.Drawing.Size(1284, 883);
            this.pnContent.TabIndex = 1;
            // 
            // pnSidebar
            // 
            this.pnSidebar.Controls.Add(this.lblLog);
            this.pnSidebar.Controls.Add(this.btnInstance);
            this.pnSidebar.Controls.Add(this.btnNetwork);
            this.pnSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnSidebar.Name = "pnSidebar";
            this.pnSidebar.Size = new System.Drawing.Size(280, 883);
            this.pnSidebar.TabIndex = 0;
            // 
            // btnInstance
            // 
            this.btnInstance.Animated = true;
            this.btnInstance.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnInstance.CheckedState.BorderColor = System.Drawing.Color.Black;
            this.btnInstance.CheckedState.FillColor = System.Drawing.SystemColors.ControlLight;
            this.btnInstance.CheckedState.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInstance.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnInstance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnInstance.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnInstance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnInstance.FillColor = System.Drawing.Color.Transparent;
            this.btnInstance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnInstance.ForeColor = System.Drawing.Color.Black;
            this.btnInstance.HoverState.FillColor = System.Drawing.Color.LightGray;
            this.btnInstance.Location = new System.Drawing.Point(0, 209);
            this.btnInstance.Name = "btnInstance";
            this.btnInstance.Size = new System.Drawing.Size(280, 63);
            this.btnInstance.TabIndex = 0;
            this.btnInstance.Text = "Instance";
            this.btnInstance.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnInstance.Click += new System.EventHandler(this.btnInstance_Click);
            // 
            // btnNetwork
            // 
            this.btnNetwork.Animated = true;
            this.btnNetwork.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNetwork.Checked = true;
            this.btnNetwork.CheckedState.BorderColor = System.Drawing.Color.Black;
            this.btnNetwork.CheckedState.FillColor = System.Drawing.SystemColors.ControlLight;
            this.btnNetwork.CheckedState.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNetwork.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNetwork.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNetwork.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNetwork.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNetwork.FillColor = System.Drawing.Color.Transparent;
            this.btnNetwork.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnNetwork.ForeColor = System.Drawing.Color.Black;
            this.btnNetwork.HoverState.FillColor = System.Drawing.Color.LightGray;
            this.btnNetwork.Location = new System.Drawing.Point(0, 140);
            this.btnNetwork.Name = "btnNetwork";
            this.btnNetwork.Size = new System.Drawing.Size(280, 63);
            this.btnNetwork.TabIndex = 0;
            this.btnNetwork.Text = "Network";
            this.btnNetwork.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNetwork.Click += new System.EventHandler(this.btnNetwork_Click);
            // 
            // lblLog
            // 
            this.lblLog.AutoSize = true;
            this.lblLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblLog.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Underline);
            this.lblLog.Location = new System.Drawing.Point(14, 13);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(91, 28);
            this.lblLog.TabIndex = 54;
            this.lblLog.Text = "View Log";
            this.lblLog.Click += new System.EventHandler(this.lblLog_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnHome);
            this.Name = "Home";
            this.Size = new System.Drawing.Size(1553, 883);
            this.Load += new System.EventHandler(this.Home_Load);
            this.pnHome.ResumeLayout(false);
            this.pnSidebar.ResumeLayout(false);
            this.pnSidebar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnHome;
        private Guna.UI2.WinForms.Guna2Panel pnSidebar;
        private Guna.UI2.WinForms.Guna2Panel pnContent;
        private Guna.UI2.WinForms.Guna2Button btnNetwork;
        private Guna.UI2.WinForms.Guna2Button btnInstance;
        private System.Windows.Forms.Label lblLog;
    }
}
