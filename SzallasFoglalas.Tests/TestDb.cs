using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SzallasFoglalas.Api.Data;

namespace SzallasFoglalas.Tests
{
    // Minden teszt saját, memóriában lévő SQLite adatbázist kap a kezdeti adatokkal.
    public class TestDb : IDisposable
    {
        private readonly SqliteConnection _connection;

        public AppDbContext Context { get; }

        public TestDb()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new AppDbContext(options);
            Context.Database.EnsureCreated();
            SeedData.Load(Context);
            Context.ChangeTracker.Clear();
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
