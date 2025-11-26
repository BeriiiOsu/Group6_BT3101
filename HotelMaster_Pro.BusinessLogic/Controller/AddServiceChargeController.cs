using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Model;
using System;
using System.Data;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class AddServiceChargeController
    {
        private readonly AddServiceChargeRepository _addServiceChargeRepository;
        public AddServiceChargeController() { _addServiceChargeRepository = new AddServiceChargeRepository(); }

        public async Task<int> AddService(AddServiceModel addServiceModel)
        {
            try { return await _addServiceChargeRepository.AddService(addServiceModel); }
            catch (Exception ex) {  throw; }
        }

        public async Task<DataTable> GetServices()
        {
            try { return await _addServiceChargeRepository.GetServices(); }
            catch (Exception ex) { throw; }
        }

        public bool ValidateService(int reservationId, int selectedValue, DateTime dtpServiceDate, int numQuantity)
        {
            if (reservationId <= 0) throw new Exception("Invalid Reservation ID.");
            if (selectedValue <= 0) throw new Exception("Please select a valid service.");
            if (numQuantity <= 0) throw new Exception("Quantity must be at least 1.");
            if (dtpServiceDate == DateTime.MinValue) throw new Exception("Invalid Service Date.");
            return true;
        }
    }
}
