using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace Hotel
{
    public partial class Form1 : KryptonForm
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
       
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
          
            string username = txtUsernameEmail.Text?.Trim() ?? "";
            string password = txtPassword.Text?.Trim() ?? "";

           
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username or email.", "Login Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsernameEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.", "Login Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                this.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void txtUsernameEmail_TextChanged(object sender, EventArgs e)
        {
 
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}