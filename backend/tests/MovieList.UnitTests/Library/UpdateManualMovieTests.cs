using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class UpdateManualMovieTests
{
    [Fact]
    public async Task EditsEveryUserEnteredField()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = SeedManual(db, "Dune", 2021);

        var result = await Patch(
            db,
            movie.Id,
            new UpdateLibraryMovieRequest(
                null,
                default,
                Title: PatchJson.Of("\"  Dune: Part One \""),
                OriginalTitle: PatchJson.Of("\"Dune\""),
                ReleaseYear: PatchJson.Of("2022"),
                Overview: PatchJson.Of("\"Sand.\""),
                Genres: PatchJson.Of("[\"Sci-Fi\",\"Drama\"]"),
                RuntimeMinutes: PatchJson.Of("155")));

        var dto = Assert.IsType<Ok<LibraryMovieDto>>(result.Result).Value!;
        Assert.Equal("Dune: Part One", dto.Title);
        Assert.Equal("Dune", dto.OriginalTitle);
        Assert.Equal((short?)2022, dto.ReleaseYear);
        Assert.Equal("Sand.", dto.Overview);
        Assert.Equal(["Sci-Fi", "Drama"], dto.Genres!);
        Assert.Equal(155, dto.RuntimeMinutes);
        Assert.Equal("dune: part one", (await db.LibraryMovies.SingleAsync()).NormalizedTitle);
    }

    [Fact]
    public async Task ClearsOptionalFieldsWhenNullIsSent()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = SeedManual(db, "Dune", 2021);
        movie.Overview = "Sand.";
        movie.Genres = ["Drama"];
        movie.RuntimeMinutes = 155;
        await db.SaveChangesAsync();

        await Patch(
            db,
            movie.Id,
            new UpdateLibraryMovieRequest(
                null,
                default,
                Overview: PatchJson.Of("null"),
                Genres: PatchJson.Of("null"),
                RuntimeMinutes: PatchJson.Of("null")));

        var stored = await db.LibraryMovies.SingleAsync();
        Assert.Null(stored.Overview);
        Assert.Null(stored.Genres);
        Assert.Null(stored.RuntimeMinutes);
    }

    [Theory]
    [InlineData("title", "\"   \"")]
    [InlineData("title", "null")]
    [InlineData("releaseYear", "null")]
    [InlineData("releaseYear", "1700")]
    [InlineData("runtimeMinutes", "0")]
    public async Task InvalidFieldReturns400AndChangesNothing(string field, string json)
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = SeedManual(db, "Dune", 2021);
        var value = PatchJson.Of(json);
        var request = field switch
        {
            "title" => new UpdateLibraryMovieRequest(null, default, Title: value),
            "releaseYear" => new UpdateLibraryMovieRequest(null, default, ReleaseYear: value),
            _ => new UpdateLibraryMovieRequest(null, default, RuntimeMinutes: value),
        };

        var result = await Patch(db, movie.Id, request);

        Assert.Equal(400, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
        var stored = await db.LibraryMovies.SingleAsync();
        Assert.Equal("Dune", stored.Title);
        Assert.Equal((short?)2021, stored.ReleaseYear);
    }

    [Fact]
    public async Task EditMatchingAnotherEntryReturns409AndSavesNothing()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        db.LibraryMovies.Add(LibraryMovieFactory.Create("The Matrix", releaseYear: 1999));
        var movie = SeedManual(db, "Matrix", 1999);

        var result = await Patch(
            db,
            movie.Id,
            new UpdateLibraryMovieRequest(null, default, Title: PatchJson.Of("\"  the MATRIX \"")));

        Assert.Equal(409, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
        Assert.Equal("Matrix", (await db.LibraryMovies.SingleAsync(m => m.Id == movie.Id)).Title);
    }

    [Fact]
    public async Task KeepingTheSameTitleAndYearIsNotAConflict()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = SeedManual(db, "Dune", 2021);

        var result = await Patch(
            db,
            movie.Id,
            new UpdateLibraryMovieRequest(null, default, Title: PatchJson.Of("\"dune\""), Overview: PatchJson.Of("\"Sand.\"")));

        Assert.IsType<Ok<LibraryMovieDto>>(result.Result);
    }

    private static async Task<Results<Ok<LibraryMovieDto>, ProblemHttpResult>> Patch(
        AppDbContext db,
        Guid id,
        UpdateLibraryMovieRequest request) =>
        await LibraryEndpoints.UpdateLibraryMovieAsync(
            id,
            request,
            new LibraryService(db, new FakeTmdbClient(), TimeProvider.System),
            CancellationToken.None);

    private static LibraryMovie SeedManual(AppDbContext db, string title, short year)
    {
        var movie = LibraryMovieFactory.Create(title, releaseYear: year);
        movie.Source = "manual";
        db.LibraryMovies.Add(movie);
        db.SaveChanges();
        return movie;
    }
}
