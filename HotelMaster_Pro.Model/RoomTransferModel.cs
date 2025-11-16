using System;

namespace HotelMaster_Pro.Model
{
    public class RoomTransferModel
    {
        public int ReservationId { get; set; }
        public int GuestId { get; set; }
        public int OldRoomId { get; set; }
        public int NewRoomId { get; set; }
        public string OldRoomNumber { get; set; }
        public string NewRoomNumber { get; set; }
        public string OldRoomType { get; set; }
        public string NewRoomType { get; set; }
        public decimal OldRoomRate { get; set; }
        public decimal NewRoomRate { get; set; }
        public int RemainingNights { get; set; }
        public decimal PriceDifference { get; set; }
        public string TransferType { get; set; }
        public string Reason { get; set; }
        public DateTime TransferDate { get; set; }
        public int TransferredBy { get; set; }
    }
}