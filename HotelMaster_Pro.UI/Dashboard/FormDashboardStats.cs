using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormDashboardStats : KryptonForm
    {
        public FormDashboardStats()
        {
            InitializeComponent();
        }

        private void FormDashboardStats_Load(object sender, EventArgs e)
        {
            DashboardStatsStartUp();
        }

        internal async Task LoadDashboardStats()
        {
            this.Cursor = Cursors.WaitCursor;
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();

                //Guests Count
                var queryGuest = new StringBuilder();
                queryGuest.Append("SELECT COUNT(*) FROM Guests");
                object totalGuests = await dbUtil.ExecuteScalarAsync(queryGuest.ToString());
                lblTotalGuest.Text = totalGuests.ToString() ?? "0";

                //Room Availability Count
                var queryRooms = new StringBuilder();
                queryRooms.Append("SELECT * FROM Rooms WHERE Status = 'Available'");
                var availableRoomsTable = await dbUtil.ExecuteQueryAsync(queryRooms.ToString());

                dgvAvailableRooms.DataSource = availableRoomsTable;
                Functions.AutoSizeColumnToFit(dgvAvailableRooms);
                SetUpAvailableRooms();
            }
            this.Cursor = Cursors.Default;
        }

        private void SetUpAvailableRooms()
        {
            dgvAvailableRooms.ReadOnly = true;
            dgvAvailableRooms.AllowUserToAddRows = false;
            if (dgvAvailableRooms.Columns.Count > 0)
            {
                dgvAvailableRooms.Columns["RoomID"].Visible = false;
                dgvAvailableRooms.Columns["RoomTypeID"].Visible = false;
                dgvAvailableRooms.Columns["RoomNumber"].HeaderText = "Room Number";
                dgvAvailableRooms.Columns["Status"].HeaderText = "Room Status";
            }
            Functions.RoomDataGridViewColorSetter(dgvAvailableRooms);
        }

        private async void refreshTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                refreshTimer.Stop();
                await LoadDashboardStats();
            }
            finally { refreshTimer.Start(); }
        }
        private async void DashboardStatsStartUp()
        {
            await LoadDashboardStats();
            refreshTimer.Start();
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Accessed main dashboard");
        }
    }
}
