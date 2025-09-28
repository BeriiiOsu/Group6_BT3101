using System;
namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class PhoneNumberException : Exception
    {
        public PhoneNumberException() : base() { }
        public PhoneNumberException(string msg) : base(msg) { }
    }
}
