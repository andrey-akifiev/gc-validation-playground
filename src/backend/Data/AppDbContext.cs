using Microsoft.EntityFrameworkCore;
using GcValidationPlayground.Api.Entities;

namespace GcValidationPlayground.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Location> Locations => Set<Location>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(e =>
        {
            e.ToTable("Accounts");
            e.HasKey(a => a.AccNumber);
            e.Property(a => a.AccNumber).HasMaxLength(15);
            e.Property(a => a.PolicyTermNumber).HasMaxLength(15);
            e.Property(a => a.Lob).HasMaxLength(15);
            e.Property(a => a.CedantName).HasMaxLength(15);
            e.Property(a => a.PolNumber).HasMaxLength(15);
            e.Property(a => a.Perils).HasMaxLength(15);
        });

        modelBuilder.Entity<Location>(e =>
        {
            e.ToTable("Locations");
            e.HasKey(l => new { l.AccNumber, l.LocNumber });
            e.HasOne<Account>()
                .WithMany()
                .HasForeignKey(l => l.AccNumber)
                .OnDelete(DeleteBehavior.Restrict);
            e.Property(l => l.AccNumber).HasMaxLength(15);
            e.Property(l => l.StreetAddress).HasMaxLength(200);
            e.Property(l => l.City).HasMaxLength(15);
            e.Property(l => l.Area).HasMaxLength(15);
            e.Property(l => l.PostalCode).HasMaxLength(15);
            e.Property(l => l.CountryCode).HasMaxLength(3);
        });
    }
}
