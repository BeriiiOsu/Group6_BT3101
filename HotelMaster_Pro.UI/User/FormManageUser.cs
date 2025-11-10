using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;

namespace HotelMaster_Pro.UI.User
{
    public partial class FormManageUser : KryptonForm
    {
        private int selectedUserId = 0;
        private int TotalUsers = 0;
        public FormManageUser()
        {
            InitializeComponent();
        }

        private async void FormManageUser_Load(object sender, EventArgs e)
        {
            await LoadUserList();
            SetupDataGridView();
            Functions.UserDataGridViewColorSetter(dgvUserList);
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Accessed Manage User Form.");
        }

        private async Task LoadUserList()
        {
            string searchTerm = txtSearch.Text.Trim();
            try
            {
                UserController userController = new UserController();

                var resultData = await userController.GetSearchUser(searchTerm);
                dgvUserList.DataSource = resultData;

                TotalUsers = resultData.Rows.Count;
                if (TotalUsers > 0) lblTotalUsers.Text = $"Total Users: {TotalUsers}";
                else lblTotalUsers.Text = "No users found.";
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvUserList.DataSource = null;
                lblTotalUsers.Text = "Error";
            }
            Functions.UserDataGridViewColorSetter(dgvUserList);
        }

        private void SetupDataGridView()
        {
            dgvUserList.ReadOnly = true;
            dgvUserList.AllowUserToAddRows = false;
            if(dgvUserList.Columns.Count > 0)
            {
                dgvUserList.Columns["UserID"].Visible = false;
                dgvUserList.Columns["Username"].HeaderText = "Username";
                dgvUserList.Columns["FullName"].HeaderText = "Full Name";
                dgvUserList.Columns["Role"].HeaderText = "Role";
                dgvUserList.Columns["IsActive"].HeaderText = "Status";
                dgvUserList.Columns["CreatedDate"].HeaderText = "Created Date";

                Functions.AutoSizeColumnToFit(dgvUserList);
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            FormAddUser formAddUser = new FormAddUser();
            formAddUser.ShowDialog();
            await LoadUserList();
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e) 
        { 
            await LoadUserList();
            Functions.UserDataGridViewColorSetter(dgvUserList);
        }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }

        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddUser formAddUser = new FormAddUser();
            if(selectedUserId == SessionManager.CurrentUser.userId)
            {
                MessageBox.Show("You cannot edit the currently logged-in user from here.", "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (selectedUserId == 0)
            {
                MessageBox.Show("No user selected for editing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            formAddUser.selectedUserId = selectedUserId;

            formAddUser.UserDataRow = dgvUserList.CurrentRow;
            formAddUser.ShowDialog();
            await LoadUserList();
        }

        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedUserId == SessionManager.CurrentUser.userId)
            {
                MessageBox.Show("You cannot delete the currently logged-in user from here.", "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (selectedUserId == 0)
            {
                MessageBox.Show("No user selected for deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string userName = $"{dgvUserList.CurrentRow.Cells["Username"].Value}";
            if(MessageBox.Show($"Are you sure you want to delete user '{userName}'?\n\nThis action cannot be undone.", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            try
            {
                UserController userController = new UserController();
                await userController.DeleteUser(selectedUserId);
                
                MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadUserList();
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Deleted user '{userName}' (ID: {selectedUserId})");
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var sb = Functions.CopyToClipboard(dgvUserList);
                if (sb.Length > 0)
                {
                    Clipboard.SetText(sb.ToString());
                    MessageBox.Show("Row data has been copied to the clipboard.", "Copy Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please select a row to copy.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Copied user data to clipboard.");
            }
        }

        private void dgvUserList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView grid = sender as KryptonDataGridView;
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;

                selectedUserId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["UserID"].Value);
                cmsRightClick.Show(Cursor.Position);
            }
        }

        private void dgvUserList_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.UserDataGridViewColorSetter(dgvUserList); }
    }
}
