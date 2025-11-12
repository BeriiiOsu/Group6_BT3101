using System;

namespace HotelMaster_Pro.Model
{
    public class AddServiceModel
    {
        public int ReservationId { get; set; }
        public int ServiceId { get; set; }
        public DateTime ServiceDate { get; set; }
        public int Quantity { get; set; }
    }
}
