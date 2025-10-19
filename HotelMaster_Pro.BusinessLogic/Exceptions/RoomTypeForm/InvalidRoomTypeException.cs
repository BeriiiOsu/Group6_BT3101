using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.RoomTypeForm
{
    public class InvalidRoomTypeException : Exception
    {
        public InvalidRoomTypeException() : base() { }
        public InvalidRoomTypeException(string msg) : base(msg) { }
    }
}
