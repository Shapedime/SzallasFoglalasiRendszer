using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RoomType>(entity =>
            {
                entity.Property(t => t.Name).IsRequired().HasMaxLength(50);
                entity.HasIndex(t => t.Name).IsUnique();
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_RoomType_Capacity", "Capacity BETWEEN 1 AND 10");
                    t.HasCheckConstraint("CK_RoomType_PricePerNight", "PricePerNight > 0");
                });
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.Property(r => r.Number).IsRequired().HasMaxLength(10);
                entity.HasIndex(r => r.Number).IsUnique();
                entity.HasOne(r => r.RoomType)
                    .WithMany(t => t.Rooms)
                    .HasForeignKey(r => r.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Guest>(entity =>
            {
                entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
                entity.Property(g => g.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(g => g.Email).IsUnique();
                entity.Property(g => g.Phone).HasMaxLength(30);
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
                entity.HasOne(b => b.Guest)
                    .WithMany(g => g.Bookings)
                    .HasForeignKey(b => b.GuestId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(b => b.Room)
                    .WithMany(r => r.Bookings)
                    .HasForeignKey(b => b.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Booking_Dates", "CheckOut > CheckIn");
                    t.HasCheckConstraint("CK_Booking_GuestCount", "GuestCount >= 1");
                    t.HasCheckConstraint("CK_Booking_TotalPrice", "TotalPrice >= 0");
                });
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.Property(r => r.Comment).HasMaxLength(1000);
                entity.HasOne(r => r.Booking)
                    .WithOne(b => b.Review)
                    .HasForeignKey<Review>(r => r.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(r => r.BookingId).IsUnique();
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Review_Rating", "Rating BETWEEN 1 AND 5");
                });
            });
        }
    }
}
