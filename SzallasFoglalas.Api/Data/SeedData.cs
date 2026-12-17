using SzallasFoglalas.Api.Models;

namespace SzallasFoglalas.Api.Data
{
    public static class SeedData
    {
        // Csak üres adatbázisba tölt be adatokat.
        public static void Load(AppDbContext context)
        {
            if (context.RoomTypes.Any() || context.Guests.Any())
            {
                return;
            }

            context.RoomTypes.AddRange(
                new RoomType { Id = 1, Name = "Egyágyas", Capacity = 1, PricePerNight = 15000, Description = "Kis szoba egy főre." },
                new RoomType { Id = 2, Name = "Kétágyas", Capacity = 2, PricePerNight = 24000, Description = "Franciaágyas szoba két főre." },
                new RoomType { Id = 3, Name = "Családi", Capacity = 4, PricePerNight = 38000, Description = "Tágas szoba családoknak." });

            context.Rooms.AddRange(
                new Room { Id = 1, Number = "101", Floor = 1, RoomTypeId = 1 },
                new Room { Id = 2, Number = "102", Floor = 1, RoomTypeId = 1 },
                new Room { Id = 3, Number = "201", Floor = 2, RoomTypeId = 2 },
                new Room { Id = 4, Number = "202", Floor = 2, RoomTypeId = 2 },
                new Room { Id = 5, Number = "203", Floor = 2, RoomTypeId = 2 },
                new Room { Id = 6, Number = "204", Floor = 2, RoomTypeId = 2, IsActive = false },
                new Room { Id = 7, Number = "301", Floor = 3, RoomTypeId = 3 },
                new Room { Id = 8, Number = "302", Floor = 3, RoomTypeId = 3 });

            context.Guests.AddRange(
                new Guest { Id = 1, Name = "Kovács Anna", Email = "kovacs.anna@example.com", Phone = "+36 30 111 1111", RegisteredAt = new DateTime(2026, 9, 1) },
                new Guest { Id = 2, Name = "Nagy Péter", Email = "nagy.peter@example.com", Phone = "+36 20 222 2222", RegisteredAt = new DateTime(2026, 9, 10) },
                new Guest { Id = 3, Name = "Szabó Eszter", Email = "szabo.eszter@example.com", Phone = null, RegisteredAt = new DateTime(2026, 10, 2) },
                new Guest { Id = 4, Name = "Tóth Gábor", Email = "toth.gabor@example.com", Phone = "+36 70 444 4444", RegisteredAt = new DateTime(2026, 11, 5) },
                new Guest { Id = 5, Name = "Horváth Lilla", Email = "horvath.lilla@example.com", Phone = null, RegisteredAt = new DateTime(2026, 12, 1) });

            context.Bookings.AddRange(
                CreateBooking(1, 1, 1, new DateOnly(2026, 10, 5), new DateOnly(2026, 10, 8), 1, 45000, BookingStatus.CheckedOut, new DateTime(2026, 9, 20)),
                CreateBooking(2, 2, 3, new DateOnly(2026, 10, 12), new DateOnly(2026, 10, 16), 2, 96000, BookingStatus.CheckedOut, new DateTime(2026, 9, 25)),
                CreateBooking(3, 3, 7, new DateOnly(2026, 10, 30), new DateOnly(2026, 11, 2), 4, 114000, BookingStatus.CheckedOut, new DateTime(2026, 10, 3)),
                CreateBooking(4, 1, 4, new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 12), 2, 48000, BookingStatus.CheckedOut, new DateTime(2026, 10, 28)),
                CreateBooking(5, 4, 2, new DateOnly(2026, 11, 20), new DateOnly(2026, 11, 23), 1, 45000, BookingStatus.Cancelled, new DateTime(2026, 11, 6)),
                CreateBooking(6, 2, 8, new DateOnly(2026, 11, 27), new DateOnly(2026, 11, 29), 3, 76000, BookingStatus.CheckedOut, new DateTime(2026, 11, 15)),
                CreateBooking(7, 5, 3, new DateOnly(2026, 12, 15), new DateOnly(2026, 12, 19), 2, 96000, BookingStatus.CheckedIn, new DateTime(2026, 12, 2)),
                CreateBooking(8, 1, 7, new DateOnly(2026, 12, 22), new DateOnly(2026, 12, 27), 4, 190000, BookingStatus.Confirmed, new DateTime(2026, 12, 4)),
                CreateBooking(9, 3, 5, new DateOnly(2026, 12, 28), new DateOnly(2027, 1, 2), 2, 120000, BookingStatus.Confirmed, new DateTime(2026, 12, 8)),
                CreateBooking(10, 4, 1, new DateOnly(2027, 1, 8), new DateOnly(2027, 1, 10), 1, 30000, BookingStatus.Pending, new DateTime(2026, 12, 14)));

            context.Reviews.AddRange(
                new Review { Id = 1, BookingId = 1, Rating = 5, Comment = "Tiszta, csendes szoba.", CreatedOn = new DateOnly(2026, 10, 9) },
                new Review { Id = 2, BookingId = 2, Rating = 4, Comment = "Jó volt, a reggeli lehetne bőségesebb.", CreatedOn = new DateOnly(2026, 10, 18) },
                new Review { Id = 3, BookingId = 3, Rating = 5, Comment = "A gyerekek is jól érezték magukat.", CreatedOn = new DateOnly(2026, 11, 3) },
                new Review { Id = 4, BookingId = 6, Rating = 3, Comment = null, CreatedOn = new DateOnly(2026, 11, 30) });

            context.SaveChanges();
        }

        private static Booking CreateBooking(int id, int guestId, int roomId, DateOnly checkIn, DateOnly checkOut,
            int guestCount, int totalPrice, BookingStatus status, DateTime createdAt)
        {
            return new Booking
            {
                Id = id,
                GuestId = guestId,
                RoomId = roomId,
                CheckIn = checkIn,
                CheckOut = checkOut,
                GuestCount = guestCount,
                TotalPrice = totalPrice,
                Status = status,
                CreatedAt = createdAt
            };
        }
    }
}
