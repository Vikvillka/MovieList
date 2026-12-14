using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class LibraryListSearchTests
{
    [Fact]
    public async Task SearchMatchesTitleIgnoringCase()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(db, LibraryMovieFactory.Create("The Matrix"), LibraryMovieFactory.Create("Inception"));

        var movies = await ListTitlesAsync(db, q: "MATRIX");

        Assert.Equal(["The Matrix"], movies);
    }

    [Fact]
    public async Task SearchMatchesOriginalTitle()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Унесённые призраками", originalTitle: "Spirited Away"),
            LibraryMovieFactory.Create("Inception"));

        var movies = await ListTitlesAsync(db, q: "spirited");

        Assert.Equal(["Унесённые призраками"], movies);
    }

    [Fact]
    public async Task StatusAllReturnsEveryMovie()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Alpha", LibraryMovieRules.WantToWatch),
            LibraryMovieFactory.Create("Bravo", LibraryMovieRules.Watched));

        var movies = await ListTitlesAsync(db, status: "all");

        Assert.Equal(["Alpha", "Bravo"], movies);
    }

    [Fact]
    public async Task StatusWantToWatchReturnsOnlyUnwatchedMovies()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Alpha", LibraryMovieRules.WantToWatch),
            LibraryMovieFactory.Create("Bravo", LibraryMovieRules.Watched));

        var movies = await ListTitlesAsync(db, status: LibraryMovieRules.WantToWatch);

        Assert.Equal(["Alpha"], movies);
    }

    [Fact]
    public async Task StatusWatchedReturnsOnlyWatchedMovies()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Alpha", LibraryMovieRules.WantToWatch),
            LibraryMovieFactory.Create("Bravo", LibraryMovieRules.Watched));

        var movies = await ListTitlesAsync(db, status: LibraryMovieRules.Watched);

        Assert.Equal(["Bravo"], movies);
    }

    [Fact]
    public async Task SearchCombinesWithStatusFilter()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("The Matrix", LibraryMovieRules.WantToWatch),
            LibraryMovieFactory.Create("The Thing", LibraryMovieRules.Watched),
            LibraryMovieFactory.Create("Inception", LibraryMovieRules.Watched));

        var movies = await ListTitlesAsync(db, status: LibraryMovieRules.Watched, q: "the");

        Assert.Equal(["The Thing"], movies);
    }

    [Fact]
    public async Task UnknownStatusReturns400()
    {
        using var db = InMemoryAppDbContextFactory.Create();

        var result = await ListAsync(db, status: "rated");

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(400, problem.StatusCode);
    }

    [Fact]
    public async Task SearchLongerThan200CharactersReturns400()
    {
        using var db = InMemoryAppDbContextFactory.Create();

        var result = await ListAsync(db, q: new string('a', 201));

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(400, problem.StatusCode);
    }

    private static async Task SeedAsync(AppDbContext db, params LibraryMovie[] movies)
    {
        db.LibraryMovies.AddRange(movies);
        await db.SaveChangesAsync();
    }

    private static async Task<List<string>> ListTitlesAsync(
        AppDbContext db,
        string status = "all",
        string? q = null,
        string sort = "title_asc")
    {
        var result = await ListAsync(db, status, q, sort);
        var ok = Assert.IsType<Ok<List<LibraryMovieDto>>>(result.Result);
        return ok.Value!.Select(m => m.Title).ToList();
    }

    private static Task<Results<Ok<List<LibraryMovieDto>>, ProblemHttpResult>> ListAsync(
        AppDbContext db,
        string status = "all",
        string? q = null,
        string sort = "title_asc")
    {
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);
        return LibraryEndpoints.ListLibraryMoviesAsync(service, CancellationToken.None, status, q, sort);
    }
}
