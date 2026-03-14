using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DACS.Models
{
    public class ParkingSlot
    {
        public int Id { get; set; }

        public string Floor { get; set; }        // B1 hoặc B2

        public string Area { get; set; }         // A1, A2, ..., F5

        public int SlotNumber { get; set; }      // Vị trí 1–10 trong khu đó

        public bool IsOccupied { get; set; }     // true nếu có xe

        [NotMapped]
        public string DisplayName => $"{Floor}-{Area}-{SlotNumber:D2}";

        public Vehicle? Vehicle { get; set; }

    }
}
