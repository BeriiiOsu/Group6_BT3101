using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm
{
    public class InvalidCheckInDateException : Exception
    {
        public InvalidCheckInDateException() : base() { }
        public InvalidCheckInDateException(string message) : base(message) { }
    }
}
