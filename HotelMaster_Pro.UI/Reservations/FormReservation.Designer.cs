using System;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Reservations
{
    partial class FormReservation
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
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.kryptonLabel10 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            this.btnViewOverdue = new Krypton.Toolkit.KryptonButton();
            this.btnNewReservation = new Krypton.Toolkit.KryptonButton();
            this.txtSearch = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonGroupBox2 = new Krypton.Toolkit.KryptonGroupBox();
            this.dgvReservations = new Krypton.Toolkit.KryptonDataGridView();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.kryptonGroupBox11 = new Krypton.Toolkit.KryptonGroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTotalReservations = new System.Windows.Forms.Label();
            this.kryptonGroupBox10 = new Krypton.Toolkit.KryptonGroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPending = new System.Windows.Forms.Label();
            this.kryptonGroupBox9 = new Krypton.Toolkit.KryptonGroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblConfirmed = new System.Windows.Forms.Label();
            this.kryptonGroupBox8 = new Krypton.Toolkit.KryptonGroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCheckedIn = new System.Windows.Forms.Label();
            this.kryptonGroupBox1 = new Krypton.Toolkit.KryptonGroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblAwaitingCheckins = new System.Windows.Forms.Label();
            this.tmp = new System.Windows.Forms.Timer(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsRightClick = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cancelBookingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printReservationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).BeginInit();
            this.kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox2.Panel)).BeginInit();
            this.kryptonGroupBox2.Panel.SuspendLayout();
            this.kryptonGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox11.Panel)).BeginInit();
            this.kryptonGroupBox11.Panel.SuspendLayout();
            this.kryptonGroupBox11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox10.Panel)).BeginInit();
            this.kryptonGroupBox10.Panel.SuspendLayout();
            this.kryptonGroupBox10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox9.Panel)).BeginInit();
            this.kryptonGroupBox9.Panel.SuspendLayout();
            this.kryptonGroupBox9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox8.Panel)).BeginInit();
            this.kryptonGroupBox8.Panel.SuspendLayout();
            this.kryptonGroupBox8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1.Panel)).BeginInit();
            this.kryptonGroupBox1.Panel.SuspendLayout();
            this.kryptonGroupBox1.SuspendLayout();
            this.cmsRightClick.SuspendLayout();
            this.SuspendLayout();
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.kryptonLabel10);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Size = new System.Drawing.Size(973, 48);
            this.kryptonPanel1.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(83)))), ((int)(((byte)(148)))));
            this.kryptonPanel1.TabIndex = 12;
            // 
            // kryptonLabel10
            // 
            this.kryptonLabel10.Location = new System.Drawing.Point(12, 12);
            this.kryptonLabel10.Name = "kryptonLabel10";
            this.kryptonLabel10.Size = new System.Drawing.Size(117, 23);
            this.kryptonLabel10.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.kryptonLabel10.StateCommon.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel10.TabIndex = 0;
            this.kryptonLabel10.Values.Text = "Reservations";
            // 
            // kryptonPanel2
            // 
            this.kryptonPanel2.Controls.Add(this.btnViewOverdue);
            this.kryptonPanel2.Controls.Add(this.btnNewReservation);
            this.kryptonPanel2.Controls.Add(this.txtSearch);
            this.kryptonPanel2.Controls.Add(this.kryptonGroupBox2);
            this.kryptonPanel2.Controls.Add(this.flowLayoutPanel1);
            this.kryptonPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel2.Location = new System.Drawing.Point(0, 48);
            this.kryptonPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonPanel2.Name = "kryptonPanel2";
            this.kryptonPanel2.PaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365BlueDarkMode;
            this.kryptonPanel2.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ControlGroupBox;
            this.kryptonPanel2.Size = new System.Drawing.Size(973, 416);
            this.kryptonPanel2.TabIndex = 13;
            // 
            // btnViewOverdue
            // 
            this.btnViewOverdue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewOverdue.Location = new System.Drawing.Point(837, 134);
            this.btnViewOverdue.Margin = new System.Windows.Forms.Padding(2);
            this.btnViewOverdue.Name = "btnViewOverdue";
            this.btnViewOverdue.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.btnViewOverdue.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnViewOverdue.OverrideDefault.Border.Rounding = 12F;
            this.btnViewOverdue.Size = new System.Drawing.Size(124, 38);
            this.btnViewOverdue.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.btnViewOverdue.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnViewOverdue.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnViewOverdue.StateCommon.Border.Rounding = 12F;
            this.btnViewOverdue.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnViewOverdue.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewOverdue.TabIndex = 48;
            this.btnViewOverdue.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnViewOverdue.Values.Text = "View Overdue(s)";
            this.btnViewOverdue.Click += new System.EventHandler(this.btnViewOverdue_Click);
            // 
            // btnNewReservation
            // 
            this.btnNewReservation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewReservation.Location = new System.Drawing.Point(728, 134);
            this.btnNewReservation.Margin = new System.Windows.Forms.Padding(2);
            this.btnNewReservation.Name = "btnNewReservation";
            this.btnNewReservation.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnNewReservation.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnNewReservation.Size = new System.Drawing.Size(105, 38);
            this.btnNewReservation.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnNewReservation.StateCommon.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this.btnNewReservation.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnNewReservation.StateCommon.Border.Rounding = 12F;
            this.btnNewReservation.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnNewReservation.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewReservation.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnNewReservation.TabIndex = 47;
            this.btnNewReservation.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnNewReservation.Values.Text = "Reserve Guest";
            this.btnNewReservation.Click += new System.EventHandler(this.btnNewReservation_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.CueHint.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(106)))), ((int)(((byte)(129)))));
            this.txtSearch.CueHint.CueHintText = "Search GuestName / RoomNumber / Status";
            this.txtSearch.CueHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.txtSearch.Location = new System.Drawing.Point(13, 133);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(375, 38);
            this.txtSearch.StateActive.Border.Color1 = System.Drawing.Color.Black;
            this.txtSearch.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.txtSearch.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(236)))));
            this.txtSearch.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtSearch.StateCommon.Border.Rounding = 8F;
            this.txtSearch.StateCommon.Border.Width = 1;
            this.txtSearch.StateCommon.Content.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(78)))), ((int)(((byte)(96)))));
            this.txtSearch.StateCommon.Content.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearch.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtSearch.TabIndex = 46;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // kryptonGroupBox2
            // 
            this.kryptonGroupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.kryptonGroupBox2.Location = new System.Drawing.Point(12, 177);
            // 
            // kryptonGroupBox2.Panel
            // 
            this.kryptonGroupBox2.Panel.Controls.Add(this.dgvReservations);
            this.kryptonGroupBox2.Size = new System.Drawing.Size(949, 227);
            this.kryptonGroupBox2.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox2.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox2.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox2.StateCommon.Border.Width = 1;
            this.kryptonGroupBox2.StateCommon.Content.LongText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox2.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox2.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox2.TabIndex = 25;
            this.kryptonGroupBox2.Values.Description = "Note: Right Click for more details.";
            this.kryptonGroupBox2.Values.Heading = "Reservation List";
            // 
            // dgvReservations
            // 
            this.dgvReservations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReservations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReservations.Location = new System.Drawing.Point(0, 0);
            this.dgvReservations.Margin = new System.Windows.Forms.Padding(2);
            this.dgvReservations.Name = "dgvReservations";
            this.dgvReservations.RowHeadersWidth = 51;
            this.dgvReservations.RowTemplate.Height = 24;
            this.dgvReservations.Size = new System.Drawing.Size(939, 197);
            this.dgvReservations.StateCommon.Background.Color1 = System.Drawing.Color.Transparent;
            this.dgvReservations.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            this.dgvReservations.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Arial", 11.25F);
            this.dgvReservations.TabIndex = 6;
            this.dgvReservations.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvReservations_CellMouseClick);
            this.dgvReservations.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvReservations_ColumnHeaderMouseClick);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Controls.Add(this.kryptonGroupBox11);
            this.flowLayoutPanel1.Controls.Add(this.kryptonGroupBox10);
            this.flowLayoutPanel1.Controls.Add(this.kryptonGroupBox9);
            this.flowLayoutPanel1.Controls.Add(this.kryptonGroupBox8);
            this.flowLayoutPanel1.Controls.Add(this.kryptonGroupBox1);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(973, 127);
            this.flowLayoutPanel1.TabIndex = 44;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // kryptonGroupBox11
            // 
            this.kryptonGroupBox11.Location = new System.Drawing.Point(13, 6);
            this.kryptonGroupBox11.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            // 
            // kryptonGroupBox11.Panel
            // 
            this.kryptonGroupBox11.Panel.Controls.Add(this.label5);
            this.kryptonGroupBox11.Panel.Controls.Add(this.lblTotalReservations);
            this.kryptonGroupBox11.Size = new System.Drawing.Size(176, 105);
            this.kryptonGroupBox11.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox11.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox11.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox11.StateCommon.Border.Width = 1;
            this.kryptonGroupBox11.StateCommon.Content.LongText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox11.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox11.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox11.TabIndex = 38;
            this.kryptonGroupBox11.Values.Heading = "";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(2, 9);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(146, 18);
            this.label5.TabIndex = 30;
            this.label5.Text = "Total Reservations:";
            // 
            // lblTotalReservations
            // 
            this.lblTotalReservations.AutoSize = true;
            this.lblTotalReservations.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalReservations.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalReservations.ForeColor = System.Drawing.Color.White;
            this.lblTotalReservations.Location = new System.Drawing.Point(73, 46);
            this.lblTotalReservations.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalReservations.Name = "lblTotalReservations";
            this.lblTotalReservations.Size = new System.Drawing.Size(22, 24);
            this.lblTotalReservations.TabIndex = 29;
            this.lblTotalReservations.Text = "0";
            this.lblTotalReservations.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // kryptonGroupBox10
            // 
            this.kryptonGroupBox10.Location = new System.Drawing.Point(212, 6);
            this.kryptonGroupBox10.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            // 
            // kryptonGroupBox10.Panel
            // 
            this.kryptonGroupBox10.Panel.Controls.Add(this.label4);
            this.kryptonGroupBox10.Panel.Controls.Add(this.lblPending);
            this.kryptonGroupBox10.Size = new System.Drawing.Size(176, 105);
            this.kryptonGroupBox10.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox10.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox10.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox10.StateCommon.Border.Width = 1;
            this.kryptonGroupBox10.StateCommon.Content.LongText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox10.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox10.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox10.TabIndex = 37;
            this.kryptonGroupBox10.Values.Heading = "";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(2, 9);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 18);
            this.label4.TabIndex = 10;
            this.label4.Text = "Pending:";
            // 
            // lblPending
            // 
            this.lblPending.AutoSize = true;
            this.lblPending.BackColor = System.Drawing.Color.Transparent;
            this.lblPending.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPending.ForeColor = System.Drawing.Color.White;
            this.lblPending.Location = new System.Drawing.Point(73, 46);
            this.lblPending.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPending.Name = "lblPending";
            this.lblPending.Size = new System.Drawing.Size(22, 24);
            this.lblPending.TabIndex = 9;
            this.lblPending.Text = "0";
            this.lblPending.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // kryptonGroupBox9
            // 
            this.kryptonGroupBox9.Location = new System.Drawing.Point(411, 6);
            this.kryptonGroupBox9.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            // 
            // kryptonGroupBox9.Panel
            // 
            this.kryptonGroupBox9.Panel.Controls.Add(this.label3);
            this.kryptonGroupBox9.Panel.Controls.Add(this.lblConfirmed);
            this.kryptonGroupBox9.Size = new System.Drawing.Size(176, 105);
            this.kryptonGroupBox9.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox9.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox9.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox9.StateCommon.Border.Width = 1;
            this.kryptonGroupBox9.StateCommon.Content.LongText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox9.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox9.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox9.TabIndex = 36;
            this.kryptonGroupBox9.Values.Heading = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(2, 9);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 18);
            this.label3.TabIndex = 8;
            this.label3.Text = "Confirmed:";
            // 
            // lblConfirmed
            // 
            this.lblConfirmed.AutoSize = true;
            this.lblConfirmed.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmed.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmed.ForeColor = System.Drawing.Color.White;
            this.lblConfirmed.Location = new System.Drawing.Point(76, 46);
            this.lblConfirmed.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblConfirmed.Name = "lblConfirmed";
            this.lblConfirmed.Size = new System.Drawing.Size(22, 24);
            this.lblConfirmed.TabIndex = 7;
            this.lblConfirmed.Text = "0";
            this.lblConfirmed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // kryptonGroupBox8
            // 
            this.kryptonGroupBox8.Location = new System.Drawing.Point(610, 6);
            this.kryptonGroupBox8.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            // 
            // kryptonGroupBox8.Panel
            // 
            this.kryptonGroupBox8.Panel.Controls.Add(this.label2);
            this.kryptonGroupBox8.Panel.Controls.Add(this.lblCheckedIn);
            this.kryptonGroupBox8.Size = new System.Drawing.Size(176, 105);
            this.kryptonGroupBox8.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox8.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox8.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox8.StateCommon.Border.Width = 1;
            this.kryptonGroupBox8.StateCommon.Content.LongText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox8.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox8.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox8.TabIndex = 35;
            this.kryptonGroupBox8.Values.Heading = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(2, 9);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 18);
            this.label2.TabIndex = 6;
            this.label2.Text = "Checked-In:";
            // 
            // lblCheckedIn
            // 
            this.lblCheckedIn.AutoSize = true;
            this.lblCheckedIn.BackColor = System.Drawing.Color.Transparent;
            this.lblCheckedIn.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckedIn.ForeColor = System.Drawing.Color.White;
            this.lblCheckedIn.Location = new System.Drawing.Point(72, 46);
            this.lblCheckedIn.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCheckedIn.Name = "lblCheckedIn";
            this.lblCheckedIn.Size = new System.Drawing.Size(22, 24);
            this.lblCheckedIn.TabIndex = 5;
            this.lblCheckedIn.Text = "0";
            this.lblCheckedIn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // kryptonGroupBox1
            // 
            this.kryptonGroupBox1.Location = new System.Drawing.Point(809, 6);
            this.kryptonGroupBox1.Margin = new System.Windows.Forms.Padding(3, 3, 20, 3);
            // 
            // kryptonGroupBox1.Panel
            // 
            this.kryptonGroupBox1.Panel.Controls.Add(this.label1);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblAwaitingCheckins);
            this.kryptonGroupBox1.Size = new System.Drawing.Size(176, 105);
            this.kryptonGroupBox1.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox1.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox1.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox1.StateCommon.Border.Width = 1;
            this.kryptonGroupBox1.StateCommon.Content.LongText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox1.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox1.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox1.TabIndex = 39;
            this.kryptonGroupBox1.Values.Heading = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(2, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 18);
            this.label1.TabIndex = 6;
            this.label1.Text = "Awaiting Checked-In:";
            // 
            // lblAwaitingCheckins
            // 
            this.lblAwaitingCheckins.AutoSize = true;
            this.lblAwaitingCheckins.BackColor = System.Drawing.Color.Transparent;
            this.lblAwaitingCheckins.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAwaitingCheckins.ForeColor = System.Drawing.Color.White;
            this.lblAwaitingCheckins.Location = new System.Drawing.Point(72, 46);
            this.lblAwaitingCheckins.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAwaitingCheckins.Name = "lblAwaitingCheckins";
            this.lblAwaitingCheckins.Size = new System.Drawing.Size(22, 24);
            this.lblAwaitingCheckins.TabIndex = 5;
            this.lblAwaitingCheckins.Text = "0";
            this.lblAwaitingCheckins.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tmp
            // 
            this.tmp.Interval = 120000;
            this.tmp.Tick += new System.EventHandler(this.tmp_Tick);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.editToolStripMenuItem.Text = "Transfer Room";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.transferRoomToolStripMenuItem_Click);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.copyToolStripMenuItem.Text = "Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // cmsRightClick
            // 
            this.cmsRightClick.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmsRightClick.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewDetailsToolStripMenuItem,
            this.cancelBookingToolStripMenuItem,
            this.editToolStripMenuItem,
            this.printReservationToolStripMenuItem,
            this.copyToolStripMenuItem});
            this.cmsRightClick.Name = "cmsRightClick";
            this.cmsRightClick.Size = new System.Drawing.Size(181, 136);
            // 
            // cancelBookingToolStripMenuItem
            // 
            this.cancelBookingToolStripMenuItem.Name = "cancelBookingToolStripMenuItem";
            this.cancelBookingToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.cancelBookingToolStripMenuItem.Text = "Cancel Booking";
            this.cancelBookingToolStripMenuItem.Click += new System.EventHandler(this.cancelBookingToolStripMenuItem_Click);
            // 
            // printReservationToolStripMenuItem
            // 
            this.printReservationToolStripMenuItem.Name = "printReservationToolStripMenuItem";
            this.printReservationToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.printReservationToolStripMenuItem.Text = "Print Reservation";
            this.printReservationToolStripMenuItem.Click += new System.EventHandler(this.printReservationToolStripMenuItem_Click);
            // 
            // viewDetailsToolStripMenuItem
            // 
            this.viewDetailsToolStripMenuItem.Name = "viewDetailsToolStripMenuItem";
            this.viewDetailsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.viewDetailsToolStripMenuItem.Text = "View Details";
            this.viewDetailsToolStripMenuItem.Click += new System.EventHandler(this.viewDetailsToolStripMenuItem_Click);
            // 
            // FormReservation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(197)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(973, 464);
            this.ControlBox = false;
            this.Controls.Add(this.kryptonPanel2);
            this.Controls.Add(this.kryptonPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormReservation";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.FormReservation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).EndInit();
            this.kryptonPanel2.ResumeLayout(false);
            this.kryptonPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox2.Panel)).EndInit();
            this.kryptonGroupBox2.Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox2)).EndInit();
            this.kryptonGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox11.Panel)).EndInit();
            this.kryptonGroupBox11.Panel.ResumeLayout(false);
            this.kryptonGroupBox11.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox11)).EndInit();
            this.kryptonGroupBox11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox10.Panel)).EndInit();
            this.kryptonGroupBox10.Panel.ResumeLayout(false);
            this.kryptonGroupBox10.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox10)).EndInit();
            this.kryptonGroupBox10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox9.Panel)).EndInit();
            this.kryptonGroupBox9.Panel.ResumeLayout(false);
            this.kryptonGroupBox9.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox9)).EndInit();
            this.kryptonGroupBox9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox8.Panel)).EndInit();
            this.kryptonGroupBox8.Panel.ResumeLayout(false);
            this.kryptonGroupBox8.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox8)).EndInit();
            this.kryptonGroupBox8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1.Panel)).EndInit();
            this.kryptonGroupBox1.Panel.ResumeLayout(false);
            this.kryptonGroupBox1.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1)).EndInit();
            this.kryptonGroupBox1.ResumeLayout(false);
            this.cmsRightClick.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel10;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox11;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTotalReservations;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox10;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPending;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblConfirmed;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCheckedIn;
        private Krypton.Toolkit.KryptonTextBox txtSearch;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox2;
        private Krypton.Toolkit.KryptonDataGridView dgvReservations;
        private Krypton.Toolkit.KryptonButton btnNewReservation;
        private Timer tmp;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem copyToolStripMenuItem;
        private ContextMenuStrip cmsRightClick;
        private ToolStripMenuItem cancelBookingToolStripMenuItem;
        private Krypton.Toolkit.KryptonButton btnViewOverdue;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox1;
        private Label label1;
        private Label lblAwaitingCheckins;
        private ToolStripMenuItem printReservationToolStripMenuItem;
        private ToolStripMenuItem viewDetailsToolStripMenuItem;
    }
}