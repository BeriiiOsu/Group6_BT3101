using HotelMaster_Pro.BusinessLogic.Exceptions.RoomTypeForm;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Common.Utilities;
using System;
using System.Data;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class RoomTypeController
    {
        private RoomTypeRepository _roomTypeRepository;

        public async Task DeleteRoomType(int selectedRoomTypeId)
        {
            _roomTypeRepository = new RoomTypeRepository();
            try { await _roomTypeRepository.DeleteRoomType(selectedRoomTypeId); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error deleting room type: " + ex.Message);
                throw new Exception("Error deleting room type.", ex);
            }
        }

        public async Task<DataTable> GetAllRoomsTypes()
        {
            _roomTypeRepository = new RoomTypeRepository();
            try { return await _roomTypeRepository.GetAllRoomsTypes(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving room type data: " + ex.Message);
                throw new Exception("Error retrieving room type data.", ex);
            }
        }

        public async Task<DataTable> GetAllRoomType_ID()
        {
            _roomTypeRepository = new RoomTypeRepository();
            try { return await _roomTypeRepository.GetAllRoomType_ID(); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error retrieving room type ID data: " + ex.Message);
                throw new Exception("Error retrieving room type ID data.", ex);
            }
        }
        public async Task<int> SaveRoomTypeDetails(int selectedRoomTypeId, string txtTypeName, string txtDescription, decimal numPricePerNight, int numMaxOccupancy)
        {
            _roomTypeRepository = new RoomTypeRepository();
            try { return await _roomTypeRepository.SaveRoomTypeDetails(selectedRoomTypeId, txtTypeName, txtDescription, numPricePerNight, numMaxOccupancy); }
            catch (Exception ex)
            {
                await Logs.LogErrorAsync("Error saving room type details: " + ex.Message);
                throw new Exception("Error saving room type details.", ex);
            }
        }
        public bool ValidatedRoomType(string txtTypeName, decimal numPrice, int numMaxOccupancy)
        {
            if (string.IsNullOrWhiteSpace(txtTypeName)) throw new InvalidRoomTypeException();
            if (numPrice <= 0) throw new InvalidPriceValueException();
            if (numMaxOccupancy <= 0) throw new InvalidOccupancyValueException();
            return true;
        }
    }
}
