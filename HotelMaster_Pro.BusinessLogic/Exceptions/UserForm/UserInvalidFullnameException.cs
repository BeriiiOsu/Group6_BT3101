using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.UserForm
{
    public class UserInvalidFullnameException : Exception
    {
        public UserInvalidFullnameException() : base("Fullname cannot be empty or whitespace.") { }
        public UserInvalidFullnameException(string msg) : base(msg) { }
    }
}