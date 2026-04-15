using LocalFlow.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalFlow.Api.Tests.Support;

/// <summary>
/// Creates an isolated in-memory <see cref="AppDbContext"/> per call (new database name).
/// </summary>
public static class InMemoryDatabase
{
    public static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }
}
