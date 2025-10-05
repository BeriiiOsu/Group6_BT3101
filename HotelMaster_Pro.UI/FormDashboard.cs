using HotelMaster_Pro.UI.Utils;
using Krypton.Toolkit;
using System;
using System.Text;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormDashboard : KryptonForm
    {
        public FormDashboard()
        {
            InitializeComponent();
            footer.Values.Description = string.Empty;
        }

        private void Dashboard_Shown(object sender, EventArgs e)
        {
            tmp.Start();
            ShowLoginForm(false);
        }
        private void ShowLoginForm(bool state)
        {
            using (FormLogin login = new FormLogin())
            {
                if (state)
                {
                    this.Text = "HotelMaster Pro - Dashboard";
                    footer.Values.Description = string.Empty;
                    CheckFormLogin(login);
                }
                else
                    CheckFormLogin(login);
            }
        }
        private void CheckFormLogin(FormLogin login)
        {
            login.ShowDialog();
            if (login.currentUser != null)
            {
                footer.Values.Description = $"Welcome, {login.currentUser.fullname}!";
                this.Text = $"HotelMaster Pro - Dashboard ({login.currentUser.role})";
            }
            else
                Application.Exit();
        }
        private void tmp_Tick(object sender, EventArgs e)
        {
            tmp.Stop();
            footer.Values.Heading = $"{DateTime.Now:dddd, dd MMMM yyyy, hh:mm-ss tt}";
            tmp.Start();
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) { Application.Exit(); }
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ShowLoginForm(true);
        }

        private void FormDashboard_Load(object sender, EventArgs e) { LoadDashboardStats(); }

        private async void LoadDashboardStats()
        {
            using (var dbUtil = new DatabaseUtil())
            {
                await dbUtil.OpenConnectionAsync();

                var queryGuest = new StringBuilder();
                queryGuest.Append("SELECT COUNT(*) FROM Guests");
                object totalGuests = await dbUtil.ExecuteScalarAsync(queryGuest.ToString());
                lblTotalGuest.Text =  totalGuests.ToString() ?? "0";
            }
        }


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
    }
}
