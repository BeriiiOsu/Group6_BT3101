using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.UserForm
{
    public class DeleteUserException : Exception
    {
        public DeleteUserException() : base(){ }
        public DeleteUserException(string message) : base(message) { }
    }
}
