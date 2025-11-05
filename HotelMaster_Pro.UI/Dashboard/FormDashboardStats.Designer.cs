namespace HotelMaster_Pro.UI
{
    partial class FormDashboardStats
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
            this.kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            this.kryptonGroupBox1 = new Krypton.Toolkit.KryptonGroupBox();
            this.kryptonGroupBox3 = new Krypton.Toolkit.KryptonGroupBox();
            this.dgvAvailableRooms = new Krypton.Toolkit.KryptonDataGridView();
            this.kryptonGroupBox2 = new Krypton.Toolkit.KryptonGroupBox();
            this.dgvOccupiedRooms = new Krypton.Toolkit.KryptonDataGridView();
            this.lblOccupancyCount = new Krypton.Toolkit.KryptonLabel();
            this.lblSelectedDate = new Krypton.Toolkit.KryptonLabel();
            this.cdOccupiedRooms = new Krypton.Toolkit.KryptonMonthCalendar();
            this.kryptonGroupBox4 = new Krypton.Toolkit.KryptonGroupBox();
            this.dgvRecentReservations = new Krypton.Toolkit.KryptonDataGridView();
            this.lblPendingReservations = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel8 = new Krypton.Toolkit.KryptonLabel();
            this.lblTodayCheckOut = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            this.lblTodayCheckIn = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalGuest = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).BeginInit();
            this.kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1.Panel)).BeginInit();
            this.kryptonGroupBox1.Panel.SuspendLayout();
            this.kryptonGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox3.Panel)).BeginInit();
            this.kryptonGroupBox3.Panel.SuspendLayout();
            this.kryptonGroupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox2.Panel)).BeginInit();
            this.kryptonGroupBox2.Panel.SuspendLayout();
            this.kryptonGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOccupiedRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox4.Panel)).BeginInit();
            this.kryptonGroupBox4.Panel.SuspendLayout();
            this.kryptonGroupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentReservations)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonPanel2
            // 
            this.kryptonPanel2.Controls.Add(this.kryptonGroupBox1);
            this.kryptonPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel2.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.kryptonPanel2.Name = "kryptonPanel2";
            this.kryptonPanel2.Size = new System.Drawing.Size(1310, 493);
            this.kryptonPanel2.StateCommon.Color1 = System.Drawing.Color.Transparent;
            this.kryptonPanel2.TabIndex = 4;
            // 
            // kryptonGroupBox1
            // 
            this.kryptonGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.kryptonGroupBox1.Margin = new System.Windows.Forms.Padding(10);
            // 
            // kryptonGroupBox1.Panel
            // 
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonGroupBox3);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonGroupBox2);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonGroupBox4);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblPendingReservations);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonLabel8);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblTodayCheckOut);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonLabel6);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblTodayCheckIn);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonLabel4);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblTotalGuest);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonLabel1);
            this.kryptonGroupBox1.Size = new System.Drawing.Size(1310, 493);
            this.kryptonGroupBox1.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.kryptonGroupBox1.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox1.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox1.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox1.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox1.TabIndex = 9;
            this.kryptonGroupBox1.Values.Heading = "Dashboard Statistics";
            // 
            // kryptonGroupBox3
            // 
            this.kryptonGroupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.kryptonGroupBox3.Location = new System.Drawing.Point(379, 3);
            this.kryptonGroupBox3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            // 
            // kryptonGroupBox3.Panel
            // 
            this.kryptonGroupBox3.Panel.Controls.Add(this.dgvAvailableRooms);
            this.kryptonGroupBox3.Size = new System.Drawing.Size(196, 233);
            this.kryptonGroupBox3.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox3.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox3.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox3.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox3.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox3.TabIndex = 15;
            this.kryptonGroupBox3.Values.Heading = "Available Rooms";
            // 
            // dgvAvailableRooms
            // 
            this.dgvAvailableRooms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAvailableRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAvailableRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAvailableRooms.Location = new System.Drawing.Point(0, 0);
            this.dgvAvailableRooms.Name = "dgvAvailableRooms";
            this.dgvAvailableRooms.Size = new System.Drawing.Size(186, 208);
            this.dgvAvailableRooms.StateCommon.Background.Color1 = System.Drawing.Color.Transparent;
            this.dgvAvailableRooms.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            this.dgvAvailableRooms.StateCommon.DataCell.Back.Color1 = System.Drawing.Color.White;
            this.dgvAvailableRooms.StateCommon.DataCell.Content.Color1 = System.Drawing.Color.Black;
            this.dgvAvailableRooms.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAvailableRooms.TabIndex = 14;
            this.dgvAvailableRooms.CellToolTipTextNeeded += new System.Windows.Forms.DataGridViewCellToolTipTextNeededEventHandler(this.dgvAvailableRooms_CellToolTipTextNeeded);
            this.dgvAvailableRooms.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvAvailableRooms_ColumnHeaderMouseClick);
            // 
            // kryptonGroupBox2
            // 
            this.kryptonGroupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.kryptonGroupBox2.Location = new System.Drawing.Point(584, 7);
            this.kryptonGroupBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            // 
            // kryptonGroupBox2.Panel
            // 
            this.kryptonGroupBox2.Panel.Controls.Add(this.dgvOccupiedRooms);
            this.kryptonGroupBox2.Panel.Controls.Add(this.lblOccupancyCount);
            this.kryptonGroupBox2.Panel.Controls.Add(this.lblSelectedDate);
            this.kryptonGroupBox2.Panel.Controls.Add(this.cdOccupiedRooms);
            this.kryptonGroupBox2.Size = new System.Drawing.Size(702, 458);
            this.kryptonGroupBox2.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox2.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox2.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox2.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox2.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox2.TabIndex = 10;
            this.kryptonGroupBox2.Values.Heading = "Occupied Rooms Calendar";
            // 
            // dgvOccupiedRooms
            // 
            this.dgvOccupiedRooms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOccupiedRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOccupiedRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOccupiedRooms.Location = new System.Drawing.Point(0, 220);
            this.dgvOccupiedRooms.Name = "dgvOccupiedRooms";
            this.dgvOccupiedRooms.Size = new System.Drawing.Size(692, 213);
            this.dgvOccupiedRooms.StateCommon.Background.Color1 = System.Drawing.Color.Transparent;
            this.dgvOccupiedRooms.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            this.dgvOccupiedRooms.StateCommon.DataCell.Back.Color1 = System.Drawing.Color.White;
            this.dgvOccupiedRooms.StateCommon.DataCell.Content.Color1 = System.Drawing.Color.Black;
            this.dgvOccupiedRooms.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvOccupiedRooms.TabIndex = 18;
            // 
            // lblOccupancyCount
            // 
            this.lblOccupancyCount.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOccupancyCount.Location = new System.Drawing.Point(0, 203);
            this.lblOccupancyCount.Name = "lblOccupancyCount";
            this.lblOccupancyCount.Size = new System.Drawing.Size(692, 17);
            this.lblOccupancyCount.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblOccupancyCount.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOccupancyCount.TabIndex = 17;
            this.lblOccupancyCount.Values.Text = "0 room(s) occupied";
            // 
            // lblSelectedDate
            // 
            this.lblSelectedDate.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelectedDate.Location = new System.Drawing.Point(0, 182);
            this.lblSelectedDate.Name = "lblSelectedDate";
            this.lblSelectedDate.Size = new System.Drawing.Size(692, 21);
            this.lblSelectedDate.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblSelectedDate.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDate.TabIndex = 16;
            this.lblSelectedDate.Values.Text = "Occupancy for November 04, 2025";
            // 
            // cdOccupiedRooms
            // 
            this.cdOccupiedRooms.CalendarDimensions = new System.Drawing.Size(3, 1);
            this.cdOccupiedRooms.Dock = System.Windows.Forms.DockStyle.Top;
            this.cdOccupiedRooms.Location = new System.Drawing.Point(0, 0);
            this.cdOccupiedRooms.MaxSelectionCount = 31;
            this.cdOccupiedRooms.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.cdOccupiedRooms.Name = "cdOccupiedRooms";
            this.cdOccupiedRooms.Size = new System.Drawing.Size(682, 182);
            this.cdOccupiedRooms.TabIndex = 15;
            this.cdOccupiedRooms.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.cdOccupiedRooms_DateChanged);
            // 
            // kryptonGroupBox4
            // 
            this.kryptonGroupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.kryptonGroupBox4.Location = new System.Drawing.Point(16, 242);
            this.kryptonGroupBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            // 
            // kryptonGroupBox4.Panel
            // 
            this.kryptonGroupBox4.Panel.Controls.Add(this.dgvRecentReservations);
            this.kryptonGroupBox4.Size = new System.Drawing.Size(559, 219);
            this.kryptonGroupBox4.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox4.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox4.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox4.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox4.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox4.TabIndex = 8;
            this.kryptonGroupBox4.Values.Heading = "Recent Reservations";
            // 
            // dgvRecentReservations
            // 
            this.dgvRecentReservations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecentReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentReservations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentReservations.Location = new System.Drawing.Point(0, 0);
            this.dgvRecentReservations.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvRecentReservations.Name = "dgvRecentReservations";
            this.dgvRecentReservations.Size = new System.Drawing.Size(549, 194);
            this.dgvRecentReservations.StateCommon.Background.Color1 = System.Drawing.Color.Transparent;
            this.dgvRecentReservations.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            this.dgvRecentReservations.StateCommon.DataCell.Back.Color1 = System.Drawing.Color.White;
            this.dgvRecentReservations.StateCommon.DataCell.Content.Color1 = System.Drawing.Color.Black;
            this.dgvRecentReservations.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRecentReservations.TabIndex = 0;
            this.dgvRecentReservations.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvRecentReservations_ColumnHeaderMouseClick);
            // 
            // lblPendingReservations
            // 
            this.lblPendingReservations.Location = new System.Drawing.Point(193, 49);
            this.lblPendingReservations.Name = "lblPendingReservations";
            this.lblPendingReservations.Size = new System.Drawing.Size(21, 22);
            this.lblPendingReservations.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblPendingReservations.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPendingReservations.TabIndex = 7;
            this.lblPendingReservations.Values.Text = "0";
            // 
            // kryptonLabel8
            // 
            this.kryptonLabel8.Location = new System.Drawing.Point(184, 21);
            this.kryptonLabel8.Name = "kryptonLabel8";
            this.kryptonLabel8.Size = new System.Drawing.Size(190, 22);
            this.kryptonLabel8.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel8.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel8.TabIndex = 6;
            this.kryptonLabel8.Values.Text = "Pending Reservations:";
            // 
            // lblTodayCheckOut
            // 
            this.lblTodayCheckOut.Location = new System.Drawing.Point(193, 161);
            this.lblTodayCheckOut.Name = "lblTodayCheckOut";
            this.lblTodayCheckOut.Size = new System.Drawing.Size(21, 22);
            this.lblTodayCheckOut.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblTodayCheckOut.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodayCheckOut.TabIndex = 5;
            this.lblTodayCheckOut.Values.Text = "0";
            // 
            // kryptonLabel6
            // 
            this.kryptonLabel6.Location = new System.Drawing.Point(184, 133);
            this.kryptonLabel6.Name = "kryptonLabel6";
            this.kryptonLabel6.Size = new System.Drawing.Size(173, 22);
            this.kryptonLabel6.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel6.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel6.TabIndex = 4;
            this.kryptonLabel6.Values.Text = "Today\'s Check-outs:";
            // 
            // lblTodayCheckIn
            // 
            this.lblTodayCheckIn.Location = new System.Drawing.Point(25, 161);
            this.lblTodayCheckIn.Name = "lblTodayCheckIn";
            this.lblTodayCheckIn.Size = new System.Drawing.Size(21, 22);
            this.lblTodayCheckIn.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblTodayCheckIn.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodayCheckIn.TabIndex = 3;
            this.lblTodayCheckIn.Values.Text = "0";
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(16, 133);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(162, 22);
            this.kryptonLabel4.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel4.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel4.TabIndex = 2;
            this.kryptonLabel4.Values.Text = "Today\'s Check-ins:";
            // 
            // lblTotalGuest
            // 
            this.lblTotalGuest.Location = new System.Drawing.Point(25, 49);
            this.lblTotalGuest.Name = "lblTotalGuest";
            this.lblTotalGuest.Size = new System.Drawing.Size(21, 22);
            this.lblTotalGuest.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblTotalGuest.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalGuest.TabIndex = 1;
            this.lblTotalGuest.Values.Text = "0";
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(16, 21);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(128, 22);
            this.kryptonLabel1.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel1.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel1.TabIndex = 0;
            this.kryptonLabel1.Values.Text = "Total Guest(s):";
            // 
            // refreshTimer
            // 
            this.refreshTimer.Enabled = true;
            this.refreshTimer.Interval = 120000;
            this.refreshTimer.Tick += new System.EventHandler(this.refreshTimer_Tick);
            // 
            // FormDashboardStats
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1310, 493);
            this.ControlBox = false;
            this.Controls.Add(this.kryptonPanel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormDashboardStats";
            this.Load += new System.EventHandler(this.FormDashboardStats_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).EndInit();
            this.kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1.Panel)).EndInit();
            this.kryptonGroupBox1.Panel.ResumeLayout(false);
            this.kryptonGroupBox1.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1)).EndInit();
            this.kryptonGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox3.Panel)).EndInit();
            this.kryptonGroupBox3.Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox3)).EndInit();
            this.kryptonGroupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox2.Panel)).EndInit();
            this.kryptonGroupBox2.Panel.ResumeLayout(false);
            this.kryptonGroupBox2.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox2)).EndInit();
            this.kryptonGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOccupiedRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox4.Panel)).EndInit();
            this.kryptonGroupBox4.Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox4)).EndInit();
            this.kryptonGroupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentReservations)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox1;
        private Krypton.Toolkit.KryptonDataGridView dgvAvailableRooms;
        private Krypton.Toolkit.KryptonLabel lblPendingReservations;
        private Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private Krypton.Toolkit.KryptonLabel lblTodayCheckOut;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonLabel lblTodayCheckIn;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel lblTotalGuest;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox4;
        private Krypton.Toolkit.KryptonDataGridView dgvRecentReservations;
        private System.Windows.Forms.Timer refreshTimer;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox2;
        private Krypton.Toolkit.KryptonDataGridView dgvOccupiedRooms;
        private Krypton.Toolkit.KryptonLabel lblOccupancyCount;
        private Krypton.Toolkit.KryptonLabel lblSelectedDate;
        private Krypton.Toolkit.KryptonMonthCalendar cdOccupiedRooms;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox3;
    }
}