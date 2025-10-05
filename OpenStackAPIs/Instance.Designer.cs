namespace OpenStackAPIs
{
    partial class Instance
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
            this.pnInstance = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvInstance = new System.Windows.Forms.DataGridView();
            this.cbKeyPairs = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbSecurityGroup = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbFlavors = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbImages = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.btnCreate = new Guna.UI2.WinForms.Guna2Button();
            this.lblCustomScript = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblPortID = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblSecurityGroup = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblFlavors = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblImage = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tbCustomScript = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbPortID = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblInstance = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.pnInstance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInstance)).BeginInit();
            this.SuspendLayout();
            // 
            // pnInstance
            // 
            this.pnInstance.AutoScroll = true;
            this.pnInstance.Controls.Add(this.guna2Separator1);
            this.pnInstance.Controls.Add(this.dgvInstance);
            this.pnInstance.Controls.Add(this.cbKeyPairs);
            this.pnInstance.Controls.Add(this.cbSecurityGroup);
            this.pnInstance.Controls.Add(this.cbFlavors);
            this.pnInstance.Controls.Add(this.cbImages);
            this.pnInstance.Controls.Add(this.btnClear);
            this.pnInstance.Controls.Add(this.btnCreate);
            this.pnInstance.Controls.Add(this.lblCustomScript);
            this.pnInstance.Controls.Add(this.lblPortID);
            this.pnInstance.Controls.Add(this.guna2HtmlLabel1);
            this.pnInstance.Controls.Add(this.lblName);
            this.pnInstance.Controls.Add(this.lblSecurityGroup);
            this.pnInstance.Controls.Add(this.lblFlavors);
            this.pnInstance.Controls.Add(this.lblImage);
            this.pnInstance.Controls.Add(this.tbCustomScript);
            this.pnInstance.Controls.Add(this.tbPortID);
            this.pnInstance.Controls.Add(this.tbName);
            this.pnInstance.Controls.Add(this.lblInstance);
            this.pnInstance.Location = new System.Drawing.Point(0, 0);
            this.pnInstance.Name = "pnInstance";
            this.pnInstance.Size = new System.Drawing.Size(1284, 858);
            this.pnInstance.TabIndex = 0;
            // 
            // dgvInstance
            // 
            this.dgvInstance.AllowUserToAddRows = false;
            this.dgvInstance.BackgroundColor = System.Drawing.Color.White;
            this.dgvInstance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInstance.Location = new System.Drawing.Point(51, 1010);
            this.dgvInstance.Name = "dgvInstance";
            this.dgvInstance.RowHeadersWidth = 51;
            this.dgvInstance.RowTemplate.Height = 24;
            this.dgvInstance.Size = new System.Drawing.Size(1113, 307);
            this.dgvInstance.TabIndex = 7;
            this.dgvInstance.TabStop = false;
            // 
            // cbKeyPairs
            // 
            this.cbKeyPairs.BackColor = System.Drawing.Color.Transparent;
            this.cbKeyPairs.BorderColor = System.Drawing.Color.Gray;
            this.cbKeyPairs.BorderRadius = 15;
            this.cbKeyPairs.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbKeyPairs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbKeyPairs.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbKeyPairs.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbKeyPairs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbKeyPairs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbKeyPairs.ItemHeight = 30;
            this.cbKeyPairs.Location = new System.Drawing.Point(284, 424);
            this.cbKeyPairs.Name = "cbKeyPairs";
            this.cbKeyPairs.Size = new System.Drawing.Size(880, 36);
            this.cbKeyPairs.TabIndex = 3;
            // 
            // cbSecurityGroup
            // 
            this.cbSecurityGroup.BackColor = System.Drawing.Color.Transparent;
            this.cbSecurityGroup.BorderColor = System.Drawing.Color.Gray;
            this.cbSecurityGroup.BorderRadius = 15;
            this.cbSecurityGroup.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbSecurityGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSecurityGroup.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbSecurityGroup.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbSecurityGroup.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbSecurityGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbSecurityGroup.ItemHeight = 30;
            this.cbSecurityGroup.Location = new System.Drawing.Point(284, 324);
            this.cbSecurityGroup.Name = "cbSecurityGroup";
            this.cbSecurityGroup.Size = new System.Drawing.Size(880, 36);
            this.cbSecurityGroup.TabIndex = 2;
            // 
            // cbFlavors
            // 
            this.cbFlavors.BackColor = System.Drawing.Color.Transparent;
            this.cbFlavors.BorderColor = System.Drawing.Color.Gray;
            this.cbFlavors.BorderRadius = 15;
            this.cbFlavors.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbFlavors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFlavors.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFlavors.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbFlavors.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbFlavors.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbFlavors.ItemHeight = 30;
            this.cbFlavors.Location = new System.Drawing.Point(284, 230);
            this.cbFlavors.Name = "cbFlavors";
            this.cbFlavors.Size = new System.Drawing.Size(880, 36);
            this.cbFlavors.TabIndex = 1;
            // 
            // cbImages
            // 
            this.cbImages.BackColor = System.Drawing.Color.Transparent;
            this.cbImages.BorderColor = System.Drawing.Color.Gray;
            this.cbImages.BorderRadius = 15;
            this.cbImages.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbImages.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbImages.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbImages.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbImages.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbImages.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbImages.ItemHeight = 30;
            this.cbImages.Location = new System.Drawing.Point(284, 137);
            this.cbImages.Name = "cbImages";
            this.cbImages.Size = new System.Drawing.Size(880, 36);
            this.cbImages.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.Animated = true;
            this.btnClear.BorderRadius = 20;
            this.btnClear.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClear.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClear.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClear.FillColor = System.Drawing.Color.White;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnClear.Location = new System.Drawing.Point(930, 895);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(105, 63);
            this.btnClear.TabIndex = 101;
            this.btnClear.TabStop = false;
            this.btnClear.Text = "Clear";
            // 
            // btnCreate
            // 
            this.btnCreate.Animated = true;
            this.btnCreate.BorderRadius = 20;
            this.btnCreate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCreate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCreate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCreate.FillColor = System.Drawing.Color.Black;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnCreate.Location = new System.Drawing.Point(1059, 895);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(105, 63);
            this.btnCreate.TabIndex = 100;
            this.btnCreate.TabStop = false;
            this.btnCreate.Text = "Create";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // lblCustomScript
            // 
            this.lblCustomScript.BackColor = System.Drawing.Color.Transparent;
            this.lblCustomScript.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCustomScript.Location = new System.Drawing.Point(46, 776);
            this.lblCustomScript.Name = "lblCustomScript";
            this.lblCustomScript.Size = new System.Drawing.Size(130, 30);
            this.lblCustomScript.TabIndex = 98;
            this.lblCustomScript.TabStop = false;
            this.lblCustomScript.Text = "Custom Script:";
            // 
            // lblPortID
            // 
            this.lblPortID.BackColor = System.Drawing.Color.Transparent;
            this.lblPortID.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPortID.Location = new System.Drawing.Point(47, 650);
            this.lblPortID.Name = "lblPortID";
            this.lblPortID.Size = new System.Drawing.Size(68, 30);
            this.lblPortID.TabIndex = 97;
            this.lblPortID.TabStop = false;
            this.lblPortID.Text = "Port ID:";
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(46, 424);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(85, 30);
            this.guna2HtmlLabel1.TabIndex = 96;
            this.guna2HtmlLabel1.TabStop = false;
            this.guna2HtmlLabel1.Text = "Key Pairs:";
            // 
            // lblName
            // 
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblName.Location = new System.Drawing.Point(47, 540);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(59, 30);
            this.lblName.TabIndex = 95;
            this.lblName.TabStop = false;
            this.lblName.Text = "Name:";
            // 
            // lblSecurityGroup
            // 
            this.lblSecurityGroup.BackColor = System.Drawing.Color.Transparent;
            this.lblSecurityGroup.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSecurityGroup.Location = new System.Drawing.Point(46, 324);
            this.lblSecurityGroup.Name = "lblSecurityGroup";
            this.lblSecurityGroup.Size = new System.Drawing.Size(146, 30);
            this.lblSecurityGroup.TabIndex = 94;
            this.lblSecurityGroup.TabStop = false;
            this.lblSecurityGroup.Text = "Security Groups:";
            // 
            // lblFlavors
            // 
            this.lblFlavors.BackColor = System.Drawing.Color.Transparent;
            this.lblFlavors.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblFlavors.Location = new System.Drawing.Point(46, 236);
            this.lblFlavors.Name = "lblFlavors";
            this.lblFlavors.Size = new System.Drawing.Size(69, 30);
            this.lblFlavors.TabIndex = 93;
            this.lblFlavors.TabStop = false;
            this.lblFlavors.Text = "Flavors:";
            // 
            // lblImage
            // 
            this.lblImage.BackColor = System.Drawing.Color.Transparent;
            this.lblImage.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblImage.Location = new System.Drawing.Point(46, 137);
            this.lblImage.Name = "lblImage";
            this.lblImage.Size = new System.Drawing.Size(69, 30);
            this.lblImage.TabIndex = 99;
            this.lblImage.Text = "Images:";
            // 
            // tbCustomScript
            // 
            this.tbCustomScript.BorderColor = System.Drawing.Color.Gray;
            this.tbCustomScript.BorderRadius = 30;
            this.tbCustomScript.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbCustomScript.DefaultText = "";
            this.tbCustomScript.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbCustomScript.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbCustomScript.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbCustomScript.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbCustomScript.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbCustomScript.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbCustomScript.ForeColor = System.Drawing.Color.Black;
            this.tbCustomScript.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbCustomScript.Location = new System.Drawing.Point(284, 744);
            this.tbCustomScript.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbCustomScript.Multiline = true;
            this.tbCustomScript.Name = "tbCustomScript";
            this.tbCustomScript.PlaceholderText = "";
            this.tbCustomScript.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.tbCustomScript.SelectedText = "";
            this.tbCustomScript.Size = new System.Drawing.Size(880, 111);
            this.tbCustomScript.TabIndex = 6;
            this.tbCustomScript.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // tbPortID
            // 
            this.tbPortID.BorderColor = System.Drawing.Color.Gray;
            this.tbPortID.BorderRadius = 30;
            this.tbPortID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbPortID.DefaultText = "";
            this.tbPortID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbPortID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbPortID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPortID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPortID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPortID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbPortID.ForeColor = System.Drawing.Color.Black;
            this.tbPortID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPortID.Location = new System.Drawing.Point(284, 638);
            this.tbPortID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbPortID.Name = "tbPortID";
            this.tbPortID.PlaceholderText = "";
            this.tbPortID.SelectedText = "";
            this.tbPortID.Size = new System.Drawing.Size(880, 60);
            this.tbPortID.TabIndex = 5;
            this.tbPortID.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // tbName
            // 
            this.tbName.BorderColor = System.Drawing.Color.Gray;
            this.tbName.BorderRadius = 30;
            this.tbName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbName.DefaultText = "";
            this.tbName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbName.ForeColor = System.Drawing.Color.Black;
            this.tbName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbName.Location = new System.Drawing.Point(284, 529);
            this.tbName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbName.Name = "tbName";
            this.tbName.PlaceholderText = "";
            this.tbName.SelectedText = "";
            this.tbName.Size = new System.Drawing.Size(880, 60);
            this.tbName.TabIndex = 4;
            this.tbName.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // lblInstance
            // 
            this.lblInstance.BackColor = System.Drawing.Color.Transparent;
            this.lblInstance.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstance.Location = new System.Drawing.Point(46, 27);
            this.lblInstance.Name = "lblInstance";
            this.lblInstance.Size = new System.Drawing.Size(150, 56);
            this.lblInstance.TabIndex = 89;
            this.lblInstance.TabStop = false;
            this.lblInstance.Text = "Instance";
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.FillColor = System.Drawing.Color.Black;
            this.guna2Separator1.Location = new System.Drawing.Point(46, 89);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(1116, 10);
            this.guna2Separator1.TabIndex = 20;
            this.guna2Separator1.TabStop = false;
            // 
            // Instance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnInstance);
            this.Name = "Instance";
            this.Size = new System.Drawing.Size(1284, 883);
            this.Load += new System.EventHandler(this.Instance_Load);
            this.pnInstance.ResumeLayout(false);
            this.pnInstance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInstance)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnInstance;
        private System.Windows.Forms.DataGridView dgvInstance;
        private Guna.UI2.WinForms.Guna2ComboBox cbKeyPairs;
        private Guna.UI2.WinForms.Guna2ComboBox cbSecurityGroup;
        private Guna.UI2.WinForms.Guna2ComboBox cbFlavors;
        private Guna.UI2.WinForms.Guna2ComboBox cbImages;
        private Guna.UI2.WinForms.Guna2Button btnClear;
        private Guna.UI2.WinForms.Guna2Button btnCreate;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCustomScript;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPortID;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSecurityGroup;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFlavors;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblImage;
        private Guna.UI2.WinForms.Guna2TextBox tbCustomScript;
        private Guna.UI2.WinForms.Guna2TextBox tbPortID;
        private Guna.UI2.WinForms.Guna2TextBox tbName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblInstance;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
    }
}
