using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.CheckOutForm
{
    public class InvalidBalanceException : Exception
    {
        public InvalidBalanceException() : base() { }
        public InvalidBalanceException(string message) : base(message) { }
    }
}
