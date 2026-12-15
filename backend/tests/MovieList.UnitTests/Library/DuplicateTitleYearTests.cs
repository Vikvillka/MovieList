using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Modules.Library;
using MovieList.Api.Modules.Tmdb;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class DuplicateTitleYearTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);

    private static readonly TmdbMovie Matrix = new(603, "The Matrix", ReleaseDate: "1999-03-30");

    private static ManualMovieInput ManualInput(string title, int releaseYear) =>
        new(title, null, releaseYear, null, null, null, null);

    [Fact]
    public async Task ManualAddWithWhitespaceAndCaseDifferenceReturnsConflict()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(LibraryMovieFactory.Create("Dune", releaseYear: 2021));
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<LibraryConflictException>(
            () => service.AddManualAsync(ManualInput("  dune ", 2021), CancellationToken.None));
        Assert.Equal(1, await db.LibraryMovies.CountAsync());
    }

    [Fact]
    public async Task TmdbAddMatchingManualMovieTitleAndYearReturnsConflict()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(LibraryMovieFactory.Create("The Matrix", releaseYear: 1999));
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient { Movie = Matrix }, new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<LibraryConflictException>(() => service.AddFromTmdbAsync(603, CancellationToken.None));
        Assert.Equal(1, await db.LibraryMovies.CountAsync());
    }

    [Fact]
    public async Task ManualAddMatchingTmdbMovieTitleAndYearReturnsConflict()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var tmdbMovie = LibraryMovieFactory.Create("The Matrix", releaseYear: 1999);
        tmdbMovie.Source = "tmdb";
        tmdbMovie.TmdbId = 603;
        db.LibraryMovies.Add(tmdbMovie);
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<LibraryConflictException>(
            () => service.AddManualAsync(ManualInput("The Matrix", 1999), CancellationToken.None));
        Assert.Equal(1, await db.LibraryMovies.CountAsync());
    }

    [Fact]
    public async Task ManualAddWithSameTitleAndDifferentYearIsAllowed()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(LibraryMovieFactory.Create("Dune", releaseYear: 2021));
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        await service.AddManualAsync(ManualInput("Dune", 1984), CancellationToken.None);

        Assert.Equal(2, await db.LibraryMovies.CountAsync());
    }

    [Fact]
    public async Task EndpointReturns409ForManualDuplicate()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(LibraryMovieFactory.Create("Dune", releaseYear: 2021));
        await db.SaveChangesAsync();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddManualMovieAsync(
            ManualInput("Dune", 2021), service, CancellationToken.None);

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(409, problem.StatusCode);
    }
}
