namespace HotelMaster_Pro.UI.Reservations
{
    partial class FormReservationDetails
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region

        private void InitializeComponent()
        {
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.lblTitle = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            this.btnClose = new Krypton.Toolkit.KryptonButton();
            this.grpCompanions = new Krypton.Toolkit.KryptonGroupBox();
            this.lblNoCompanions = new Krypton.Toolkit.KryptonLabel();
            this.dgvCompanions = new Krypton.Toolkit.KryptonDataGridView();
            this.grpReservation = new Krypton.Toolkit.KryptonGroupBox();
            this.lblStatus = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel9 = new Krypton.Toolkit.KryptonLabel();
            this.lblTotalAmount = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel7 = new Krypton.Toolkit.KryptonLabel();
            this.lblCheckOut = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel5 = new Krypton.Toolkit.KryptonLabel();
            this.lblCheckIn = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.lblRoom = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.grpGuest = new Krypton.Toolkit.KryptonGroupBox();
            this.lblEmail = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            this.lblPhone = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            this.lblGuestName = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).BeginInit();
            this.kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpCompanions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpCompanions.Panel)).BeginInit();
            this.grpCompanions.Panel.SuspendLayout();
            this.grpCompanions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpReservation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpReservation.Panel)).BeginInit();
            this.grpReservation.Panel.SuspendLayout();
            this.grpReservation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpGuest)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGuest.Panel)).BeginInit();
            this.grpGuest.Panel.SuspendLayout();
            this.grpGuest.SuspendLayout();
            this.SuspendLayout();
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.lblTitle);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Size = new System.Drawing.Size(790, 48);
            this.kryptonPanel1.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(83)))), ((int)(((byte)(148)))));
            this.kryptonPanel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(168, 23);
            this.lblTitle.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblTitle.StateCommon.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Values.Text = "Reservation Details";
            // 
            // kryptonPanel2
            // 
            this.kryptonPanel2.Controls.Add(this.btnClose);
            this.kryptonPanel2.Controls.Add(this.grpCompanions);
            this.kryptonPanel2.Controls.Add(this.grpReservation);
            this.kryptonPanel2.Controls.Add(this.grpGuest);
            this.kryptonPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel2.Location = new System.Drawing.Point(0, 48);
            this.kryptonPanel2.Name = "kryptonPanel2";
            this.kryptonPanel2.PaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365BlueDarkMode;
            this.kryptonPanel2.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ControlGroupBox;
            this.kryptonPanel2.Size = new System.Drawing.Size(790, 493);
            this.kryptonPanel2.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(683, 446);
            this.btnClose.Name = "btnClose";
            this.btnClose.PaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365White;
            this.btnClose.Size = new System.Drawing.Size(95, 35);
            this.btnClose.StateCommon.Border.Rounding = 8F;
            this.btnClose.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.TabIndex = 3;
            this.btnClose.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnClose.Values.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // grpCompanions
            // 
            this.grpCompanions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCompanions.Location = new System.Drawing.Point(12, 220);
            // 
            // grpCompanions.Panel
            // 
            this.grpCompanions.Panel.Controls.Add(this.lblNoCompanions);
            this.grpCompanions.Panel.Controls.Add(this.dgvCompanions);
            this.grpCompanions.Size = new System.Drawing.Size(766, 214);
            this.grpCompanions.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.grpCompanions.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.grpCompanions.StateCommon.Border.Rounding = 12F;
            this.grpCompanions.StateCommon.Border.Width = 1;
            this.grpCompanions.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.grpCompanions.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.grpCompanions.TabIndex = 2;
            this.grpCompanions.Values.Heading = "Companions List";
            // 
            // lblNoCompanions
            // 
            this.lblNoCompanions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNoCompanions.Location = new System.Drawing.Point(0, 0);
            this.lblNoCompanions.Name = "lblNoCompanions";
            this.lblNoCompanions.Size = new System.Drawing.Size(756, 184);
            this.lblNoCompanions.StateCommon.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblNoCompanions.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Italic);
            this.lblNoCompanions.StateCommon.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.lblNoCompanions.StateCommon.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.lblNoCompanions.TabIndex = 18;
            this.lblNoCompanions.Values.Text = "No companions found for this reservation.";
            this.lblNoCompanions.Visible = false;
            // 
            // dgvCompanions
            // 
            this.dgvCompanions.AllowUserToAddRows = false;
            this.dgvCompanions.AllowUserToDeleteRows = false;
            this.dgvCompanions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCompanions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCompanions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompanions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCompanions.Location = new System.Drawing.Point(0, 0);
            this.dgvCompanions.Name = "dgvCompanions";
            this.dgvCompanions.ReadOnly = true;
            this.dgvCompanions.RowHeadersVisible = false;
            this.dgvCompanions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompanions.Size = new System.Drawing.Size(756, 184);
            this.dgvCompanions.StateCommon.Background.Color1 = System.Drawing.Color.Transparent;
            this.dgvCompanions.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            this.dgvCompanions.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Arial", 11F);
            this.dgvCompanions.TabIndex = 0;
            // 
            // grpReservation
            // 
            this.grpReservation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpReservation.Location = new System.Drawing.Point(397, 15);
            // 
            // grpReservation.Panel
            // 
            this.grpReservation.Panel.Controls.Add(this.lblStatus);
            this.grpReservation.Panel.Controls.Add(this.kryptonLabel9);
            this.grpReservation.Panel.Controls.Add(this.lblTotalAmount);
            this.grpReservation.Panel.Controls.Add(this.kryptonLabel7);
            this.grpReservation.Panel.Controls.Add(this.lblCheckOut);
            this.grpReservation.Panel.Controls.Add(this.kryptonLabel5);
            this.grpReservation.Panel.Controls.Add(this.lblCheckIn);
            this.grpReservation.Panel.Controls.Add(this.kryptonLabel3);
            this.grpReservation.Panel.Controls.Add(this.lblRoom);
            this.grpReservation.Panel.Controls.Add(this.kryptonLabel1);
            this.grpReservation.Size = new System.Drawing.Size(381, 190);
            this.grpReservation.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.grpReservation.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.grpReservation.StateCommon.Border.Rounding = 12F;
            this.grpReservation.StateCommon.Border.Width = 1;
            this.grpReservation.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.grpReservation.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.grpReservation.TabIndex = 1;
            this.grpReservation.Values.Heading = "Reservation Info";
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(117, 125);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(17, 21);
            this.lblStatus.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblStatus.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Values.Text = "-";
            // 
            // kryptonLabel9
            // 
            this.kryptonLabel9.Location = new System.Drawing.Point(15, 125);
            this.kryptonLabel9.Name = "kryptonLabel9";
            this.kryptonLabel9.Size = new System.Drawing.Size(58, 21);
            this.kryptonLabel9.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel9.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11F);
            this.kryptonLabel9.TabIndex = 8;
            this.kryptonLabel9.Values.Text = "Status:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Location = new System.Drawing.Point(117, 98);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(17, 21);
            this.lblTotalAmount.StateCommon.ShortText.Color1 = System.Drawing.Color.DarkGreen;
            this.lblTotalAmount.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.TabIndex = 7;
            this.lblTotalAmount.Values.Text = "-";
            // 
            // kryptonLabel7
            // 
            this.kryptonLabel7.Location = new System.Drawing.Point(15, 98);
            this.kryptonLabel7.Name = "kryptonLabel7";
            this.kryptonLabel7.Size = new System.Drawing.Size(105, 21);
            this.kryptonLabel7.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel7.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11F);
            this.kryptonLabel7.TabIndex = 6;
            this.kryptonLabel7.Values.Text = "Total Amount:";
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.Location = new System.Drawing.Point(117, 71);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(17, 21);
            this.lblCheckOut.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblCheckOut.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckOut.TabIndex = 5;
            this.lblCheckOut.Values.Text = "-";
            // 
            // kryptonLabel5
            // 
            this.kryptonLabel5.Location = new System.Drawing.Point(15, 71);
            this.kryptonLabel5.Name = "kryptonLabel5";
            this.kryptonLabel5.Size = new System.Drawing.Size(88, 21);
            this.kryptonLabel5.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel5.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11F);
            this.kryptonLabel5.TabIndex = 4;
            this.kryptonLabel5.Values.Text = "Check-Out:";
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.Location = new System.Drawing.Point(117, 44);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(17, 21);
            this.lblCheckIn.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblCheckIn.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckIn.TabIndex = 3;
            this.lblCheckIn.Values.Text = "-";
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(15, 44);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(76, 21);
            this.kryptonLabel3.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel3.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11F);
            this.kryptonLabel3.TabIndex = 2;
            this.kryptonLabel3.Values.Text = "Check-In:";
            // 
            // lblRoom
            // 
            this.lblRoom.Location = new System.Drawing.Point(117, 17);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(17, 21);
            this.lblRoom.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblRoom.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom.TabIndex = 1;
            this.lblRoom.Values.Text = "-";
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(15, 17);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(56, 21);
            this.kryptonLabel1.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel1.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11F);
            this.kryptonLabel1.TabIndex = 0;
            this.kryptonLabel1.Values.Text = "Room:";
            // 
            // grpGuest
            // 
            this.grpGuest.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpGuest.Location = new System.Drawing.Point(12, 15);
            // 
            // grpGuest.Panel
            // 
            this.grpGuest.Panel.Controls.Add(this.lblEmail);
            this.grpGuest.Panel.Controls.Add(this.kryptonLabel6);
            this.grpGuest.Panel.Controls.Add(this.lblPhone);
            this.grpGuest.Panel.Controls.Add(this.kryptonLabel4);
            this.grpGuest.Panel.Controls.Add(this.lblGuestName);
            this.grpGuest.Panel.Controls.Add(this.kryptonLabel2);
            this.grpGuest.Size = new System.Drawing.Size(379, 190);
            this.grpGuest.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.grpGuest.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.grpGuest.StateCommon.Border.Rounding = 12F;
            this.grpGuest.StateCommon.Border.Width = 1;
            this.grpGuest.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.grpGuest.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F);
            this.grpGuest.TabIndex = 0;
            this.grpGuest.Values.Heading = "Guest Info";
            // 
            // lblEmail
            // 
            this.lblEmail.Location = new System.Drawing.Point(108, 71);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(17, 21);
            this.lblEmail.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblEmail.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Values.Text = "-";
            // 
            // kryptonLabel6
            // 
            this.kryptonLabel6.Location = new System.Drawing.Point(16, 71);
            this.kryptonLabel6.Name = "kryptonLabel6";
            this.kryptonLabel6.Size = new System.Drawing.Size(53, 21);
            this.kryptonLabel6.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel6.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11F);
            this.kryptonLabel6.TabIndex = 4;
            this.kryptonLabel6.Values.Text = "Email:";
            // 
            // lblPhone
            // 
            this.lblPhone.Location = new System.Drawing.Point(108, 44);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(17, 21);
            this.lblPhone.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblPhone.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.TabIndex = 3;
            this.lblPhone.Values.Text = "-";
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(16, 44);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(59, 21);
            this.kryptonLabel4.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel4.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11F);
            this.kryptonLabel4.TabIndex = 2;
            this.kryptonLabel4.Values.Text = "Phone:";
            // 
            // lblGuestName
            // 
            this.lblGuestName.Location = new System.Drawing.Point(108, 17);
            this.lblGuestName.Name = "lblGuestName";
            this.lblGuestName.Size = new System.Drawing.Size(17, 21);
            this.lblGuestName.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblGuestName.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuestName.TabIndex = 1;
            this.lblGuestName.Values.Text = "-";
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(16, 17);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(56, 21);
            this.kryptonLabel2.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel2.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11F);
            this.kryptonLabel2.TabIndex = 0;
            this.kryptonLabel2.Values.Text = "Name:";
            // 
            // FormReservationDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 541);
            this.ControlBox = false;
            this.Controls.Add(this.kryptonPanel2);
            this.Controls.Add(this.kryptonPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(804, 556);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(804, 556);
            this.Name = "FormReservationDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.FormReservationDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).EndInit();
            this.kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpCompanions.Panel)).EndInit();
            this.grpCompanions.Panel.ResumeLayout(false);
            this.grpCompanions.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpCompanions)).EndInit();
            this.grpCompanions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompanions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpReservation.Panel)).EndInit();
            this.grpReservation.Panel.ResumeLayout(false);
            this.grpReservation.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpReservation)).EndInit();
            this.grpReservation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpGuest.Panel)).EndInit();
            this.grpGuest.Panel.ResumeLayout(false);
            this.grpGuest.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpGuest)).EndInit();
            this.grpGuest.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonLabel lblTitle;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonGroupBox grpCompanions;
        private Krypton.Toolkit.KryptonGroupBox grpReservation;
        private Krypton.Toolkit.KryptonGroupBox grpGuest;
        private Krypton.Toolkit.KryptonButton btnClose;
        private Krypton.Toolkit.KryptonDataGridView dgvCompanions;
        private Krypton.Toolkit.KryptonLabel lblStatus;
        private Krypton.Toolkit.KryptonLabel kryptonLabel9;
        private Krypton.Toolkit.KryptonLabel lblTotalAmount;
        private Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private Krypton.Toolkit.KryptonLabel lblCheckOut;
        private Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Krypton.Toolkit.KryptonLabel lblCheckIn;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonLabel lblRoom;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonLabel lblEmail;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonLabel lblPhone;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonLabel lblGuestName;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonLabel lblNoCompanions;
    }
}