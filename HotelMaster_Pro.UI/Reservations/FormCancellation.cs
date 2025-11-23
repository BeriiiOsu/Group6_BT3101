using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Reservations
{
    public partial class FormCancellation : KryptonForm
    {
        private int _reservationId;
        private string _guestEmail;
        private decimal _totalPaid;
        private string _guestName;
        private string _roomNumber;

        private decimal refundAmount = 0;
        private decimal cancelFee = 0;

        public FormCancellation(int reservationId, string guestName, string email, string roomNum, decimal totalPaid)
        {
            InitializeComponent();
            _reservationId = reservationId;
            _guestName = guestName;
            _guestEmail = email;
            _roomNumber = roomNum;
            _totalPaid = totalPaid;

            LoadData();
        }

        private void LoadData()
        {
            lblReservationId.Text = _reservationId.ToString();
            lblGuestName.Text = _guestName;
            lblRoomNum.Text = _roomNumber;
            lblTotalPaid.Text = $"₱ {_totalPaid:N2}";

            decimal refundPercent = 0.75m;
            refundAmount = _totalPaid * refundPercent;
            cancelFee = _totalPaid - refundAmount;

            lblRefundAmount.Text = $"₱ {refundAmount:N2}";
            lblCancellationFee.Text = $"₱ {cancelFee:N2}"; 

            if (_totalPaid <= 0)
            {
                lblWarning.Text = "Guest has not paid yet. No refund required.";
                lblRefundAmount.Text = "₱ 0.00";
            }
        }

        private async void btnConfirmCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                btnConfirmCancel.Enabled = false;
                btnConfirmCancel.Text = "Processing...";
                btnClose.Enabled = false;
                ReservationController reservationController = new ReservationController();
                if (!reservationController.isValidReason(txtReason.Text)) return;

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to cancel this reservation?\n\n" +
                    $"A refund of {lblRefundAmount.Text} (75%) will be recorded.",
                    "Confirm Cancellation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    bool success = await reservationController.ProcessCancellation(_reservationId);

                    if (success)
                    {
                        await Functions.SendCancellationEmail(
                            _guestEmail,
                            _reservationId,
                            _guestName,
                            _roomNumber,
                            _totalPaid,
                            this.Cursor
                        );
                        await Logs.LogUserActivityAsync(SessionManager.CurrentUser.username, $"Cancelled Reservation ID: {_reservationId}. Refund processed: {lblRefundAmount.Text}");
                        MessageBox.Show("Reservation cancelled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            this.Cursor = Cursors.Default;
            btnConfirmCancel.Enabled = true;
            btnConfirmCancel.Text = "Confirm Cancellation";
            btnClose.Enabled = true;
        }
        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }

        private void btnPrintPDF_Click(object sender, EventArgs e) 
        {
            btnPrintPDF.Enabled = false;
            Functions.ExportCancellationToPdf(_reservationId, _guestName, _roomNumber, _totalPaid, refundAmount, cancelFee, txtReason.Text, SessionManager.CurrentUser.fullname);
            btnPrintPDF.Enabled = true;
        }
    }
}
