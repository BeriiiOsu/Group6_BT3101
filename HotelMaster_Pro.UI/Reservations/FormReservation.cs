using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.UI.Billing;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Reservations
{
    public partial class FormReservation : KryptonForm
    {
        private int _selectedReservationId = 0;
        private int _currentRoom = 0;
        private DateTime _checkOutDate;
        public FormReservation()
        {
            InitializeComponent();
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e) { await LoadReservations(); }

        private async void FormReservation_Load(object sender, EventArgs e)
        {
            tmp.Start();
            await LoadReservations();
            await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Opened Reservation Management");
        }
        private async Task LoadReservations()
        {
            ReservationController reservationController = new ReservationController();
            try
            {
                await ProcessCheckInStatusUpdates();
                DataTable reservationTable;
                if(string.IsNullOrWhiteSpace(txtSearch.Text)) reservationTable = await reservationController.GetAllReservations();
                else reservationTable = await reservationController.SearchReservations(txtSearch.Text);

                dgvReservations.DataSource = reservationTable;

                SetupReservationDataGridView();

                lblTotalReservations.Text = $"{reservationTable.Rows.Count}";

                int pending = 0, checkedIn = 0, confirmed = 0, awaitingCheckIn = 0;
                foreach (DataRow row in reservationTable.Rows)
                {
                    switch (row["Status"].ToString())
                    {
                        case "Pending": pending++; break;
                        case "CheckedIn": checkedIn++; break;
                        case "Confirmed": confirmed++; break;
                        case "AwaitingCheckIn": awaitingCheckIn++; break;
                    }
                }
                lblPending.Text = $"{pending}";
                lblCheckedIn.Text = $"{checkedIn}";
                lblConfirmed.Text = $"{confirmed}";
                lblAwaitingCheckins.Text = $"{awaitingCheckIn}";
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error loading reservations: " + ex.Message);
                MessageBox.Show($"Error loading reservations: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupReservationDataGridView()
        {
            dgvReservations.ReadOnly = true;
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.MultiSelect = false;
            if (dgvReservations.Columns.Count > 0)
            {
                dgvReservations.Columns["ReservationID"].Visible = false;
                dgvReservations.Columns["GuestID"].Visible = false;
                dgvReservations.Columns["RoomID"].Visible = false;
                dgvReservations.Columns["GuestName"].HeaderText = "Guest Name";
                dgvReservations.Columns["RoomNumber"].HeaderText = "Room Number";
                dgvReservations.Columns["RoomTypeName"].HeaderText = "Room Type";
                dgvReservations.Columns["CheckInDate"].HeaderText = "Check-In Date";
                dgvReservations.Columns["CheckOutDate"].HeaderText = "Check-Out Date";
                dgvReservations.Columns["Status"].HeaderText = "Status";

                dgvReservations.Columns["CheckInDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";
                dgvReservations.Columns["CheckOutDate"].DefaultCellStyle.Format = "MMMM dd, yyyy hh:mm tt";

                dgvReservations.Columns["Nights"].HeaderText = "Total Nights";

                dgvReservations.Columns["Rate"].DefaultCellStyle.Format = "C2";
                dgvReservations.Columns["Rate"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("fil-PH");

                dgvReservations.Columns["TotalAmount"].HeaderText = "Total";
                dgvReservations.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                dgvReservations.Columns["TotalAmount"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("fil-PH");

                dgvReservations.Columns["CreatedBy"].HeaderText = "Created By";
                dgvReservations.Columns["CreatedBy"].Visible = SessionManager.HasPermission("ViewCreatedBy");
                Functions.AutoSizeColumnToFitEquallyResizable(dgvReservations);
                Functions.ReservationDataGridViewColorSetter(dgvReservations);
            }
        }
        private async Task CheckAndApplyOverdueCharges()
        {
            try
            {
                ReservationController reservationController = new ReservationController();
                await reservationController.ProcessOverdueCharges();
            }
            catch (Exception ex){ await Logs.LogErrorAsync($"Error checking overdue charges: {ex.Message}"); }
        }

        private async Task ProcessCheckInStatusUpdates()
        {
            try
            {
                ReservationController reservationController = new ReservationController();
                await reservationController.ProcessCheckInStatusUpdates();
            }
            catch (Exception ex) { await Logs.LogErrorAsync($"Error processing check-in status updates: {ex.Message}"); }
        }

        private void btnNewReservation_Click(object sender, EventArgs e)
        {
            //FormAddReservations formReservationDetails = new FormAddReservations();
            //formReservationDetails.ShowDialog();
            //await LoadReservations();
            using (FormAddReservations formAddReservation = new FormAddReservations())
            {
                if(formAddReservation.ShowDialog() == DialogResult.OK)
                {
                    FormMain main = this.ParentForm as FormMain;
                    main.OpenBillingFormWithReservationId(formAddReservation.NewReservationId);
                }
            }
        }

        private async void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var sb = Functions.CopyToClipboard(dgvReservations);
                if (sb.Length > 0)
                {
                    Clipboard.SetText(sb.ToString());
                    MessageBox.Show("Row data has been copied to the clipboard.", "Copy Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ex) { MessageBox.Show("Please select a row to copy.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally { await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Copied guest '{dgvReservations.CurrentRow.Cells["GuestName"].Value}' details to clipboard"); }
        }
        private async void confirmBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReservationController reservationController = new ReservationController();
            try
            {
                await reservationController.UpdateReservationStatus("Confirmed", _selectedReservationId);
                await LoadReservations();
            }
            catch(Exception ex)
            {
                await Logs.LogErrorAsync($"Error confirming booking: {ex.Message}");
                MessageBox.Show($"Error confirming booking: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private async void cancelBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReservationController reservationController = new ReservationController();
            try
            {
                await reservationController.CancelBooking("Cancelled", _selectedReservationId);
                await LoadReservations();
            }catch(Exception ex)
            {
                await Logs.LogErrorAsync($"Error cancelling booking: {ex.Message}");
                MessageBox.Show($"Error cancelling booking: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTransferRoom formReservation = new FormTransferRoom(_selectedReservationId, _currentRoom, _checkOutDate);
            try
            {
                if (_selectedReservationId == 0)
                {
                    MessageBox.Show("No reservation selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                formReservation.ShowDialog();
                await LoadReservations();
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error editing reservation: {ex.Message}");
                MessageBox.Show($"Error editing reservation: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvReservations_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            KryptonDataGridView grid = sender as KryptonDataGridView;

            if (grid.Rows.Count > 0 && e.ColumnIndex >= 0 && e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];

                string status = grid.Rows[e.RowIndex].Cells["Status"].Value?.ToString() ?? "";

                confirmBookingToolStripMenuItem.Visible = (status == "Pending");

                cancelBookingToolStripMenuItem.Visible = (status == "Pending" || status == "Reserved" || status == "AwaitingCheckIn");

                editToolStripMenuItem.Visible = (status == "Pending" || status == "CheckedIn");

                _selectedReservationId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["ReservationID"].Value);
                _currentRoom = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["RoomID"].Value);
                _checkOutDate = Convert.ToDateTime(grid.Rows[e.RowIndex].Cells["CheckOutDate"].Value);
                cmsRightClick.Show(Cursor.Position);
            }
        }

        private void dgvReservations_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.ReservationDataGridViewColorSetter(dgvReservations); }

        private async void tmp_Tick(object sender, EventArgs e)
        {
            try
            {
                tmp.Stop();
                await LoadReservations();
                //await CheckAndApplyOverdueCharges();
                await ProcessCheckInStatusUpdates();
            }
            finally {  tmp.Start(); }
        }

        private async void btnViewOverdue_Click(object sender, EventArgs e)
        {
            try
            {
                FormOverdueCheckouts formOverdue = new FormOverdueCheckouts();
                formOverdue.ShowDialog();

                await LoadReservations();

                await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, "Viewed overdue checkouts report");
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error opening overdue checkouts form: {ex.Message}");
                MessageBox.Show($"Error opening overdue checkouts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
