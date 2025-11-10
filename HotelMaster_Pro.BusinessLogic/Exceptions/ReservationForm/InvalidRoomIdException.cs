using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.ReservationForm
{
    public class InvalidRoomIdException : Exception
    {
        public InvalidRoomIdException() : base() { }
        public InvalidRoomIdException(string message) : base(message) { }
    }
}