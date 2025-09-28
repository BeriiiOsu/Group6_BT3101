namespace HotelMaster_Pro.Model
{
    public class CountryInfoModel
    {
        public string Name { get; set; }
        public string Region { get; set; }
        public string PhoneCode { get; set; }

        public CountryInfoModel(string name, string region, string phoneCode)
        {
            Name = name;
            Region = region;
            PhoneCode = phoneCode;
        }
    }
}
