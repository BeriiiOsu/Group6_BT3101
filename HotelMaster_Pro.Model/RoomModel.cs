namespace HotelMaster_Pro.Model
{
    public class RoomModel
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public int RoomTypeID { get; set; }
        public string Status { get; set; }
        public RoomTypeModel RoomType { get; set; }
        public bool IsAvailable => Status == "Available";
        public override string ToString() { return RoomNumber; }
    }
}
