using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormDashboardStats : KryptonForm
    {
        private Dictionary<DateTime, List<string>> dateRoomInfo;
        public FormDashboardStats()
        {
            InitializeComponent();
        }

        private void FormDashboardStats_Load(object sender, EventArgs e)
        {
            DashboardStatsStartUp();
        }

        public async Task LoadDashboardStats()
        {
            this.Cursor = Cursors.WaitCursor;

            DashboardController dc = new DashboardController();

            //Guests Count
            lblTotalGuest.Text = (await dc.GetGuestCount()).ToString();

            // Pending Reservations Count
            lblPendingReservations.Text = (await dc.GetPendingReservationsCount()).ToString();

            // Today's Check-ins
            lblTodayCheckIn.Text = (await dc.GetTodayCheckInsCount()).ToString();

            // Today's Check-outs
            lblTodayCheckOut.Text = (await dc.GetTodayCheckOutsCount()).ToString();

            //Room Availability Count - Load for today's date initially
            await LoadAvailableRoomsForDate(DateTime.Today);

            // Load Recent Reservations
            await LoadRecentReservations();

            // Load Calendar with Occupied Rooms
            await LoadReservationCalendar();
            this.Cursor = Cursors.Default;
        }

        private async Task LoadReservationCalendar()
        {
            try
            {
                DashboardController dc = new DashboardController();

                DataTable reservations = await dc.LoadReservationCalendar();

                cdOccupiedRooms.BoldedDates = null;
                List<DateTime> boldDates = new List<DateTime>();
                dateRoomInfo = new Dictionary<DateTime, List<string>>();

                foreach (DataRow row in reservations.Rows)
                {
                    DateTime checkIn = Convert.ToDateTime(row["CheckInDate"]);
                    DateTime checkOut = Convert.ToDateTime(row["CheckOutDate"]);
                    string roomNumber = row["RoomNumber"].ToString();
                    string guestName = row["GuestName"].ToString();
                    string status = row["Status"].ToString();

                    for (DateTime date = checkIn.Date; date <= checkOut.Date; date = date.AddDays(1))
                    {
                        if (!boldDates.Contains(date))
                            boldDates.Add(date);

                        if (!dateRoomInfo.ContainsKey(date))
                            dateRoomInfo[date] = new List<string>();

                        dateRoomInfo[date].Add($"Room {roomNumber} - {guestName} ({status})");
                    }
                }
                cdOccupiedRooms.BoldedDates = boldDates.ToArray();
                await LoadOccupiedRoomsForDate(DateTime.Today); 
                await LoadAvailableRoomsForDate(DateTime.Today);

                await Logs.LogInformationAsync($"Loaded {reservations.Rows.Count} reservations into calendar");
            }
            catch (Exception ex) { await Logs.LogErrorAsync($"Error loading reservation calendar: {ex.Message}"); }

        }
        private async Task LoadOccupiedRoomsForDate(DateTime selectedDate)
        {
            DashboardController dc = new DashboardController();
            DataTable occupiedRooms = await dc.LoadOccupiedRoomsForDate(selectedDate);

            dgvOccupiedRooms.DataSource = occupiedRooms;

            lblSelectedDate.Text = $"Occupancy for {selectedDate:MMMM dd, yyyy}";
            lblOccupancyCount.Text = $"{occupiedRooms.Rows.Count} room(s) occupied";
            SetupOccupiedRoomsGrid();
        }
        private void SetupOccupiedRoomsGrid()
        {
            dgvOccupiedRooms.ReadOnly = true;
            dgvOccupiedRooms.AllowUserToAddRows = false;
            if (dgvOccupiedRooms.Columns.Count > 0)
            {
                dgvOccupiedRooms.Columns["ReservationID"].Visible = false;
                dgvOccupiedRooms.Columns["RoomNumber"].HeaderText = "Room #";
                dgvOccupiedRooms.Columns["RoomTypeName"].HeaderText = "Type";
                dgvOccupiedRooms.Columns["GuestName"].HeaderText = "Guest";
                dgvOccupiedRooms.Columns["Status"].HeaderText = "Status";
                dgvOccupiedRooms.Columns["CheckInDate"].HeaderText = "Check In";
                dgvOccupiedRooms.Columns["CheckInDate"].DefaultCellStyle.Format = "MMM dd";
                dgvOccupiedRooms.Columns["CheckOutDate"].HeaderText = "Check Out";
                dgvOccupiedRooms.Columns["CheckOutDate"].DefaultCellStyle.Format = "MMM dd";
                dgvOccupiedRooms.Columns["Nights"].HeaderText = "Nights";

                Functions.OccupiedRoomsGridColorSetter(dgvOccupiedRooms);
                Functions.AutoSizeColumnToFitEqually(dgvOccupiedRooms);
            }
        }
        private async Task LoadRecentReservations()
        {
            DashboardController dc = new DashboardController();
            dgvRecentReservations.DataSource = await dc.LoadRecentReservations();
            SetupRecentReservationsGrid();
        }
        private void SetupRecentReservationsGrid()
        {
            dgvRecentReservations.ReadOnly = true;
            dgvRecentReservations.AllowUserToAddRows = false;
            if (dgvRecentReservations.Columns.Count > 0)
            {
                //dgvRecentReservations.Columns["ReservationID"].HeaderText = "ID";
                dgvRecentReservations.Columns["ReservationID"].Visible = false;
                dgvRecentReservations.Columns["GuestName"].HeaderText = "Guest Name";
                dgvRecentReservations.Columns["RoomNumber"].HeaderText = "Room";
                dgvRecentReservations.Columns["RoomTypeName"].HeaderText = "Room Type";
                dgvRecentReservations.Columns["CheckInDate"].HeaderText = "Check In";
                dgvRecentReservations.Columns["CheckInDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                dgvRecentReservations.Columns["CheckOutDate"].HeaderText = "Check Out";
                dgvRecentReservations.Columns["CheckOutDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                dgvRecentReservations.Columns["Status"].HeaderText = "Status";
                dgvRecentReservations.Columns["Nights"].HeaderText = "Nights";

                Functions.ReservationDataGridViewColorSetter(dgvRecentReservations);
                Functions.AutoSizeColumnToFitEqually(dgvRecentReservations);
            }
        }
        private void SetUpAvailableRooms()
        {
            dgvAvailableRooms.ReadOnly = true;
            dgvAvailableRooms.AllowUserToAddRows = false;
            if (dgvAvailableRooms.Columns.Count > 0)
            {
                dgvAvailableRooms.Columns["RoomID"].Visible = false;
                //dgvAvailableRooms.Columns["RoomTypeID"].Visible = false;
                dgvAvailableRooms.Columns["RoomNumber"].HeaderText = "Room Number";
                dgvAvailableRooms.Columns["RoomTypeName"].HeaderText = "Room Type";

                //dgvAvailableRooms.Columns["Description"].HeaderText = "Room Description";
                dgvAvailableRooms.Columns["Description"].Visible = false;

                dgvAvailableRooms.Columns["PricePerNight"].HeaderText = "Price Per Night";
                dgvAvailableRooms.Columns["PricePerNight"].DefaultCellStyle.Format = "C2";
                dgvAvailableRooms.Columns["PricePerNight"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");

                dgvAvailableRooms.Columns["MaxOccupancy"].HeaderText = "Max Occupancy";
                dgvAvailableRooms.Columns["NumberOfBeds"].HeaderText = "# Beds";
                dgvAvailableRooms.Columns["Status"].HeaderText = "Room Status";
            }
            Functions.RoomDataGridViewColorSetter(dgvAvailableRooms);
            Functions.AutoSizeColumnToFitEqually(dgvAvailableRooms);
        }
        private async Task LoadAvailableRoomsForDate(DateTime selectedDate)
        {
            try
            {
                DashboardController dc = new DashboardController();

                DataTable availableRooms = await dc.GetAvailableRoomsForDate(selectedDate);

                dgvAvailableRooms.DataSource = availableRooms;
                SetUpAvailableRooms();

                lblAvailableRoomsDate.Text = $"Available Rooms for {selectedDate:MMMM dd, yyyy}";
                lblAvailableRoomsCount.Text = $"{availableRooms.Rows.Count} room(s) available";

                await Logs.LogInformationAsync($"Loaded {availableRooms.Rows.Count} available rooms for {selectedDate:yyyy-MM-dd}");
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading available rooms for date: {ex.Message}");
                MessageBox.Show($"Error loading available rooms: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void refreshTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                refreshTimer.Stop();
                await LoadDashboardStats();
                await LoadReservationCalendar();
                await LoadRecentReservations();
            }
            finally { refreshTimer.Start(); }
        }
        private async void DashboardStatsStartUp()
        {
            await LoadDashboardStats();
            refreshTimer.Start();
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Accessed main dashboard");
        }

        private void dgvAvailableRooms_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.RoomDataGridViewColorSetter(dgvAvailableRooms); }

        private void dgvAvailableRooms_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e) { if (e.RowIndex > -1) e.ToolTipText = dgvAvailableRooms.Rows[e.RowIndex].Cells["Description"].Value.ToString(); }

        private async void cdOccupiedRooms_DateChanged(object sender, DateRangeEventArgs e) 
        {
            await LoadOccupiedRoomsForDate(e.Start.Date);
            await LoadAvailableRoomsForDate(e.Start.Date);
        }

        private void dgvRecentReservations_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.ReservationDataGridViewColorSetter(dgvRecentReservations); }

        private void dgvOccupiedRooms_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.OccupiedRoomsGridColorSetter(dgvOccupiedRooms); }
    }
}
