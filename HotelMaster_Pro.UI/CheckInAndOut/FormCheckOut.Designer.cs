namespace HotelMaster_Pro.UI.CheckInAndOut
{
    partial class FormCheckOut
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
            this.kryptonGroupBox3 = new Krypton.Toolkit.KryptonGroupBox();
            this.kryptonPanel3 = new Krypton.Toolkit.KryptonPanel();
            this.lblLegendLate = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.lblTotalCheckOuts = new Krypton.Toolkit.KryptonLabel();
            this.txtSearch = new Krypton.Toolkit.KryptonTextBox();
            this.dgvCheckOutList = new Krypton.Toolkit.KryptonDataGridView();
            this.kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.cmsRightClick = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.processToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewBillingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addServiceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox3.Panel)).BeginInit();
            this.kryptonGroupBox3.Panel.SuspendLayout();
            this.kryptonGroupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel3)).BeginInit();
            this.kryptonPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckOutList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).BeginInit();
            this.kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            this.cmsRightClick.SuspendLayout();
            this.SuspendLayout();
            // 
            // kryptonGroupBox3
            // 
            this.kryptonGroupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.kryptonGroupBox3.Location = new System.Drawing.Point(12, 3);
            // 
            // kryptonGroupBox3.Panel
            // 
            this.kryptonGroupBox3.Panel.Controls.Add(this.kryptonPanel3);
            this.kryptonGroupBox3.Panel.Controls.Add(this.dgvCheckOutList);
            this.kryptonGroupBox3.Size = new System.Drawing.Size(1218, 573);
            this.kryptonGroupBox3.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox3.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox3.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox3.StateCommon.Border.Width = 1;
            this.kryptonGroupBox3.StateCommon.Content.LongText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox3.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox3.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox3.TabIndex = 4;
            this.kryptonGroupBox3.Values.Heading = "Who\'s Checking Out?";
            // 
            // kryptonPanel3
            // 
            this.kryptonPanel3.Controls.Add(this.lblLegendLate);
            this.kryptonPanel3.Controls.Add(this.lblLegend);
            this.kryptonPanel3.Controls.Add(this.lblTotalCheckOuts);
            this.kryptonPanel3.Controls.Add(this.txtSearch);
            this.kryptonPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonPanel3.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel3.Name = "kryptonPanel3";
            this.kryptonPanel3.Size = new System.Drawing.Size(1208, 84);
            this.kryptonPanel3.StateCommon.Color1 = System.Drawing.Color.Transparent;
            this.kryptonPanel3.TabIndex = 33;
            // 
            // lblLegendLate
            // 
            this.lblLegendLate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegendLate.AutoSize = true;
            this.lblLegendLate.BackColor = System.Drawing.Color.LightSalmon;
            this.lblLegendLate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLegendLate.Location = new System.Drawing.Point(1143, 62);
            this.lblLegendLate.Name = "lblLegendLate";
            this.lblLegendLate.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.lblLegendLate.Size = new System.Drawing.Size(62, 19);
            this.lblLegendLate.TabIndex = 36;
            this.lblLegendLate.Text = "Overdue";
            // 
            // lblLegend
            // 
            this.lblLegend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLegend.AutoSize = true;
            this.lblLegend.BackColor = System.Drawing.Color.Transparent;
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLegend.Location = new System.Drawing.Point(1086, 62);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Size = new System.Drawing.Size(51, 15);
            this.lblLegend.TabIndex = 35;
            this.lblLegend.Text = "Legend:";
            // 
            // lblTotalCheckOuts
            // 
            this.lblTotalCheckOuts.Location = new System.Drawing.Point(15, 62);
            this.lblTotalCheckOuts.Name = "lblTotalCheckOuts";
            this.lblTotalCheckOuts.Size = new System.Drawing.Size(163, 19);
            this.lblTotalCheckOuts.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblTotalCheckOuts.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCheckOuts.StateCommon.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.lblTotalCheckOuts.StateCommon.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.lblTotalCheckOuts.TabIndex = 21;
            this.lblTotalCheckOuts.Values.Text = "Pending Check-outs: 0";
            // 
            // txtSearch
            // 
            this.txtSearch.CueHint.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(106)))), ((int)(((byte)(129)))));
            this.txtSearch.CueHint.CueHintText = "Search Guest / Phone / Room";
            this.txtSearch.CueHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.txtSearch.Location = new System.Drawing.Point(15, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(353, 38);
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
            this.txtSearch.TabIndex = 34;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // dgvCheckOutList
            // 
            this.dgvCheckOutList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCheckOutList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCheckOutList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCheckOutList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheckOutList.Location = new System.Drawing.Point(0, 86);
            this.dgvCheckOutList.Margin = new System.Windows.Forms.Padding(2);
            this.dgvCheckOutList.Name = "dgvCheckOutList";
            this.dgvCheckOutList.RowHeadersWidth = 51;
            this.dgvCheckOutList.RowTemplate.Height = 24;
            this.dgvCheckOutList.Size = new System.Drawing.Size(1208, 455);
            this.dgvCheckOutList.StateCommon.Background.Color1 = System.Drawing.Color.Transparent;
            this.dgvCheckOutList.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            this.dgvCheckOutList.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Arial", 11.25F);
            this.dgvCheckOutList.TabIndex = 0;
            this.dgvCheckOutList.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCheckOutList_CellMouseClick);
            this.dgvCheckOutList.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvCheckOutList_ColumnHeaderMouseClick);
            // 
            // kryptonPanel2
            // 
            this.kryptonPanel2.Controls.Add(this.kryptonGroupBox3);
            this.kryptonPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel2.Location = new System.Drawing.Point(0, 48);
            this.kryptonPanel2.Name = "kryptonPanel2";
            this.kryptonPanel2.Size = new System.Drawing.Size(1242, 579);
            this.kryptonPanel2.TabIndex = 4;
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.kryptonLabel2);
            this.kryptonPanel1.Controls.Add(this.kryptonLabel1);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Size = new System.Drawing.Size(1242, 48);
            this.kryptonPanel1.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(83)))), ((int)(((byte)(148)))));
            this.kryptonPanel1.TabIndex = 3;
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.kryptonLabel2.Location = new System.Drawing.Point(984, 28);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(258, 17);
            this.kryptonLabel2.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel2.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel2.StateCommon.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kryptonLabel2.StateCommon.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kryptonLabel2.TabIndex = 38;
            this.kryptonLabel2.Values.Text = "Note: Press \"Right Click\" for more details.";
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(12, 12);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(97, 23);
            this.kryptonLabel1.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.kryptonLabel1.StateCommon.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel1.TabIndex = 0;
            this.kryptonLabel1.Values.Text = "Check-Out";
            // 
            // cmsRightClick
            // 
            this.cmsRightClick.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmsRightClick.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.processToolStripMenuItem,
            this.viewBillingToolStripMenuItem,
            this.addServiceToolStripMenuItem,
            this.copyToolStripMenuItem});
            this.cmsRightClick.Name = "cmsRightClick";
            this.cmsRightClick.Size = new System.Drawing.Size(181, 114);
            // 
            // processToolStripMenuItem
            // 
            this.processToolStripMenuItem.Name = "processToolStripMenuItem";
            this.processToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.processToolStripMenuItem.Text = "Process Check-Out";
            this.processToolStripMenuItem.Click += new System.EventHandler(this.processToolStripMenuItem_Click);
            // 
            // viewBillingToolStripMenuItem
            // 
            this.viewBillingToolStripMenuItem.Name = "viewBillingToolStripMenuItem";
            this.viewBillingToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.viewBillingToolStripMenuItem.Text = "View Billing";
            this.viewBillingToolStripMenuItem.Click += new System.EventHandler(this.viewBillingToolStripMenuItem_Click);
            // 
            // addServiceToolStripMenuItem
            // 
            this.addServiceToolStripMenuItem.Name = "addServiceToolStripMenuItem";
            this.addServiceToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.addServiceToolStripMenuItem.Text = "Add Service";
            this.addServiceToolStripMenuItem.Click += new System.EventHandler(this.addServiceToolStripMenuItem_Click);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.copyToolStripMenuItem.Text = "Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // FormCheckOut
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1242, 627);
            this.Controls.Add(this.kryptonPanel2);
            this.Controls.Add(this.kryptonPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimumSize = new System.Drawing.Size(1244, 672);
            this.Name = "FormCheckOut";
            this.ShowIcon = false;
            this.Load += new System.EventHandler(this.FormCheckOut_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox3.Panel)).EndInit();
            this.kryptonGroupBox3.Panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox3)).EndInit();
            this.kryptonGroupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel3)).EndInit();
            this.kryptonPanel3.ResumeLayout(false);
            this.kryptonPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckOutList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).EndInit();
            this.kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonPanel1.PerformLayout();
            this.cmsRightClick.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox3;
        private Krypton.Toolkit.KryptonPanel kryptonPanel3;
        private System.Windows.Forms.Label lblLegendLate;
        private System.Windows.Forms.Label lblLegend;
        private Krypton.Toolkit.KryptonLabel lblTotalCheckOuts;
        private Krypton.Toolkit.KryptonTextBox txtSearch;
        private Krypton.Toolkit.KryptonDataGridView dgvCheckOutList;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private System.Windows.Forms.ContextMenuStrip cmsRightClick;
        private System.Windows.Forms.ToolStripMenuItem processToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewBillingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addServiceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
    }
}