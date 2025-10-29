using HotelMaster_Pro.Common.Utilities;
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
        public FormMain()
        {
            InitializeComponent();
            footer.Values.Description = string.Empty;
            this.Resize += new EventHandler(FormDashboard_Resize);
        }
        private void FormDashboard_Load(object sender, EventArgs e)
        {
            tmp.Start();
            refreshToolStripMenuItem.Visible = true;
            footer.Values.Description = $"Welcome, {SessionManager.CurrentUser.fullname}!";
            this.Text = $"HotelMaster Pro - Dashboard ({SessionManager.CurrentUser.role})";
            SetUpPermissions();
            OpenChildForm(new FormDashboardStats());
        }
        
        private void SetUpPermissions()
        {
            btnGuestManagement.Enabled = SessionManager.HasPermission("ManageGuests");
            btnRoomManagement.Enabled = SessionManager.HasPermission("ManageRooms");
            btnReservation.Enabled = SessionManager.HasPermission("ManageReservations");
            btnInAndOut.Enabled = SessionManager.HasPermission("CheckInOut");
            btnBilling.Enabled = SessionManager.HasPermission("ViewBilling");
            btnServices.Enabled = SessionManager.HasPermission("AddServices");
            archiveToolStripMenuItem.Enabled = SessionManager.HasPermission("ViewArchives");
            addUserToolStripMenuItem.Enabled = SessionManager.HasPermission("ManageUsers");

            btnGuestManagement.Visible = SessionManager.HasPermission("ManageGuests");
            btnRoomManagement.Visible = SessionManager.HasPermission("ManageRooms");
            btnReservation.Visible = SessionManager.HasPermission("ManageReservations");
            btnInAndOut.Visible = SessionManager.HasPermission("CheckInOut");
            btnBilling.Visible = SessionManager.HasPermission("ViewBilling");
            btnServices.Visible = SessionManager.HasPermission("AddServices");
            archiveToolStripMenuItem.Visible = SessionManager.HasPermission("ViewArchives");
            addUserToolStripMenuItem.Visible = SessionManager.HasPermission("ManageUsers");
        }
        private void FormDashboard_Resize(object sender, EventArgs e) { if (this.WindowState != FormWindowState.Maximized) this.WindowState = FormWindowState.Maximized; }

        private void OpenChildForm(KryptonForm childForm)
        {
            if (currentForm != null) currentForm.Close();

            refreshToolStripMenuItem.Visible = !(currentForm is FormDashboardStats);
            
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

        private void archiveToolStripMenuItem_Click(object sender, EventArgs e)
        {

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
        private async Task OpenReservationForm()
        {
            using (FormReservation reservation = new FormReservation())
            {
                reservation.ShowDialog();
                //await LoadDashboardStats();
            }
        }
        private async Task OpenCheckInAndOutForm()
        {
            using (FormCheckInOut checkInAndOut = new FormCheckInOut())
            {
                checkInAndOut.ShowDialog();
                //await LoadDashboardStats();
            }
        }
        private async Task OpenBillingForm()
        {
            using (FormBillingPayments billing = new FormBillingPayments())
            {
                billing.ShowDialog();
                //await LoadDashboardStats();
            }
        }
        private async Task OpenServicesForm()
        {
            using (FormServices services = new FormServices())
            {
                services.ShowDialog();
               // await LoadDashboardStats();
            }
        }
        #endregion

        #region Button Click Events
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormDashboardStats());
        }
        private void btnGuestManagement_Click(object sender, EventArgs e)
        {
            OpenGuestManagementForm();
        }
        private void btnRoomManagement_Click(object sender, EventArgs e)
        {
            OpenRoomManagementForm();
        }

        private async void btnReservation_Click(object sender, EventArgs e)
        {
            await OpenReservationForm();
        }

        private async void btnInAndOut_Click(object sender, EventArgs e)
        {
            await OpenCheckInAndOutForm();
        }

        private async void btnBilling_Click(object sender, EventArgs e)
        {
            await OpenBillingForm();
        }

        private async void btnServices_Click(object sender, EventArgs e)
        {
            await OpenServicesForm();
        }
        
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
    }
}
