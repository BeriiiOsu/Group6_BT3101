using System;

namespace HotelMaster_Pro.Model
{
    public class GuestModel
    {
        public int GuestId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Sex { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string PhoneCode { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}
