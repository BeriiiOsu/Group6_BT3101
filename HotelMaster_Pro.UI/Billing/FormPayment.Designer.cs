namespace HotelMaster_Pro.UI.Billing
{
    partial class FormPayment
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
            this.kryptonPanel3 = new Krypton.Toolkit.KryptonPanel();
            this.lblHeader = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            this.kryptonGroupBox1 = new Krypton.Toolkit.KryptonGroupBox();
            this.txtReference = new Krypton.Toolkit.KryptonTextBox();
            this.lblReference = new Krypton.Toolkit.KryptonLabel();
            this.txtDescription = new Krypton.Toolkit.KryptonTextBox();
            this.lblPayingFor = new Krypton.Toolkit.KryptonLabel();
            this.lblAmountDue = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.numPaymentReceived = new Krypton.Toolkit.KryptonNumericUpDown();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            this.numAmountToPay = new Krypton.Toolkit.KryptonNumericUpDown();
            this.lblChange = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel6 = new Krypton.Toolkit.KryptonLabel();
            this.cmbPaymentMethod = new Krypton.Toolkit.KryptonComboBox();
            this.btnProcess = new Krypton.Toolkit.KryptonButton();
            this.btnCancel = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel3)).BeginInit();
            this.kryptonPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).BeginInit();
            this.kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1.Panel)).BeginInit();
            this.kryptonGroupBox1.Panel.SuspendLayout();
            this.kryptonGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbPaymentMethod)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonPanel3
            // 
            this.kryptonPanel3.Controls.Add(this.lblHeader);
            this.kryptonPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonPanel3.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel3.Name = "kryptonPanel3";
            this.kryptonPanel3.Size = new System.Drawing.Size(449, 48);
            this.kryptonPanel3.StateCommon.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(83)))), ((int)(((byte)(148)))));
            this.kryptonPanel3.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.Location = new System.Drawing.Point(12, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(151, 23);
            this.lblHeader.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblHeader.StateCommon.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Values.Text = "Process Payment";
            // 
            // kryptonPanel2
            // 
            this.kryptonPanel2.Controls.Add(this.kryptonGroupBox1);
            this.kryptonPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel2.Location = new System.Drawing.Point(0, 48);
            this.kryptonPanel2.Name = "kryptonPanel2";
            this.kryptonPanel2.PaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365BlueDarkMode;
            this.kryptonPanel2.PanelBackStyle = Krypton.Toolkit.PaletteBackStyle.ControlGroupBox;
            this.kryptonPanel2.Size = new System.Drawing.Size(449, 492);
            this.kryptonPanel2.TabIndex = 1;
            // 
            // kryptonGroupBox1
            // 
            this.kryptonGroupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.kryptonGroupBox1.Location = new System.Drawing.Point(12, 6);
            // 
            // kryptonGroupBox1.Panel
            // 
            this.kryptonGroupBox1.Panel.Controls.Add(this.txtReference);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblReference);
            this.kryptonGroupBox1.Panel.Controls.Add(this.txtDescription);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblPayingFor);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblAmountDue);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonLabel3);
            this.kryptonGroupBox1.Panel.Controls.Add(this.numPaymentReceived);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonLabel4);
            this.kryptonGroupBox1.Panel.Controls.Add(this.numAmountToPay);
            this.kryptonGroupBox1.Panel.Controls.Add(this.lblChange);
            this.kryptonGroupBox1.Panel.Controls.Add(this.kryptonLabel6);
            this.kryptonGroupBox1.Panel.Controls.Add(this.cmbPaymentMethod);
            this.kryptonGroupBox1.Panel.Controls.Add(this.btnProcess);
            this.kryptonGroupBox1.Panel.Controls.Add(this.btnCancel);
            this.kryptonGroupBox1.Size = new System.Drawing.Size(425, 474);
            this.kryptonGroupBox1.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(168)))), ((int)(((byte)(220)))));
            this.kryptonGroupBox1.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox1.StateCommon.Border.Rounding = 12F;
            this.kryptonGroupBox1.StateCommon.Border.Width = 1;
            this.kryptonGroupBox1.StateCommon.Content.LongText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox1.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonGroupBox1.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonGroupBox1.TabIndex = 0;
            this.kryptonGroupBox1.Values.Heading = "Payment Details";
            // 
            // txtReference
            // 
            this.txtReference.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReference.CueHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReference.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.txtReference.Location = new System.Drawing.Point(182, 330);
            this.txtReference.Name = "txtReference";
            this.txtReference.Size = new System.Drawing.Size(209, 31);
            this.txtReference.StateActive.Border.Color1 = System.Drawing.Color.Black;
            this.txtReference.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.txtReference.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.txtReference.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtReference.StateCommon.Border.Rounding = 6F;
            this.txtReference.StateCommon.Border.Width = 1;
            this.txtReference.StateCommon.Content.Color1 = System.Drawing.Color.Black;
            this.txtReference.StateCommon.Content.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtReference.TabIndex = 7;
            this.txtReference.Visible = false;
            // 
            // lblReference
            // 
            this.lblReference.Location = new System.Drawing.Point(31, 336);
            this.lblReference.Name = "lblReference";
            this.lblReference.Size = new System.Drawing.Size(126, 21);
            this.lblReference.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblReference.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReference.TabIndex = 6;
            this.lblReference.Values.Text = "Reference No.: *";
            this.lblReference.Visible = false;
            // 
            // txtDescription
            // 
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescription.CueHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.txtDescription.Enabled = false;
            this.txtDescription.Location = new System.Drawing.Point(31, 49);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(359, 127);
            this.txtDescription.StateActive.Border.Color1 = System.Drawing.Color.Black;
            this.txtDescription.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.txtDescription.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(236)))));
            this.txtDescription.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtDescription.StateCommon.Border.Rounding = 8F;
            this.txtDescription.StateCommon.Border.Width = 1;
            this.txtDescription.StateCommon.Content.Color1 = System.Drawing.Color.Black;
            this.txtDescription.StateCommon.Content.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDescription.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.txtDescription.TabIndex = 12;
            // 
            // lblPayingFor
            // 
            this.lblPayingFor.Location = new System.Drawing.Point(16, 21);
            this.lblPayingFor.Name = "lblPayingFor";
            this.lblPayingFor.Size = new System.Drawing.Size(98, 22);
            this.lblPayingFor.StateCommon.ShortText.Color1 = System.Drawing.Color.White;
            this.lblPayingFor.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayingFor.TabIndex = 0;
            this.lblPayingFor.Values.Text = "Paying for:";
            // 
            // lblAmountDue
            // 
            this.lblAmountDue.Location = new System.Drawing.Point(31, 190);
            this.lblAmountDue.Name = "lblAmountDue";
            this.lblAmountDue.Size = new System.Drawing.Size(148, 22);
            this.lblAmountDue.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblAmountDue.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountDue.TabIndex = 1;
            this.lblAmountDue.Values.Text = "Amount Due: N/A";
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(31, 230);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(145, 21);
            this.kryptonLabel3.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel3.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel3.TabIndex = 2;
            this.kryptonLabel3.Values.Text = "Payment Received:";
            // 
            // numPaymentReceived
            // 
            this.numPaymentReceived.AllowDecimals = true;
            this.numPaymentReceived.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numPaymentReceived.DecimalPlaces = 2;
            this.numPaymentReceived.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPaymentReceived.Location = new System.Drawing.Point(182, 228);
            this.numPaymentReceived.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPaymentReceived.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numPaymentReceived.Name = "numPaymentReceived";
            this.numPaymentReceived.Size = new System.Drawing.Size(209, 28);
            this.numPaymentReceived.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.numPaymentReceived.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.numPaymentReceived.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.numPaymentReceived.StateCommon.Border.Rounding = 6F;
            this.numPaymentReceived.StateCommon.Border.Width = 1;
            this.numPaymentReceived.StateCommon.Content.Color1 = System.Drawing.Color.Black;
            this.numPaymentReceived.StateCommon.Content.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPaymentReceived.TabIndex = 3;
            this.numPaymentReceived.ThousandsSeparator = true;
            this.numPaymentReceived.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numPaymentReceived.ValueChanged += new System.EventHandler(this.numPaymentReceived_ValueChanged);
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(31, 264);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(117, 21);
            this.kryptonLabel4.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel4.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel4.TabIndex = 4;
            this.kryptonLabel4.Values.Text = "Amount to Pay:";
            // 
            // numAmountToPay
            // 
            this.numAmountToPay.AllowDecimals = true;
            this.numAmountToPay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numAmountToPay.DecimalPlaces = 2;
            this.numAmountToPay.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAmountToPay.Location = new System.Drawing.Point(182, 262);
            this.numAmountToPay.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numAmountToPay.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numAmountToPay.Name = "numAmountToPay";
            this.numAmountToPay.Size = new System.Drawing.Size(209, 28);
            this.numAmountToPay.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.numAmountToPay.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.numAmountToPay.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.numAmountToPay.StateCommon.Border.Rounding = 6F;
            this.numAmountToPay.StateCommon.Border.Width = 1;
            this.numAmountToPay.StateCommon.Content.Color1 = System.Drawing.Color.Black;
            this.numAmountToPay.StateCommon.Content.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numAmountToPay.TabIndex = 5;
            this.numAmountToPay.ThousandsSeparator = true;
            this.numAmountToPay.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numAmountToPay.ValueChanged += new System.EventHandler(this.numAmountToPay_ValueChanged);
            // 
            // lblChange
            // 
            this.lblChange.Location = new System.Drawing.Point(31, 380);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(111, 22);
            this.lblChange.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.lblChange.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange.TabIndex = 10;
            this.lblChange.Values.Text = "Change: N/A";
            // 
            // kryptonLabel6
            // 
            this.kryptonLabel6.Location = new System.Drawing.Point(31, 298);
            this.kryptonLabel6.Name = "kryptonLabel6";
            this.kryptonLabel6.Size = new System.Drawing.Size(133, 21);
            this.kryptonLabel6.StateCommon.ShortText.Color1 = System.Drawing.Color.Black;
            this.kryptonLabel6.StateCommon.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel6.TabIndex = 8;
            this.kryptonLabel6.Values.Text = "Payment Method:";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.DropDownWidth = 209;
            this.cmbPaymentMethod.IntegralHeight = false;
            this.cmbPaymentMethod.Items.AddRange(new object[] {
            "Cash",
            "Credit Card",
            "Bank Transfer"});
            this.cmbPaymentMethod.Location = new System.Drawing.Point(182, 296);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(209, 28);
            this.cmbPaymentMethod.StateCommon.ComboBox.Back.Color1 = System.Drawing.Color.White;
            this.cmbPaymentMethod.StateCommon.ComboBox.Border.Color1 = System.Drawing.Color.Black;
            this.cmbPaymentMethod.StateCommon.ComboBox.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.cmbPaymentMethod.StateCommon.ComboBox.Border.Rounding = 6F;
            this.cmbPaymentMethod.StateCommon.ComboBox.Border.Width = 1;
            this.cmbPaymentMethod.StateCommon.ComboBox.Content.Color1 = System.Drawing.Color.Black;
            this.cmbPaymentMethod.StateCommon.ComboBox.Content.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPaymentMethod.StateCommon.DropBack.Color1 = System.Drawing.Color.White;
            this.cmbPaymentMethod.StateCommon.Item.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.cmbPaymentMethod.StateCommon.Item.Content.ShortText.Font = new System.Drawing.Font("Arial", 11.25F);
            this.cmbPaymentMethod.TabIndex = 9;
            this.cmbPaymentMethod.Text = "Cash";
            this.cmbPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cmbPaymentMethod_SelectedIndexChanged);
            // 
            // btnProcess
            // 
            this.btnProcess.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProcess.Location = new System.Drawing.Point(204, 406);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnProcess.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnProcess.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnProcess.OverrideDefault.Border.Rounding = 8F;
            this.btnProcess.OverrideDefault.Border.Width = 1;
            this.btnProcess.Size = new System.Drawing.Size(90, 35);
            this.btnProcess.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnProcess.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnProcess.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnProcess.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnProcess.StateCommon.Border.Rounding = 8F;
            this.btnProcess.StateCommon.Border.Width = 1;
            this.btnProcess.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnProcess.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcess.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnProcess.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnProcess.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(123)))));
            this.btnProcess.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnProcess.TabIndex = 11;
            this.btnProcess.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnProcess.Values.Text = "Process";
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Location = new System.Drawing.Point(300, 406);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnCancel.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(122)))), ((int)(((byte)(137)))));
            this.btnCancel.OverrideDefault.Border.Color1 = System.Drawing.Color.Black;
            this.btnCancel.OverrideDefault.Border.Rounding = 8F;
            this.btnCancel.OverrideDefault.Border.Width = 1;
            this.btnCancel.PaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365White;
            this.btnCancel.Size = new System.Drawing.Size(90, 35);
            this.btnCancel.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnCancel.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(122)))), ((int)(((byte)(137)))));
            this.btnCancel.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.btnCancel.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnCancel.StateCommon.Border.Rounding = 8F;
            this.btnCancel.StateCommon.Border.Width = 1;
            this.btnCancel.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnCancel.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.StatePressed.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(122)))), ((int)(((byte)(137)))));
            this.btnCancel.StatePressed.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnCancel.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCancel.StateTracking.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(449, 540);
            this.ControlBox = false;
            this.Controls.Add(this.kryptonPanel2);
            this.Controls.Add(this.kryptonPanel3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Location = new System.Drawing.Point(471, 568);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(471, 568);
            this.MinimizeBox = false;
            this.Name = "FormPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.FormPayment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel3)).EndInit();
            this.kryptonPanel3.ResumeLayout(false);
            this.kryptonPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).EndInit();
            this.kryptonPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1.Panel)).EndInit();
            this.kryptonGroupBox1.Panel.ResumeLayout(false);
            this.kryptonGroupBox1.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroupBox1)).EndInit();
            this.kryptonGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cmbPaymentMethod)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel3;
        private Krypton.Toolkit.KryptonLabel lblHeader;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonGroupBox kryptonGroupBox1;
        private Krypton.Toolkit.KryptonLabel lblPayingFor;
        private Krypton.Toolkit.KryptonLabel lblAmountDue;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonNumericUpDown numPaymentReceived;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private Krypton.Toolkit.KryptonNumericUpDown numAmountToPay;
        private Krypton.Toolkit.KryptonLabel lblChange;
        private Krypton.Toolkit.KryptonLabel kryptonLabel6;
        private Krypton.Toolkit.KryptonComboBox cmbPaymentMethod;
        private Krypton.Toolkit.KryptonButton btnProcess;
        private Krypton.Toolkit.KryptonButton btnCancel;
        private Krypton.Toolkit.KryptonTextBox txtDescription;
        private Krypton.Toolkit.KryptonLabel lblReference;
        private Krypton.Toolkit.KryptonTextBox txtReference;
    }
}