using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class LibraryWithoutTmdbTests
{
    [Fact]
    public async Task ListWithSearchFilterAndSortReturnsOkWithoutTmdbCalls()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(LibraryMovieFactory.Create("The Matrix", LibraryMovieRules.Watched, rating: 9));
        await db.SaveChangesAsync();
        var tmdb = new FakeTmdbClient { IsUnavailable = true };
        var service = new LibraryService(db, tmdb, TimeProvider.System);

        var result = await LibraryEndpoints.ListLibraryMoviesAsync(
            service,
            CancellationToken.None,
            status: LibraryMovieRules.Watched,
            q: "matrix",
            sort: "rating_desc");

        var ok = Assert.IsType<Ok<List<LibraryMovieDto>>>(result.Result);
        Assert.Single(ok.Value!);
        Assert.Equal(0, tmdb.CallCount);
    }
}
