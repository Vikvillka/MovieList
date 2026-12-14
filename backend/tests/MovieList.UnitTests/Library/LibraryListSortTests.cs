using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class LibraryListSortTests
{
    [Fact]
    public async Task TitleAscendingOrdersAlphabetically()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(db, LibraryMovieFactory.Create("Charlie"), LibraryMovieFactory.Create("Alpha"), LibraryMovieFactory.Create("Bravo"));

        var titles = await TitlesAsync(db, "title_asc");

        Assert.Equal(["Alpha", "Bravo", "Charlie"], titles);
    }

    [Fact]
    public async Task TitleDescendingOrdersReverseAlphabetically()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(db, LibraryMovieFactory.Create("Charlie"), LibraryMovieFactory.Create("Alpha"), LibraryMovieFactory.Create("Bravo"));

        var titles = await TitlesAsync(db, "title_desc");

        Assert.Equal(["Charlie", "Bravo", "Alpha"], titles);
    }

    [Fact]
    public async Task YearDescendingPutsMissingYearLast()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Old", releaseYear: 2000),
            LibraryMovieFactory.Create("Unknown"),
            LibraryMovieFactory.Create("New", releaseYear: 2010));

        var titles = await TitlesAsync(db, "year_desc");

        Assert.Equal(["New", "Old", "Unknown"], titles);
    }

    [Fact]
    public async Task YearAscendingPutsMissingYearLast()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Old", releaseYear: 2000),
            LibraryMovieFactory.Create("Unknown"),
            LibraryMovieFactory.Create("New", releaseYear: 2010));

        var titles = await TitlesAsync(db, "year_asc");

        Assert.Equal(["Old", "New", "Unknown"], titles);
    }

    [Fact]
    public async Task RatingDescendingPutsUnratedLast()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Five", LibraryMovieRules.Watched, rating: 5),
            LibraryMovieFactory.Create("Unrated", LibraryMovieRules.Watched),
            LibraryMovieFactory.Create("Nine", LibraryMovieRules.Watched, rating: 9));

        var titles = await TitlesAsync(db, "rating_desc");

        Assert.Equal(["Nine", "Five", "Unrated"], titles);
    }

    [Fact]
    public async Task YearTiesOrderByDateAddedNewestFirst()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var now = DateTimeOffset.UtcNow;
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Older", releaseYear: 2000, dateAdded: now.AddDays(-2)),
            LibraryMovieFactory.Create("Newer", releaseYear: 2000, dateAdded: now));

        var titles = await TitlesAsync(db, "year_desc");

        Assert.Equal(["Newer", "Older"], titles);
    }

    [Fact]
    public async Task AddedDescendingReturnsNewestFirst()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var now = DateTimeOffset.UtcNow;
        await SeedAsync(
            db,
            LibraryMovieFactory.Create("Older", dateAdded: now.AddDays(-2)),
            LibraryMovieFactory.Create("Newer", dateAdded: now));

        var titles = await TitlesAsync(db, "added_desc");

        Assert.Equal(["Newer", "Older"], titles);
    }

    [Fact]
    public async Task UnknownSortReturns400()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        var result = await LibraryEndpoints.ListLibraryMoviesAsync(service, CancellationToken.None, sort: "popularity");

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(400, problem.StatusCode);
    }

    private static async Task SeedAsync(AppDbContext db, params LibraryMovie[] movies)
    {
        db.LibraryMovies.AddRange(movies);
        await db.SaveChangesAsync();
    }

    private static async Task<List<string>> TitlesAsync(AppDbContext db, string sort)
    {
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);
        var movies = await service.ListAsync("all", null, sort, CancellationToken.None);
        return movies.Select(m => m.Title).ToList();
    }
}
