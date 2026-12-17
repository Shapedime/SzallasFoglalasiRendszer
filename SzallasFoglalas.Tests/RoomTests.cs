using SzallasFoglalas.Api.Dtos;
using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Tests
{
    public class RoomTests
    {
        [Fact]
        public async Task GetAvailable_LeavesOutBookedInactiveAndSmallRooms()
        {
            using var db = new TestDb();
            var service = new RoomService(db.Context);

            var rooms = await service.GetAvailable(new DateOnly(2026, 12, 23), new DateOnly(2026, 12, 26), 2);
            var numbers = rooms.Select(r => r.Number).ToList();

            Assert.Contains("201", numbers);
            Assert.DoesNotContain("301", numbers);
            Assert.DoesNotContain("204", numbers);
            Assert.DoesNotContain("101", numbers);
        }

        [Fact]
        public async Task GetAvailable_CancelledBookingDoesNotBlockRoom()
        {
            using var db = new TestDb();
            var service = new RoomService(db.Context);

            var rooms = await service.GetAvailable(new DateOnly(2026, 11, 20), new DateOnly(2026, 11, 23), 1);

            Assert.Contains(rooms, r => r.Number == "102");
        }

        [Fact]
        public async Task GetAvailable_WrongDates_ThrowsBusinessRule()
        {
            using var db = new TestDb();
            var service = new RoomService(db.Context);

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => service.GetAvailable(new DateOnly(2026, 12, 26), new DateOnly(2026, 12, 23), 2));
        }

        [Fact]
        public async Task GetAll_ReturnsPageAndTotalCount()
        {
            using var db = new TestDb();
            var service = new RoomService(db.Context);

            var result = await service.GetAll(null, null, "number", false, 2, 3);

            Assert.Equal(8, result.TotalCount);
            Assert.Equal(3, result.Items.Count);
            Assert.Equal("202", result.Items[0].Number);
        }

        [Fact]
        public async Task GetAll_UnknownSortField_ThrowsBusinessRule()
        {
            using var db = new TestDb();
            var service = new RoomService(db.Context);

            await Assert.ThrowsAsync<BusinessRuleException>(() => service.GetAll(null, null, "szin", false, 1, 10));
        }

        [Fact]
        public async Task Delete_RoomWithBookings_ThrowsConflict()
        {
            using var db = new TestDb();
            var service = new RoomService(db.Context);

            await Assert.ThrowsAsync<ConflictException>(() => service.Delete(1));
        }

        [Fact]
        public async Task CreateRoomType_DuplicateName_ThrowsConflict()
        {
            using var db = new TestDb();
            var service = new RoomTypeService(db.Context);

            var dto = new RoomTypeSaveDto { Name = "Egyágyas", Capacity = 1, PricePerNight = 10000 };

            await Assert.ThrowsAsync<ConflictException>(() => service.Create(dto));
        }

        [Fact]
        public async Task DeleteRoomType_WithRooms_ThrowsConflict()
        {
            using var db = new TestDb();
            var service = new RoomTypeService(db.Context);

            await Assert.ThrowsAsync<ConflictException>(() => service.Delete(1));
        }

        [Fact]
        public async Task OccupancyReport_CountsBookedRoomsPerType()
        {
            using var db = new TestDb();
            var service = new ReportService(db.Context);

            var report = await service.GetOccupancyByRoomType(new DateOnly(2026, 12, 1), new DateOnly(2027, 1, 1));
            var doubleRooms = report.Single(r => r.RoomTypeName == "Kétágyas");

            Assert.Equal(4, doubleRooms.RoomCount);
            Assert.Equal(2, doubleRooms.BookedRoomCount);
            Assert.Equal(50, doubleRooms.OccupancyPercent);
        }
    }
}
