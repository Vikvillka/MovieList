using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class UpdateTmdbMovieTests
{
    [Theory]
    [InlineData("title", "\"Other\"")]
    [InlineData("originalTitle", "\"Other\"")]
    [InlineData("releaseYear", "2000")]
    [InlineData("overview", "\"Other\"")]
    [InlineData("genres", "[\"Drama\"]")]
    [InlineData("runtimeMinutes", "120")]
    public async Task TmdbSourcedFieldReturns400AndChangesNothing(string field, string json)
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = LibraryMovieFactory.Create("The Matrix", releaseYear: 1999);
        movie.Source = "tmdb";
        movie.PersonalNote = "Note";
        db.LibraryMovies.Add(movie);
        await db.SaveChangesAsync();
        var value = PatchJson.Of(json);
        var request = field switch
        {
            "title" => new UpdateLibraryMovieRequest(null, default, PersonalNote: PatchJson.Of("\"New note\""), Title: value),
            "originalTitle" => new UpdateLibraryMovieRequest(null, default, PersonalNote: PatchJson.Of("\"New note\""), OriginalTitle: value),
            "releaseYear" => new UpdateLibraryMovieRequest(null, default, PersonalNote: PatchJson.Of("\"New note\""), ReleaseYear: value),
            "overview" => new UpdateLibraryMovieRequest(null, default, PersonalNote: PatchJson.Of("\"New note\""), Overview: value),
            "genres" => new UpdateLibraryMovieRequest(null, default, PersonalNote: PatchJson.Of("\"New note\""), Genres: value),
            _ => new UpdateLibraryMovieRequest(null, default, PersonalNote: PatchJson.Of("\"New note\""), RuntimeMinutes: value),
        };

        var result = await LibraryEndpoints.UpdateLibraryMovieAsync(
            movie.Id,
            request,
            new LibraryService(db, new FakeTmdbClient(), TimeProvider.System),
            CancellationToken.None);

        Assert.Equal(400, Assert.IsType<ProblemHttpResult>(result.Result).StatusCode);
        var stored = await db.LibraryMovies.SingleAsync();
        Assert.Equal("The Matrix", stored.Title);
        Assert.Equal("Note", stored.PersonalNote);
        Assert.Equal((short?)1999, stored.ReleaseYear);
    }
}
