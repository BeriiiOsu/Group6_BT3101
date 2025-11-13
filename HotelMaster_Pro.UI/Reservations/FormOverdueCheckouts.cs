using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Reservations
{
    public partial class FormOverdueCheckouts : KryptonForm
    {
        public FormOverdueCheckouts()
        {
            InitializeComponent();
        }

        private async void FormOverdueCheckouts_Load(object sender, EventArgs e)
        {
            await LoadOverdueCheckouts();
        }

        private async Task LoadOverdueCheckouts()
        {
            ReservationController reservationController = new ReservationController();
            try
            {
                this.Cursor = Cursors.WaitCursor;

                DataTable overdueTable = await reservationController.GetOverdueCheckouts();

                if (overdueTable == null || overdueTable.Rows.Count == 0)
                {
                    lblNoRecords.Visible = true;
                    dgvOverdue.Visible = false;
                    lblTotalOverdue.Text = "0";
                    lblTotalCharges.Text = "₱0.00";
                    return;
                }

                lblNoRecords.Visible = false;
                dgvOverdue.Visible = true;
                dgvOverdue.DataSource = overdueTable;

                SetupDataGridView();
                CalculateTotals(overdueTable);
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error loading overdue checkouts: {ex.Message}");
                MessageBox.Show($"Error loading overdue checkouts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { this.Cursor = Cursors.Default; }
        }

        private void SetupDataGridView()
        {
            dgvOverdue.ReadOnly = true;
            dgvOverdue.AllowUserToAddRows = false;
            dgvOverdue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOverdue.MultiSelect = false;

            if (dgvOverdue.Columns.Count > 0)
            {
                if (dgvOverdue.Columns.Contains("ReservationID"))
                    dgvOverdue.Columns["ReservationID"].Visible = false;

                if (dgvOverdue.Columns.Contains("GuestName"))
                {
                    dgvOverdue.Columns["GuestName"].HeaderText = "Guest Name";
                    dgvOverdue.Columns["GuestName"].FillWeight = 100;
                }

                if (dgvOverdue.Columns.Contains("RoomNumber"))
                {
                    dgvOverdue.Columns["RoomNumber"].HeaderText = "Room";
                    dgvOverdue.Columns["RoomNumber"].FillWeight = 50;
                }

                if (dgvOverdue.Columns.Contains("RoomTypeName"))
                {
                    dgvOverdue.Columns["RoomTypeName"].HeaderText = "Room Type";
                    dgvOverdue.Columns["RoomTypeName"].FillWeight = 80;
                }

                if (dgvOverdue.Columns.Contains("CheckInDate"))
                {
                    dgvOverdue.Columns["CheckInDate"].HeaderText = "Check-In";
                    dgvOverdue.Columns["CheckInDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
                    dgvOverdue.Columns["CheckInDate"].FillWeight = 70;
                }

                if (dgvOverdue.Columns.Contains("CheckOutDate"))
                {
                    dgvOverdue.Columns["CheckOutDate"].HeaderText = "Expected Checkout";
                    dgvOverdue.Columns["CheckOutDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                    dgvOverdue.Columns["CheckOutDate"].FillWeight = 100;
                }

                if (dgvOverdue.Columns.Contains("DaysOverdue"))
                {
                    dgvOverdue.Columns["DaysOverdue"].HeaderText = "Days Overdue";
                    dgvOverdue.Columns["DaysOverdue"].FillWeight = 60;
                    dgvOverdue.Columns["DaysOverdue"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvOverdue.Columns["DaysOverdue"].DefaultCellStyle.Font = new Font(dgvOverdue.Font, FontStyle.Bold);
                    dgvOverdue.Columns["DaysOverdue"].DefaultCellStyle.ForeColor = Color.Red;
                }

                if (dgvOverdue.Columns.Contains("PricePerNight"))
                {
                    dgvOverdue.Columns["PricePerNight"].HeaderText = "Rate/Night";
                    dgvOverdue.Columns["PricePerNight"].DefaultCellStyle.Format = "C2";
                    dgvOverdue.Columns["PricePerNight"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");
                    dgvOverdue.Columns["PricePerNight"].FillWeight = 70;
                }

                if (dgvOverdue.Columns.Contains("OverdueCharges"))
                {
                    dgvOverdue.Columns["OverdueCharges"].HeaderText = "Total Late Fees";
                    dgvOverdue.Columns["OverdueCharges"].DefaultCellStyle.Format = "C2";
                    dgvOverdue.Columns["OverdueCharges"].DefaultCellStyle.FormatProvider = new CultureInfo("fil-PH");
                    dgvOverdue.Columns["OverdueCharges"].DefaultCellStyle.Font = new Font(dgvOverdue.Font, FontStyle.Bold);
                    dgvOverdue.Columns["OverdueCharges"].DefaultCellStyle.ForeColor = Color.DarkRed;
                    dgvOverdue.Columns["OverdueCharges"].FillWeight = 80;
                }
                Functions.AutoSizeColumnToFitEqually(dgvOverdue);
                Functions.ColorizeRows(dgvOverdue);
            }
        }
        private void CalculateTotals(DataTable overdueTable)
        {
            decimal totalCharges = 0;
            foreach (DataRow row in overdueTable.Rows) totalCharges += Convert.ToDecimal(row["OverdueCharges"]);
            

            lblTotalOverdue.Text = overdueTable.Rows.Count.ToString();
            lblTotalCharges.Text = totalCharges.ToString("C2", new CultureInfo("fil-PH"));
        }

        private async void btnRefresh_Click(object sender, EventArgs e) { await LoadOverdueCheckouts(); }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }

        private void dgvOverdue_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int reservationId = Convert.ToInt32(dgvOverdue.Rows[e.RowIndex].Cells["ReservationID"].Value);
                string guestName = dgvOverdue.Rows[e.RowIndex].Cells["GuestName"].Value.ToString();
                string roomNumber = dgvOverdue.Rows[e.RowIndex].Cells["RoomNumber"].Value.ToString();
                int daysOverdue = Convert.ToInt32(dgvOverdue.Rows[e.RowIndex].Cells["DaysOverdue"].Value);
                decimal overdueCharges = Convert.ToDecimal(dgvOverdue.Rows[e.RowIndex].Cells["OverdueCharges"].Value);

                MessageBox.Show(
                    $"Reservation ID: {reservationId}\n" +
                    $"Guest: {guestName}\n" +
                    $"Room: {roomNumber}\n" +
                    $"Days Overdue: {daysOverdue}\n" +
                    $"Late Fees: {overdueCharges:C2}\n\n" +
                    "Please process checkout or contact guest immediately.",
                    "Overdue Reservation Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show($"Error displaying details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dgvOverdue_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e) { Functions.ColorizeRows(dgvOverdue); }
    }
}