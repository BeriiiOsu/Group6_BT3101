using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class DeleteGuestException : Exception
    {
        public DeleteGuestException(string message) : base(message) { }
        public DeleteGuestException() : base() { }
    }
}
