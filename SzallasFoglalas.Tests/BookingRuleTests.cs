using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Tests
{
    // A kezdeti adatokban a 201-es szoba (Id 3) december 15-től 19-ig foglalt,
    // a 204-es (Id 6) inaktív, a 101-es (Id 1) egyágyas,
    // a 102-es (Id 2) november 20-23-ra szóló foglalása le van mondva.
    public class BookingRuleTests
    {
        private static BookingSaveDto NewBooking(int roomId, DateOnly checkIn, DateOnly checkOut, int guestCount)
        {
            return new BookingSaveDto
            {
                GuestId = 2,
                RoomId = roomId,
                CheckIn = checkIn,
                CheckOut = checkOut,
                GuestCount = guestCount
            };
        }

        [Fact]
        public async Task Create_OverlappingBooking_ThrowsConflict()
        {
            using var db = new TestDb();
            var service = new BookingService(db.Context);

            var dto = NewBooking(3, new DateOnly(2026, 12, 18), new DateOnly(2026, 12, 20), 2);

            await Assert.ThrowsAsync<ConflictException>(() => service.Create(dto));
        }

        [Fact]
        public async Task Create_ArrivalOnCheckOutDay_IsAllowed()
        {
            using var db = new TestDb();
            var service = new BookingService(db.Context);

            var dto = NewBooking(3, new DateOnly(2026, 12, 19), new DateOnly(2026, 12, 21), 2);
            var created = await service.Create(dto);

            Assert.Equal("201", created.RoomNumber);
        }

        [Fact]
        public async Task Create_OnCancelledBookingDates_IsAllowed()
        {
            using var db = new TestDb();
            var service = new BookingService(db.Context);

            var dto = NewBooking(2, new DateOnly(2026, 11, 20), new DateOnly(2026, 11, 23), 1);
            var created = await service.Create(dto);

            Assert.Equal("102", created.RoomNumber);
        }

        [Fact]
        public async Task Create_InactiveRoom_ThrowsBusinessRule()
        {
            using var db = new TestDb();
            var service = new BookingService(db.Context);

            var dto = NewBooking(6, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 3), 1);

            await Assert.ThrowsAsync<BusinessRuleException>(() => service.Create(dto));
        }

        [Fact]
        public async Task Create_MoreGuestsThanCapacity_ThrowsBusinessRule()
        {
            using var db = new TestDb();
            var service = new BookingService(db.Context);

            var dto = NewBooking(1, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 3), 2);

            await Assert.ThrowsAsync<BusinessRuleException>(() => service.Create(dto));
        }

        [Fact]
        public async Task Create_CalculatesTotalPrice()
        {
            using var db = new TestDb();
            var service = new BookingService(db.Context);

            // Kétágyas szoba, 24 000 Ft/éjszaka, 3 éjszaka.
            var dto = NewBooking(4, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 4), 2);
            var created = await service.Create(dto);

            Assert.Equal(72000, created.TotalPrice);
        }

        [Fact]
        public async Task Update_OwnBooking_DoesNotConflictWithItself()
        {
            using var db = new TestDb();
            var service = new BookingService(db.Context);

            // A 7-es foglalás meghosszabbítása egy nappal.
            var dto = new BookingSaveDto
            {
                GuestId = 5,
                RoomId = 3,
                CheckIn = new DateOnly(2026, 12, 15),
                CheckOut = new DateOnly(2026, 12, 20),
                GuestCount = 2
            };
            var updated = await service.Update(7, dto);

            Assert.Equal(120000, updated.TotalPrice);
        }
    }
}
