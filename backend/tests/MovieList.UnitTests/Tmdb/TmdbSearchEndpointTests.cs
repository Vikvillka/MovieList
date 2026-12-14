using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Modules.Tmdb;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Tmdb;

public class TmdbSearchEndpointTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyQueryReturns400WithoutCallingTmdb(string? query)
    {
        var tmdb = new FakeTmdbClient();

        var result = await TmdbEndpoints.SearchAsync(query, 1, tmdb, CancellationToken.None);

        AssertProblem(result.Result, 400);
        Assert.Equal(0, tmdb.CallCount);
    }

    [Fact]
    public async Task QueryLongerThan200CharactersReturns400WithoutCallingTmdb()
    {
        var tmdb = new FakeTmdbClient();

        var result = await TmdbEndpoints.SearchAsync(new string('a', 201), 1, tmdb, CancellationToken.None);

        AssertProblem(result.Result, 400);
        Assert.Equal(0, tmdb.CallCount);
    }

    [Fact]
    public async Task PageBelowOneReturns400WithoutCallingTmdb()
    {
        var tmdb = new FakeTmdbClient();

        var result = await TmdbEndpoints.SearchAsync("matrix", 0, tmdb, CancellationToken.None);

        AssertProblem(result.Result, 400);
        Assert.Equal(0, tmdb.CallCount);
    }

    [Fact]
    public async Task ReturnsPageWithTwentyResults()
    {
        var tmdb = new FakeTmdbClient
        {
            SearchPage = new TmdbSearchPage(
                2,
                5,
                Enumerable.Range(1, 20).Select(i => new TmdbMovie(i, $"Movie {i}")).ToList())
        };

        var result = await TmdbEndpoints.SearchAsync("movie", 2, tmdb, CancellationToken.None);

        var ok = Assert.IsType<Ok<TmdbSearchPageDto>>(result.Result);
        var page = ok.Value!;
        Assert.Equal(2, page.Page);
        Assert.Equal(5, page.TotalPages);
        Assert.Equal(20, page.Results.Count);
        Assert.Equal(1, page.Results[0].TmdbId);
        Assert.Equal(1, tmdb.CallCount);
    }

    [Fact]
    public async Task TmdbFailureReturns503()
    {
        var tmdb = new FakeTmdbClient { IsUnavailable = true };

        var result = await TmdbEndpoints.SearchAsync("matrix", 1, tmdb, CancellationToken.None);

        AssertProblem(result.Result, 503);
    }

    private static void AssertProblem(object? result, int expectedStatus)
    {
        var problem = Assert.IsType<ProblemHttpResult>(result);
        Assert.Equal(expectedStatus, problem.StatusCode);
    }
}
