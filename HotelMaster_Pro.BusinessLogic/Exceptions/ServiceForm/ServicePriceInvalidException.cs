using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ServiceForm
{
    public class ServicePriceInvalidException : Exception
    {
        public ServicePriceInvalidException() : base() { }
        public ServicePriceInvalidException(string msg) : base(msg) { }
    }
}
