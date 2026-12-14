using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Modules.Tmdb;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Tmdb;

public class TmdbDetailsEndpointTests
{
    [Fact]
    public async Task ReturnsGenresAndRuntime()
    {
        var tmdb = new FakeTmdbClient
        {
            Movie = new TmdbMovie(
                603,
                "The Matrix",
                ReleaseDate: "1999-03-30",
                Genres: ["Action", "Science Fiction"],
                RuntimeMinutes: 136)
        };

        var result = await TmdbEndpoints.GetDetailsAsync(603, tmdb, CancellationToken.None);

        var ok = Assert.IsType<Ok<TmdbMovieDto>>(result.Result);
        Assert.Equal(new[] { "Action", "Science Fiction" }, ok.Value!.Genres);
        Assert.Equal(136, ok.Value.RuntimeMinutes);
    }

    [Fact]
    public async Task UnknownIdReturns404()
    {
        var tmdb = new FakeTmdbClient { Movie = null };

        var result = await TmdbEndpoints.GetDetailsAsync(999999, tmdb, CancellationToken.None);

        AssertProblem(result.Result, 404);
    }

    [Fact]
    public async Task TmdbTimeoutReturns503()
    {
        var tmdb = new FakeTmdbClient { IsUnavailable = true };

        var result = await TmdbEndpoints.GetDetailsAsync(603, tmdb, CancellationToken.None);

        AssertProblem(result.Result, 503);
    }

    [Fact]
    public async Task NonPositiveIdReturns400WithoutCallingTmdb()
    {
        var tmdb = new FakeTmdbClient();

        var result = await TmdbEndpoints.GetDetailsAsync(0, tmdb, CancellationToken.None);

        AssertProblem(result.Result, 400);
        Assert.Equal(0, tmdb.CallCount);
    }

    private static void AssertProblem(object? result, int expectedStatus)
    {
        var problem = Assert.IsType<ProblemHttpResult>(result);
        Assert.Equal(expectedStatus, problem.StatusCode);
    }
}
