using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Modules.Library;
using MovieList.Api.Modules.Tmdb;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class AddTmdbMovieTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 10, 30, 0, TimeSpan.Zero);

    private static readonly TmdbMovie Matrix = new(
        603,
        "The Matrix",
        OriginalTitle: "The Matrix",
        ReleaseDate: "1999-03-30",
        PosterPath: "/matrix.jpg",
        Overview: "A hacker learns the truth.",
        VoteAverage: 8.2,
        Genres: ["Action", "Science Fiction"],
        RuntimeMinutes: 136);

    [Fact]
    public async Task ServiceStoresTmdbMovieWithWantToWatchStatus()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient { Movie = Matrix }, new FixedTimeProvider(Now));

        var added = await service.AddFromTmdbAsync(603, CancellationToken.None);

        Assert.NotNull(added);
        var stored = await db.LibraryMovies.SingleAsync();
        Assert.Equal("tmdb", stored.Source);
        Assert.Equal(603, stored.TmdbId);
        Assert.Equal("want_to_watch", stored.Status);
        Assert.Equal("the matrix", stored.NormalizedTitle);
        Assert.Equal(Now, stored.DateAdded);
    }

    [Fact]
    public async Task ServiceReturnsNullAndStoresNothingForUnknownTmdbId()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient { Movie = null }, new FixedTimeProvider(Now));

        var added = await service.AddFromTmdbAsync(999999, CancellationToken.None);

        Assert.Null(added);
        Assert.Empty(db.LibraryMovies);
    }

    [Fact]
    public async Task ServiceThrowsAndStoresNothingWhenTmdbIsUnavailable()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient { IsUnavailable = true }, new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<TmdbUnavailableException>(() => service.AddFromTmdbAsync(603, CancellationToken.None));
        Assert.Empty(db.LibraryMovies);
    }

    [Fact]
    public async Task EndpointReturns201WithTmdbSourceAndWantToWatchStatus()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient { Movie = Matrix }, new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddTmdbMovieAsync(
            new AddTmdbMovieRequest(603), service, CancellationToken.None);

        var created = Assert.IsType<Created<LibraryMovieDto>>(result.Result);
        Assert.Equal("tmdb", created.Value!.Source);
        Assert.Equal(603, created.Value.TmdbId);
        Assert.Equal("want_to_watch", created.Value.Status);
        Assert.Equal($"/api/library/{created.Value.Id}", created.Location);
    }

    [Fact]
    public async Task EndpointReturns404ForUnknownTmdbId()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient { Movie = null }, new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddTmdbMovieAsync(
            new AddTmdbMovieRequest(999999), service, CancellationToken.None);

        AssertProblem(result.Result, 404);
    }

    [Fact]
    public async Task EndpointReturns503WhenTmdbIsUnavailable()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient { IsUnavailable = true }, new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddTmdbMovieAsync(
            new AddTmdbMovieRequest(603), service, CancellationToken.None);

        AssertProblem(result.Result, 503);
        Assert.Empty(db.LibraryMovies);
    }

    [Fact]
    public async Task EndpointReturns400ForNonPositiveTmdbIdWithoutCallingTmdb()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var tmdb = new FakeTmdbClient { Movie = Matrix };
        var service = new LibraryService(db, tmdb, new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddTmdbMovieAsync(
            new AddTmdbMovieRequest(0), service, CancellationToken.None);

        AssertProblem(result.Result, 400);
        Assert.Equal(0, tmdb.CallCount);
    }

    private static void AssertProblem(object? result, int expectedStatus)
    {
        var problem = Assert.IsType<ProblemHttpResult>(result);
        Assert.Equal(expectedStatus, problem.StatusCode);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
