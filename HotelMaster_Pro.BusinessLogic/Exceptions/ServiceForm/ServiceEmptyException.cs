using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ServiceForm
{
    public class ServiceEmptyException : Exception
    {
        public ServiceEmptyException() : base() { }
        public ServiceEmptyException(string msg) : base(msg) { }
    }
}
