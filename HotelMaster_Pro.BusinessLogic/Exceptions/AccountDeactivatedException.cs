using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions
{
    public class AccountDeactivatedException : Exception
    {
        public AccountDeactivatedException() : base() { }
        public AccountDeactivatedException(string msg) : base(msg) { }
    }
}
