namespace HotelMaster_Pro.UI
{
    partial class FormDashboard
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.footer = new Krypton.Toolkit.KryptonHeader();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refreshToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tmp = new System.Windows.Forms.Timer(this.components);
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGuestManagement = new Krypton.Toolkit.KryptonButton();
            this.btnRoomManagement = new Krypton.Toolkit.KryptonButton();
            this.btnReservation = new Krypton.Toolkit.KryptonButton();
            this.btnInAndOut = new Krypton.Toolkit.KryptonButton();
            this.btnBilling = new Krypton.Toolkit.KryptonButton();
            this.btnServices = new Krypton.Toolkit.KryptonButton();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // footer
            // 
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 547);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(1345, 31);
            this.footer.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.footer.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.footer.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.footer.TabIndex = 0;
            this.footer.Values.Heading = "Date goes here";
            this.footer.Values.Image = null;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(83)))), ((int)(((byte)(148)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1345, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(83)))), ((int)(((byte)(148)))));
            this.fileToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.refreshToolStripMenuItem,
            this.toolStripSeparator1,
            this.logoutToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(38, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // refreshToolStripMenuItem
            // 
            this.refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
            this.refreshToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.refreshToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.refreshToolStripMenuItem.Text = "Refresh";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(136, 6);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // tmp
            // 
            this.tmp.Tick += new System.EventHandler(this.tmp_Tick);
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.flowLayoutPanel1);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 24);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.kryptonPanel1.Size = new System.Drawing.Size(215, 523);
            this.kryptonPanel1.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.kryptonPanel1.TabIndex = 2;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel1.Controls.Add(this.btnGuestManagement);
            this.flowLayoutPanel1.Controls.Add(this.btnRoomManagement);
            this.flowLayoutPanel1.Controls.Add(this.btnReservation);
            this.flowLayoutPanel1.Controls.Add(this.btnInAndOut);
            this.flowLayoutPanel1.Controls.Add(this.btnBilling);
            this.flowLayoutPanel1.Controls.Add(this.btnServices);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(25);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(215, 523);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // btnGuestManagement
            // 
            this.btnGuestManagement.Location = new System.Drawing.Point(28, 28);
            this.btnGuestManagement.Name = "btnGuestManagement";
            this.btnGuestManagement.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnGuestManagement.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnGuestManagement.OverrideFocus.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnGuestManagement.Size = new System.Drawing.Size(155, 52);
            this.btnGuestManagement.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnGuestManagement.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnGuestManagement.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnGuestManagement.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnGuestManagement.StateCommon.Border.Rounding = 20F;
            this.btnGuestManagement.StateCommon.Border.Width = 1;
            this.btnGuestManagement.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnGuestManagement.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuestManagement.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnGuestManagement.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnGuestManagement.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnGuestManagement.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnGuestManagement.StateTracking.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnGuestManagement.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnGuestManagement.TabIndex = 1;
            this.btnGuestManagement.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnGuestManagement.Values.Text = "Guest Management";
            this.btnGuestManagement.Click += new System.EventHandler(this.btnGuestManagement_Click);
            // 
            // btnRoomManagement
            // 
            this.btnRoomManagement.Location = new System.Drawing.Point(28, 98);
            this.btnRoomManagement.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.btnRoomManagement.Name = "btnRoomManagement";
            this.btnRoomManagement.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnRoomManagement.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnRoomManagement.OverrideFocus.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnRoomManagement.Size = new System.Drawing.Size(155, 52);
            this.btnRoomManagement.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnRoomManagement.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnRoomManagement.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnRoomManagement.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnRoomManagement.StateCommon.Border.Rounding = 20F;
            this.btnRoomManagement.StateCommon.Border.Width = 1;
            this.btnRoomManagement.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnRoomManagement.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRoomManagement.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnRoomManagement.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnRoomManagement.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnRoomManagement.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnRoomManagement.StateTracking.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnRoomManagement.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnRoomManagement.TabIndex = 2;
            this.btnRoomManagement.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnRoomManagement.Values.Text = "Room Management";
            this.btnRoomManagement.Click += new System.EventHandler(this.btnRoomManagement_Click);
            // 
            // btnReservation
            // 
            this.btnReservation.Location = new System.Drawing.Point(28, 168);
            this.btnReservation.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.btnReservation.Name = "btnReservation";
            this.btnReservation.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnReservation.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnReservation.OverrideFocus.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnReservation.Size = new System.Drawing.Size(155, 52);
            this.btnReservation.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnReservation.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnReservation.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnReservation.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnReservation.StateCommon.Border.Rounding = 20F;
            this.btnReservation.StateCommon.Border.Width = 1;
            this.btnReservation.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnReservation.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReservation.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnReservation.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnReservation.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnReservation.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnReservation.StateTracking.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnReservation.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnReservation.TabIndex = 2;
            this.btnReservation.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnReservation.Values.Text = "Reservation";
            this.btnReservation.Click += new System.EventHandler(this.btnReservation_Click);
            // 
            // btnInAndOut
            // 
            this.btnInAndOut.Location = new System.Drawing.Point(28, 238);
            this.btnInAndOut.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.btnInAndOut.Name = "btnInAndOut";
            this.btnInAndOut.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnInAndOut.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnInAndOut.OverrideFocus.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnInAndOut.Size = new System.Drawing.Size(155, 52);
            this.btnInAndOut.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnInAndOut.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnInAndOut.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnInAndOut.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnInAndOut.StateCommon.Border.Rounding = 20F;
            this.btnInAndOut.StateCommon.Border.Width = 1;
            this.btnInAndOut.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnInAndOut.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnInAndOut.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnInAndOut.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnInAndOut.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnInAndOut.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnInAndOut.StateTracking.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnInAndOut.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnInAndOut.TabIndex = 3;
            this.btnInAndOut.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnInAndOut.Values.Text = "Check-In / Check-Out";
            this.btnInAndOut.Click += new System.EventHandler(this.btnInAndOut_Click);
            // 
            // btnBilling
            // 
            this.btnBilling.Location = new System.Drawing.Point(28, 308);
            this.btnBilling.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.btnBilling.Name = "btnBilling";
            this.btnBilling.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnBilling.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnBilling.OverrideFocus.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnBilling.Size = new System.Drawing.Size(155, 52);
            this.btnBilling.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnBilling.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnBilling.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnBilling.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnBilling.StateCommon.Border.Rounding = 20F;
            this.btnBilling.StateCommon.Border.Width = 1;
            this.btnBilling.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnBilling.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBilling.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnBilling.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnBilling.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnBilling.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnBilling.StateTracking.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnBilling.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnBilling.TabIndex = 4;
            this.btnBilling.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnBilling.Values.Text = "Billing Payment";
            this.btnBilling.Click += new System.EventHandler(this.btnBilling_Click);
            // 
            // btnServices
            // 
            this.btnServices.Location = new System.Drawing.Point(28, 378);
            this.btnServices.Margin = new System.Windows.Forms.Padding(3, 15, 3, 3);
            this.btnServices.Name = "btnServices";
            this.btnServices.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnServices.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnServices.Size = new System.Drawing.Size(155, 52);
            this.btnServices.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.btnServices.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnServices.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnServices.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnServices.StateCommon.Border.Rounding = 20F;
            this.btnServices.StateCommon.Border.Width = 1;
            this.btnServices.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnServices.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnServices.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnServices.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(133)))), ((int)(((byte)(198)))));
            this.btnServices.StatePressed.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnServices.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnServices.StateTracking.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.btnServices.StateTracking.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnServices.TabIndex = 5;
            this.btnServices.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnServices.Values.Text = "Services";
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1345, 578);
            this.CloseBox = false;
            this.Controls.Add(this.kryptonPanel1);
            this.Controls.Add(this.footer);
            this.Controls.Add(this.menuStrip1);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1353, 623);
            this.Name = "FormDashboard";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.StateCommon.Border.Rounding = 12F;
            this.Text = "Hotel Reservation System - Dashboard";
            this.Shown += new System.EventHandler(this.Dashboard_Shown);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonHeader footer;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem refreshToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Timer tmp;
        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Krypton.Toolkit.KryptonButton btnRoomManagement;
        private Krypton.Toolkit.KryptonButton btnReservation;
        private Krypton.Toolkit.KryptonButton btnInAndOut;
        private Krypton.Toolkit.KryptonButton btnBilling;
        private Krypton.Toolkit.KryptonButton btnServices;
        private Krypton.Toolkit.KryptonButton btnGuestManagement;
    }
}