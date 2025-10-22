using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class EmergencyException : Exception
    {
        public EmergencyException() : base() { }
        public EmergencyException(string msg) : base(msg) { }
    }
}
