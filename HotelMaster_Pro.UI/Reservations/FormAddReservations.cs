using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Reservations
{
    public partial class FormAddReservations : KryptonForm
    {
        private readonly string[] status = new string[] { "Pending", "Confirmed", "Checked-In", "Checked-Out", "Cancelled" };
        public int selectedReservationId { get; set; }
        public DataGridViewRow selectedReservationRow { get; set; }
        private DataTable roomsTable;
        private int selectedGuestId = 0;
        private bool isUpdating = false;
        public int NewReservationId { get; set; }
        public FormAddReservations()
        {
            InitializeComponent();
        }

        private async void FormEditReservations_Load(object sender, EventArgs e)
        {
            lblHeader.Text = "Add Reservation";
            LoadDates();
            dtpCheckIn.MinDate = DateTime.Now;
            await LoadGuest();
            await ReservationDetails();            
        }

        private void LoadDates()
        {
            dtpCheckIn.MinDate = DateTime.Now.Date;
            DateTime defaultCheckIn = DateTime.Now.Date.AddHours(14);
            DateTime defaultCheckOut = DateTime.Now.Date.AddDays(1).AddHours(11);
            isUpdating = true;
            dtpCheckIn.Value = defaultCheckIn;
            dtpCheckOut.Value = defaultCheckOut;
            isUpdating = false;
        }

        private async void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            if (isUpdating) return;

            DateTime currentCheckIn = dtpCheckIn.Value;
            DateTime adjustedCheckIn = currentCheckIn;

            if (currentCheckIn.Hour < 12)
                adjustedCheckIn = new DateTime(currentCheckIn.Year, currentCheckIn.Month, currentCheckIn.Day, 12, 0, 0);
            
            else if (currentCheckIn.Hour >= 14 && currentCheckIn.Minute > 0 || currentCheckIn.Hour > 14)
                adjustedCheckIn = new DateTime(currentCheckIn.Year, currentCheckIn.Month, currentCheckIn.Day, 14, 0, 0);
            

            if (dtpCheckIn.Value != adjustedCheckIn)
            {
                isUpdating = true;
                dtpCheckIn.Value = adjustedCheckIn;
                isUpdating = false;
            }
            dtpCheckOut.MinDate = dtpCheckIn.Value.Date.AddDays(1);

            await ReservationDetails();
        }
        private async void dtpCheckOut_ValueChanged(object sender, EventArgs e) 
        {
            if (isUpdating) return;

            DateTime currentCheckOut = dtpCheckOut.Value;

            if ((currentCheckOut.Hour == 11 && currentCheckOut.Minute > 0) || currentCheckOut.Hour > 11)
            {
                isUpdating = true;
                dtpCheckOut.Value = new DateTime(currentCheckOut.Year, currentCheckOut.Month, currentCheckOut.Day, 11, 0, 0);
                isUpdating = false;
            }

            await ReservationDetails();
        }
        private async void cbRoom_SelectedIndexChangedAsync(object sender, EventArgs e) { await UpdateRoomInfo(); }
        private void dgvGuestView_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView dgv = sender as KryptonDataGridView;
            if (dgv.Rows.Count > 0 && e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv.Rows[e.RowIndex];
                lblGuestName.Text = $"{row.Cells["FirstName"].Value} {row.Cells["LastName"].Value}";
                selectedGuestId = Convert.ToInt32(row.Cells["GuestID"].Value);
            }
        }
        private async Task ReservationDetails()
        {
            ReservationController reservationController = new ReservationController();
            cbStatus.Items.Clear();
            cbStatus.Enabled = false;
            cbStatus.Items.AddRange(status);
            cbStatus.SelectedIndex = 0;
            roomsTable = await reservationController.GetAvailableRooms(dtpCheckIn.Value, dtpCheckOut.Value);

            if (roomsTable != null && roomsTable.Rows.Count > 0)
            {
                cbRoom.DataSource = roomsTable;
                cbRoom.DisplayMember = "RoomNumber";
                cbRoom.ValueMember = "RoomID";
                cbRoom.SelectedIndex = -1;

                await Logs.LogInformationAsync($"Loaded {roomsTable.Rows.Count} total available rooms");
            }
            else
            {
                cbRoom.DataSource = null;
                lblRoomType.Text = "-";
                lblRate.Text = "-";
                lblTotal.Text = "₱0.00";
                await Logs.LogWarningAsync("No rooms found in database");
            }
        }
        private async void btnSelectRoom_Click(object sender, EventArgs e)
        {
            if (dtpCheckIn.Value >= dtpCheckOut.Value)
            {
                MessageBox.Show("Check-out date must be after check-in date.",
                    "Invalid Dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FormSelectRoomReservation fsrr = new FormSelectRoomReservation();

            fsrr.CheckInDate = dtpCheckIn.Value;
            fsrr.CheckOutDate = dtpCheckOut.Value;

            if (fsrr.ShowDialog() == DialogResult.OK && fsrr.SelectedRoomId > 0)
            {
                cbRoom.SelectedValue = fsrr.SelectedRoomId;

                await UpdateRoomInfo();

                await Logs.LogInformationAsync($"Room {fsrr.SelectedRoomNumber} (ID: {fsrr.SelectedRoomId}) selected via dialog");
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
                        string roomType = selectedRow["RoomTypeName"]?.ToString() ?? "-";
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
            lblRoomType.Text = "-";
            lblRate.Text = "-";
            lblTotal.Text = "₱0.00";
        }
        private async Task LoadGuest()
        {
            ReservationController reservationController = new ReservationController();
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearchGuest.Text))
                    dgvGuestView.DataSource  = await reservationController.GetAllGuest();
                else
                    dgvGuestView.DataSource  = await reservationController.SearchGuest(txtSearchGuest.Text);

                SetupGuestDataGridView();
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading guest data, Error: {ex.Message}");
                MessageBox.Show($"An Error Occured: {ex.Message}");
                return;
            }
        }
        private void SetupGuestDataGridView()
        {
            dgvGuestView.ReadOnly = true;
            dgvGuestView.AllowUserToAddRows = false;
            dgvGuestView.MultiSelect = false;
            if (dgvGuestView.Columns.Count > 0)
            {
                dgvGuestView.Columns["GuestID"].Visible = false;
                dgvGuestView.Columns["FirstName"].HeaderText = "First Name";
                dgvGuestView.Columns["LastName"].HeaderText = "Last Name";
                dgvGuestView.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                dgvGuestView.Columns["DateOfBirth"].DefaultCellStyle.Format = "MMMM dd, yyyy";

                dgvGuestView.Columns["Phone"].HeaderText = "Phone Number";
                dgvGuestView.Columns["Email"].HeaderText = "Email Address";
                Functions.AutoSizeColumnToFit(dgvGuestView);
            }
        }

        private async void txtSearchGuest_TextChanged(object sender, EventArgs e) { await LoadGuest(); }

        private void btnCancel_Click(object sender, EventArgs e) { this.Close(); }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ReservationController reservationController = new ReservationController();
                if (!reservationController.ValidatedReservation(lblGuestName.Text, cbRoom.Text)) return;
                    ReservationModel rm = new ReservationModel()
                    {
                        GuestId = selectedGuestId,
                        RoomId = int.Parse(cbRoom.SelectedValue.ToString()),
                        CheckInDate = dtpCheckIn.Value,
                        CheckOutDate = dtpCheckOut.Value,
                        CreatedBy = SessionManager.CurrentUser.userId
                    };
                NewReservationId = await reservationController.SaveReservationDetails(rm, lblGuestName.Text);
                this.DialogResult = DialogResult.OK;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                await Logs.LogErrorAsync($"Error adding reservation: {ex.Message}");
            }
        }

        
    }
}
