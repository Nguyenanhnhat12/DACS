using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DACS.Models
{
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập biển số xe.")]
        [StringLength(20, ErrorMessage = "Biển số xe không được quá 20 ký tự.")]
        public string LicensePlate { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        public DateTime TimeIn { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Vui lòng chọn vị trí đỗ xe.")]
        public int ParkingSlotId { get; set; }


        [ForeignKey("ParkingSlotId")]
        public ParkingSlot? ParkingSlot { get; set; }

        [Required]
        public bool IsRegularCustomer { get; set; }

        public string ParkingPosition { get; set; }

        public string VehicleType { get; set; } = string.Empty;

    }
}
