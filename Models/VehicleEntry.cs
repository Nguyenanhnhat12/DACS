using System;
using System.ComponentModel.DataAnnotations;

namespace DACS.Models
{
    public class VehicleEntry
    {
        public int Id { get; set; }

        [Required]
        public string LicensePlate { get; set; } = string.Empty;

        public string? ImageBase64 { get; set; }

        public DateTime TimeIn { get; set; } = DateTime.Now;
    }
}
