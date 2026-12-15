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
        }
    }
}
