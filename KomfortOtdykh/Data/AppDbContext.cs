using Microsoft.EntityFrameworkCore;

namespace KomfortOtdykh.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Country>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(80).IsRequired();
            entity.Property(c => c.Code).HasMaxLength(2).IsRequired();
            entity.Property(c => c.Description).HasMaxLength(500).IsRequired();
            entity.HasIndex(c => c.Code).IsUnique();
            entity.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.Property(c => c.FullName).HasMaxLength(120).IsRequired();
            entity.Property(c => c.Email).HasMaxLength(160).IsRequired();
            entity.Property(c => c.Phone).HasMaxLength(32).IsRequired();
            entity.Property(c => c.PassportNumber).HasMaxLength(32);
            entity.HasIndex(c => c.Email).IsUnique();
        });

        modelBuilder.Entity<Tour>(entity =>
        {
            entity.Property(t => t.Title).HasMaxLength(140).IsRequired();
            entity.Property(t => t.City).HasMaxLength(80).IsRequired();
            entity.Property(t => t.Hotel).HasMaxLength(140).IsRequired();
            entity.Property(t => t.Description).HasMaxLength(2000).IsRequired();
            entity.Property(t => t.MealPlan).HasMaxLength(80).IsRequired();
            entity.Property(t => t.Price).HasPrecision(12, 2);
            entity.HasIndex(t => t.StartDate);
            entity.HasOne(t => t.Country)
                .WithMany(c => c.Tours)
                .HasForeignKey(t => t.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.Property(b => b.TotalPrice).HasPrecision(12, 2);
            entity.Property(b => b.Comment).HasMaxLength(500);
            entity.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(b => b.Status);
            entity.HasOne(b => b.Client)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(b => b.Tour)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TourId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(p => p.Amount).HasPrecision(12, 2);
            entity.Property(p => p.Note).HasMaxLength(300);
            entity.Property(p => p.Method).HasConversion<string>().HasMaxLength(20);
            entity.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasOne(p => p.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.Property(u => u.Login).HasMaxLength(60).IsRequired();
            entity.Property(u => u.PasswordHash).HasMaxLength(200).IsRequired();
            entity.Property(u => u.DisplayName).HasMaxLength(80).IsRequired();
            entity.HasIndex(u => u.Login).IsUnique();
        });
    }
}
