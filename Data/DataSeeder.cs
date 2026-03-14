using DACS.Models;
using Microsoft.AspNetCore.Identity; // đổi theo namespace của bạn


namespace DACS.Seeders
{
    public static class DataSeeder
    {
        public static void SeedParkingSlots(ApplicationDbContext context)
        {
            if (!context.ParkingSlots.Any())
            {
                var floors = new[] { "B1", "B2" };
                var areas = new List<string>();

                foreach (var letter in new[] { "A", "B", "C", "D", "E", "F" })
                {
                    for (int num = 1; num <= 5; num++)
                    {
                        areas.Add(letter + num);  // A1 → F5
                    }
                }

                var slots = new List<ParkingSlot>();

                foreach (var floor in floors)
                {
                    foreach (var area in areas)
                    {
                        for (int slotNum = 1; slotNum <= 10; slotNum++)
                        {
                            slots.Add(new ParkingSlot
                            {
                                Floor = floor,
                                Area = area,
                                SlotNumber = slotNum,
                                IsOccupied = false
                            });
                        }
                    }
                }

                context.ParkingSlots.AddRange(slots);
                context.SaveChanges();
            }
        }

        public static void SeedSettingData(ApplicationDbContext context)
        {
            if (!context.Settings.Any())
            {
                context.Settings.AddRange(
                    new Setting { Key = "HourlyFee", Value = "3000" },
                    new Setting { Key = "MonthlyFee", Value = "150000" }
                );

                context.SaveChanges();
            }
        }

    
    public static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "User", "Author" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }
    }
}