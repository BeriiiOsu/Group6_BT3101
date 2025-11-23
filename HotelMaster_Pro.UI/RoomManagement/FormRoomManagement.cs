using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.UI.RoomManagement;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace HotelMaster_Pro.UI
{
    public partial class FormRoomManagement : KryptonForm
    {
        private int selectedRoomId = 0;
        private int selectedRoomTypeId = 0;
        public FormRoomManagement()
        {
            InitializeComponent();
        }

        private async void FormRoomManagement_Load(object sender, EventArgs e)
        {
            await LoadRoomTypes();
            await LoadRooms();
            editRT.Enabled = SessionManager.HasPermission("ManageRoomTypes");
            deleteRT.Enabled = SessionManager.HasPermission("ManageRoomTypes");

            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Opened Room Management");
        }

        private async Task<bool> CanDeleteRoom()
        {
            // Check if room has any active reservations
            if (selectedRoomId == 0) return false;
            try
            {
                RoomController roomController = new RoomController();
                int count = await roomController.GetActiveReservations(selectedRoomId);
                return count == 0;
            }
            catch { return false; }
        }
        private void SetupRoomsDataGridView()
        {
            // Setup Rooms Grid
            dgvRoomDetails.ReadOnly = true;
            dgvRoomDetails.AllowUserToAddRows = false;
            dgvRoomDetails.MultiSelect = false;
            if (dgvRoomDetails.Columns.Count > 0)
            {
                dgvRoomDetails.Columns["RoomID"].Visible = false;
                dgvRoomDetails.Columns["RoomNumber"].HeaderText = "Room #";
                dgvRoomDetails.Columns["RoomTypeName"].HeaderText = "Type";
                dgvRoomDetails.Columns["PricePerNight"].HeaderText = "Rate";
                dgvRoomDetails.Columns["MaxOccupancy"].HeaderText = "Max Occupancy";
                dgvRoomDetails.Columns["NumberOfBeds"].HeaderText = "No. Beds";
                dgvRoomDetails.Columns["Status"].HeaderText = "Status";

                dgvRoomDetails.Columns["PricePerNight"].DefaultCellStyle.Format = "C2";
                dgvRoomDetails.Columns["PricePerNight"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");

                Functions.RoomDataGridViewColorSetter(dgvRoomDetails);
                Functions.AutoSizeColumnToFitEqually(dgvRoomDetails);
            }
        }

        private void SetupRoomTypesDataGridView()
        {
            // Setup Room Types Grid
            dgvRoomTypeList.ReadOnly = true;
            dgvRoomTypeList.AllowUserToAddRows = false;
            dgvRoomTypeList.MultiSelect = false;
            if (dgvRoomTypeList.Columns.Count > 0)
            {
                dgvRoomTypeList.Columns["RoomTypeID"].Visible = false;
                dgvRoomTypeList.Columns["RoomTypeName"].HeaderText = "Type Name";
                dgvRoomTypeList.Columns["Description"].HeaderText = "Description";
                dgvRoomTypeList.Columns["PricePerNight"].HeaderText = "Price/Night";
                dgvRoomTypeList.Columns["MaxOccupancy"].HeaderText = "Max Occupancy";
                dgvRoomTypeList.Columns["NumberOfBeds"].HeaderText = "Number of Beds";
                dgvRoomTypeList.Columns["PricePerNight"].DefaultCellStyle.Format = "C2";
                dgvRoomTypeList.Columns["PricePerNight"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");

                Functions.AutoSizeColumnToFitEqually(dgvRoomTypeList);
            }
            
        }



        #region Room Tab
        private async void txtSearch_TextChanged(object sender, EventArgs e) { await LoadRooms(txtSearch.Text); }
        private async Task LoadRooms(string searchTxt = null)
        {
            RoomController roomController = new RoomController();
            try
            {
                DataTable roomsTable;
                if (string.IsNullOrWhiteSpace(searchTxt)) roomsTable = await roomController.GetAllRooms(); 
                else roomsTable = await roomController.SearchRooms(searchTxt); 
                
                dgvRoomDetails.DataSource = roomsTable;
                
                SetupRoomsDataGridView();
                
                lblTotalRooms.Text = $"{roomsTable.Rows.Count}";

                int available = 0, maintenance = 0;
                foreach (DataRow row in roomsTable.Rows)
                {
                    switch (row["Status"].ToString())
                    {
                        case "Available": available++; break;
                        case "Maintenance": maintenance++; break;
                    }
                }

                lblAvailable.Text = $"{available}";
                lblMaintenance.Text = $"{maintenance}";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading rooms, Error: {ex.Message}");
                MessageBox.Show("Error loading room data.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddRoom formAddRoom = new FormAddRoom();
            if(selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            formAddRoom.selectedRoomId = selectedRoomId;
            formAddRoom.selectedRoomRow = dgvRoomDetails.CurrentRow;
            formAddRoom.ShowDialog();
            await LoadRooms();
        }
        private async void btnNew_Click(object sender, EventArgs e)
        {
            FormAddRoom formAddRoom = new FormAddRoom();
            formAddRoom.ShowDialog();
            await LoadRooms();
        }
        private async void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RoomController roomController = new RoomController();
            if (selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!await CanDeleteRoom())
            {
                MessageBox.Show("Cannot delete this room because it has active reservations.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string roomNumber = dgvRoomDetails.CurrentRow.Cells["RoomNumber"].Value.ToString();
            if (MessageBox.Show($"Are you sure you want to delete room '{roomNumber}'?\n\n" +
                "This action cannot be undone.", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            await roomController.DeleteRoomDetails(selectedRoomId, roomNumber);
            await LoadRooms();
        }
        private async void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var sb = Functions.CopyToClipboard(dgvRoomDetails);
                if (sb.Length > 0)
                {
                    Clipboard.SetText(sb.ToString());
                    MessageBox.Show("Row data has been copied to the clipboard.", "Copy Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Please select a row to copy.", "No Row Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Copied room '{dgvRoomDetails.CurrentRow.Cells["RoomNumber"]} {dgvRoomDetails.CurrentRow.Cells["RoomTypeName"]}' details to clipboard");
            }
        }
        

        #endregion





        #region Room Type Tab
        private async Task LoadRoomTypes()
        {
            RoomTypeController roomTypeController = new RoomTypeController();
            try
            {
                var roomsTypeTable = await roomTypeController.GetAllRoomsTypes();
                dgvRoomTypeList.DataSource = roomsTypeTable;
                
                SetupRoomTypesDataGridView();
                
                lblTotalTypes.Text = $"{roomsTypeTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading room types, Error: {ex.Message}");
                MessageBox.Show("Error loading room type data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private async void editRT_Click(object sender, EventArgs e)
        {
            FormAddRoomType formRT = new FormAddRoomType();
            if (!SessionManager.HasPermission("ManageRoomTypes"))
            {
                MessageBox.Show("You don't have permission to manage room types.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedRoomTypeId == 0)
            {
                MessageBox.Show("Please select a room type to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            formRT.selectedRoomTypeRow = dgvRoomTypeList.CurrentRow;
            formRT.selectedRoomTypeId = selectedRoomTypeId;
            formRT.ShowDialog();
            await LoadRoomTypes();
            await LoadRooms();
        }

        private async void deleteRT_Click(object sender, EventArgs e)
        {
            RoomTypeController roomTypeController = new RoomTypeController();
            if (!SessionManager.HasPermission("ManageRoomTypes"))
            {
                MessageBox.Show("You don't have permission to manage room types.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedRoomTypeId == 0)
            {
                MessageBox.Show("Please select a room type to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Check if room type is being used
            try 
            {
                if (MessageBox.Show($"Are you sure you want to delete room type '{dgvRoomTypeList.CurrentRow.Cells["RoomTypeName"].Value}'?\n\n" +
                            "This action cannot be undone.", "Confirm Delete",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                await new RoomTypeController().DeleteRoomType(selectedRoomTypeId);

                MessageBox.Show("Room type deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadRoomTypes();
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error deleting room type, Error: {ex.Message}");
                MessageBox.Show("Error deleting room type.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void copyRT_Click(object sender, EventArgs e)
        {
            try
            {
                var sb = Functions.CopyToClipboard(dgvRoomTypeList);
                if (sb.Length > 0)
                {
                    Clipboard.SetText(sb.ToString());
                    MessageBox.Show("Row data has been copied to the clipboard.", "Copy Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Please select a row to copy.", "No Row Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Copied room '{dgvRoomTypeList.CurrentRow.Cells["RoomTypeName"]}' details to clipboard");
            }
        }
        
        #endregion

        private async void refreshTimer_Tick(object sender, EventArgs e)
        {
            refreshTimer.Stop();
            await LoadRoomTypes();
            await LoadRooms();
            refreshTimer.Start();
        }

        private void dgvRoomDetails_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView grid = sender as KryptonDataGridView;

            if (grid.Rows.Count > 0 && e.ColumnIndex >= 0 && e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];

                selectedRoomId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["RoomID"].Value);
                contextMenuStrip1.Show(Cursor.Position);
            }
        }

        private void dgvRoomTypeList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView grid = sender as KryptonDataGridView;

            if (grid.Rows.Count > 0 && e.ColumnIndex >= 0 && e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];

                selectedRoomTypeId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["RoomTypeID"].Value);
                contextMenuStrip2.Show(Cursor.Position);
            }
        }

        private void dgvRoomDetails_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.RoomDataGridViewColorSetter(dgvRoomDetails); }

        private async void btnAddRoomType_Click(object sender, EventArgs e)
        {
            FormAddRoomType formRT = new FormAddRoomType();
            formRT.ShowDialog();
            await LoadRoomTypes();
        }
    }
}
