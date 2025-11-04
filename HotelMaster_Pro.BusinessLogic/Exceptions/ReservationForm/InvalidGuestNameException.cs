using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm
{
    public class InvalidGuestNameException : Exception
    {
        public InvalidGuestNameException() : base() { }
        public InvalidGuestNameException(string message) : base(message) { }
    }
}
