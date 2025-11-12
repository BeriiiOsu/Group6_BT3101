using System;
using System.Text;

namespace HotelMaster_Pro.Model
{
    public class ChargeModel
    {
        public int ReservationID { get; set; }
        public DateTime ServiceDate { get; set; }
        public StringBuilder Description { get; set; }
        public decimal Amount { get; set; }
    }
}
