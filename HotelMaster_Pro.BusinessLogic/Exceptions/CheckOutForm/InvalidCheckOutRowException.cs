using System;

namespace HotelMaster_Pro.BusinessLogic.Exceptions.CheckOutForm
{
    public class InvalidCheckOutRowException : Exception
    {
        public InvalidCheckOutRowException() : base() { }
        public InvalidCheckOutRowException(string message) : base(message) { }
    }
}
