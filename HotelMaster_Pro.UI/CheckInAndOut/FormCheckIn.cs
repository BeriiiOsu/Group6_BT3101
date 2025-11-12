using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.UI.Billing;
using Krypton.Toolkit;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.CheckInAndOut
{
    public partial class FormCheckIn : KryptonForm
    {
        private int selectedReservationId = 0;
        public FormCheckIn()
        {
            InitializeComponent();
        }

        private async void FormCheckInOut_Load(object sender, EventArgs e)
        {
            await LoadCheckIns();
        }

        private async Task LoadCheckIns()
        {
            CheckInController checkInController = new CheckInController();
            if(string.IsNullOrWhiteSpace(txtSearch.Text)) dgvCheckInList.DataSource = await checkInController.GetAllCheckIns();
            else dgvCheckInList.DataSource = await checkInController.GetSearchCheckIns(txtSearch.Text);
            SetupCheckInGrid();

            lblTotalCheckIns.Text = $"Pending Check-ins: {dgvCheckInList.Rows.Count}";


            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Opened Check-In Management");

        }

        private void SetupCheckInGrid()
        {
            dgvCheckInList.ReadOnly = true;
            dgvCheckInList.AllowUserToAddRows = false;
            if (dgvCheckInList.Columns.Count > 0)
            {
                if (dgvCheckInList.Columns.Contains("ReservationID"))
                    dgvCheckInList.Columns["ReservationID"].Visible = false;
                if (dgvCheckInList.Columns.Contains("GuestName"))
                    dgvCheckInList.Columns["GuestName"].HeaderText = "Guest Name";
                if (dgvCheckInList.Columns.Contains("Phone"))
                    dgvCheckInList.Columns["Phone"].HeaderText = "Phone #";
                if (dgvCheckInList.Columns.Contains("RoomNumber"))
                    dgvCheckInList.Columns["RoomNumber"].HeaderText = "Room #";
                if (dgvCheckInList.Columns.Contains("RoomTypeName"))
                    dgvCheckInList.Columns["RoomTypeName"].HeaderText = "Room Type";
                if (dgvCheckInList.Columns.Contains("CheckInDate"))
                {
                    dgvCheckInList.Columns["CheckInDate"].HeaderText = "Check-In Date";
                    dgvCheckInList.Columns["CheckInDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                }
                if (dgvCheckInList.Columns.Contains("CheckOutDate"))
                {
                    dgvCheckInList.Columns["CheckOutDate"].HeaderText = "Check-Out Date";
                    dgvCheckInList.Columns["CheckOutDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                }
                if (dgvCheckInList.Columns.Contains("Nights"))
                    dgvCheckInList.Columns["Nights"].HeaderText = "Nights";
                if (dgvCheckInList.Columns.Contains("Status"))
                    dgvCheckInList.Columns["Status"].Visible = false;

                Functions.CheckInGridColorSetter(dgvCheckInList);
            }
        }

        private void dgvCheckInList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView dgv = sender as KryptonDataGridView;
            if(e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv.ClearSelection();
                dgv.Rows[e.RowIndex].Selected = true;

                selectedReservationId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ReservationID"].Value);
                cmsRightClick.Show(Cursor.Position);
            }
        }

        private void dgvCheckInList_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.CheckInGridColorSetter(dgvCheckInList); }

        private async void processToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckInController checkInController = new CheckInController();
            try
            {
                if (!checkInController.IsIdNotNull(selectedReservationId, dgvCheckInList.CurrentRow)) return;

                selectedReservationId = Convert.ToInt32(dgvCheckInList.CurrentRow.Cells["ReservationID"].Value);
                var guestName = dgvCheckInList.CurrentRow.Cells["GuestName"].Value.ToString();
                var roomNumber = dgvCheckInList.CurrentRow.Cells["RoomNumber"].Value.ToString();

                if(await checkInController.ProcessCheckIn(selectedReservationId, guestName, roomNumber))
                {
                    await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Checked in reservation #{selectedReservationId} - Guest: {guestName}, Room: {roomNumber}");
                    MessageBox.Show($"Check-in successful!\n\nGuest: {guestName}\nRoom: {roomNumber}", "Check-In Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                    await LoadCheckIns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing check-in for ReservationID {selectedReservationId}: {ex.Message}");
                await Logs.LogErrorAsync($"Error processing check-in for ReservationID {selectedReservationId}: {ex.Message}");
                return;
            }
        }

        private async void viewBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CheckInController checkInController = new CheckInController();
            try
            {
                if (!checkInController.ValidateRow(dgvCheckInList.CurrentRow)) return;

                //FormBillingPayments formBillingPayments = new FormBillingPayments(selectedReservationId);
                //FormMain mainForm = Application.OpenForms.OfType<FormMain>().FirstOrDefault();
                FormMain mainForm = this.ParentForm as FormMain;
                mainForm.OpenBillingFormWithReservationId(selectedReservationId);

            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error validating selected row: {ex.Message}");
                await Logs.LogErrorAsync($"Error validating selected row: {ex.Message}");
            }
        }

        private void addServiceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private async void txtSearch_TextChanged(object sender, EventArgs e) { await LoadCheckIns(); }
    }
}
