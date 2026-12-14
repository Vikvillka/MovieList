using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class UpdateStatusAndRatingTests
{
    [Fact]
    public async Task RatingOnWantToWatchReturns400()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.WantToWatch);

        var result = await Patch(db, movie.Id, null, Json("5"));

        AssertProblem(result.Result, 400);
    }

    [Fact]
    public async Task RatingZeroReturns400AndKeepsRating()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.Watched, rating: 4);

        var result = await Patch(db, movie.Id, null, Json("0"));

        AssertProblem(result.Result, 400);
        Assert.Equal((short?)4, (await db.LibraryMovies.SingleAsync()).PersonalRating);
    }

    [Fact]
    public async Task RatingElevenReturns400()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.Watched);

        var result = await Patch(db, movie.Id, null, Json("11"));

        AssertProblem(result.Result, 400);
    }

    [Fact]
    public async Task FractionalRatingReturns400()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.Watched);

        var result = await Patch(db, movie.Id, null, Json("7.5"));

        AssertProblem(result.Result, 400);
    }

    [Fact]
    public async Task TextRatingReturns400()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.Watched);

        var result = await Patch(db, movie.Id, null, Json("\"ten\""));

        AssertProblem(result.Result, 400);
    }

    [Fact]
    public async Task ValidRatingOnWatchedReturns200WithRating()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.Watched);

        var result = await Patch(db, movie.Id, null, Json("8"));

        var ok = Assert.IsType<Ok<LibraryMovieDto>>(result.Result);
        Assert.Equal((short?)8, ok.Value!.PersonalRating);
    }

    [Fact]
    public async Task ChangingWatchedToWantToWatchReturns200AndRemovesRating()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.Watched, rating: 7);

        var result = await Patch(db, movie.Id, LibraryMovieRules.WantToWatch, default);

        var ok = Assert.IsType<Ok<LibraryMovieDto>>(result.Result);
        Assert.Equal(LibraryMovieRules.WantToWatch, ok.Value!.Status);
        Assert.Null(ok.Value.PersonalRating);
        Assert.Null((await db.LibraryMovies.SingleAsync()).PersonalRating);
    }

    [Fact]
    public async Task UnknownIdReturns404()
    {
        using var db = InMemoryAppDbContextFactory.Create();

        var result = await Patch(db, Guid.NewGuid(), null, Json("5"));

        AssertProblem(result.Result, 404);
    }

    private static async Task<Results<Ok<LibraryMovieDto>, ProblemHttpResult>> Patch(
        AppDbContext db,
        Guid id,
        string? status,
        JsonElement personalRating)
    {
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);
        return await LibraryEndpoints.UpdateLibraryMovieAsync(
            id,
            new UpdateLibraryMovieRequest(status, personalRating),
            service,
            CancellationToken.None);
    }

    private static LibraryMovie Seed(AppDbContext db, string status, short? rating = null)
    {
        var movie = new LibraryMovie
        {
            Id = Guid.NewGuid(),
            Source = "tmdb",
            Title = "The Matrix",
            Status = status,
            PersonalRating = rating,
        };
        db.LibraryMovies.Add(movie);
        db.SaveChanges();
        return movie;
    }

    private static void AssertProblem(object? result, int expectedStatus)
    {
        var problem = Assert.IsType<ProblemHttpResult>(result);
        Assert.Equal(expectedStatus, problem.StatusCode);
    }

    private static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement;
}
