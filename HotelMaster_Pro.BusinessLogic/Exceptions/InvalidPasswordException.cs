using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions
{
    public class InvalidPasswordException : Exception
    {
        public InvalidPasswordException() : base() { }
        public InvalidPasswordException(string msg) : base(msg) { }
    }
}
