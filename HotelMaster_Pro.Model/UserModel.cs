using System;

namespace HotelMaster_Pro.Model
{
    public class UserModel
    {
        public int userId { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string fullname { get; set; }
        public string role { get; set; }
        public bool isActive { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
