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
using HotelMaster_Pro.Model;
using Krypton.Toolkit;

namespace HotelMaster_Pro.UI.Reservations
{
    public partial class FormEditReservations : KryptonForm
    {
        private readonly string[] status = new string[] { "Pending", "Confirmed", "Checked-In", "Checked-Out", "Cancelled" };
        private int guestId = 0;
        public int selectedReservationId = 0;
        public DataGridViewRow selectedReservationRow;
        public DataTable roomsTable;

        public FormEditReservations()
        {
            InitializeComponent();
        }

        private async void FormReservationDetails_Load(object sender, EventArgs e)
        {
            lblHeader.Text = "Edit Reservation";
            dtpCheckIn.MinDate = DateTime.Now;
            lblGuestName.Text = string.Empty;
            lblRoomType.Text = string.Empty;
            lblRate.Text = string.Empty;
            lblTotal.Text = string.Empty;

            cbStatus.Items.Clear();
            cbStatus.Enabled = true;
            cbStatus.Items.AddRange(status);

            await DisplayReservationDetails(selectedReservationRow);
            await ReservationDetails();
        }

        private async void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            dtpCheckOut.MinDate = dtpCheckIn.Value.AddDays(1);
            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                dtpCheckOut.Value = dtpCheckIn.Value.AddDays(1);
            }
            await ReservationDetails();
        }

        private async void dtpCheckOut_ValueChanged(object sender, EventArgs e) { await ReservationDetails(); }

        private async void cbRoom_SelectedIndexChanged(object sender, EventArgs e) { await UpdateRoomInfo(); }

        private async Task ReservationDetails()
        {
            ReservationController reservationController = new ReservationController();
           

            roomsTable = await reservationController.GetAvailableRooms(dtpCheckIn.Value, dtpCheckOut.Value, selectedReservationId);

            if (roomsTable != null && roomsTable.Rows.Count > 0)
            {
                object previouslySelectedRoomId = cbRoom.SelectedValue;

                cbRoom.DataSource = roomsTable;
                cbRoom.DisplayMember = "RoomNumber";
                cbRoom.ValueMember = "RoomID";
                if (previouslySelectedRoomId != null)
                {
                    cbRoom.SelectedValue = previouslySelectedRoomId;
                }
                else
                {
                    cbRoom.SelectedIndex = -1;
                }
                await Logs.LogInformationAsync($"Loaded {roomsTable.Rows.Count} total available rooms");
            }
            else
            {
                cbRoom.DataSource = null;
                lblRoomType.Text = "N/A";
                lblRate.Text = "N/A";
                lblTotal.Text = "₱0.00";
                await Logs.LogWarningAsync("No rooms found in database");
            }
        }

        private async Task UpdateRoomInfo()
        {
            try
            {
                if (cbRoom.SelectedIndex >= 0 && roomsTable != null && cbRoom.SelectedItem != null)
                {
                    DataRowView selectedRow = (DataRowView)cbRoom.SelectedItem;

                    if (selectedRow != null)
                    {
                        string roomType = selectedRow["RoomTypeName"]?.ToString() ?? "N/A";
                        decimal rate = Convert.ToDecimal(selectedRow["PricePerNight"] ?? 0);
                        int nights = Math.Max(1, (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days);
                        decimal total = rate * nights;

                        lblRoomType.Text = $"{roomType}";
                        lblRate.Text = $"₱{rate:N2}/night";
                        lblTotal.Text = $"₱{total:N2} ({nights} nights)";
                    }
                    else
                    {
                        ClearRoomInfo();
                    }
                }
                else
                {
                    ClearRoomInfo();
                }
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error updating room info, {ex}");
                ClearRoomInfo();
            }
        }

        private void ClearRoomInfo()
        {
            lblRoomType.Text = "N/A";
            lblRate.Text = "N/A";
            lblTotal.Text = "₱0.00";
        }

        private async Task DisplayReservationDetails(DataGridViewRow selectedReservationRow)
        {
            if (selectedReservationRow == null) return;

            try
            {
                selectedReservationId = Convert.ToInt32(selectedReservationRow.Cells["ReservationID"].Value);
                guestId = Convert.ToInt32(selectedReservationRow.Cells["GuestID"].Value);
                lblGuestName.Text = selectedReservationRow.Cells["GuestName"].Value?.ToString() ?? "";

                DateTime checkInDate = Convert.ToDateTime(selectedReservationRow.Cells["CheckInDate"].Value);
                DateTime checkOutDate = Convert.ToDateTime(selectedReservationRow.Cells["CheckOutDate"].Value);
                object roomId = selectedReservationRow.Cells["RoomID"].Value;
                string roomNumber = selectedReservationRow.Cells["RoomNumber"].Value?.ToString() ?? "";
                string reservationStatus = selectedReservationRow.Cells["Status"].Value?.ToString() ?? "";

                dtpCheckIn.Value = checkInDate;
                dtpCheckOut.Value = checkOutDate;

                await ReservationDetails();
                cbStatus.Text = reservationStatus;
                cbRoom.SelectedValue = roomId;

                lblRoomType.Text = selectedReservationRow.Cells["RoomTypeName"].Value?.ToString() ?? "N/A";
                lblRate.Text = selectedReservationRow.Cells["Rate"].Value?.ToString() ?? "N/A";
                lblTotal.Text = selectedReservationRow.Cells["TotalAmount"].Value?.ToString() ?? "₱0.00";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error displaying reservation details, Error: {ex.Message}");
                MessageBox.Show($"An Error Occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            ReservationController reservationController = new ReservationController();

            try
            {
                if (cbRoom.SelectedValue == null)
                {
                    MessageBox.Show("Please select a room.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cbRoom.Focus();
                    return;
                }

                if (!reservationController.Validated(
                    guestId,
                    dtpCheckIn.Value,
                    dtpCheckOut.Value,
                    cbRoom.Text,
                    cbStatus.Text))
                    return;

                string currentStatus = selectedReservationRow.Cells["Status"].Value?.ToString() ?? "";
                if (currentStatus == "Checked-Out" || currentStatus == "Cancelled")
                {
                    MessageBox.Show(
                        $"Cannot edit a {currentStatus} reservation.",
                        "Cannot Edit",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (cbStatus.Text == "Checked-Out" || cbStatus.Text == "Cancelled")
                {
                    DialogResult confirmResult = MessageBox.Show(
                        $"Are you sure you want to change the status to '{cbStatus.Text}'? This action may be irreversible.",
                        "Confirm Status Change",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirmResult != DialogResult.Yes)
                        return;
                }

                ReservationModel reservationModel = new ReservationModel()
                {
                    ReservationId = selectedReservationId,
                    GuestId = guestId,
                    CheckInDate = dtpCheckIn.Value,
                    CheckOutDate = dtpCheckOut.Value,
                    RoomId = Convert.ToInt32(cbRoom.SelectedValue),
                    Status = cbStatus.Text,
                    CreatedBy = SessionManager.CurrentUser.userId
                };

                int result = await reservationController.UpdateReservationDetails(reservationModel);

                if (result == 1)
                {
                    MessageBox.Show(
                        "Reservation updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else MessageBox.Show("Failed to update reservation. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error saving reservation details: {ex.Message}");
                MessageBox.Show($"An error occurred while updating the reservation:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { this.Cursor = Cursors.Default; }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}