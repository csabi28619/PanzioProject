
using Microsoft.EntityFrameworkCore;
using PanzioProject.Data;
using PanzioProject.Models;

namespace PanzioProject.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.RoomTypes.Any())
        {
            return;
        }

        var roomTypes = new List<RoomType>
        {
            new RoomType
            {
                Id = 1,
                Name = "Egyágyas",
                Capacity = 1,
                PricePerNight = 18000,
                Description = "Kényelmes szoba egy személy részére."
            },
            new RoomType
            {
                Id = 2,
                Name = "Kétágyas",
                Capacity = 2,
                PricePerNight = 26000,
                Description = "Két személy számára alkalmas szoba."
            },
            new RoomType
            {
                Id = 3,
                Name = "Családi",
                Capacity = 4,
                PricePerNight = 42000,
                Description = "Tágas szoba családok számára."
            }
        };

        context.RoomTypes.AddRange(roomTypes);
        context.SaveChanges();

        var rooms = new List<Room>
        {
            new Room { Id = 1, Number = 101, Floor = 1, RoomTypeId = 1, IsActive = true },
            new Room { Id = 2, Number = 102, Floor = 1, RoomTypeId = 1, IsActive = true },
            new Room { Id = 3, Number = 201, Floor = 2, RoomTypeId = 2, IsActive = true },
            new Room { Id = 4, Number = 202, Floor = 2, RoomTypeId = 2, IsActive = true },
            new Room { Id = 5, Number = 203, Floor = 2, RoomTypeId = 2, IsActive = true },
            new Room { Id = 6, Number = 301, Floor = 3, RoomTypeId = 3, IsActive = true },
            new Room { Id = 7, Number = 302, Floor = 3, RoomTypeId = 3, IsActive = true },
            new Room { Id = 8, Number = 303, Floor = 3, RoomTypeId = 3, IsActive = false }
        };

        context.Rooms.AddRange(rooms);
        context.SaveChanges();

        var guests = new List<Guest>
        {
            new Guest { Id = 1, Name = "Kovács Péter", Email = "peter@example.com", Phone = "+36301234567" },
            new Guest { Id = 2, Name = "Nagy Anna", Email = "anna@example.com", Phone = "+36302345678" },
            new Guest { Id = 3, Name = "Szabó Gábor", Email = "gabor@example.com", Phone = "+36303456789" },
            new Guest { Id = 4, Name = "Tóth Eszter", Email = "eszter@example.com", Phone = "+36304567890" },
            new Guest { Id = 5, Name = "Kiss Balázs", Email = "balazs@example.com", Phone = "+36305678901" }
        };

        context.Guests.AddRange(guests);
        context.SaveChanges();

        var today = DateTime.Today;

        var bookings = new List<Booking>
        {
            new Booking
            {
                Id = 1, GuestId = 1, RoomId = 1,
                CheckIn = today.AddDays(-30),
                CheckOut = today.AddDays(-28),
                NumberOfGuests = 1,
                Status = "Kijelentkezett",
                TotalPrice = 36000
            },
            new Booking
            {
                Id = 2, GuestId = 2, RoomId = 3,
                CheckIn = today.AddDays(-25),
                CheckOut = today.AddDays(-22),
                NumberOfGuests = 2,
                Status = "Kijelentkezett",
                TotalPrice = 78000
            },
            new Booking
            {
                Id = 3, GuestId = 3, RoomId = 6,
                CheckIn = today.AddDays(-20),
                CheckOut = today.AddDays(-18),
                NumberOfGuests = 3,
                Status = "Kijelentkezett",
                TotalPrice = 84000
            },
            new Booking
            {
                Id = 4, GuestId = 4, RoomId = 2,
                CheckIn = today.AddDays(-15),
                CheckOut = today.AddDays(-12),
                NumberOfGuests = 1,
                Status = "Kijelentkezett",
                TotalPrice = 54000
            },
            new Booking
            {
                Id = 5, GuestId = 5, RoomId = 4,
                CheckIn = today.AddDays(5),
                CheckOut = today.AddDays(8),
                NumberOfGuests = 2,
                Status = "Megerősített",
                TotalPrice = 78000
            },
            new Booking
            {
                Id = 6, GuestId = 1, RoomId = 5,
                CheckIn = today.AddDays(10),
                CheckOut = today.AddDays(12),
                NumberOfGuests = 2,
                Status = "Függő",
                TotalPrice = 52000
            },
            new Booking
            {
                Id = 7, GuestId = 2, RoomId = 7,
                CheckIn = today.AddDays(15),
                CheckOut = today.AddDays(18),
                NumberOfGuests = 4,
                Status = "Megerősített",
                TotalPrice = 126000
            },
            new Booking
            {
                Id = 8, GuestId = 3, RoomId = 1,
                CheckIn = today.AddDays(25),
                CheckOut = today.AddDays(27),
                NumberOfGuests = 1,
                Status = "Függő",
                TotalPrice = 36000
            },
            new Booking
            {
                Id = 9, GuestId = 4, RoomId = 2,
                CheckIn = today.AddDays(30),
                CheckOut = today.AddDays(33),
                NumberOfGuests = 1,
                Status = "Megerősített",
                TotalPrice = 54000
            },
            new Booking
            {
                Id = 10, GuestId = 5, RoomId = 8,
                CheckIn = today.AddDays(35),
                CheckOut = today.AddDays(37),
                NumberOfGuests = 4,
                Status = "Lemondott",
                TotalPrice = 84000
            }
        };

        context.Bookings.AddRange(bookings);
        context.SaveChanges();

        var reviews = new List<Review>
        {
            new Review
            {
                Id = 1,
                BookingId = 1,
                Rating = 5,
                Comment = "Nagyon tiszta és kényelmes szoba volt.",
                CreatedAt = today.AddDays(-27)
            },
            new Review
            {
                Id = 2,
                BookingId = 2,
                Rating = 4,
                Comment = "Kedves személyzet, jó elhelyezkedés.",
                CreatedAt = today.AddDays(-21)
            },
            new Review
            {
                Id = 3,
                BookingId = 3,
                Rating = 5,
                Comment = "Nagyszerű családi szállás, ajánlom!",
                CreatedAt = today.AddDays(-17)
            }
        };

        context.Reviews.AddRange(reviews);
        context.SaveChanges();
    }
}
