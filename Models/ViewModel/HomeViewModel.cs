using System.Collections.Generic;
using DACS.Models;

namespace DACS.Models.ViewModel
{
    public class HomeViewModel
    {
        public List<ParkingSlot> ParkingSlots { get; set; } = new();
    }
}