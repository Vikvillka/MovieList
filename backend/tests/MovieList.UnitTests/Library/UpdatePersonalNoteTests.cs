using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class UpdatePersonalNoteTests
{
    [Fact]
    public async Task SetsANoteOnAMovieWithoutOne()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, note: null);

        var result = await Patch(db, movie.Id, PatchJson.Of("\"Great ending\""));

        Assert.Equal("Great ending", Assert.IsType<Ok<LibraryMovieDto>>(result.Result).Value!.PersonalNote);
        Assert.Equal("Great ending", (await db.LibraryMovies.SingleAsync()).PersonalNote);
    }

    [Fact]
    public async Task ChangesAnExistingNote()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, note: "Old");

        await Patch(db, movie.Id, PatchJson.Of("\"New\""));

        Assert.Equal("New", (await db.LibraryMovies.SingleAsync()).PersonalNote);
    }

    [Fact]
    public async Task ClearsTheNoteWhenNullIsSent()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, note: "Old");

        var result = await Patch(db, movie.Id, PatchJson.Of("null"));

        Assert.Null(Assert.IsType<Ok<LibraryMovieDto>>(result.Result).Value!.PersonalNote);
        Assert.Null((await db.LibraryMovies.SingleAsync()).PersonalNote);
    }

    [Fact]
    public async Task KeepsTheNoteWhenItIsOmitted()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, note: "Keep me");

        await Patch(db, movie.Id, PatchJson.NotProvided);

        Assert.Equal("Keep me", (await db.LibraryMovies.SingleAsync()).PersonalNote);
    }

    [Fact]
    public async Task RejectsANoteThatIsNotText()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, note: "Keep me");

        var result = await Patch(db, movie.Id, PatchJson.Of("5"));

        Assert.Equal(400, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
        Assert.Equal("Keep me", (await db.LibraryMovies.SingleAsync()).PersonalNote);
    }

    private static async Task<Results<Ok<LibraryMovieDto>, ProblemHttpResult>> Patch(
        AppDbContext db,
        Guid id,
        System.Text.Json.JsonElement note) =>
        await LibraryEndpoints.UpdateLibraryMovieAsync(
            id,
            new UpdateLibraryMovieRequest(null, default, PersonalNote: note),
            new LibraryService(db, new FakeTmdbClient(), TimeProvider.System),
            CancellationToken.None);

    private static LibraryMovie Seed(AppDbContext db, string? note)
    {
        var movie = LibraryMovieFactory.Create("The Matrix", releaseYear: 1999);
        movie.PersonalNote = note;
        db.LibraryMovies.Add(movie);
        db.SaveChanges();
        return movie;
    }
}
