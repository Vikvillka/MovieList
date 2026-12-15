using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class PersonalRatingConstraintTests
{
    [Fact]
    public async Task ServiceRejectsRatingOnWantToWatchAndStoresNothing()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.WantToWatch);
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        await Assert.ThrowsAsync<LibraryValidationException>(
            () => service.UpdateAsync(movie.Id, new UpdateLibraryMovieRequest(null, Json("5")), CancellationToken.None));

        var stored = await db.LibraryMovies.SingleAsync();
        Assert.Null(stored.PersonalRating);
    }

    [Fact]
    public async Task ServiceRejectsRatingBelowRangeAndKeepsStoredRating()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.Watched, rating: 3);
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        await Assert.ThrowsAsync<LibraryValidationException>(
            () => service.UpdateAsync(movie.Id, new UpdateLibraryMovieRequest(null, Json("0")), CancellationToken.None));

        var stored = await db.LibraryMovies.SingleAsync();
        Assert.Equal((short?)3, stored.PersonalRating);
    }

    [Fact]
    public async Task ServiceRejectsRatingAboveRangeAndKeepsStoredRating()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var movie = Seed(db, LibraryMovieRules.Watched, rating: 3);
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        await Assert.ThrowsAsync<LibraryValidationException>(
            () => service.UpdateAsync(movie.Id, new UpdateLibraryMovieRequest(null, Json("11")), CancellationToken.None));

        var stored = await db.LibraryMovies.SingleAsync();
        Assert.Equal((short?)3, stored.PersonalRating);
    }

    [Fact]
    public async Task ServiceReturnsNullForUnknownLibraryMovie()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), TimeProvider.System);

        var updated = await service.UpdateAsync(Guid.NewGuid(), new UpdateLibraryMovieRequest(null, Json("5")), CancellationToken.None);

        Assert.Null(updated);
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

    private static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement;
}
