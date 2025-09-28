using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions
{
    public class InvalidUsernameException : Exception
    {
        public InvalidUsernameException(string msg) : base(msg) { }
        public InvalidUsernameException() : base() { }
    }
} 
