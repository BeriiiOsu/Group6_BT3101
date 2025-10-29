using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ServiceForm
{
    public class ServiceNameEmptyException : Exception
    {
        public ServiceNameEmptyException() : base() { }
        public ServiceNameEmptyException(string msg) : base(msg) { }
    }
}
