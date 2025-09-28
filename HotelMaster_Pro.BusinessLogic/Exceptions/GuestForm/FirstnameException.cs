using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class FirstnameException : Exception
    {
        public FirstnameException() : base() { }
        public FirstnameException(string msg) : base(msg) { }
    }
}
