using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.RoomTypeForm
{
    public class InvalidOccupancyValueException : Exception
    {
        public InvalidOccupancyValueException() : base() { }
        public InvalidOccupancyValueException(string msg) : base(msg) { }
    }
}
