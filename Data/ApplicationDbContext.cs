using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BrooklynPearlManagement.Models;

namespace BrooklynPearlManagement.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Guest> Guests { get; set; }
    public DbSet<DiningTable> DiningTables { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Guest configuration
        modelBuilder.Entity<Guest>(entity =>
        {
            entity.Property(g => g.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(g => g.Email);
        });

        // DiningTable configuration — TableNumber must be unique
        modelBuilder.Entity<DiningTable>(entity =>
        {
            entity.HasIndex(t => t.TableNumber).IsUnique();
            entity.Property(t => t.Capacity).HasDefaultValue(1);
        });

        // Reservation configuration
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.Property(r => r.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            // One Guest has many Reservations — restrict delete to protect history
            entity.HasOne(r => r.Guest)
                .WithMany(g => g.Reservations)
                .HasForeignKey(r => r.GuestId)
                .OnDelete(DeleteBehavior.Restrict);

            // One DiningTable has many Reservations over time — restrict delete to protect history
            entity.HasOne(r => r.Table)
                .WithMany(t => t.Reservations)
                .HasForeignKey(r => r.TableId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
