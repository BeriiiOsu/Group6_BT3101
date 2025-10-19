using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.RoomForm
{
    public class InvalidRoomIdException : Exception
    {
        public InvalidRoomIdException() : base() { }
        public InvalidRoomIdException(string msg) : base(msg) { }
    }
}
