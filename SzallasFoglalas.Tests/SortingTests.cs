using SzallasFoglalas.Api.Exceptions;
using SzallasFoglalas.Api.Services;

namespace SzallasFoglalas.Tests
{
    public class SortingTests
    {
        [Fact]
        public async Task Guests_SortedByRegistrationDescending()
        {
            using var db = new TestDb();
            var service = new GuestService(db.Context);

            var result = await service.GetAll("registered", true, 1, 10);

            Assert.Equal(new[] { 5, 4, 3, 2, 1 }, result.Items.Select(g => g.Id));
        }

        [Fact]
        public async Task Bookings_SortedByPriceDescending()
        {
            using var db = new TestDb();
            var service = new BookingService(db.Context);

            var result = await service.GetAll(null, null, null, null, "price", true, 1, 3);

            Assert.Equal(10, result.TotalCount);
            Assert.Equal(new[] { 190000, 120000, 114000 }, result.Items.Select(b => b.TotalPrice));
        }

        [Fact]
        public async Task Reviews_SortedByRating()
        {
            using var db = new TestDb();
            var service = new ReviewService(db.Context);

            var result = await service.GetAll(null, "rating", false, 1, 10);

            Assert.Equal(new[] { 3, 4, 5, 5 }, result.Items.Select(r => r.Rating));
        }

        [Fact]
        public async Task UnknownSortField_ThrowsBusinessRule()
        {
            using var db = new TestDb();

            await Assert.ThrowsAsync<BusinessRuleException>(() => new GuestService(db.Context).GetAll("szin", false, 1, 10));
            await Assert.ThrowsAsync<BusinessRuleException>(() => new BookingService(db.Context).GetAll(null, null, null, null, "szin", false, 1, 10));
            await Assert.ThrowsAsync<BusinessRuleException>(() => new ReviewService(db.Context).GetAll(null, "szin", false, 1, 10));
        }
    }
}
