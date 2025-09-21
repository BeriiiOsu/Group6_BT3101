using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions;
using HotelMaster_Pro.Model;
using HotelMaster_Pro.UI.Utils;
using Krypton.Toolkit;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormLogin : KryptonForm
    {
        public UserModel currentUser { get; set; } = new UserModel();
        //implement max attempts soon
        private UserController _userController;

        public FormLogin()
        {
            InitializeComponent();
            if (Debugger.IsAttached)
            {
                txtUsername.Text = "admin";
                txtPassword.Text = "admin123";
            }
        }

        private void LoginForm_Load(object sender, EventArgs e) 
        { 
            txtUsername.Focus();
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            _userController = new UserController();
            try
            {
                currentUser = _userController.ValidateUser(txtUsername.Text?.Trim() ?? "", txtPassword.Text?.Trim() ?? "");
                _userController.CheckUser(currentUser);
                
                MessageBox.Show($"Welcome {currentUser.fullname}!\n\nLogin successful!", "Login Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            catch(InvalidUsernameException ex)
            {
                Functions.Shake(this);
                lblInvalidUsername.Visible = true;
                txtUsername.Focus();
                return;
            }
            catch(InvalidPasswordException ex)
            {
                Functions.Shake(this);
                lblInvalidPassword.Visible = true;
                lblInvalidPassword.Focus();
                return;
            }
            catch(AccountDeactivatedException ex)
            {
                Functions.Shake(this);
                MessageBox.Show(ex.Message, "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                currentUser = new UserModel(); //clears the credentials
                return;
            }
            catch (Exception ex)
            {
                Functions.Shake(this);
                MessageBox.Show(ex.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           // MessageBox.Show($"Welcome {username}!\n\nLogin successful!", "Login Success",
              //  MessageBoxButtons.OK, MessageBoxIcon.Information);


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

        private void txtUsernameEmail_TextChanged(object sender, EventArgs e) { lblInvalidUsername.Visible = false; }

        private void txtPassword_TextChanged(object sender, EventArgs e) { lblInvalidPassword.Visible = false; }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
