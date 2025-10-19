using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.UI.Utils;
using Krypton.Toolkit;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormDashboard : KryptonForm
    {
        public FormDashboard()
        {
            InitializeComponent();
            footer.Values.Description = string.Empty;
            this.Resize += new EventHandler(FormDashboard_Resize);
        }
        private async void FormDashboard_Load(object sender, EventArgs e)
        {
            footer.Values.Description = $"Welcome, {SessionManager.CurrentUser.fullname}!";
            this.Text = $"HotelMaster Pro - Dashboard ({SessionManager.CurrentUser.role})";
            await StartUp();
        }
        private async Task StartUp()
        {
            SetUpPermissions();
            await LoadDashboardStats();
            tmp.Start();
            refreshTimer.Start();
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Accessed main dashboard");
        }
        private async Task LoadDashboardStats()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();

                var queryGuest = new StringBuilder();
                queryGuest.Append("SELECT COUNT(*) FROM Guests");
                object totalGuests = await dbUtil.ExecuteScalarAsync(queryGuest.ToString());
                lblTotalGuest.Text = totalGuests.ToString() ?? "0";
            }
        }

        private void SetUpPermissions()
        {
            btnGuestManagement.Enabled = SessionManager.HasPermission("ManageGuests");
            btnRoomManagement.Enabled = SessionManager.HasPermission("ManageRooms");
            btnReservation.Enabled = SessionManager.HasPermission("ManageReservations");
            btnInAndOut.Enabled = SessionManager.HasPermission("CheckInOut");
            btnBilling.Enabled = SessionManager.HasPermission("ViewBilling");
            btnServices.Enabled = SessionManager.HasPermission("AddServices");

            btnGuestManagement.Visible = SessionManager.HasPermission("ManageGuests");
            btnRoomManagement.Visible = SessionManager.HasPermission("ManageRooms");
            btnReservation.Visible = SessionManager.HasPermission("ManageReservations");
            btnInAndOut.Visible = SessionManager.HasPermission("CheckInOut");
            btnBilling.Visible = SessionManager.HasPermission("ViewBilling");
            btnServices.Visible = SessionManager.HasPermission("AddServices");
        }

        private void FormDashboard_Resize(object sender, EventArgs e) { if (this.WindowState != FormWindowState.Maximized) this.WindowState = FormWindowState.Maximized; }


        #region Timers
        private void tmp_Tick(object sender, EventArgs e)
        {
            tmp.Stop();
            footer.Values.Heading = $"{DateTime.Now:dddd, dd MMMM yyyy, hh:mm:ss tt}";
            this.TextExtra = $"Session: {SessionManager.GetSessionDuration()}";
            tmp.Start();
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
        #endregion

        #region Menu Strip Events
        private async void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await SessionManager.EndSession();
                Application.Exit();
            }
        }
        private async void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await SessionManager.EndSession();
                this.Close();
            }

        }
        private async void refreshToolStripMenuItem_Click(object sender, EventArgs e) { await LoadDashboardStats(); }
        #endregion

        #region Open Forms Methods
        private void OpenGuestManagementForm()
        {
            using (FormGuestManagement guestManagement = new FormGuestManagement())
            {
                guestManagement.ShowDialog();
            }
        }
        private void OpenRoomManagementForm()
        {
            using (FormRoomManagement roomManagement = new FormRoomManagement())
            {
                roomManagement.ShowDialog();
            }
        }
        private void OpenReservationForm()
        {
            using (FormReservation reservation = new FormReservation())
            {
                reservation.ShowDialog();
            }
        }
        private void OpenCheckInAndOutForm()
        {
            using (FormCheckInOut checkInAndOut = new FormCheckInOut())
            {
                checkInAndOut.ShowDialog();
            }
        }
        private void OpenBillingForm()
        {
            using (FormBillingPayments billing = new FormBillingPayments())
            {
                billing.ShowDialog();
            }
        }
        private void OpenServicesForm()
        {
            using (FormServices services = new FormServices())
            {
                services.ShowDialog();
            }
        }
        #endregion

        #region Button Click Events
        private void btnGuestManagement_Click(object sender, EventArgs e)
        {
            OpenGuestManagementForm();
        }
        private void btnRoomManagement_Click(object sender, EventArgs e)
        {
            OpenRoomManagementForm();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            OpenReservationForm();
        }

        private void btnInAndOut_Click(object sender, EventArgs e)
        {
            OpenCheckInAndOutForm();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            OpenServicesForm();
        }

        #endregion

        protected override void WndProc(ref Message m)
        {
            if (Functions.HandleWndProc(ref m)) return;
            base.WndProc(ref m);
        }
    }
}
