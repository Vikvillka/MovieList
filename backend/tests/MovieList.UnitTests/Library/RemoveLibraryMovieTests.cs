using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class RemoveLibraryMovieTests
{
    [Fact]
    public async Task DeleteReturns204AndRemovesTheRowWithoutCallingTmdb()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var kept = LibraryMovieFactory.Create("Kept", releaseYear: 2000);
        var removed = LibraryMovieFactory.Create("Removed", releaseYear: 2001);
        db.LibraryMovies.AddRange(kept, removed);
        await db.SaveChangesAsync();
        var tmdb = new FakeTmdbClient();

        var result = await LibraryEndpoints.RemoveLibraryMovieAsync(
            removed.Id,
            new LibraryService(db, tmdb, TimeProvider.System),
            CancellationToken.None);

        Assert.IsType<NoContent>(result.Result);
        Assert.Equal(kept.Id, (await db.LibraryMovies.SingleAsync()).Id);
        Assert.Equal(0, tmdb.CallCount);
    }

    [Fact]
    public async Task DeleteOfUnknownIdReturns404()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var tmdb = new FakeTmdbClient();

        var result = await LibraryEndpoints.RemoveLibraryMovieAsync(
            Guid.NewGuid(),
            new LibraryService(db, tmdb, TimeProvider.System),
            CancellationToken.None);

        Assert.Equal(404, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
        Assert.Equal(0, tmdb.CallCount);
    }

    [Fact]
    public async Task GetReturnsTheMovieOrNotFound()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = LibraryMovieFactory.Create("Dune", releaseYear: 2021);
        db.LibraryMovies.Add(movie);
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        var found = await LibraryEndpoints.GetLibraryMovieAsync(movie.Id, service, CancellationToken.None);
        var missing = await LibraryEndpoints.GetLibraryMovieAsync(Guid.NewGuid(), service, CancellationToken.None);

        Assert.Equal("Dune", Assert.IsType<Ok<LibraryMovieDto>>(found.Result).Value!.Title);
        Assert.Equal(404, Assert.IsType<ProblemHttpResult>(missing.Result).StatusCode);
    }
}
