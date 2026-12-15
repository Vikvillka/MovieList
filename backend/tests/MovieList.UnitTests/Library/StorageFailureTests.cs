using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class StorageFailureTests
{
    private static FailingDbContext SeedFailingDb(out LibraryMovie movie)
    {
        var seeded = LibraryMovieFactory.Create("Dune", releaseYear: 2021);
        movie = seeded;
        return FailingDbContext.Create(db => db.LibraryMovies.Add(seeded));
    }

    [Fact]
    public async Task PatchPropagatesStorageFailureAndLogsIt()
    {
        using var db = SeedFailingDb(out var movie);
        var logger = new ListLogger<LibraryService>();
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System, logger);

        await Assert.ThrowsAsync<DbUpdateException>(() => LibraryEndpoints.UpdateLibraryMovieAsync(
            movie.Id,
            new UpdateLibraryMovieRequest(null, default, PersonalNote: PatchJson.Of("\"Note\"")),
            service,
            CancellationToken.None));

        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Error, entry.Level);
        Assert.IsType<DbUpdateException>(entry.Exception);
    }

    [Fact]
    public async Task DeletePropagatesStorageFailureAndLogsIt()
    {
        using var db = SeedFailingDb(out var movie);
        var logger = new ListLogger<LibraryService>();
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System, logger);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => LibraryEndpoints.RemoveLibraryMovieAsync(movie.Id, service, CancellationToken.None));

        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Error, entry.Level);
    }
}
