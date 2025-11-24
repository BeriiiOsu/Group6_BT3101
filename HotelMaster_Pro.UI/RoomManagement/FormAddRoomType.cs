using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.BusinessLogic.Exceptions.RoomTypeForm;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.RoomManagement
{
    public partial class FormAddRoomType : KryptonForm
    {
        public int selectedRoomTypeId { get; set; }
        public DataGridViewRow selectedRoomTypeRow;
        public FormAddRoomType()
        {
            InitializeComponent();
        }

        private async void FormAddRoomType_Load(object sender, EventArgs e)
        {
            if (selectedRoomTypeId > 0 && selectedRoomTypeRow != null)
            {
                await DisplayRoomTypeData(selectedRoomTypeRow);
                lblHeaderRoomType.Text = "Edit Room Type"; 
            }
            else lblHeaderRoomType.Text = "Add New Room Type"; 
        }

        private async void btnSaveRT_Click(object sender, EventArgs e)
        {
            RoomTypeController roomTypeController = new RoomTypeController();
            try
            {
                if (!roomTypeController.ValidatedRoomType(txtTypeName.Text, numPricePerNight.Value, (int)numMaxOccupancy.Value, (int)numNumBeds.Value))
                    return;

                RoomTypeModel roomTypeModel = new RoomTypeModel
                {
                    RoomTypeID = selectedRoomTypeId,
                    RoomTypeName = txtTypeName.Text.Trim(),
                    Description = txtDescription?.Text.Trim(),
                    PricePerNight = numPricePerNight.Value,
                    MaxOccupancy = (int)numMaxOccupancy.Value,
                    NumberOfBeds = (int)numNumBeds.Value
                };

                int result = await roomTypeController.SaveRoomTypeDetails(roomTypeModel);

                if (result == 1)
                {
                    MessageBox.Show("Room type added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else if (result == 2)
                {
                    MessageBox.Show("Room type updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                    
            }
            catch (InvalidRoomTypeException)
            {
                MessageBox.Show("Room type name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTypeName.Focus();
                await Logs.LogErrorAsync("Room Type Validation Error: Room type name is required.");
            }
            catch (InvalidPriceValueException)
            {
                MessageBox.Show("Price must be greater than zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPricePerNight.Focus();
                await Logs.LogErrorAsync("Room Type Validation Error: Price must be greater than zero.");
            }
            catch (InvalidOccupancyValueException)
            {
                MessageBox.Show("Maximum occupancy must be at least 1.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMaxOccupancy.Focus();
                await Logs.LogErrorAsync("Room Type Validation Error: Maximum occupancy must be at least 1.");
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error saving room type details: " + ex.Message);
                MessageBox.Show("Error saving room type details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelRT_Click(object sender, EventArgs e) { this.Close(); }

        public async Task DisplayRoomTypeData(DataGridViewRow row)
        {
            if (row == null) return;
            try
            {
                selectedRoomTypeId = Convert.ToInt32(row.Cells["RoomTypeID"].Value);
                txtTypeName.Text = row.Cells["RoomTypeName"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
                numPricePerNight.Value = Convert.ToDecimal(row.Cells["PricePerNight"].Value);
                numMaxOccupancy.Value = Convert.ToInt32(row.Cells["MaxOccupancy"].Value);
                numNumBeds.Value = Convert.ToInt32(row.Cells["NumberOfBeds"].Value);
            }
            catch(Exception e)
            {
                await Logs.LogErrorAsync($"Error displaying room type data: {e.Message}");  
                MessageBox.Show($"An Error Occured: {e.Message}");
                return;
            }
        }
    }
}
