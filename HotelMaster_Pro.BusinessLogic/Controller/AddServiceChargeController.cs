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
            catch (Exception ex) {  throw ex; }
        }

        public async Task<DataTable> GetServices()
        {
            try { return await _addServiceChargeRepository.GetServices(); }
            catch (Exception ex) { throw ex; }
        }
    }
}
