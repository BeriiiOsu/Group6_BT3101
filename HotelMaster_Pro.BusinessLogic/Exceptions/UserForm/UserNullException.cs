using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.UserForm
{
    public class UserNullException : Exception
    {
        public UserNullException() : base("User data cannot be null.") { }
        public UserNullException(string message) : base(message) { }
    }
}
