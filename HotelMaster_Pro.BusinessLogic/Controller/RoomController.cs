using HotelMaster_Pro.BusinessLogic.Exceptions.RoomForm;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class RoomController
    {
        private RoomRepository _roomRepository;

        public async Task DeleteRoomDetails(int selectedRoomId, string roomNumber)
        {
            _roomRepository = new RoomRepository();
            try { await _roomRepository.DeleteRoomDetails(selectedRoomId, roomNumber); }
            catch (Exception ex) { await Logs.LogErrorAsync($"Error deleting room, Error: {ex.Message}"); }
        }

        public async Task<int> GetActiveReservations(int selectedRoomId)
        {
            _roomRepository = new RoomRepository();
            try { return await _roomRepository.GetActiveReservationsCount(selectedRoomId); }
            catch (Exception ex) 
            {
                Logs.LogErrorAsync("Error checking active reservations: " + ex.Message).Wait();
                throw new Exception("Error checking active reservations.", ex);
            }
        }

        public async Task<DataTable> GetAllRooms()
        {
            _roomRepository = new RoomRepository();
            try { return await _roomRepository.GetAllRooms(); }
            catch (Exception ex) 
            {
                await Logs.LogErrorAsync("Error retrieving room data: " + ex.Message);
                throw new Exception("Error retrieving room data.", ex); 
            }
        }

        public async Task<DataTable> GetCurrentRoom(int selectedRoomId)
        {
            _roomRepository = new RoomRepository();
            try { return await _roomRepository.GetCurrentRoom(selectedRoomId); }
            catch (Exception ex) 
            { 
                await Logs.LogErrorAsync($"Error loading room details, Error: {ex.Message}");
                throw new Exception($"Error loading room details, Error: {ex.Message}");
            }
        }
        public bool Validated(string text, int selectedIndex)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new InvalidRoomNumberException("Room number is required.");
            if (selectedIndex < 0) throw new InvalidRoomIdException("Please select a room type.");
            return true;
        }
        public async Task<int> SaveRoomDetails(string txtRoomNumber, string cmbRoomType, int selectedRoomId, string cmbStatus)
        {
            _roomRepository = new RoomRepository();
            try { return await _roomRepository.SaveRoomDetails(txtRoomNumber, cmbRoomType, selectedRoomId, cmbStatus); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error saving room details: " + ex.Message);
                throw new Exception("Error saving room details.", ex);
            }
        }

        public async Task<DataTable> SearchRooms(string searchTxt)
        {
            _roomRepository = new RoomRepository();
            return await _roomRepository.SearchRoomsAsync(searchTxt);
            
        }
    }
}
