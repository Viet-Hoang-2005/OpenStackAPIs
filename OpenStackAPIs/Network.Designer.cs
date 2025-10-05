namespace OpenStackAPIs
{
    partial class Network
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
            this.cbSubnet = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnClearPort = new Guna.UI2.WinForms.Guna2Button();
            this.btnCreatePort = new Guna.UI2.WinForms.Guna2Button();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tbPortNetID = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbNamePort = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnClearSubnet = new Guna.UI2.WinForms.Guna2Button();
            this.btnCreateSubnet = new Guna.UI2.WinForms.Guna2Button();
            this.lblGateway = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblAddress = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblSubnet = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tbGateway = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbAddress = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbNameSubnet = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnCreateNetwork = new Guna.UI2.WinForms.Guna2Button();
            this.lblName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tbNameNetwork = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNetwork = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnNetwork = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Separator2 = new Guna.UI2.WinForms.Guna2Separator();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.dgvNetworks = new System.Windows.Forms.DataGridView();
            this.guna2HtmlLabel7 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tbFixedID = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel6 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tbNetworkID = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel8 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Separator3 = new Guna.UI2.WinForms.Guna2Separator();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.pnNetwork.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNetworks)).BeginInit();
            this.SuspendLayout();
            // 
            // cbSubnet
            // 
            this.cbSubnet.BackColor = System.Drawing.Color.Transparent;
            this.cbSubnet.BorderColor = System.Drawing.Color.Gray;
            this.cbSubnet.BorderRadius = 15;
            this.cbSubnet.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbSubnet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSubnet.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbSubnet.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbSubnet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbSubnet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbSubnet.ItemHeight = 30;
            this.cbSubnet.Location = new System.Drawing.Point(230, 946);
            this.cbSubnet.Name = "cbSubnet";
            this.cbSubnet.Size = new System.Drawing.Size(936, 36);
            this.cbSubnet.TabIndex = 8;
            // 
            // btnClearPort
            // 
            this.btnClearPort.Animated = true;
            this.btnClearPort.BorderRadius = 20;
            this.btnClearPort.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClearPort.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClearPort.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClearPort.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClearPort.FillColor = System.Drawing.Color.White;
            this.btnClearPort.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearPort.ForeColor = System.Drawing.Color.Black;
            this.btnClearPort.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnClearPort.Location = new System.Drawing.Point(936, 1027);
            this.btnClearPort.Name = "btnClearPort";
            this.btnClearPort.Size = new System.Drawing.Size(105, 63);
            this.btnClearPort.TabIndex = 14;
            this.btnClearPort.TabStop = false;
            this.btnClearPort.Text = "Clear";
            this.btnClearPort.Click += new System.EventHandler(this.btnClearPort_Click);
            // 
            // btnCreatePort
            // 
            this.btnCreatePort.Animated = true;
            this.btnCreatePort.BorderRadius = 20;
            this.btnCreatePort.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCreatePort.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCreatePort.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreatePort.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCreatePort.FillColor = System.Drawing.Color.Black;
            this.btnCreatePort.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreatePort.ForeColor = System.Drawing.Color.White;
            this.btnCreatePort.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnCreatePort.Location = new System.Drawing.Point(1061, 1027);
            this.btnCreatePort.Name = "btnCreatePort";
            this.btnCreatePort.Size = new System.Drawing.Size(105, 63);
            this.btnCreatePort.TabIndex = 13;
            this.btnCreatePort.TabStop = false;
            this.btnCreatePort.Text = "Create";
            this.btnCreatePort.Click += new System.EventHandler(this.btnCreatePort_Click);
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(50, 952);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(69, 30);
            this.guna2HtmlLabel2.TabIndex = 28;
            this.guna2HtmlLabel2.TabStop = false;
            this.guna2HtmlLabel2.Text = "Subnet:";
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(50, 842);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(106, 30);
            this.guna2HtmlLabel3.TabIndex = 27;
            this.guna2HtmlLabel3.TabStop = false;
            this.guna2HtmlLabel3.Text = "Network ID:";
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(50, 724);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(97, 30);
            this.guna2HtmlLabel4.TabIndex = 25;
            this.guna2HtmlLabel4.TabStop = false;
            this.guna2HtmlLabel4.Text = "Port name:";
            // 
            // tbPortNetID
            // 
            this.tbPortNetID.BorderColor = System.Drawing.Color.Gray;
            this.tbPortNetID.BorderRadius = 30;
            this.tbPortNetID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbPortNetID.DefaultText = "";
            this.tbPortNetID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbPortNetID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbPortNetID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPortNetID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbPortNetID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPortNetID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbPortNetID.ForeColor = System.Drawing.Color.Black;
            this.tbPortNetID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbPortNetID.Location = new System.Drawing.Point(230, 827);
            this.tbPortNetID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbPortNetID.Name = "tbPortNetID";
            this.tbPortNetID.PlaceholderText = "";
            this.tbPortNetID.SelectedText = "";
            this.tbPortNetID.Size = new System.Drawing.Size(936, 60);
            this.tbPortNetID.TabIndex = 7;
            this.tbPortNetID.TextOffset = new System.Drawing.Point(15, 0);
            this.tbPortNetID.Leave += new System.EventHandler(this.tbPortNetID_Leave);
            // 
            // tbNamePort
            // 
            this.tbNamePort.BorderColor = System.Drawing.Color.Gray;
            this.tbNamePort.BorderRadius = 30;
            this.tbNamePort.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbNamePort.DefaultText = "";
            this.tbNamePort.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbNamePort.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbNamePort.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNamePort.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNamePort.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNamePort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNamePort.ForeColor = System.Drawing.Color.Black;
            this.tbNamePort.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNamePort.Location = new System.Drawing.Point(230, 707);
            this.tbNamePort.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbNamePort.Name = "tbNamePort";
            this.tbNamePort.PlaceholderText = "";
            this.tbNamePort.SelectedText = "";
            this.tbNamePort.Size = new System.Drawing.Size(332, 60);
            this.tbNamePort.TabIndex = 5;
            this.tbNamePort.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(46, 601);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(76, 56);
            this.guna2HtmlLabel5.TabIndex = 24;
            this.guna2HtmlLabel5.TabStop = false;
            this.guna2HtmlLabel5.Text = "Port";
            // 
            // btnClearSubnet
            // 
            this.btnClearSubnet.Animated = true;
            this.btnClearSubnet.BorderRadius = 20;
            this.btnClearSubnet.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClearSubnet.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClearSubnet.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClearSubnet.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClearSubnet.FillColor = System.Drawing.Color.White;
            this.btnClearSubnet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSubnet.ForeColor = System.Drawing.Color.Black;
            this.btnClearSubnet.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnClearSubnet.Location = new System.Drawing.Point(936, 544);
            this.btnClearSubnet.Name = "btnClearSubnet";
            this.btnClearSubnet.Size = new System.Drawing.Size(105, 63);
            this.btnClearSubnet.TabIndex = 12;
            this.btnClearSubnet.TabStop = false;
            this.btnClearSubnet.Text = "Clear";
            this.btnClearSubnet.Click += new System.EventHandler(this.btnClearSubnet_Click);
            // 
            // btnCreateSubnet
            // 
            this.btnCreateSubnet.Animated = true;
            this.btnCreateSubnet.BorderRadius = 20;
            this.btnCreateSubnet.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateSubnet.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateSubnet.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreateSubnet.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCreateSubnet.FillColor = System.Drawing.Color.Black;
            this.btnCreateSubnet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateSubnet.ForeColor = System.Drawing.Color.White;
            this.btnCreateSubnet.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnCreateSubnet.Location = new System.Drawing.Point(1061, 544);
            this.btnCreateSubnet.Name = "btnCreateSubnet";
            this.btnCreateSubnet.Size = new System.Drawing.Size(105, 63);
            this.btnCreateSubnet.TabIndex = 11;
            this.btnCreateSubnet.TabStop = false;
            this.btnCreateSubnet.Text = "Create";
            this.btnCreateSubnet.Click += new System.EventHandler(this.btnCreateSubnet_Click);
            // 
            // lblGateway
            // 
            this.lblGateway.BackColor = System.Drawing.Color.Transparent;
            this.lblGateway.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblGateway.Location = new System.Drawing.Point(663, 453);
            this.lblGateway.Name = "lblGateway";
            this.lblGateway.Size = new System.Drawing.Size(150, 30);
            this.lblGateway.TabIndex = 22;
            this.lblGateway.TabStop = false;
            this.lblGateway.Text = "Default Gateway:";
            // 
            // lblAddress
            // 
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblAddress.Location = new System.Drawing.Point(46, 453);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(154, 30);
            this.lblAddress.TabIndex = 23;
            this.lblAddress.TabStop = false;
            this.lblAddress.Text = "Network address:";
            // 
            // lblSubnet
            // 
            this.lblSubnet.BackColor = System.Drawing.Color.Transparent;
            this.lblSubnet.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSubnet.Location = new System.Drawing.Point(46, 342);
            this.lblSubnet.Name = "lblSubnet";
            this.lblSubnet.Size = new System.Drawing.Size(122, 30);
            this.lblSubnet.TabIndex = 20;
            this.lblSubnet.TabStop = false;
            this.lblSubnet.Text = "Subnet name:";
            // 
            // tbGateway
            // 
            this.tbGateway.BorderColor = System.Drawing.Color.Gray;
            this.tbGateway.BorderRadius = 30;
            this.tbGateway.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbGateway.DefaultText = "";
            this.tbGateway.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbGateway.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbGateway.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbGateway.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbGateway.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbGateway.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbGateway.ForeColor = System.Drawing.Color.Black;
            this.tbGateway.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbGateway.Location = new System.Drawing.Point(834, 440);
            this.tbGateway.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbGateway.Name = "tbGateway";
            this.tbGateway.PlaceholderText = "";
            this.tbGateway.SelectedText = "";
            this.tbGateway.Size = new System.Drawing.Size(332, 60);
            this.tbGateway.TabIndex = 4;
            this.tbGateway.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // tbAddress
            // 
            this.tbAddress.BorderColor = System.Drawing.Color.Gray;
            this.tbAddress.BorderRadius = 30;
            this.tbAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbAddress.DefaultText = "";
            this.tbAddress.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbAddress.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbAddress.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbAddress.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbAddress.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbAddress.ForeColor = System.Drawing.Color.Black;
            this.tbAddress.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbAddress.Location = new System.Drawing.Point(230, 440);
            this.tbAddress.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbAddress.Name = "tbAddress";
            this.tbAddress.PlaceholderText = "";
            this.tbAddress.SelectedText = "";
            this.tbAddress.Size = new System.Drawing.Size(332, 60);
            this.tbAddress.TabIndex = 3;
            this.tbAddress.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // tbNameSubnet
            // 
            this.tbNameSubnet.BorderColor = System.Drawing.Color.Gray;
            this.tbNameSubnet.BorderRadius = 30;
            this.tbNameSubnet.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbNameSubnet.DefaultText = "";
            this.tbNameSubnet.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbNameSubnet.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbNameSubnet.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNameSubnet.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNameSubnet.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNameSubnet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNameSubnet.ForeColor = System.Drawing.Color.Black;
            this.tbNameSubnet.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNameSubnet.Location = new System.Drawing.Point(230, 325);
            this.tbNameSubnet.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbNameSubnet.Name = "tbNameSubnet";
            this.tbNameSubnet.PlaceholderText = "";
            this.tbNameSubnet.SelectedText = "";
            this.tbNameSubnet.Size = new System.Drawing.Size(332, 60);
            this.tbNameSubnet.TabIndex = 1;
            this.tbNameSubnet.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(46, 208);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(129, 56);
            this.guna2HtmlLabel1.TabIndex = 18;
            this.guna2HtmlLabel1.TabStop = false;
            this.guna2HtmlLabel1.Text = "Subnet";
            // 
            // btnCreateNetwork
            // 
            this.btnCreateNetwork.Animated = true;
            this.btnCreateNetwork.BorderRadius = 20;
            this.btnCreateNetwork.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateNetwork.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateNetwork.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreateNetwork.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCreateNetwork.FillColor = System.Drawing.Color.Black;
            this.btnCreateNetwork.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateNetwork.ForeColor = System.Drawing.Color.White;
            this.btnCreateNetwork.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnCreateNetwork.Location = new System.Drawing.Point(1061, 111);
            this.btnCreateNetwork.Name = "btnCreateNetwork";
            this.btnCreateNetwork.Size = new System.Drawing.Size(105, 60);
            this.btnCreateNetwork.TabIndex = 10;
            this.btnCreateNetwork.TabStop = false;
            this.btnCreateNetwork.Text = "Create";
            this.btnCreateNetwork.Click += new System.EventHandler(this.btnCreateNetwork_Click);
            // 
            // lblName
            // 
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblName.Location = new System.Drawing.Point(50, 124);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(135, 30);
            this.lblName.TabIndex = 17;
            this.lblName.TabStop = false;
            this.lblName.Text = "Network name:";
            // 
            // tbNameNetwork
            // 
            this.tbNameNetwork.BorderColor = System.Drawing.Color.Gray;
            this.tbNameNetwork.BorderRadius = 30;
            this.tbNameNetwork.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbNameNetwork.DefaultText = "";
            this.tbNameNetwork.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbNameNetwork.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbNameNetwork.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNameNetwork.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNameNetwork.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNameNetwork.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNameNetwork.ForeColor = System.Drawing.Color.Black;
            this.tbNameNetwork.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNameNetwork.Location = new System.Drawing.Point(230, 111);
            this.tbNameNetwork.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbNameNetwork.Name = "tbNameNetwork";
            this.tbNameNetwork.PlaceholderText = "";
            this.tbNameNetwork.SelectedText = "";
            this.tbNameNetwork.Size = new System.Drawing.Size(714, 60);
            this.tbNameNetwork.TabIndex = 0;
            this.tbNameNetwork.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // lblNetwork
            // 
            this.lblNetwork.BackColor = System.Drawing.Color.Transparent;
            this.lblNetwork.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetwork.Location = new System.Drawing.Point(46, 27);
            this.lblNetwork.Name = "lblNetwork";
            this.lblNetwork.Size = new System.Drawing.Size(154, 56);
            this.lblNetwork.TabIndex = 16;
            this.lblNetwork.TabStop = false;
            this.lblNetwork.Text = "Network";
            // 
            // pnNetwork
            // 
            this.pnNetwork.AutoScroll = true;
            this.pnNetwork.Controls.Add(this.guna2Separator2);
            this.pnNetwork.Controls.Add(this.guna2Separator3);
            this.pnNetwork.Controls.Add(this.guna2Separator1);
            this.pnNetwork.Controls.Add(this.dgvNetworks);
            this.pnNetwork.Controls.Add(this.cbSubnet);
            this.pnNetwork.Controls.Add(this.btnRefresh);
            this.pnNetwork.Controls.Add(this.btnClearPort);
            this.pnNetwork.Controls.Add(this.btnCreatePort);
            this.pnNetwork.Controls.Add(this.guna2HtmlLabel2);
            this.pnNetwork.Controls.Add(this.guna2HtmlLabel7);
            this.pnNetwork.Controls.Add(this.guna2HtmlLabel3);
            this.pnNetwork.Controls.Add(this.guna2HtmlLabel4);
            this.pnNetwork.Controls.Add(this.tbPortNetID);
            this.pnNetwork.Controls.Add(this.tbFixedID);
            this.pnNetwork.Controls.Add(this.tbNamePort);
            this.pnNetwork.Controls.Add(this.guna2HtmlLabel5);
            this.pnNetwork.Controls.Add(this.btnClearSubnet);
            this.pnNetwork.Controls.Add(this.btnCreateSubnet);
            this.pnNetwork.Controls.Add(this.lblGateway);
            this.pnNetwork.Controls.Add(this.lblAddress);
            this.pnNetwork.Controls.Add(this.guna2HtmlLabel6);
            this.pnNetwork.Controls.Add(this.lblSubnet);
            this.pnNetwork.Controls.Add(this.tbGateway);
            this.pnNetwork.Controls.Add(this.tbAddress);
            this.pnNetwork.Controls.Add(this.tbNetworkID);
            this.pnNetwork.Controls.Add(this.tbNameSubnet);
            this.pnNetwork.Controls.Add(this.guna2HtmlLabel1);
            this.pnNetwork.Controls.Add(this.btnCreateNetwork);
            this.pnNetwork.Controls.Add(this.lblName);
            this.pnNetwork.Controls.Add(this.tbNameNetwork);
            this.pnNetwork.Controls.Add(this.guna2HtmlLabel8);
            this.pnNetwork.Controls.Add(this.lblNetwork);
            this.pnNetwork.Location = new System.Drawing.Point(0, 0);
            this.pnNetwork.Name = "pnNetwork";
            this.pnNetwork.Size = new System.Drawing.Size(1263, 858);
            this.pnNetwork.TabIndex = 1;
            // 
            // guna2Separator2
            // 
            this.guna2Separator2.FillColor = System.Drawing.Color.Black;
            this.guna2Separator2.Location = new System.Drawing.Point(46, 663);
            this.guna2Separator2.Name = "guna2Separator2";
            this.guna2Separator2.Size = new System.Drawing.Size(1120, 10);
            this.guna2Separator2.TabIndex = 56;
            this.guna2Separator2.TabStop = false;
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.FillColor = System.Drawing.Color.Black;
            this.guna2Separator1.Location = new System.Drawing.Point(46, 270);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(1120, 10);
            this.guna2Separator1.TabIndex = 19;
            this.guna2Separator1.TabStop = false;
            // 
            // dgvNetworks
            // 
            this.dgvNetworks.AllowUserToAddRows = false;
            this.dgvNetworks.BackgroundColor = System.Drawing.Color.White;
            this.dgvNetworks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNetworks.Location = new System.Drawing.Point(50, 1194);
            this.dgvNetworks.Name = "dgvNetworks";
            this.dgvNetworks.RowHeadersWidth = 51;
            this.dgvNetworks.RowTemplate.Height = 24;
            this.dgvNetworks.Size = new System.Drawing.Size(1116, 520);
            this.dgvNetworks.TabIndex = 30;
            this.dgvNetworks.TabStop = false;
            // 
            // guna2HtmlLabel7
            // 
            this.guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel7.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.guna2HtmlLabel7.Location = new System.Drawing.Point(663, 724);
            this.guna2HtmlLabel7.Name = "guna2HtmlLabel7";
            this.guna2HtmlLabel7.Size = new System.Drawing.Size(74, 30);
            this.guna2HtmlLabel7.TabIndex = 26;
            this.guna2HtmlLabel7.TabStop = false;
            this.guna2HtmlLabel7.Text = "Fixed IP:";
            // 
            // tbFixedID
            // 
            this.tbFixedID.BorderColor = System.Drawing.Color.Gray;
            this.tbFixedID.BorderRadius = 30;
            this.tbFixedID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbFixedID.DefaultText = "";
            this.tbFixedID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbFixedID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbFixedID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbFixedID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbFixedID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbFixedID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbFixedID.ForeColor = System.Drawing.Color.Black;
            this.tbFixedID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbFixedID.Location = new System.Drawing.Point(834, 707);
            this.tbFixedID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbFixedID.Name = "tbFixedID";
            this.tbFixedID.PlaceholderText = "";
            this.tbFixedID.SelectedText = "";
            this.tbFixedID.Size = new System.Drawing.Size(332, 60);
            this.tbFixedID.TabIndex = 6;
            this.tbFixedID.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // guna2HtmlLabel6
            // 
            this.guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel6.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.guna2HtmlLabel6.Location = new System.Drawing.Point(663, 342);
            this.guna2HtmlLabel6.Name = "guna2HtmlLabel6";
            this.guna2HtmlLabel6.Size = new System.Drawing.Size(106, 30);
            this.guna2HtmlLabel6.TabIndex = 21;
            this.guna2HtmlLabel6.TabStop = false;
            this.guna2HtmlLabel6.Text = "Network ID:";
            // 
            // tbNetworkID
            // 
            this.tbNetworkID.BorderColor = System.Drawing.Color.Gray;
            this.tbNetworkID.BorderRadius = 30;
            this.tbNetworkID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbNetworkID.DefaultText = "";
            this.tbNetworkID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.tbNetworkID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.tbNetworkID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNetworkID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.tbNetworkID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNetworkID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tbNetworkID.ForeColor = System.Drawing.Color.Black;
            this.tbNetworkID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.tbNetworkID.Location = new System.Drawing.Point(834, 325);
            this.tbNetworkID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tbNetworkID.Name = "tbNetworkID";
            this.tbNetworkID.PlaceholderText = "";
            this.tbNetworkID.SelectedText = "";
            this.tbNetworkID.Size = new System.Drawing.Size(332, 60);
            this.tbNetworkID.TabIndex = 2;
            this.tbNetworkID.TextOffset = new System.Drawing.Point(15, 0);
            // 
            // guna2HtmlLabel8
            // 
            this.guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel8.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel8.Location = new System.Drawing.Point(50, 1118);
            this.guna2HtmlLabel8.Name = "guna2HtmlLabel8";
            this.guna2HtmlLabel8.Size = new System.Drawing.Size(218, 56);
            this.guna2HtmlLabel8.TabIndex = 29;
            this.guna2HtmlLabel8.TabStop = false;
            this.guna2HtmlLabel8.Text = "List network";
            // 
            // guna2Separator3
            // 
            this.guna2Separator3.FillColor = System.Drawing.Color.Black;
            this.guna2Separator3.Location = new System.Drawing.Point(46, 89);
            this.guna2Separator3.Name = "guna2Separator3";
            this.guna2Separator3.Size = new System.Drawing.Size(1120, 10);
            this.guna2Separator3.TabIndex = 19;
            this.guna2Separator3.TabStop = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Animated = true;
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRefresh.BorderRadius = 25;
            this.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefresh.FillColor = System.Drawing.Color.White;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.Black;
            this.btnRefresh.HoverState.FillColor = System.Drawing.Color.SkyBlue;
            this.btnRefresh.Image = global::OpenStackAPIs.Properties.Resources.Refresh;
            this.btnRefresh.ImageSize = new System.Drawing.Size(40, 40);
            this.btnRefresh.Location = new System.Drawing.Point(1116, 1124);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(50, 50);
            this.btnRefresh.TabIndex = 15;
            this.btnRefresh.TabStop = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // Network
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnNetwork);
            this.Name = "Network";
            this.Size = new System.Drawing.Size(1263, 883);
            this.Load += new System.EventHandler(this.Network_Load);
            this.pnNetwork.ResumeLayout(false);
            this.pnNetwork.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNetworks)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2ComboBox cbSubnet;
        private Guna.UI2.WinForms.Guna2Button btnClearPort;
        private Guna.UI2.WinForms.Guna2Button btnCreatePort;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2TextBox tbPortNetID;
        private Guna.UI2.WinForms.Guna2TextBox tbNamePort;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2Button btnClearSubnet;
        private Guna.UI2.WinForms.Guna2Button btnCreateSubnet;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblGateway;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAddress;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubnet;
        private Guna.UI2.WinForms.Guna2TextBox tbGateway;
        private Guna.UI2.WinForms.Guna2TextBox tbAddress;
        private Guna.UI2.WinForms.Guna2TextBox tbNameSubnet;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Button btnCreateNetwork;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblName;
        private Guna.UI2.WinForms.Guna2TextBox tbNameNetwork;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNetwork;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel6;
        private Guna.UI2.WinForms.Guna2TextBox tbNetworkID;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel7;
        private Guna.UI2.WinForms.Guna2TextBox tbFixedID;
        private System.Windows.Forms.DataGridView dgvNetworks;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel8;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator2;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2Panel pnNetwork;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator3;
    }
}
