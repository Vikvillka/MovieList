using System.Text.Json;
using MovieList.Api.Modules.Library;

namespace MovieList.UnitTests.Library;

public class LibraryMovieRulesTests
{
    private static readonly JsonElement NotProvided = default;

    [Fact]
    public void RatingIsRejectedWhenResultingStatusIsWantToWatch()
    {
        var movie = NewMovie(LibraryMovieRules.WantToWatch);

        Assert.Throws<LibraryValidationException>(() => LibraryMovieRules.ApplyUpdate(movie, null, Json("5")));
        Assert.Null(movie.PersonalRating);
    }

    [Fact]
    public void RatingIsRejectedWhenStatusIsChangedToWantToWatchInSameUpdate()
    {
        var movie = NewMovie(LibraryMovieRules.Watched);

        Assert.Throws<LibraryValidationException>(
            () => LibraryMovieRules.ApplyUpdate(movie, LibraryMovieRules.WantToWatch, Json("5")));
        Assert.Equal(LibraryMovieRules.Watched, movie.Status);
    }

    [Fact]
    public void RatingBelowRangeIsRejected()
    {
        var movie = NewMovie(LibraryMovieRules.Watched);

        Assert.Throws<LibraryValidationException>(() => LibraryMovieRules.ApplyUpdate(movie, null, Json("0")));
        Assert.Null(movie.PersonalRating);
    }

    [Fact]
    public void RatingAboveRangeIsRejected()
    {
        var movie = NewMovie(LibraryMovieRules.Watched);

        Assert.Throws<LibraryValidationException>(() => LibraryMovieRules.ApplyUpdate(movie, null, Json("11")));
        Assert.Null(movie.PersonalRating);
    }

    [Fact]
    public void RatingsOneAndTenAreAccepted()
    {
        var movie = NewMovie(LibraryMovieRules.Watched);

        LibraryMovieRules.ApplyUpdate(movie, null, Json("1"));
        Assert.Equal((short?)1, movie.PersonalRating);

        LibraryMovieRules.ApplyUpdate(movie, null, Json("10"));
        Assert.Equal((short?)10, movie.PersonalRating);
    }

    [Fact]
    public void SwitchingWatchedToWantToWatchClearsRating()
    {
        var movie = NewMovie(LibraryMovieRules.Watched, rating: 7);

        LibraryMovieRules.ApplyUpdate(movie, LibraryMovieRules.WantToWatch, NotProvided);

        Assert.Equal(LibraryMovieRules.WantToWatch, movie.Status);
        Assert.Null(movie.PersonalRating);
    }

    [Fact]
    public void SwitchingToWatchedAssignsNoRating()
    {
        var movie = NewMovie(LibraryMovieRules.WantToWatch);

        LibraryMovieRules.ApplyUpdate(movie, LibraryMovieRules.Watched, NotProvided);

        Assert.Equal(LibraryMovieRules.Watched, movie.Status);
        Assert.Null(movie.PersonalRating);
    }

    [Fact]
    public void ExplicitNullRatingClearsRatingAndKeepsWatchedStatus()
    {
        var movie = NewMovie(LibraryMovieRules.Watched, rating: 7);

        LibraryMovieRules.ApplyUpdate(movie, null, Json("null"));

        Assert.Equal(LibraryMovieRules.Watched, movie.Status);
        Assert.Null(movie.PersonalRating);
    }

    private static LibraryMovie NewMovie(string status, short? rating = null) => new()
    {
        Source = "tmdb",
        Title = "The Matrix",
        Status = status,
        PersonalRating = rating,
    };

    private static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement;
}
