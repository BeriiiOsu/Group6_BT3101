using System;
namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class GenderException : Exception
    {
        public GenderException() : base() { }
        public GenderException(string msg) : base(msg) { }
    }
}
