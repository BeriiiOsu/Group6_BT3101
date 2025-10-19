using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions.RoomForm;
using HotelMaster_Pro.BusinessLogic.Exceptions.RoomTypeForm;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace HotelMaster_Pro.UI
{
    public partial class FormRoomManagement : KryptonForm
    {
        private int selectedRoomId = 0;
        private int selectedRoomTypeId = 0;
        private bool isEditMode = false;
        private List<string> status = new List<string> { "Available", "Occupied", "Maintenance" };
        public FormRoomManagement()
        {
            InitializeComponent();
            foreach (var stat in status) { cbStatus.Items.Add(stat); }
        }

        private async void FormRoomManagement_Load(object sender, EventArgs e)
        {
            await LoadRoomTypes();
            LoadRoomTypesCombo();
            await LoadRooms();
            ClearRoomForm();
            ClearRoomTypeForm();
            SetFormMode(false);
            if (dgvRoomDetails.Rows.Count > 0) dgvRoomDetails_SelectionChanged(null, null);
            if (dgvRoomTypeList.Rows.Count > 0) dgvRoomTypeList_SelectionChanged(null, null);

            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Opened Room Management");
        }

        private void SetFormMode(bool editMode)
        {
            isEditMode = editMode;

            // Room controls
            btnNew.Enabled = !editMode;
            btnSave.Enabled = editMode;
            btnCancel.Enabled = editMode;

            txtRoomNumber.Enabled = editMode;
            cbRoomType.Enabled = editMode;
            cbStatus.Enabled = editMode && selectedRoomId > 0; // Can't set status for new room

            // Room Type controls
            btnNewRT.Enabled = !editMode && SessionManager.HasPermission("ManageRoomTypes");

            editToolStripMenuItem.Enabled = !editMode && selectedRoomTypeId > 0 && SessionManager.HasPermission("ManageRoomTypes");
            deleteToolStripMenuItem.Enabled = !editMode && selectedRoomTypeId > 0 && SessionManager.HasPermission("ManageRoomTypes");
            btnSaveRT.Enabled = editMode;
            btnCancelRT.Enabled = editMode;

            txtTypeName.Enabled = editMode;
            txtDescription.Enabled = editMode;
            numPricePerNight.Enabled = editMode;
            numMaxOccupancy.Enabled = editMode;

            dgvRoomDetails.Enabled = !editMode;
            dgvRoomTypeList.Enabled = !editMode;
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
            if (dgvRoomDetails.Columns.Count > 0)
            {
                dgvRoomDetails.Columns["RoomID"].Visible = false;
                dgvRoomDetails.Columns["RoomNumber"].HeaderText = "Room #";
                dgvRoomDetails.Columns["RoomTypeName"].HeaderText = "Type";
                dgvRoomDetails.Columns["PricePerNight"].HeaderText = "Rate";
                dgvRoomDetails.Columns["MaxOccupancy"].HeaderText = "Max Guests";
                dgvRoomDetails.Columns["Status"].HeaderText = "Status";

                dgvRoomDetails.Columns["PricePerNight"].DefaultCellStyle.Format = "C2";

                foreach(DataGridViewRow row in dgvRoomDetails.Rows)
                {
                    StringBuilder status = new StringBuilder();
                    status.Append(row.Cells["Status"].Value?.ToString());
                    switch (status.ToString())
                    {
                        case "Available":
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case "Occupied":
                            row.DefaultCellStyle.BackColor = Color.LightBlue;
                            break;
                        case "Maintenance":
                            row.DefaultCellStyle.BackColor = Color.LightSalmon;
                            break;
                    }
                }
            }
        }

        private void SetupRoomTypesDataGridView()
        {
            // Setup Room Types Grid
            dgvRoomTypeList.ReadOnly = true;
            dgvRoomTypeList.AllowUserToAddRows = false;
            if(dgvRoomTypeList.Columns.Count > 0)
            {
                dgvRoomTypeList.Columns["RoomTypeID"].Visible = false;
                dgvRoomTypeList.Columns["RoomTypeName"].HeaderText = "Type Name";
                dgvRoomTypeList.Columns["Description"].HeaderText = "Description";
                dgvRoomTypeList.Columns["PricePerNight"].HeaderText = "Price/Night";
                dgvRoomTypeList.Columns["MaxOccupancy"].HeaderText = "Max Occupancy";
                dgvRoomTypeList.Columns["PricePerNight"].DefaultCellStyle.Format = "C2";
            }
        }
        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }



        #region Room Tab

        private async Task LoadRooms()
        {
            RoomController roomController = new RoomController();
            try
            {
                this.dgvRoomDetails.SelectionChanged -= new System.EventHandler(dgvRoomDetails_SelectionChanged);
                var roomsTable = await roomController.GetAllRooms();
                dgvRoomDetails.DataSource = roomsTable;
                
                SetupRoomsDataGridView();
                
                lblTotalRooms.Text = $"Total Rooms: {roomsTable.Rows.Count}";

                int available = 0, occupied = 0, maintenance = 0;
                foreach (DataRow row in roomsTable.Rows)
                {
                    switch (row["Status"].ToString())
                    {
                        case "Available": available++; break;
                        case "Occupied": occupied++; break;
                        case "Maintenance": maintenance++; break;
                    }
                }

                lblAvailable.Text = $"Available: {available}";
                lblOccupied.Text = $"Occupied: {occupied}";
                lblMaintenance.Text = $"Maintenance: {maintenance}";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading rooms, Error: {ex.Message}");
                MessageBox.Show("Error loading room data.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.dgvRoomDetails.SelectionChanged += new System.EventHandler(dgvRoomDetails_SelectionChanged);
            }
        }
        private void ClearRoomForm()
        {
            txtRoomNumber.Clear();
            cbRoomType.SelectedIndex = -1;
            cbStatus.SelectedIndex = 0;
            selectedRoomId = 0;
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            LoadRoomTypesCombo();
            ClearRoomForm();
            SetFormMode(true);
            txtRoomNumber.Focus();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearRoomForm();
            SetFormMode(false);
            if(dgvRoomDetails.Rows.Count > 0 && dgvRoomDetails.CurrentRow != null) dgvRoomDetails_SelectionChanged(sender, e);
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            RoomController roomController = new RoomController();
            try
            {
                if (!roomController.Validated(txtRoomNumber.Text, cbRoomType.SelectedIndex)) return;

                int result = await roomController.SaveRoomDetails(txtRoomNumber.Text, cbRoomType.SelectedValue.ToString(), selectedRoomId, cbStatus.Text);

                if (result == 1)
                    MessageBox.Show("Room added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else if (result == 2)
                    MessageBox.Show("Room updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadRooms();
                ClearRoomForm();
                SetFormMode(false);
            }
            catch(InvalidRoomNumberException ex)
            {
                txtRoomNumber.Focus();
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await Logs.LogErrorAsync("Room Validation Error: " + ex.Message);
            }
            catch(InvalidRoomIdException ex)
            {
                cbRoomType.Focus();
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await Logs.LogErrorAsync("Room Validation Error: " + ex.Message);
            }catch(Exception ex)
            {
                MessageBox.Show("Error saving room details.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync("Error saving room details: " + ex.Message);
            }
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedRoomId == 0)
            {
                MessageBox.Show("Please select a room to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadRoomTypesCombo();
            SetFormMode(true);
            txtRoomNumber.Focus();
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

            if (! await CanDeleteRoom())
            {
                MessageBox.Show("Cannot delete this room because it has active reservations.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string roomNumber = txtRoomNumber.Text;
            if (MessageBox.Show($"Are you sure you want to delete room '{roomNumber}'?\n\n" +
                "This action cannot be undone.", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            await roomController.DeleteRoomDetails(selectedRoomId, roomNumber);
            await LoadRooms();
            ClearRoomForm();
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
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Copied room '{txtRoomNumber.Text} {cbRoomType.Text}' details to clipboard");
            }
        }
        private async void dgvRoomDetails_SelectionChanged(object sender, EventArgs e)
        {
            RoomController roomController = new RoomController();
            if(dgvRoomDetails.CurrentRow != null && !isEditMode && dgvRoomDetails.Columns.Contains("RoomID"))
            {
                DataGridViewRow row = dgvRoomDetails.CurrentRow;
                selectedRoomId = Convert.ToInt32(row.Cells["RoomID"].Value);

                DataTable dt = await roomController.GetCurrentRoom(selectedRoomId);

                if(dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    txtRoomNumber.Text = r["RoomNumber"].ToString();
                    
                    if (cbRoomType.DataSource == null || cbRoomType.Items.Count == 0) LoadRoomTypesCombo();
                    
                    cbRoomType.SelectedValue = r["RoomTypeID"];
                    cbStatus.Text = r["Status"].ToString();

                    editToolStripMenuItem.Enabled = true;
                    deleteToolStripMenuItem.Enabled = await CanDeleteRoom();
                }
            }
        }

        #endregion





        #region Room Type Tab
        private async Task LoadRoomTypes()
        {
            RoomTypeController roomTypeController = new RoomTypeController();
            try
            {
                this.dgvRoomTypeList.SelectionChanged -= new System.EventHandler(dgvRoomTypeList_SelectionChanged);
                var roomsTypeTable = await roomTypeController.GetAllRoomsTypes();
                dgvRoomTypeList.DataSource = roomsTypeTable;
                
                SetupRoomTypesDataGridView();
                
                lblTotalTypes.Text = $"Total Types: {roomsTypeTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading rooms, Error: {ex.Message}");
                MessageBox.Show("Error loading room data.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.dgvRoomTypeList.SelectionChanged += new System.EventHandler(dgvRoomTypeList_SelectionChanged);
            }
        }
        private void ClearRoomTypeForm()
        {
            txtTypeName.Clear();
            txtDescription.Clear();
            numPricePerNight.Value = 0;
            numMaxOccupancy.Value = 1;
            selectedRoomTypeId = 0;
        }
        private async void LoadRoomTypesCombo()
        {
            try
            {
                RoomTypeController roomTypeController = new RoomTypeController();
                DataTable dt = await roomTypeController.GetAllRoomType_ID();
                cbRoomType.DataSource = dt;
                cbRoomType.DisplayMember = "RoomTypeName";
                cbRoomType.ValueMember = "RoomTypeID";
            }
            catch (Exception ex) { await Logs.LogErrorAsync($"Error loading room types for combo, Error: {ex}"); }
        }
        private void btnCancelRT_Click(object sender, EventArgs e)
        {
            ClearRoomTypeForm();
            SetFormMode(false);
            if (dgvRoomTypeList.Rows.Count > 0 && dgvRoomTypeList.CurrentRow != null) dgvRoomTypeList_SelectionChanged(sender, e); 
        }

        private async void btnSaveRT_Click(object sender, EventArgs e)
        {
            RoomTypeController roomTypeController = new RoomTypeController();
            try
            {
                if (!roomTypeController.ValidatedRoomType(txtTypeName.Text, numPricePerNight.Value, (int)numMaxOccupancy.Value))
                    return;

                int result = await roomTypeController.SaveRoomTypeDetails(selectedRoomTypeId, txtTypeName.Text.Trim(), txtDescription?.Text.Trim(), numPricePerNight.Value, (int)numMaxOccupancy.Value);

                if (result == 1)
                    MessageBox.Show("Room type added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else if (result == 2)
                    MessageBox.Show("Room type updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadRoomTypes();
                await LoadRooms(); // Refresh rooms to show updated prices
                ClearRoomTypeForm();
                SetFormMode(false);
            }
            catch (InvalidRoomTypeException)
            {
                MessageBox.Show("Room type name is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTypeName.Focus();
                await Logs.LogErrorAsync("Room Type Validation Error: Room type name is required.");
            }
            catch (InvalidPriceValueException)
            {
                MessageBox.Show("Price must be greater than zero.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPricePerNight.Focus();
                await Logs.LogErrorAsync("Room Type Validation Error: Price must be greater than zero.");
            }
            catch (InvalidOccupancyValueException)
            {
                MessageBox.Show("Maximum occupancy must be at least 1.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMaxOccupancy.Focus();
                await Logs.LogErrorAsync("Room Type Validation Error: Maximum occupancy must be at least 1.");
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error saving room type details: " + ex.Message);
                MessageBox.Show("Error saving room type details.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnNewRT_Click(object sender, EventArgs e)
        {
            if (!SessionManager.HasPermission("ManageRoomTypes"))
            {
                MessageBox.Show("You don't have permission to manage room types.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ClearRoomTypeForm();
            SetFormMode(true);
            txtTypeName.Focus();
        }
        private void editRT_Click(object sender, EventArgs e)
        {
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
            SetFormMode(true);
            txtTypeName.Focus();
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
                if (MessageBox.Show($"Are you sure you want to delete room type '{txtTypeName.Text}'?\n\n" +
                            "This action cannot be undone.", "Confirm Delete",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                await new RoomTypeController().DeleteRoomType(selectedRoomTypeId);

                MessageBox.Show("Room type deleted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadRoomTypes();
                ClearRoomTypeForm();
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
                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Copied room '{txtTypeName.Text}' details to clipboard");
            }
        }
        private void dgvRoomTypeList_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRoomTypeList.CurrentRow != null && !isEditMode)
            {
                DataGridViewRow row = dgvRoomTypeList.CurrentRow;
                selectedRoomTypeId = Convert.ToInt32(row.Cells["RoomTypeID"].Value);
                txtTypeName.Text = row.Cells["RoomTypeName"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
                numPricePerNight.Value = Convert.ToDecimal(row.Cells["PricePerNight"].Value);
                numMaxOccupancy.Value = Convert.ToInt32(row.Cells["MaxOccupancy"].Value);

                editRT.Enabled = SessionManager.HasPermission("ManageRoomTypes");
                deleteRT.Enabled = SessionManager.HasPermission("ManageRoomTypes");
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
                if (grid.Name.Equals(dgvRoomDetails.Name))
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
                if (grid.Name.Equals(dgvRoomTypeList.Name))
                    contextMenuStrip2.Show(Cursor.Position);
            }
        }
    }
}
