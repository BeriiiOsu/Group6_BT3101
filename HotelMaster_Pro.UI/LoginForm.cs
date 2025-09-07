using HotelMaster_Pro.UI.Utils;
using Krypton.Toolkit;
using System;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class LoginForm : KryptonForm
    {

        //implement max attempts soon
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {

            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string username = txtUsername.Text?.Trim() ?? "";
            string password = txtPassword.Text?.Trim() ?? "";


            if (string.IsNullOrWhiteSpace(username))
            {
                lblInvalidUsername.Visible = true;
                Functions.Shake(this);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                lblInvalidPassword.Visible = true;
                Functions.Shake(this);
                txtPassword.Focus();
                return;
            }

            MessageBox.Show($"Welcome {username}!\n\nLogin successful!", "Login Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);


        }
        private void btnCancel_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtUsernameEmail_TextChanged(object sender, EventArgs e)
        {
            lblInvalidUsername.Visible = false;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            lblInvalidPassword.Visible = false;
        }

        
    }
}
