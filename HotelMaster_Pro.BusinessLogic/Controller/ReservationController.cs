using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Threading.Tasks;
using HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm;
using HotelMaster_Pro.Model;
using System.Windows.Forms;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class ReservationController
    {
        private ReservationRepository _reservationRepository;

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

        public async Task SaveReservationDetails(ReservationModel reservationModel, string guestName)
        {
            _reservationRepository = new ReservationRepository();
            try { await _reservationRepository.SaveReservationDetails(reservationModel, guestName); }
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
            if (rm.GuestId == 0)
                throw new InvalidGuestIdException("Invalid Guest");
            else if (rm.RoomId == 0)
                throw new InvalidRoomIdException("Invalid Room");
            return true;
        }

        public async Task<int> UpdateReservationDetails(ReservationModel reservationModel)
        {
            if (!isValidated(reservationModel)) return 0;
            _reservationRepository = new ReservationRepository();

            try { return await _reservationRepository.EditReservationDetails(reservationModel); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync($"Error updating reservation details: {ex.Message}");
                throw new Exception("Error updating reservation details.", ex);
            }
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
    }
}
