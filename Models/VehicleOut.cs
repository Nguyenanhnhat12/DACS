using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DACS
{
    public class VehicleOut
    {
        public int Id { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public string ParkingPosition { get; set; } = string.Empty;
        public bool IsRegularCustomer { get; set; }
        public double Fee { get; set; } // nếu bạn tính phí gửi

    }
}
