using DACS;
using DACS.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Vehicle> Vehicles { get; set; } = null!;
    public DbSet<ParkingSlot> ParkingSlots { get; set; } = null!;

    public DbSet<VehicleEntry> VehicleEntries { get; set; }
    public DbSet<Customer> Customers { get; set; }

    public DbSet<VehicleOut> VehicleOuts { get; set; }

    public DbSet<Setting> Settings { get; set; }


    // Các DbSet khác của bạn ở đây (nếu có)
}
