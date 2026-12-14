using MovieList.Api.Modules.Tmdb;

namespace MovieList.UnitTests.Tmdb;

public class TmdbMovieMapperTests
{
    [Fact]
    public void MissingPosterYieldsNullPosterPath()
    {
        var result = TmdbMovieMapper.ToSearchResult(new TmdbMovie(1, "A", PosterPath: null));

        Assert.Null(result.PosterPath);
    }

    [Fact]
    public void BlankOverviewYieldsNullOverview()
    {
        var result = TmdbMovieMapper.ToSearchResult(new TmdbMovie(1, "A", Overview: "   "));

        Assert.Null(result.Overview);
    }

    [Theory]
    [InlineData("1999-03-31", 1999)]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("1999", null)]
    [InlineData("1999-02-30", null)]
    public void ReleaseYearIsParsedOrNull(string? releaseDate, int? expectedYear)
    {
        var result = TmdbMovieMapper.ToSearchResult(new TmdbMovie(1, "A", ReleaseDate: releaseDate));

        Assert.Equal(expectedYear, (int?)result.ReleaseYear);
    }

    [Theory]
    [InlineData(7.46, 7.5)]
    [InlineData(0.0, 0.0)]
    [InlineData(10.0, 10.0)]
    [InlineData(10.5, null)]
    [InlineData(-0.1, null)]
    [InlineData(null, null)]
    public void TmdbRatingIsStoredOnlyWithinZeroToTen(double? voteAverage, double? expectedRating)
    {
        var result = TmdbMovieMapper.ToSearchResult(new TmdbMovie(1, "A", VoteAverage: voteAverage));

        Assert.Equal(expectedRating, (double?)result.TmdbRating);
    }

    [Fact]
    public void ToLibraryMovieSetsTmdbSourceAndWantToWatch()
    {
        var added = new DateTimeOffset(2026, 12, 14, 10, 0, 0, TimeSpan.Zero);
        var id = Guid.NewGuid();
        var movie = new TmdbMovie(
            603, "The Matrix", "The Matrix", "1999-03-30", "/p.jpg", "A hacker.", 8.2,
            ["Action", "Science Fiction"], 136);

        var entity = TmdbMovieMapper.ToLibraryMovie(movie, id, added);

        Assert.Equal(id, entity.Id);
        Assert.Equal("tmdb", entity.Source);
        Assert.Equal(603, entity.TmdbId);
        Assert.Equal("the matrix", entity.NormalizedTitle);
        Assert.Equal((short)1999, entity.ReleaseYear);
        Assert.Equal("want_to_watch", entity.Status);
        Assert.Equal(added, entity.DateAdded);
        Assert.Equal(136, entity.RuntimeMinutes);
        Assert.Equal(new[] { "Action", "Science Fiction" }, entity.Genres);
    }
}
