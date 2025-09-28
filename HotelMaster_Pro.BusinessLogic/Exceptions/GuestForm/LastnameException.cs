using System;
namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class LastnameException : Exception
    {
        public LastnameException() : base() { }
        public LastnameException(string msg) : base(msg) { }
    }
}
