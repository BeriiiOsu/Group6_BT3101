using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.RoomTypeForm
{
    public class InvalidBedCountException : Exception
    {
        public InvalidBedCountException() : base() { }
        public InvalidBedCountException(string msg) : base(msg) { }

    }
}
