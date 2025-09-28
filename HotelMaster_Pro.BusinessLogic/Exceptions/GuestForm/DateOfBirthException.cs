using System;
namespace HotelMaster_Pro.BusinessLogic.Exceptions.GuestForm
{
    public class DateOfBirthException : Exception
    {
        public DateOfBirthException() : base() { }
        public DateOfBirthException(string msg) : base(msg) { }
    }
}
