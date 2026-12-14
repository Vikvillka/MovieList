using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class LibraryRatingFallbackSortTests
{
    [Fact]
    public async Task RatingSortWithNoRatedMoviesOrdersByTitle()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var now = DateTimeOffset.UtcNow;
        db.LibraryMovies.AddRange(
            LibraryMovieFactory.Create("Zulu", LibraryMovieRules.Watched, dateAdded: now),
            LibraryMovieFactory.Create("Alpha", LibraryMovieRules.Watched, dateAdded: now.AddDays(-1)));
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        var movies = await service.ListAsync("all", null, "rating_desc", CancellationToken.None);

        Assert.Equal(["Alpha", "Zulu"], movies.Select(m => m.Title));
    }

    [Fact]
    public async Task RatingSortWithRatedMoviesKeepsDateAddedTieBreak()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var now = DateTimeOffset.UtcNow;
        db.LibraryMovies.AddRange(
            LibraryMovieFactory.Create("Rated", LibraryMovieRules.Watched, rating: 7, dateAdded: now.AddDays(-3)),
            LibraryMovieFactory.Create("Alpha", LibraryMovieRules.Watched, dateAdded: now.AddDays(-1)),
            LibraryMovieFactory.Create("Zulu", LibraryMovieRules.Watched, dateAdded: now));
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        var movies = await service.ListAsync("all", null, "rating_desc", CancellationToken.None);

        Assert.Equal(["Rated", "Zulu", "Alpha"], movies.Select(m => m.Title));
    }
}
