using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Entities.Property;
using RealEstate.Domain.Entities.User;

namespace RealEstate.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Havli> Havlis { get; set; } = null!;
    public DbSet<DomApartment> DomApartments { get; set; } = null!;
    public DbSet<Apartment> Apartments { get; set; } = null!;
    public DbSet<Sale> Sales { get; set; } = null!;
    public DbSet<Rental> Rentals { get; set; } = null!;
    public DbSet<Price> Prices { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Havli>(b =>
        {
            b.ToTable("Havlis");
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(250);
            b.Property(x => x.Price).HasColumnType("decimal(18,2)");
            b.Property(x => x.ImageUrls)
                .HasConversion(
                    v => string.Join(";", v),
                    v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList());
        });

        modelBuilder.Entity<DomApartment>(b =>
        {
            b.ToTable("DomApartments");
            b.HasKey(x => x.Id);
            b.Property(x => x.Price).HasColumnType("decimal(18,2)");
            b.Property(x => x.ImageUrls)
                .HasConversion(
                    v => string.Join(";", v),
                    v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList());
        });

        modelBuilder.Entity<Apartment>(b =>
        {
            b.ToTable("Apartments");
            b.HasKey(x => x.Id);
            b.Property(x => x.MonthlyRent).HasColumnType("decimal(18,2)");
            b.Property(x => x.ImageUrls)
                .HasConversion(
                    v => string.Join(";", v),
                    v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList());
        });

        modelBuilder.Entity<Sale>(b => { b.ToTable("Sales"); b.HasKey(x => x.Id); b.Property(x => x.AgreePrice).HasColumnType("decimal(18,2)"); });
        modelBuilder.Entity<Rental>(b => { b.ToTable("Rentals"); b.HasKey(x => x.Id); b.Property(x => x.MonthlyPrice).HasColumnType("decimal(18,2)"); });
        modelBuilder.Entity<Price>(b => { b.ToTable("Prices"); b.HasKey(x => x.Id); b.Property(x => x.Amount).HasColumnType("decimal(18,2)"); });
    }
}
