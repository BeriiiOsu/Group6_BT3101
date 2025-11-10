using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm
{
    public class InvalidGuestIdException : Exception
    {
        public InvalidGuestIdException() : base() { }
        public InvalidGuestIdException(string message) : base(message) { }
    }
}