using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Reservations
{
    public partial class FormTransferRoom : KryptonForm
    {
        private readonly TransferRoomController _controller;
        private DataTable _availableRoomsTable;
        private int _selectedReservationId = 0;
        private int _currentRoomId = 0;
        private DateTime _checkOutDate;
        private readonly string[] _transferReasons = new string[]
        {
            "Guest Request - Upgrade",
            "Guest Request - Downgrade",
            "Guest Request - Different View",
            "Room Maintenance Issue",
            "Room Cleanliness Issue",
            "Noise Complaint",
            "Room Amenity Issue",
            "Overbooking Resolution",
            "Other"
        };
        private DataTable _currentReservation;

        public FormTransferRoom(int selectedReservationId, int _currentRoomId, DateTime _checkOutDate)
        {
            this._selectedReservationId = selectedReservationId;
            this._currentRoomId = _currentRoomId;
            this._checkOutDate = _checkOutDate;
            InitializeComponent();
            _controller = new TransferRoomController();
        }

        private async void FormTransferRoom_Load(object sender, EventArgs e)
        {
            lblHeader.Text = "Room Transfer";
            ClearTransferDetails();
            await LoadActiveReservations();
            await LoadAvailableRooms();
            LoadTransferReasons();
        }

        private void LoadTransferReasons()
        {
            cmbReason.Items.Clear();
            cmbReason.Items.AddRange(_transferReasons);
        }

        private async Task LoadActiveReservations()
        {
            try
            {
                _currentReservation = await _controller.GetActiveReservationsForTransfer(_selectedReservationId);
                DataRow row = _currentReservation.Rows[0];
                lblCurrentGuest.Text = row["GuestName"]?.ToString() ?? "";
                lblCurrentRoom.Text = row["RoomNumber"]?.ToString() ?? "";
                lblCurrentRoomType.Text = row["RoomTypeName"]?.ToString() ?? "";
                lblCurrentRate.Text = $"₱{Convert.ToDecimal(row["PricePerNight"]):N2}/night";
                lblRemainingNights.Text = $"{row["RemainingNights"]} nights";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading active reservations: {ex.Message}");
                MessageBox.Show("Error loading active reservations.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupAvailableRoomsGrid()
        {
            if (dgvAvailableRooms.Columns.Count == 0) return;

            dgvAvailableRooms.ReadOnly = true;
            dgvAvailableRooms.AllowUserToAddRows = false;
            dgvAvailableRooms.Columns["RoomID"].Visible = false;
            dgvAvailableRooms.Columns["RoomNumber"].HeaderText = "Room";
            dgvAvailableRooms.Columns["RoomTypeName"].HeaderText = "Type";
            dgvAvailableRooms.Columns["PricePerNight"].HeaderText = "Rate/Night";
            dgvAvailableRooms.Columns["PricePerNight"].DefaultCellStyle.Format = "₱#,##0.00";
            dgvAvailableRooms.Columns["MaxOccupancy"].HeaderText = "Max Guests";

            Functions.AutoSizeColumnToFitEqually(dgvAvailableRooms);
        }

        private async Task LoadAvailableRooms()
        {
            try
            {
                DateTime currentDate = DateTime.Now.Date;
                _availableRoomsTable = await _controller.GetAvailableRoomsForTransfer(currentDate, _checkOutDate, _currentRoomId);
                dgvAvailableRooms.DataSource = _availableRoomsTable;
                SetupAvailableRoomsGrid();

                if (_availableRoomsTable.Rows.Count == 0) MessageBox.Show("No available rooms found for the remaining stay period.", "No Rooms Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                grpTransferDetails.Enabled = true;
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading available rooms: {ex.Message}");
                MessageBox.Show("Error loading available rooms.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAvailableRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvAvailableRooms.Rows[e.RowIndex];

            lblNewRoom.Text = row.Cells["RoomNumber"].Value?.ToString() ?? "";
            lblNewRoomType.Text = row.Cells["RoomTypeName"].Value?.ToString() ?? "";
            lblNewRate.Text = $"₱{Convert.ToDecimal(row.Cells["PricePerNight"].Value):N2}/night";

            CalculateTransferCost();
        }

        private void CalculateTransferCost()
        {
            if (string.IsNullOrEmpty(lblCurrentRate.Text) || string.IsNullOrEmpty(lblNewRate.Text))
                return;

            decimal oldRate = decimal.Parse(lblCurrentRate.Text.Replace("₱", "").Replace("/night", "").Replace(",", ""));
            decimal newRate = decimal.Parse(lblNewRate.Text.Replace("₱", "").Replace("/night", "").Replace(",", ""));
            int remainingNights = int.Parse(lblRemainingNights.Text.Replace(" nights", ""));

            decimal priceDifference = newRate - oldRate;
            decimal totalAdjustment = priceDifference * remainingNights;

            string transferType = _controller.DetermineTransferType(oldRate, newRate);

            lblTransferType.Text = transferType;
            lblPriceDifference.Text = $"₱{Math.Abs(priceDifference):N2}/night";

            if (transferType == "Upgrade")
            {
                lblTotalAdjustment.Text = $"+₱{totalAdjustment:N2}";
                lblTotalAdjustment.ForeColor = Color.Red;
                lblTransferType.ForeColor = Color.Blue;
                lblPriceDifference.ForeColor = Color.Red;
                chkApplyDowngradeCredit.Visible = false;
            }
            else if (transferType == "Downgrade")
            {
                lblTotalAdjustment.Text = $"-₱{Math.Abs(totalAdjustment):N2}";
                lblTotalAdjustment.ForeColor = Color.Green;
                lblTransferType.ForeColor = Color.Green;
                lblPriceDifference.ForeColor = Color.Green;
                chkApplyDowngradeCredit.Visible = true;
                chkApplyDowngradeCredit.Checked = true;
            }
            else // Lateral
            {
                lblTotalAdjustment.Text = "No cost change";
                lblTotalAdjustment.ForeColor = Color.Black;
                lblTransferType.ForeColor = Color.Black;
                lblPriceDifference.ForeColor = Color.Black;
                chkApplyDowngradeCredit.Visible = false;
            }

            grpBillingAdjustment.Visible = true;
        }

        private async void btnTransfer_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedReservationId == 0)
                {
                    MessageBox.Show("Please select a reservation to transfer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvAvailableRooms.CurrentRow == null)
                {
                    MessageBox.Show("Please select a new room.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbReason.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a reason for transfer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbReason.Focus();
                    return;
                }

                string confirmMessage = $"Transfer Confirmation:\n\n" +
                    $"Guest: {lblCurrentGuest.Text}\n" +
                    $"From: Room {lblCurrentRoom.Text} ({lblCurrentRoomType.Text})\n" +
                    $"To: Room {lblNewRoom.Text} ({lblNewRoomType.Text})\n" +
                    $"Transfer Type: {lblTransferType.Text}\n" +
                    $"Billing Adjustment: {lblTotalAdjustment.Text}\n" +
                    $"Reason: {cmbReason.Text}\n\n" +
                    $"Proceed with room transfer?";

                DialogResult result = MessageBox.Show(confirmMessage, "Confirm Transfer", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                this.Cursor = Cursors.WaitCursor;

                DataGridViewRow newRoomRow = dgvAvailableRooms.CurrentRow;
                //DataGridViewRow currentReservationRow = dgvCurrentReservations.CurrentRow;
                DataRow row = _currentReservation.Rows[0];

                decimal oldRate = decimal.Parse(lblCurrentRate.Text.Replace("₱", "").Replace("/night", "").Replace(",", ""));
                decimal newRate = decimal.Parse(lblNewRate.Text.Replace("₱", "").Replace("/night", "").Replace(",", ""));
                int remainingNights = int.Parse(lblRemainingNights.Text.Replace(" nights", ""));

                RoomTransferModel transfer = new RoomTransferModel
                {
                    ReservationId = _selectedReservationId,
                    GuestId = Convert.ToInt32(row["GuestID"]),
                    OldRoomId = _currentRoomId,
                    NewRoomId = Convert.ToInt32(newRoomRow.Cells["RoomID"].Value),
                    OldRoomNumber = lblCurrentRoom.Text,
                    NewRoomNumber = lblNewRoom.Text,
                    OldRoomType = lblCurrentRoomType.Text,
                    NewRoomType = lblNewRoomType.Text,
                    OldRoomRate = oldRate,
                    NewRoomRate = newRate,
                    RemainingNights = remainingNights,
                    PriceDifference = newRate - oldRate,
                    TransferType = lblTransferType.Text,
                    Reason = cmbReason.Text,
                    TransferDate = DateTime.Now,
                    TransferredBy = SessionManager.CurrentUser.userId
                };

                bool applyDowngradeCredit = chkApplyDowngradeCredit.Visible && chkApplyDowngradeCredit.Checked;

                int transferResult = await _controller.ProcessRoomTransfer(transfer, applyDowngradeCredit);

                if (transferResult == 1)
                {
                    MessageBox.Show($"Room transfer completed successfully!\n\n" +
                        $"Guest {lblCurrentGuest.Text} has been moved from Room {lblCurrentRoom.Text} to Room {lblNewRoom.Text}.",
                        "Transfer Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else MessageBox.Show("Room transfer failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error during room transfer: {ex.Message}");
                MessageBox.Show($"An error occurred during room transfer:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { this.Cursor = Cursors.Default; }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ClearTransferDetails()
        {
            lblCurrentGuest.Text = "-";
            lblCurrentRoom.Text = "-";
            lblCurrentRoomType.Text = "-";
            lblCurrentRate.Text = "-";
            lblRemainingNights.Text = "-";
            lblNewRoom.Text = "-";
            lblNewRoomType.Text = "-";
            lblNewRate.Text = "-";
            lblTransferType.Text = "-";
            lblPriceDifference.Text = "-";
            lblTotalAdjustment.Text = "-";
            cmbReason.SelectedIndex = -1;
            grpTransferDetails.Enabled = false;
            grpBillingAdjustment.Visible = false;
            chkApplyDowngradeCredit.Visible = false;
        }
    }
}