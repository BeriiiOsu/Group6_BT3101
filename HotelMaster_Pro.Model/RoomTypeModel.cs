namespace HotelMaster_Pro.Model
{
    public class RoomTypeModel
    {
        public int RoomTypeID { get; set; }
        public string RoomTypeName { get; set; }
        public string Description { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxOccupancy { get; set; }   
        public int NumberOfBeds { get; set; }
        public override string ToString() { return $"{RoomTypeName} (${PricePerNight:F2}/night)"; }
    }
}
