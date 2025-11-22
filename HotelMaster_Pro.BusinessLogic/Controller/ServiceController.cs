using HotelMaster_Pro.BusinessLogic.Exceptions.ServiceForm;
using HotelMaster_Pro.BusinessLogic.Repository;
using HotelMaster_Pro.Model;
using System;
using System.Data;
using System.Threading.Tasks;

namespace HotelMaster_Pro.BusinessLogic.Controller
{
    public class ServiceController
    {
        private readonly ServiceRepository _serviceRepository;
        public ServiceController() { _serviceRepository = new ServiceRepository(); }
        public async Task<DataTable> GetSearchServices(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm)) return await _serviceRepository.GetAllServices();
            else return await _serviceRepository.SearchServicesByName(searchTerm);

        }
        public async Task DeleteService(int selectedServiceId)
        {
            if (selectedServiceId <= 0) throw new ArgumentException("Invalid Service ID."); 
            await _serviceRepository.DeleteService(selectedServiceId);
        }

        public bool ValidateService(ServiceModel newService)
        {
            ServiceRepository _serviceRepository = new ServiceRepository();
            if (newService == null) throw new ServiceNullException();
            if (string.IsNullOrWhiteSpace(newService.ServiceName)) throw new ServiceEmptyException();
            if (string.IsNullOrWhiteSpace(newService.ServiceCategory)) throw new ServiceEmptyException();
            if (newService.Price <= 0) throw new ServicePriceInvalidException();
            return true;

        }

        public async Task<string> SaveService(ServiceModel newService) { return await _serviceRepository.SaveService(newService); }
    }
}
