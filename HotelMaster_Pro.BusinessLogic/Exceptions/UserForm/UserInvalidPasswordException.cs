using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.UserForm
{
    public class UserInvalidPasswordException : Exception
    {
        public UserInvalidPasswordException() : base("Password is invalid. Please enter a valid password.") { }
        public UserInvalidPasswordException(string msg) : base(msg) { }

    }
}
