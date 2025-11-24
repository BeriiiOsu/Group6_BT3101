using HotelMaster_Pro.BusinessLogic.Controller;
using HotelMaster_Pro.Common.Utilities;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.UI.Reservations
{
    public partial class FormReservationDetails : KryptonForm
    {
        private int _reservationId;
        private ReservationController _controller;
        public FormReservationDetails(int reservationId)
        {
            InitializeComponent();
            lblNoCompanions.Visible = true;
            _reservationId = reservationId;
            _controller = new ReservationController();
        }

        private async void FormReservationDetails_Load(object sender, EventArgs e)
        {
            await LoadReservationData();
            await LoadCompanions();
        }
        private async Task LoadReservationData()
        {
            try
            {
                DataTable dt = await _controller.GetReservationById(_reservationId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    lblGuestName.Text = row["GuestName"]?.ToString() ?? "N/A";
                    lblPhone.Text = row["Phone"]?.ToString() ?? "N/A";
                    lblEmail.Text = row["Email"]?.ToString() ?? "N/A";

                    lblRoom.Text = $"{row["RoomNumber"]} ({row["RoomTypeName"]})";

                    DateTime checkIn = Convert.ToDateTime(row["CheckInDate"]);
                    DateTime checkOut = Convert.ToDateTime(row["CheckOutDate"]);

                    lblCheckIn.Text = checkIn.ToString("MMM dd, yyyy hh:mm tt");
                    lblCheckOut.Text = checkOut.ToString("MMM dd, yyyy hh:mm tt");

                    decimal amount = Convert.ToDecimal(row["Amount"]);
                    lblTotalAmount.Text = amount.ToString("C2", new System.Globalization.CultureInfo("fil-PH"));

                    lblStatus.Text = row["Status"]?.ToString() ?? "N/A";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading details: {ex.Message}");
                await Logs.LogErrorAsync($"Error loading reservation details for ID {_reservationId}: {ex.Message}");
            }
        }

        private async Task LoadCompanions()
        {
            try
            {
                var companions = await _controller.GetCompanions(_reservationId);
                if (companions != null && companions.Rows.Count > 0)
                {
                    dgvCompanions.DataSource = companions;
                    dgvCompanions.Columns["FullName"].HeaderText = "Full Name";
                    dgvCompanions.Columns["ContactNumber"].HeaderText = "Contact Number";

                    lblNoCompanions.Visible = false;
                    Functions.AutoSizeColumnToFitEqually(dgvCompanions);
                }
                else dgvCompanions.DataSource = null;
                
            }
            catch (Exception ex) { MessageBox.Show($"Error loading companions: {ex.Message}"); }
        }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }
    }
}
