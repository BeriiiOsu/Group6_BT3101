using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions.UserForm;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.User
{
    public partial class FormAddUser : KryptonForm
    {
        public int selectedUserId { get; set; }
        public DataGridViewRow UserDataRow { get; set; }
        private readonly string[] roles = new string[] { "Admin", "FrontDesk" };
        private readonly string[] statuses = new string[] { "Active", "Inactive" };
        public FormAddUser()
        {
            InitializeComponent();
        }

        private void FormAddUser_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            cbRoles.Items.AddRange(roles);
            cbStatus.Items.AddRange(statuses);
            if (selectedUserId > 0 && UserDataRow != null)
            {
                lblHeaderUser.Text = "Edit User";
                cbStatus.Enabled = true;
                cbStatus.Visible = true;
                kryptonLabel4.Visible = true;
                DisplayUserDetails(this.UserDataRow);
            }
            else
            {
                lblHeaderUser.Text = "Add User";
                ClearForms();
                cbStatus.Enabled = false;
                cbStatus.Visible = false;
                kryptonLabel4.Visible = false;
            }
        }

        private void DisplayUserDetails(DataGridViewRow userDataRow)
        {
            if (userDataRow == null) return;
            if (selectedUserId == 0) throw new Exception();
            try
            {
                selectedUserId = Convert.ToInt32(userDataRow.Cells["UserID"].Value);
                txtUsername.Text = EncryptionHelper.DecryptText(userDataRow.Cells["Username"].Value?.ToString() ?? "");
                txtPassword.Text = EncryptionHelper.DecryptText(userDataRow.Cells["Password"].Value?.ToString());
                txtFullName.Text = userDataRow.Cells["FullName"].Value?.ToString() ?? "";

                string roleValue = userDataRow.Cells["Role"].Value?.ToString() ?? "";
                if(roleValue == "Admin") cbRoles.SelectedIndex = 0;
                else if(roleValue == "FrontDesk") cbRoles.SelectedIndex = 1;
                else cbRoles.SelectedIndex = -1;

                string statusValue = Convert.ToBoolean(userDataRow.Cells["IsActive"].Value) ? "Active" : "Inactive";
                if (statusValue == "Active") cbStatus.SelectedIndex = 0;
                else if (statusValue == "Inactive") cbStatus.SelectedIndex = 1;
                else cbStatus.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading user data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void ClearForms()
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtPassword.Clear();
            cbRoles.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;
        }
        private async void btnSaveUser_Click(object sender, EventArgs e)
        {
            UserController userControl = new UserController();
            UserModel newUser = new UserModel()
            {
                userId = selectedUserId,
                username = txtUsername.Text.Trim(),
                fullname = txtFullName.Text.Trim(),
                role = cbRoles.Text,
                isActive = cbStatus.SelectedItem?.ToString() == "Active",
                CreationDate = DateTime.Now
            };
            try
            {
                if (userControl.ValidateAddUser(newUser, txtPassword.Text)) 
                { 
                    switch(await userControl.SaveUser(newUser, txtPassword.Text))
                    {
                        case "Added":
                            MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Added new user '{newUser.username}'");
                            ClearForms();
                            this.Close();
                            break;
                         case "Updated":
                            MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForms();
                            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Updated user '{newUser.username}'");
                            this.Close();
                            break;
                    }
                }
            }
            catch (UserInvalidUsernameException ex)
            {
                await Logs.LogErrorAsync($"Username validation error: {ex.Message}");
                lblUsername.Visible = true;
                txtUsername.Focus();
                Functions.Shake(this);
            }
            catch (UserInvalidFullnameException ex)
            {
                await Logs.LogErrorAsync($"Fullname validation error: {ex.Message}");
                lblFullname.Visible = true;
                txtFullName.Focus();
                Functions.Shake(this);
            }
            catch (UserInvalidRoleException ex)
            {
                await Logs.LogErrorAsync($"Role validation error: {ex.Message}");
                lblRole.Visible = true;
                cbRoles.Focus();
                Functions.Shake(this);
            }
            catch (UserInvalidPasswordException ex)
            {
                if (ex.Message.Equals("Password must be 8 characters long!"))
                {
                    await Logs.LogErrorAsync($"Password validation error: {ex.Message}");
                    Functions.Shake(this);
                    MessageBox.Show(ex.Message);
                    txtPassword.Focus();
                }
                else
                {
                    await Logs.LogErrorAsync($"Password validation error: {ex.Message}");
                    lblPassword.Visible = true;
                    txtPassword.Focus();
                    Functions.Shake(this);
                }
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error occurred while saving user: {ex.Message}");
                Functions.Shake(this);
                MessageBox.Show("An error occurred while saving the user. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e) { txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked; }

        private void txtUsername_TextChanged(object sender, EventArgs e) { lblUsername.Visible = false; }

        private void txtPassword_TextChanged(object sender, EventArgs e) { lblPassword.Visible = false; }

        private void txtFullName_TextChanged(object sender, EventArgs e) { lblFullname.Visible = false; }

        private void cbRoles_SelectedIndexChanged(object sender, EventArgs e) { lblRole.Visible = false; }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e) { lblStatus.Visible = false; }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }
    }
}
