using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm
{
    public class InvalidStatusSelectionException : Exception
    {
        public InvalidStatusSelectionException() : base() { }
        public InvalidStatusSelectionException(string message) : base(message) { }
    }
}