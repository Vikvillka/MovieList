using Microsoft.EntityFrameworkCore;
using MovieList.Api.Modules.Library;
using MovieList.Api.Modules.Tmdb;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class ReAddAfterRemovalTests
{
    [Fact]
    public async Task RemovedMovieCanBeAddedAgainWithANewRowAndDateAdded()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var tmdb = new FakeTmdbClient { Movie = new TmdbMovie(603, "The Matrix", ReleaseDate: "1999-03-30") };
        var firstAdd = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
        var secondAdd = firstAdd.AddDays(10);

        var first = await new LibraryService(db, tmdb, new FixedTimeProvider(firstAdd))
            .AddFromTmdbAsync(603, CancellationToken.None);
        var removed = await new LibraryService(db, tmdb, TimeProvider.System).RemoveAsync(first!.Id, CancellationToken.None);
        var second = await new LibraryService(db, tmdb, new FixedTimeProvider(secondAdd))
            .AddFromTmdbAsync(603, CancellationToken.None);

        Assert.True(removed);
        Assert.NotEqual(first.Id, second!.Id);
        Assert.Equal(secondAdd, second.DateAdded);
        Assert.Equal(1, await db.LibraryMovies.CountAsync());
    }
}
