using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.UserForm
{
    public class UserInvalidUsernameException : Exception
    {
        public UserInvalidUsernameException() : base("Username cannot be empty or whitespace.") { }
        public UserInvalidUsernameException(string msg) : base(msg) { }
    }
}
