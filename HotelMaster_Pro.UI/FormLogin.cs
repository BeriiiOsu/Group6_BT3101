using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions;
using HotelMaster_Pro.Model;
using HotelMaster_Pro.UI.Utils;
using Krypton.Toolkit;
using System;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading;

namespace HotelMaster_Pro.UI
{
    public partial class FormLogin : KryptonForm
    {
        private int loginAttempts = 0;
        public UserModel currentUser { get; set; } = new UserModel();
        private UserController _userController;
        private bool _isLoggingIn = false;

        public FormLogin()
        {
            InitializeComponent();

            if (Debugger.IsAttached)
            {
                txtUsername.Text = "Admin";
                txtPassword.Text = "admin123";
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }


        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (_isLoggingIn) return; 
            _isLoggingIn = true;
            string originalButtonText = btnLogin.Text;
            btnLogin.Enabled = false;
            btnLogin.Text = "Logging in...";
            this.Cursor = Cursors.WaitCursor;


            if (_userController == null)  _userController = new UserController(); 

            try
            {
                currentUser = await _userController.ValidateUser(txtUsername.Text?.Trim() ?? "", txtPassword.Text?.Trim() ?? "");

                MessageBox.Show($"Welcome {currentUser.fullname}!\n\nLogin successful!", "Login Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await SessionManager.StartSessionAsync(currentUser);// starts the session
                await Logs.LogUserActivityAsync(currentUser.username, "Successful login");
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            catch (InvalidUsernameException)
            {
                Functions.Shake(this);
                lblInvalidUsername.Visible = true;
                txtUsername.Focus();
                return;
            }
            catch (InvalidPasswordException)
            {
                Functions.Shake(this);
                lblInvalidPassword.Visible = true;
                lblInvalidPassword.Focus();
                return;
            }
            catch (AccountDeactivatedException ex)
            {
                Functions.Shake(this);
                MessageBox.Show(ex.Message, "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await Logs.LogWarningAsync($"Inactive account login attempt: {currentUser.username}");
                currentUser = new UserModel(); //clears the credentials
                return;
            }
            catch (Exception ex)
            {
                Functions.Shake(this);
                loginAttempts++;

                if (_userController.CheckAttempts(loginAttempts))
                {
                    MessageBox.Show($"Maximum login attempts ({_userController.maxLoginAttempts}) exceeded. Application will close.",
                                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    await Logs.LogErrorAsync($"Maximum login attempts exceeded for username: {txtUsername.Text}");
                    Application.Exit();
                }
                else
                {
                    int remainingAttempts = _userController.maxLoginAttempts - loginAttempts;
                    MessageBox.Show($"{ex.Message}. {remainingAttempts} attempt(s) remaining.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
                return;
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = originalButtonText;
                this.Cursor = Cursors.Default;
            }
        }
        private async void btnCancel_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                await Logs.LogInformationAsync("Login cancelled by user");
                Application.Exit();
            }
        }

        private void txtUsernameEmail_TextChanged(object sender, EventArgs e) { lblInvalidUsername.Visible = false; }

        private void txtPassword_TextChanged(object sender, EventArgs e) { lblInvalidPassword.Visible = false; }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e) { txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked; }
    }
}
