using AutoPricerAI.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPricerAI.Data;

public class AutoPricerContext : DbContext
{
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<PriceEvaluation> PriceEvaluations => Set<PriceEvaluation>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=autopricer.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>()
            .HasMany(b => b.Vehicles)
            .WithOne(v => v.Brand)
            .HasForeignKey(v => v.BrandId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Vehicle>()
            .HasMany(v => v.Evaluations)
            .WithOne(e => e.Vehicle)
            .HasForeignKey(e => e.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
