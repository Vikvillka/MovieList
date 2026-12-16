using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Modules.Library;
using MovieList.Api.Modules.Tmdb;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Tmdb;

public class TmdbCollectionEndpointTests
{
    [Fact]
    public async Task UnknownKeyReturns404WithoutCallingTmdb()
    {
        var tmdb = new FakeTmdbClient();

        var result = await TmdbEndpoints.GetCollectionAsync("nope", tmdb, InMemoryAppDbContextFactory.Create(), CancellationToken.None);

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(404, problem.StatusCode);
        Assert.Equal(0, tmdb.CallCount);
    }

    [Theory]
    [InlineData("top_rated")]
    [InlineData("new_releases")]
    [InlineData("thriller")]
    [InlineData("horror")]
    [InlineData("drama")]
    [InlineData("comedy")]
    [InlineData("sci_fi")]
    [InlineData("action")]
    [InlineData("animation")]
    public async Task KnownKeyReturnsItsMovies(string key)
    {
        var tmdb = new FakeTmdbClient
        {
            CollectionPage = new TmdbSearchPage(1, 1, Enumerable.Range(1, 20).Select(i => new TmdbMovie(i, $"Movie {i}")).ToList())
        };

        var result = await TmdbEndpoints.GetCollectionAsync(key, tmdb, InMemoryAppDbContextFactory.Create(), CancellationToken.None);

        var ok = Assert.IsType<Ok<TmdbCollectionDto>>(result.Result);
        Assert.Equal(key, ok.Value!.Key);
        Assert.Equal(20, ok.Value.Results.Count);
        Assert.Equal(key, tmdb.LastCollection!.Key);
    }

    [Fact]
    public async Task MarksOnlyMoviesAlreadyInLibraryAsInLibrary()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(new LibraryMovie
        {
            Id = Guid.NewGuid(),
            Source = "tmdb",
            TmdbId = 2,
            Title = "Movie 2",
            NormalizedTitle = "movie 2",
            Status = "want_to_watch",
            DateAdded = DateTimeOffset.UtcNow,
        });
        await db.SaveChangesAsync();
        var tmdb = new FakeTmdbClient
        {
            CollectionPage = new TmdbSearchPage(1, 1, [new TmdbMovie(1, "Movie 1"), new TmdbMovie(2, "Movie 2")])
        };

        var result = await TmdbEndpoints.GetCollectionAsync("drama", tmdb, db, CancellationToken.None);

        var results = Assert.IsType<Ok<TmdbCollectionDto>>(result.Result).Value!.Results;
        Assert.False(results[0].InLibrary);
        Assert.True(results[1].InLibrary);
    }

    [Fact]
    public async Task ReturnsAtMostTwentyMovies()
    {
        var tmdb = new FakeTmdbClient
        {
            CollectionPage = new TmdbSearchPage(1, 1, Enumerable.Range(1, 25).Select(i => new TmdbMovie(i, $"Movie {i}")).ToList())
        };

        var result = await TmdbEndpoints.GetCollectionAsync("horror", tmdb, InMemoryAppDbContextFactory.Create(), CancellationToken.None);

        Assert.Equal(20, Assert.IsType<Ok<TmdbCollectionDto>>(result.Result).Value!.Results.Count);
    }

    [Fact]
    public async Task TmdbFailureReturns503()
    {
        var tmdb = new FakeTmdbClient { IsUnavailable = true };

        var result = await TmdbEndpoints.GetCollectionAsync("action", tmdb, InMemoryAppDbContextFactory.Create(), CancellationToken.None);

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(503, problem.StatusCode);
    }
}
