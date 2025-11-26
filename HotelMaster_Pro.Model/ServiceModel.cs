namespace HotelMaster_Pro.Model
{
    public class ServiceModel
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCategory { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ServiceStatus { get; set; }

        public override string ToString() { return $"{ServiceName} (${Price:F2})"; }
    }
}
