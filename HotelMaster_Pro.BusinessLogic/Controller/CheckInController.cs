using HotelMaster_Pro.BusinessLogic.Exceptions.CheckInForm;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class CheckInController
    {
        private readonly CheckInRepository _checkInRepository;
        public CheckInController()
        {
            _checkInRepository = new CheckInRepository();
        }
        public async Task<DataTable> GetAllCheckIns()
        {
            try { return await _checkInRepository.GetAllCheckIns(); }
            catch(Exception ex)
            {
                await Logs.LogErrorAsync($"Error retrieving check-ins: {ex.Message}");
                throw new Exception($"Error retrieving check-ins: {ex.Message}");
            }
        }

        public async Task<DataTable> GetSearchCheckIns(string text)
        {
            try { return await _checkInRepository.GetSearchCheckIns(text); }
            catch(Exception ex)
            {
                await Logs.LogErrorAsync($"Error searching check-ins: {ex.Message}");
                throw new Exception($"Error searching check-ins: {ex.Message}");
            }
        }

        public bool IsIdNotNull(int selectedReservationId, DataGridViewRow row)
        {
            if (selectedReservationId <= 0)
                throw new InvalidReservationIdException("Please select an Reservation!");
            if(row == null)
                throw new InvalidReservationIdException("Invalid Row");
            return true;
        }

        public async Task<bool> ProcessCheckIn(int reservationId, string guestName, string roomNumber)
        {
            if (MessageBox.Show($"Process check-in for:\n\nGuest: {guestName}\nRoom: {roomNumber}\n\nContinue?",
                "Confirm Check-In", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await _checkInRepository.ProcessCheckIn(reservationId);
                await Logs.LogTransactionAsync($"Check-In Processed for ReservationID {reservationId}", true, $"Guest: {guestName}, Room: {roomNumber}");
                return true;
            }
            return false;
        }

        public bool ValidateRow(DataGridViewRow currentRow)
        {
            if(currentRow == null) throw new InvalidOperationException("No row selected.");
            return true;
        }
    }
}
