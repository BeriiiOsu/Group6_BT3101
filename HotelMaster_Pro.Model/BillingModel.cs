using System;

namespace HotelMaster_Pro.Model
{
    public class BillingModel
    {
        public int BillingID { get; set; }
        public int ReservationID { get; set; }
        public DateTime ServiceDate { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string BillingStatus { get; set; }
    }
}
