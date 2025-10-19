using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.RoomForm
{
    public class InvalidRoomNumberException : Exception
    {
        public InvalidRoomNumberException() : base() { }
        public InvalidRoomNumberException(string msg) : base(msg) { }
    }
}
