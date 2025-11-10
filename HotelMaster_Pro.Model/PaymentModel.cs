using System;

namespace HotelMaster_Pro.Model
{
    public class PaymentModel
    {
        public int PaymentID { get; set; }
        public int BillingID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }
    }
}
