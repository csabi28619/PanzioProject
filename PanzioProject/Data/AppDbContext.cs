using Microsoft.EntityFrameworkCore;
using PanzioProject.Models;

namespace PanzioProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Guest> Guests => Set<Guest>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RoomType>(entity =>
            {
                entity.ToTable("RoomType", table =>
                {
                    table.HasCheckConstraint(
                        "CK_RoomType_Capacity",
                        "\"Capacity\" BETWEEN 1 AND 10");

                    table.HasCheckConstraint(
                        "CK_RoomType_PricePerNight",
                        "\"PricePerNight\" > 0");
                });

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(x => x.Name)
                    .IsUnique();

                entity.Property(x => x.Description)
                    .IsRequired(false);

                entity.HasMany(x => x.Rooms)
                    .WithOne(x => x.RoomType)
                    .HasForeignKey(x => x.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Room>(entity =>
            {
                entity.ToTable("Room");

                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.Number)
                    .IsUnique();

                entity.Property(x => x.IsActive)
                    .IsRequired();
            });

            modelBuilder.Entity<Guest>(entity =>
            {
                entity.ToTable("Guest");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(x => x.Email)
                    .IsRequired();

                entity.HasIndex(x => x.Email)
                    .IsUnique();

                entity.Property(x => x.RegisteredAt)
                    .IsRequired();
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable("Booking", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Booking_CheckOut",
                        "\"CheckOut\" > \"CheckIn\"");

                    table.HasCheckConstraint(
                        "CK_Booking_NumberOfGuests",
                        "\"NumberOfGuests\" >= 1");

                    table.HasCheckConstraint(
                        "CK_Booking_TotalPrice",
                        "\"TotalPrice\" >= 0");

                    table.HasCheckConstraint(
                        "CK_Booking_Status",
                        "\"Status\" IN ('Függő', 'Megerősített', 'Bejelentkezett', 'Kijelentkezett', 'Lemondott')");
                });

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Status)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(x => x.TotalPrice)
                    .IsRequired();

                entity.HasOne(x => x.Guest)
                    .WithMany(x => x.Bookings)
                    .HasForeignKey(x => x.GuestId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Room)
                    .WithMany(x => x.Bookings)
                    .HasForeignKey(x => x.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Review)
                    .WithOne(x => x.Booking)
                    .HasForeignKey<Review>(x => x.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable("Review", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Review_Rating",
                        "\"Rating\" BETWEEN 1 AND 5");
                });

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Comment)
                    .IsRequired(false);

                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                entity.HasIndex(x => x.BookingId)
                    .IsUnique();
            });
        }
    }
}