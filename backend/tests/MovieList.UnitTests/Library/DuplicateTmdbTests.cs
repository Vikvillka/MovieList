using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Modules.Library;
using MovieList.Api.Modules.Tmdb;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class DuplicateTmdbTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);

    private static readonly TmdbMovie Matrix = new(603, "The Matrix", ReleaseDate: "1999-03-30");

    [Fact]
    public async Task ServiceThrowsConflictAndStoresNothingWhenTmdbIdIsAlreadyInLibrary()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(new LibraryMovie
        {
            Id = Guid.NewGuid(),
            Source = "tmdb",
            TmdbId = 603,
            Title = "The Matrix",
            NormalizedTitle = "the matrix",
            ReleaseYear = 1999,
            Status = "want_to_watch",
            DateAdded = Now,
        });
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient { Movie = Matrix }, new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<LibraryConflictException>(() => service.AddFromTmdbAsync(603, CancellationToken.None));
        Assert.Equal(1, await db.LibraryMovies.CountAsync());
    }

    [Fact]
    public async Task EndpointReturns409WithExplanatoryDetailForDuplicateTmdbId()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var existing = LibraryMovieFactory.Create("The Matrix", releaseYear: 1999);
        existing.TmdbId = 603;
        db.LibraryMovies.Add(existing);
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient { Movie = Matrix }, new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddTmdbMovieAsync(
            new AddTmdbMovieRequest(603), service, CancellationToken.None);

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(409, problem.StatusCode);
        Assert.Contains("already in your library", problem.ProblemDetails.Detail);
    }
}
