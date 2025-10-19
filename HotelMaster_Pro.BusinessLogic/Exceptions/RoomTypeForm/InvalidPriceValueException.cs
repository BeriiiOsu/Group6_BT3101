using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.RoomTypeForm
{
    public class InvalidPriceValueException : Exception
    {
        public InvalidPriceValueException() : base() { }
        public InvalidPriceValueException(string msg) : base(msg) { }
    }
}
