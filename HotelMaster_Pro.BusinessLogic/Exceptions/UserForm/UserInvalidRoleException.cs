using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.UserForm
{
    public class UserInvalidRoleException : Exception
    {
        public UserInvalidRoleException() : base("User role is invalid. Please select a valid role.") { }
        public UserInvalidRoleException(string msg) : base(msg) { }
    }
}
