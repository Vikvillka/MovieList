using System.Diagnostics;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class LibraryPerformanceTests
{
    private const int MovieCount = 500;
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(1);

    [Theory]
    [InlineData("all", "movie 4", "added_desc")]
    [InlineData("watched", null, "title_asc")]
    [InlineData("want_to_watch", "movie", "year_desc")]
    [InlineData("watched", "movie 1", "rating_desc")]
    public async Task SearchFilterAndSortOf500MoviesFinishWithinOneSecond(string status, string? query, string sort)
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var start = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        db.LibraryMovies.AddRange(Enumerable.Range(1, MovieCount).Select(i => LibraryMovieFactory.Create(
            $"Movie {i}",
            status: i % 2 == 0 ? LibraryMovieRules.Watched : LibraryMovieRules.WantToWatch,
            releaseYear: (short)(1950 + i % 70),
            rating: i % 2 == 0 ? (short)(1 + i % 10) : null,
            dateAdded: start.AddMinutes(i))));
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        var stopwatch = Stopwatch.StartNew();
        var movies = await service.ListAsync(status, query, sort, CancellationToken.None);
        stopwatch.Stop();

        Assert.NotEmpty(movies);
        Assert.True(stopwatch.Elapsed < Limit, $"Listing took {stopwatch.ElapsedMilliseconds} ms.");
    }
}
