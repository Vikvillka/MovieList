using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;

namespace MovieList.UnitTests.Infrastructure;

/// <summary>
/// Creates an <see cref="AppDbContext"/> backed by the EF Core InMemory provider.
/// No database server is used; each call gets an isolated store.
/// </summary>
internal static class InMemoryAppDbContextFactory
{
    public static AppDbContext Create(string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
