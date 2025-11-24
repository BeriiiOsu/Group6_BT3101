using HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using HotelMaster_Pro.Model;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class ReservationController
    {
        private ReservationRepository _reservationRepository;
        public async Task<DataTable> GetOverdueCheckouts()
        {
            _reservationRepository = new ReservationRepository();
            try { return await _reservationRepository.GetOverdueCheckouts(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving overdue checkouts: " + ex.Message);
                throw new Exception("Error retrieving overdue checkouts.", ex);
            }
        }
        public async Task ProcessCheckInStatusUpdates()
        {
            _reservationRepository = new ReservationRepository();
            try
            {
                var (updatedCount, cancelledCount) = await _reservationRepository.ProcessCheckInStatusUpdates();

                if (updatedCount > 0)
                {
                    await Logs.LogInformationAsync($"Updated {updatedCount} reservation(s) to 'AwaitingCheckIn' status.");
                }

                if (cancelledCount > 0)
                {
                    await Logs.LogInformationAsync($"Auto-cancelled {cancelledCount} overdue reservation(s).");
                }
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error processing check-in status updates: {ex.Message}");
                throw new Exception("Error processing check-in status updates.", ex);
            }
        }
        public async Task ApplyDailyOverdueCharges()
        {
            _reservationRepository = new ReservationRepository();
            try { await _reservationRepository.ApplyDailyOverdueCharges(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error applying overdue checkouts: " + ex.Message);
                throw new Exception("Error applying overdue checkouts.", ex);
            }
        }
        public async Task ProcessOverdueCharges()
        {
            _reservationRepository = new ReservationRepository();
            try
            {
                var overdueTable = await _reservationRepository.GetOverdueCheckouts();

                if (overdueTable == null || overdueTable.Rows.Count == 0)
                {
                    await Logs.LogInformationAsync("No overdue checkouts found.");
                    return;
                }

                int chargesApplied = 0;
                foreach (DataRow row in overdueTable.Rows)
                {
                    int reservationId = Convert.ToInt32(row["ReservationID"]);
                    decimal pricePerNight = Convert.ToDecimal(row["PricePerNight"]);
                    int daysOverdue = Convert.ToInt32(row["DaysOverdue"]);

                    // apply charge for one day at a time
                    await _reservationRepository.ApplyLateCheckoutCharge(reservationId, pricePerNight, daysOverdue);
                    chargesApplied++;
                }

                await Logs.LogInformationAsync($"Applied late checkout charges to {chargesApplied} reservations.");
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error processing overdue charges: {ex.Message}");
                throw new Exception("Error processing overdue charges.", ex);
            }
        }
        public async Task<DataTable> GetAllGuest()
        {
            _reservationRepository = new ReservationRepository();
            try { return await _reservationRepository.GetAllGuest(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving guest data: " + ex.Message);
                throw new Exception("Error retrieving guest data.", ex);
            }
        }
        public async Task<DataTable> SearchGuest(string text)
        {
           _reservationRepository = new ReservationRepository();
            try { return await _reservationRepository.SearchGuest(text); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error searching guest: " + ex.Message);
                throw new Exception("Error searching guest.", ex);
            }
        }

        public async Task<DataTable> GetAllReservations()
        {
            _reservationRepository = new ReservationRepository();
            try { return await _reservationRepository.GetAllReservations(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving reservation data: " + ex.Message);
                throw new Exception("Error retrieving reservation data.", ex);
            }
        }

        public async Task<DataTable> GetAvailableRooms(DateTime checkIn, DateTime checkOut, int currentReservationId = 0)
        {
            _reservationRepository = new ReservationRepository();
            if (checkIn >= DateTime.Today && checkOut > checkIn) return await _reservationRepository.GetAvailableRooms(checkIn, checkOut, currentReservationId);
            else return await _reservationRepository.LoadAllAvailableRooms();
        }

        public async Task<int> SaveReservationDetails(ReservationModel reservationModel, string guestName)
        {
            _reservationRepository = new ReservationRepository();
            try { return await _reservationRepository.SaveReservationDetails(reservationModel, guestName); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error saving reservation details: " + ex.Message);
                throw new Exception("Error saving reservation details.", ex);
            }
        }

        public async Task<DataTable> SearchReservations(string text)
        {
            _reservationRepository = new ReservationRepository();
            try { return await _reservationRepository.SearchReservations(text); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error searching reservations: " + ex.Message);
                throw new Exception("Error searching reservations.", ex);
            }
        }

        public bool Validated(int guestId, DateTime checkIn, DateTime checkOut, string room, string status)
        {
            if (guestId <= 0)
                throw new InvalidGuestNameException("Guest name cannot be empty.");
            if (checkIn.Date < DateTime.Now.Date)
                throw new InvalidCheckInDateException("Check-in date cannot be in the past.");
            if (checkOut.Date <= checkIn.Date)
                throw new InvalidCheckOutDateException("Check-out date must be after check-in date.");
            if (string.IsNullOrWhiteSpace(room))
                throw new InvalidRoomSelectionException("Please select a room.");
            if (string.IsNullOrWhiteSpace(status))
                throw new InvalidStatusSelectionException("Please select a reservation status.");
            return true;
        }

        public bool isValidated(ReservationModel rm)
        {
            if (rm == null)
            {
                MessageBox.Show("Reservation details cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (rm.GuestId <= 0)
            {
                MessageBox.Show("Please select a valid guest.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (rm.RoomId <= 0)
            {
                MessageBox.Show("Please select a valid room.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (rm.CheckInDate == default(DateTime) || rm.CheckInDate < DateTime.Today)
            {
                MessageBox.Show("Please select a valid check-in date (today or future date).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (rm.CheckOutDate == default(DateTime))
            {
                MessageBox.Show("Please select a valid check-out date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (rm.CheckOutDate <= rm.CheckInDate)
            {
                MessageBox.Show("Check-out date must be after check-in date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (rm.CreatedBy <= 0)
            {
                MessageBox.Show("Invalid user session. Please log in again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        public async Task UpdateReservationStatus(string status, int selectedReservationId)
        {
            if (selectedReservationId == 0) throw new Exception("Invalid ReservationID");
            _reservationRepository = new ReservationRepository();
            try { await _reservationRepository.UpdateReservationStatus(status, selectedReservationId); }
            catch(Exception ex) 
            {
                await Logs.LogErrorAsync($"Error updating reservation status: {ex.Message}");
                throw new Exception($"Error updating reservation status: {ex.Message}");
            }
        }

        public async Task CancelBooking(string status, int selectedReservationId)
        {
            if (selectedReservationId == 0) throw new Exception("Invalid ReservationID");
            _reservationRepository = new ReservationRepository();
            try { await _reservationRepository.UpdateReservationStatus(status, selectedReservationId); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error cancelling booking: {ex.Message}");
                throw new Exception($"Error cancelling booking: {ex.Message}");
            }
        }

        public bool ValidatedReservation(string guestName, string roomId)
        {
            if (string.IsNullOrWhiteSpace(guestName))
                throw new InvalidGuestNameException("Invalid Guest");
            if (string.IsNullOrWhiteSpace(roomId))
                throw new InvalidRoomIdException("Invalid RoomId");
            return true;
        }

        public bool ValidateRow(DataGridViewRow currentRow)
        {
            if (currentRow == null || currentRow.Cells["ReservationID"].Value == null)
                throw new InvalidOperationException("Please select a valid reservation.");
            return true;
        }
        public bool isValidReason(string txtReason)
        {
            if (string.IsNullOrWhiteSpace(txtReason))
            {
                MessageBox.Show("Please enter a reason for cancellation.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        public async Task<bool> ProcessCancellation(int selectedReservationId)
        {
            if (selectedReservationId == 0) throw new Exception("Invalid ReservationID");
            _reservationRepository = new ReservationRepository();
            try { return await _reservationRepository.CancelReservationStatus("Cancelled", selectedReservationId); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error cancelling booking: {ex.Message}");
                throw new Exception($"Error cancelling booking: {ex.Message}");
            }
        }

        public async Task<DataTable>GetReservationById(int selectedReservationId)
        {
            if (selectedReservationId == 0) throw new Exception("Invalid ReservationID");
            _reservationRepository = new ReservationRepository();
            try { return await _reservationRepository.GetReservationById(selectedReservationId); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error getting reservation: {ex.Message}");
                throw new Exception($"Error getting reservation: {ex.Message}");
            }
        }
        public async Task AddCompanions(int reservationId, List<CompanionModel> companions)
        {
            if (companions == null || companions.Count == 0) return;

            try { 
                _reservationRepository = new ReservationRepository();
                await _reservationRepository.AddCompanions(reservationId, companions); 
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error adding companions: {ex.Message}");
                throw new Exception($"Error adding companions: {ex.Message}");
            }
        }

        public bool ValidateCompanions(FlowLayoutPanel pnlCompanions)
        {
            foreach (KryptonGroupBox group in pnlCompanions.Controls.OfType<KryptonGroupBox>())
            {
                var txtName = group.Panel.Controls.OfType<KryptonTextBox>().FirstOrDefault(c => c.Name.StartsWith("txtCompName"));

                if (txtName != null && string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show($"Please enter the Full Name for {group.Values.Heading}.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return false;
                }
            }
            return true;
        }

        public async Task<DataTable> GetCompanions(int reservationId)
        {
            try { return await _reservationRepository.GetCompanions(reservationId); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error retrieving companions: {ex.Message}");
                throw new Exception($"Error retrieving companions: {ex.Message}");
            }
        }

        public async Task<DataTable> GetCompanionGuestsByReservationId(int resId)
        {
            try 
            {
                _reservationRepository = new ReservationRepository();
                return await _reservationRepository.GetCompanionGuestsByReservationId(resId);
            }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error retrieving companion guests: {ex.Message}");
                throw new Exception($"Error retrieving companion guests: {ex.Message}");
            }
        }
    }
}
