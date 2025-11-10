using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm
{
    public class InvalidRoomSelectionException : Exception
    {
        public InvalidRoomSelectionException() : base() { }
        public InvalidRoomSelectionException(string message) : base(message) { }
    }
}
