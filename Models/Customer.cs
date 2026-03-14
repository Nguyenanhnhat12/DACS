using System.ComponentModel.DataAnnotations;

namespace DACS.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập biển số.")]
        [StringLength(20)]
        public string LicensePlate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại xe.")]
        [StringLength(20)]
        public string VehicleType { get; set; } = string.Empty;

        public DateTime ExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; }


    }
}
