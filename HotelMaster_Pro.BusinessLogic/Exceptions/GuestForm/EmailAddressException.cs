using System;
namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class EmailAddressException : Exception
    {
        public EmailAddressException() : base() { }
        public EmailAddressException(string msg) : base(msg) { }
    }
}
