using System;
namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class AddressException : Exception
    {
        public AddressException() : base() { }
        public AddressException(string msg) : base(msg) { }
    }
}
