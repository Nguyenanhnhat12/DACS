using System.ComponentModel.DataAnnotations.Schema;

namespace DACS.Models
{
    public class Setting
    {
        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        [NotMapped]
        public TimeSpan NightStart { get; set; }  // Giờ bắt đầu tính là ban đêm (ví dụ: 22:00)
        [NotMapped]
        public TimeSpan NightEnd { get; set; }    // Giờ kết thúc ban đêm (ví dụ: 06:00)

        [NotMapped]
        public int FeePerHour { get; set; }

        [NotMapped]
        public int FeePerMonth { get; set; }

        [NotMapped]
        public int CarFeePerHour { get; set; }

        [NotMapped]
        public int CarFeePerMonth { get; set; }

        [NotMapped]
        public int MotoFeePerHour { get; set; }

        [NotMapped]
        public int MotoFeePerMonth { get; set; }
        [NotMapped]
        public int CarOvernightFee { get; set; }

        [NotMapped]
        public int MotoOvernightFee { get; set; }

    }
}
