using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class SearchException : Exception
    {
        public SearchException(string message) : base(message) { }
        public SearchException() : base() { }
    }
}
