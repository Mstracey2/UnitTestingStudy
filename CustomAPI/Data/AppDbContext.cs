using System;
using CustomAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace CustomAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)  : DbContext(options)
{
     public DbSet<VehicleModel> Vehicles { get; set; }      // ← becomes the "Vehicles" TABLE

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var vehicle = modelBuilder.Entity<VehicleModel>();

        vehicle.HasKey(v => v.ModelNumber);                   // ← PRIMARY KEY
        vehicle.Property(v => v.ModelNumber).ValueGeneratedNever();   // ← you supply it, the DB doesn't
        vehicle.Property(v => v.Brand).HasMaxLength(50);
        vehicle.Property(v => v.Type).HasMaxLength(50);
    }
}
