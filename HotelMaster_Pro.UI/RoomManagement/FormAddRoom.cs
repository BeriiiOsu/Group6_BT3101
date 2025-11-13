using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions.RoomForm;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.RoomManagement
{
    public partial class FormAddRoom : KryptonForm
    {
        public int selectedRoomId { get; set; }
        private List<string> status = new List<string> { "Available", " Occupied", "Maintenance" };
        public DataGridViewRow selectedRoomRow { get; set; }
        public FormAddRoom()
        {
            InitializeComponent();
            
        }

        private async void FormAddRoom_Load(object sender, EventArgs e)
        {
            LoadRoomDetails();
            await LoadRoomTypesCombo();
            if (selectedRoomId > 0 && selectedRoomRow != null)
            {
                DisplayRoomDetails(selectedRoomRow);
                lblHeaderRoom.Text = "Edit Room";
            }
            else lblHeaderRoom.Text = "Add New Room"; 
        }
        private void LoadRoomDetails()
        {
            cbStatus.Items.Clear();
            foreach (var stat in status) { cbStatus.Items.Add(stat); }
        }
        private async Task LoadRoomTypesCombo()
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
        public async void DisplayRoomDetails(DataGridViewRow row)
        {
            if (row == null) return;

            try
            {
                selectedRoomId = Convert.ToInt32(row.Cells["RoomID"].Value);
                txtRoomNumber.Text = row.Cells["RoomNumber"].Value?.ToString() ?? "";
                cbRoomType.Text = row.Cells["RoomTypeName"].Value?.ToString() ?? "";
                cbStatus.Text = row.Cells["Status"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error displaying room details, Error: {ex.Message}");
                MessageBox.Show($"An Error Occured: {ex.Message}");
                return;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            RoomController roomController = new RoomController();
            try
            {
                if (!roomController.Validated(txtRoomNumber.Text, cbRoomType.SelectedIndex)) return;

                int result = await roomController.SaveRoomDetails(txtRoomNumber.Text, cbRoomType.SelectedValue.ToString(), selectedRoomId, cbStatus.Text);

                if (result == 1)
                {
                    MessageBox.Show("Room added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else if (result == 2)
                {
                    MessageBox.Show("Room updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }

            }
            catch (InvalidRoomNumberException ex)
            {
                txtRoomNumber.Focus();
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await Logs.LogErrorAsync("Room Validation Error: " + ex.Message);
                Functions.Shake(this);
            }
            catch (InvalidRoomIdException ex)
            {
                cbRoomType.Focus();
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await Logs.LogErrorAsync("Room Validation Error: " + ex.Message);
                Functions.Shake(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving room details.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync("Error saving room details: " + ex.Message);
                Functions.Shake(this);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) { this.Close(); }
    }
}
