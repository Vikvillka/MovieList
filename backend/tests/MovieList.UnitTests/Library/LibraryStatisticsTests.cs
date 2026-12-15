using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class LibraryStatisticsTests
{
    private static async Task<LibraryStatistics> GetStatisticsAsync(params LibraryMovie[] movies)
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.AddRange(movies);
        await db.SaveChangesAsync();

        return await new LibraryStatisticsQuery(db).GetAsync(CancellationToken.None);
    }

    [Fact]
    public async Task EmptyLibraryReturnsZerosAndNoAverage()
    {
        var stats = await GetStatisticsAsync();

        Assert.Equal(new LibraryStatistics(0, 0, 0, null), stats);
    }

    [Fact]
    public async Task CountsTotalAndEachStatus()
    {
        var stats = await GetStatisticsAsync(
            LibraryMovieFactory.Create("A"),
            LibraryMovieFactory.Create("B"),
            LibraryMovieFactory.Create("C", LibraryMovieRules.Watched));

        Assert.Equal(3, stats.Total);
        Assert.Equal(2, stats.WantToWatch);
        Assert.Equal(1, stats.Watched);
    }

    [Fact]
    public async Task AverageUsesOnlyRatedWatchedMoviesAndRoundsToOneDecimal()
    {
        var stats = await GetStatisticsAsync(
            LibraryMovieFactory.Create("A", LibraryMovieRules.Watched, rating: 8),
            LibraryMovieFactory.Create("B", LibraryMovieRules.Watched, rating: 7),
            LibraryMovieFactory.Create("C", LibraryMovieRules.Watched, rating: 7),
            LibraryMovieFactory.Create("D", LibraryMovieRules.Watched),
            LibraryMovieFactory.Create("E"));

        Assert.Equal(7.3m, stats.AveragePersonalRating);
    }

    [Fact]
    public async Task AverageIsNullWhenNoWatchedMovieIsRated()
    {
        var stats = await GetStatisticsAsync(
            LibraryMovieFactory.Create("A", LibraryMovieRules.Watched),
            LibraryMovieFactory.Create("B"));

        Assert.Null(stats.AveragePersonalRating);
    }

    [Fact]
    public async Task EndpointReturnsStatistics()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(LibraryMovieFactory.Create("A", LibraryMovieRules.Watched, rating: 9));
        await db.SaveChangesAsync();

        var result = await LibraryEndpoints.GetStatisticsAsync(new LibraryStatisticsQuery(db), CancellationToken.None);

        Assert.Equal(new LibraryStatistics(1, 0, 1, 9m), Assert.IsType<Ok<LibraryStatistics>>(result).Value);
    }
}
