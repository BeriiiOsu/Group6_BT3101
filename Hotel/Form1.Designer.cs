namespace Hotel
{
    partial class Form1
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
            this.lblUsernameEmail = new Krypton.Toolkit.KryptonLabel();
            this.txtUsernameEmail = new Krypton.Toolkit.KryptonTextBox();
            this.lblPassword = new Krypton.Toolkit.KryptonLabel();
            this.txtPassword = new Krypton.Toolkit.KryptonTextBox();
            this.chkShowPassword = new Krypton.Toolkit.KryptonCheckBox();
            this.btnLogin = new Krypton.Toolkit.KryptonButton();
            this.btnCancel = new Krypton.Toolkit.KryptonButton();
            this.SuspendLayout();
            // 
            // lblUsernameEmail
            // 
            this.lblUsernameEmail.Location = new System.Drawing.Point(67, 49);
            this.lblUsernameEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblUsernameEmail.Name = "lblUsernameEmail";
            this.lblUsernameEmail.Size = new System.Drawing.Size(126, 24);
            this.lblUsernameEmail.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsernameEmail.TabIndex = 0;
            this.lblUsernameEmail.Values.Text = "Username/Email:";
            // 
            // txtUsernameEmail
            // 
            this.txtUsernameEmail.Location = new System.Drawing.Point(67, 80);
            this.txtUsernameEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtUsernameEmail.Name = "txtUsernameEmail";
            this.txtUsernameEmail.Size = new System.Drawing.Size(400, 31);
            this.txtUsernameEmail.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom)
            | Krypton.Toolkit.PaletteDrawBorders.Left)
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtUsernameEmail.StateCommon.Border.Rounding = 5F;
            this.txtUsernameEmail.StateCommon.Content.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUsernameEmail.TabIndex = 1;
            this.txtUsernameEmail.TextChanged += new System.EventHandler(this.txtUsernameEmail_TextChanged);
            // lblPassword
            // 
            this.lblPassword.Location = new System.Drawing.Point(67, 135);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(79, 24);
            this.lblPassword.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Values.Text = "Password:";
            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(67, 166);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(400, 31);
            this.txtPassword.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom)
            | Krypton.Toolkit.PaletteDrawBorders.Left)
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtPassword.StateCommon.Border.Rounding = 5F;
            this.txtPassword.StateCommon.Content.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.Location = new System.Drawing.Point(67, 203);
            this.chkShowPassword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(124, 23);
            this.chkShowPassword.StateCommon.ShortText.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkShowPassword.TabIndex = 4;
            this.chkShowPassword.Values.Text = "Show password";
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(253, 258);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(100, 37);
            this.btnLogin.StateCommon.Back.Color1 = System.Drawing.Color.DodgerBlue;
            this.btnLogin.StateCommon.Back.Color2 = System.Drawing.Color.RoyalBlue;
            this.btnLogin.StateCommon.Border.Rounding = 5F;
            this.btnLogin.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnLogin.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnLogin.Values.Text = "Login";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(367, 258);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 37);
            this.btnCancel.StateCommon.Back.Color1 = System.Drawing.Color.LightGray;
            this.btnCancel.StateCommon.Back.Color2 = System.Drawing.Color.Gray;
            this.btnCancel.StateCommon.Border.Rounding = 5F;
            this.btnCancel.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnCancel.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.btnCancel.Values.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(537, 331);
            this.Controls.Add(this.lblUsernameEmail);
            this.Controls.Add(this.txtUsernameEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StateCommon.Back.Color1 = System.Drawing.Color.White;
            this.Text = "Hotel Login";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonLabel lblUsernameEmail;
        private Krypton.Toolkit.KryptonTextBox txtUsernameEmail;
        private Krypton.Toolkit.KryptonLabel lblPassword;
        private Krypton.Toolkit.KryptonTextBox txtPassword;
        private Krypton.Toolkit.KryptonCheckBox chkShowPassword;
        private Krypton.Toolkit.KryptonButton btnLogin;
        private Krypton.Toolkit.KryptonButton btnCancel;
    }
