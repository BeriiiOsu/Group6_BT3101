using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm
{
    public class InvalidCheckOutDateException : Exception
    {
        public InvalidCheckOutDateException() : base() { }
        public InvalidCheckOutDateException(string message) : base(message) { }
    }
}
