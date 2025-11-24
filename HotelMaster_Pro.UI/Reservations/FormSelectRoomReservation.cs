using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Reservations
{
    public partial class FormSelectRoomReservation : KryptonForm
    {
        public int SelectedRoomId { get; private set; } = 0;
        public string SelectedRoomNumber { get; private set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public FormSelectRoomReservation()
        {
            InitializeComponent();
        }

        private async void FormSelectRoomReservation_Load(object sender, EventArgs e)
        {
            await LoadAvailableRooms();
        }
        private async Task LoadAvailableRooms()
        {
            ReservationController reservationController = new ReservationController();
            lblAvailableRoomsCount.Text = "Loading...";
            lblAvailableRoomsDates.Text = $"Available Rooms for {CheckInDate:MMMM dd, yyyy hh:mm tt} to {CheckOutDate:MMMM dd, yyyy hh:mm tt}";
            try
            {
                DataTable roomsTable = await reservationController.GetAvailableRooms(CheckInDate, CheckOutDate);

                if (roomsTable != null && roomsTable.Rows.Count > 0)
                {
                    dgvRooms.DataSource = roomsTable;
                    SetupRoomDataGridView();

                    await Logs.LogInformationAsync($"Loaded {roomsTable.Rows.Count} available rooms for {CheckInDate:yyyy-MM-dd} to {CheckOutDate:yyyy-MM-dd}");
                }
                else
                {
                    dgvRooms.DataSource = null;
                    MessageBox.Show("No available rooms found for the selected dates.",
                        "No Rooms Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await Logs.LogWarningAsync("No available rooms found");
                }
                lblAvailableRoomsCount.Text = $"{dgvRooms.Rows.Count.ToString()}  room(s) available";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading available rooms: {ex.Message}");
                MessageBox.Show($"An error occurred while loading rooms: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SetupRoomDataGridView()
        {
            dgvRooms.ReadOnly = true;
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.MultiSelect = false;
            if (dgvRooms.Columns.Count > 0)
            {
                dgvRooms.Columns["RoomID"].Visible = false;
                dgvRooms.Columns["RoomNumber"].HeaderText = "Room Number";
                dgvRooms.Columns["RoomTypeName"].HeaderText = "Room Type";

                dgvRooms.Columns["PricePerNight"].HeaderText = "Price/Night";
                dgvRooms.Columns["PricePerNight"].DefaultCellStyle.Format = "C2";
                dgvRooms.Columns["PricePerNight"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");
                dgvRooms.Columns["MaxOccupancy"].HeaderText = "Max Guest";
                dgvRooms.Columns["NumberOfBeds"].HeaderText = "No. of Beds";

                //dgvRooms.Columns["PricePerNight"].HeaderText = "Price Per Night";
                //dgvRooms.Columns["PricePerNight"].DefaultCellStyle.Format = "₱#,##0.00";

                Functions.AutoSizeColumnToFit(dgvRooms);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvRooms.SelectedRows[0];
                SelectedRoomId = Convert.ToInt32(row.Cells["RoomID"].Value);
                SelectedRoomNumber = row.Cells["RoomNumber"].Value.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a room first.", "No Room Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void dgvRoom_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) btnSave_Click(sender, e); }
    }
}
