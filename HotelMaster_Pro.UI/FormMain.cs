using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.UI.Billing;
using HotelMaster_Pro.UI.CheckInAndOut;
using HotelMaster_Pro.UI.Reservations;
using HotelMaster_Pro.UI.User;
using Krypton.Toolkit;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI
{
    public partial class FormMain : KryptonForm
    {
        private KryptonForm currentForm = null;
        private bool isCheckInOutExpanded = false;
        private Timer subMenuAnimationTimer;
        private System.Threading.Timer _dailyAutomationTimer;
        public FormMain()
        {
            InitializeDailyAutomation();
            InitializeComponent();
            footer.Values.Description = string.Empty;
            this.Resize += new EventHandler(FormDashboard_Resize);
        }
        public void InitializeDailyAutomation()
        {
            DateTime now = DateTime.Now;
            DateTime nextRunTime = now.Date.AddHours(1);

            if (now > nextRunTime) nextRunTime = nextRunTime.AddDays(1);


            TimeSpan timeUntilFirstRun = nextRunTime - now;

            TimeSpan period = TimeSpan.FromHours(24);

            _dailyAutomationTimer = new System.Threading.Timer(
                async (state) => await RunDailyAutomation(),
                null,
                timeUntilFirstRun,
                period);

            Task.Run(async () => await RunDailyAutomation());
        }

        private async Task RunDailyAutomation()
        {
            try
            {
                ReservationController reservationController = new ReservationController();
                await reservationController.ApplyDailyOverdueCharges();

                await reservationController.ProcessCheckInStatusUpdates();

                await Logs.LogInformationAsync("Daily automation tasks completed successfully.");
            }
            catch (Exception ex) { await Logs.LogErrorAsync($"Daily automation failed: {ex.Message}"); }
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            tmp.Start();
            footer.Values.Description = $"Welcome, {SessionManager.CurrentUser.fullname}!";
            this.Text = $"HotelMaster Pro - Dashboard ({SessionManager.CurrentUser.role})";
            SetUpPermissions();
            SetUpButtons();
            OpenChildForm(new FormDashboardStats());
        }

        private void SetUpButtons()
        {
            btnInAndOut.Values.Text = "Check-In / Check-Out ▶";
            btnCheckIn.Visible = false;
            btnCheckIn.Height = 0;
            btnCheckOut.Visible = false;
            btnCheckOut.Height = 0;
        }

        private void SetUpPermissions()
        {
            btnGuestManagement.Enabled = SessionManager.HasPermission("ManageGuests");
            btnRoomManagement.Enabled = SessionManager.HasPermission("ManageRooms");
            btnReservation.Enabled = SessionManager.HasPermission("ManageReservations");
            btnInAndOut.Enabled = SessionManager.HasPermission("CheckInOut");
            btnBilling.Enabled = SessionManager.HasPermission("ViewBilling");
            btnServices.Enabled = SessionManager.HasPermission("AddServices");
            addUserToolStripMenuItem.Enabled = SessionManager.HasPermission("ManageUsers");

            btnGuestManagement.Visible = SessionManager.HasPermission("ManageGuests");
            btnRoomManagement.Visible = SessionManager.HasPermission("ManageRooms");
            btnReservation.Visible = SessionManager.HasPermission("ManageReservations");
            btnInAndOut.Visible = SessionManager.HasPermission("CheckInOut");
            btnBilling.Visible = SessionManager.HasPermission("ViewBilling");
            btnServices.Visible = SessionManager.HasPermission("AddServices");
            addUserToolStripMenuItem.Visible = SessionManager.HasPermission("ManageUsers");
        }
        private void FormDashboard_Resize(object sender, EventArgs e) { if (this.WindowState != FormWindowState.Maximized) this.WindowState = FormWindowState.Maximized; }

        private void OpenChildForm(KryptonForm childForm)
        {
            if (currentForm != null) currentForm.Close();
            
            currentForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.panelMain.Controls.Add(childForm);
            this.panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }


        #region Timers
        private void tmp_Tick(object sender, EventArgs e)
        {
            tmp.Stop();
            footer.Values.Heading = $"{DateTime.Now:dddd, dd MMMM yyyy, hh:mm:ss tt}";
            this.TextExtra = $"Session: {SessionManager.GetSessionDuration()}";
            tmp.Start();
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
        private async void refreshToolStripMenuItem_Click(object sender, EventArgs e) 
        { 
            FormDashboardStats dashboard = new FormDashboardStats();
            await dashboard.LoadDashboardStats();
        }
        #endregion

        #region Open Forms Methods
        private void OpenGuestManagementForm() 
        {
            btnGuestManagement.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            OpenChildForm(new FormGuestManagement());
            this.Cursor = Cursors.Default;
            btnGuestManagement.Enabled = true;
        }
        private void OpenRoomManagementForm() 
        {  
            btnRoomManagement.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            OpenChildForm(new FormRoomManagement()); 
            this.Cursor = Cursors.Default;
            btnRoomManagement.Enabled = true;
        }
        private void OpenReservationForm()
        {
            btnReservation.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            OpenChildForm(new FormReservation());
            this.Cursor = Cursors.Default;
            btnReservation.Enabled = true;
        }
        private void OpenCheckInForm()
        {
            btnCheckIn.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            OpenChildForm(new FormCheckIn());
            this.Cursor = Cursors.Default;
            btnCheckIn.Enabled = true;
        }
        private void OpenCheckOutForm()
        {
            btnCheckIn.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            OpenChildForm(new FormCheckOut());
            this.Cursor = Cursors.Default;
            btnCheckIn.Enabled = true;
        }
        private void OpenBillingForm()
        {
            btnBilling.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            OpenChildForm(new FormBillingPayments());
            this.Cursor = Cursors.Default;
            btnBilling.Enabled = true;
        }
        private void OpenServicesForm()
        {
            btnServices.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            OpenChildForm(new FormServices());
            this.Cursor = Cursors.Default;
            btnServices.Enabled = true;
        }

        public void OpenBillingFormWithReservationId(int reservationId)
        {
            btnBilling.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            OpenChildForm(new FormBillingPayments(reservationId));
            this.Cursor = Cursors.Default;
            btnBilling.Enabled = true;
        }
        #endregion

        #region Button Click Events
        private void btnDashboard_Click(object sender, EventArgs e) { OpenChildForm(new FormDashboardStats()); }
        private void btnGuestManagement_Click(object sender, EventArgs e) { OpenGuestManagementForm(); }
        private void btnRoomManagement_Click(object sender, EventArgs e) { OpenRoomManagementForm(); }
        private void btnReservation_Click(object sender, EventArgs e) { OpenReservationForm(); }
        private void btnInAndOut_Click(object sender, EventArgs e)  { AnimateDropButton(); }

        private void btnCheckIn_Click(object sender, EventArgs e) { OpenCheckInForm(); }
        private void btnCheckOut_Click(object sender, EventArgs e) { OpenCheckOutForm(); }

        private void btnBilling_Click(object sender, EventArgs e) { OpenBillingForm(); }

        private void btnServices_Click(object sender, EventArgs e) { OpenServicesForm(); }
        
        #endregion

        protected override void WndProc(ref Message m)
        {
            if (Functions.HandleWndProc(ref m)) return;
            base.WndProc(ref m);    
        }

        private void addUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormManageUser formManageUser = new FormManageUser();
            formManageUser.ShowDialog();
        }

        private void AnimateDropButton()
        {
            isCheckInOutExpanded = !isCheckInOutExpanded;
            btnInAndOut.Values.Text = isCheckInOutExpanded ? "Check-In / Check-Out ▼" : "Check-In / Check-Out ▶";

            if (subMenuAnimationTimer != null && subMenuAnimationTimer.Enabled)
            {
                subMenuAnimationTimer.Stop();
                subMenuAnimationTimer.Dispose();
            }

            subMenuAnimationTimer = new Timer();
            subMenuAnimationTimer.Interval = 10; // smooth animation (10ms interval)

            const int targetHeight = 45; // target height for sub-buttons
            const int animationStep = 5; // pixels to change per tick

            subMenuAnimationTimer.Tick += (s, args) =>
            {
                if (isCheckInOutExpanded)
                {
                    // expanding animation
                    if (btnCheckIn.Height < targetHeight)
                    {
                        // make buttons visible
                        btnCheckIn.Visible = true;
                        btnCheckOut.Visible = true;

                        // Increase height
                        int newHeight = Math.Min(btnCheckIn.Height + animationStep, targetHeight);
                        btnCheckIn.Height = newHeight;
                        btnCheckOut.Height = newHeight;

                        // update layout
                        flowLayoutPanel1.PerformLayout();
                    }
                    else
                    {
                        // animation complete
                        btnCheckIn.Height = targetHeight;
                        btnCheckOut.Height = targetHeight;
                        subMenuAnimationTimer.Stop();
                        subMenuAnimationTimer.Dispose();
                    }
                }
                else
                {
                    // collapsing animation
                    if (btnCheckIn.Height > 0)
                    {
                        // decrease height
                        int newHeight = Math.Max(btnCheckIn.Height - animationStep, 0);
                        btnCheckIn.Height = newHeight;
                        btnCheckOut.Height = newHeight;

                        // update layout
                        flowLayoutPanel1.PerformLayout();
                    }
                    else
                    {
                        // hide buttons
                        btnCheckIn.Height = 0;
                        btnCheckOut.Height = 0;
                        btnCheckIn.Visible = false;
                        btnCheckOut.Visible = false;
                        subMenuAnimationTimer.Stop();
                        subMenuAnimationTimer.Dispose();
                    }
                }
            };

            subMenuAnimationTimer.Start();
        }
    }
}
