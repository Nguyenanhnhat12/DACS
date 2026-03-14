namespace DACS.Models.ViewModel
{
    public class VehicleCurrentViewModel
    {
        public List<VehicleInfo> Motorcycles { get; set; }
        public List<VehicleInfo> Cars { get; set; }

        public class VehicleInfo
        {
            public string LicensePlate { get; set; }
            public DateTime TimeIn { get; set; }
            public string ParkingSlot { get; set; }
            public string CustomerType { get; set; }
        }
    }
}
