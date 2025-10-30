using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ServiceForm
{
    public class ServiceNullException : Exception
    {
        public ServiceNullException() : base() { }
        public ServiceNullException(string msg) : base(msg) { }
    }
}
