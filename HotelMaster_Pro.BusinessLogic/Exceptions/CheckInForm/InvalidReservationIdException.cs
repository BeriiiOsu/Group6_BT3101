using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.CheckInForm
{
    public class InvalidReservationIdException : Exception
    {
        public InvalidReservationIdException(string message) : base(message) { }
        public InvalidReservationIdException() : base() { }
    }
}
