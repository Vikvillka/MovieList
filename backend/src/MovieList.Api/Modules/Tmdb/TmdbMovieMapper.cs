using System.Globalization;
using MovieList.Api.Modules.Library;

namespace MovieList.Api.Modules.Tmdb;

public static class TmdbMovieMapper
{
    private const string ReleaseDateFormat = "yyyy-MM-dd";

    public static TmdbSearchResultDto ToSearchResult(TmdbMovie movie, bool inLibrary = false) => new(
        movie.Id,
        movie.Title,
        NullIfBlank(movie.OriginalTitle),
        ParseReleaseYear(movie.ReleaseDate),
        NullIfBlank(movie.PosterPath),
        NullIfBlank(movie.Overview),
        ToRating(movie.VoteAverage),
        inLibrary);

    public static TmdbMovieDto ToDetails(TmdbMovie movie) => new(
        movie.Id,
        movie.Title,
        NullIfBlank(movie.OriginalTitle),
        ParseReleaseYear(movie.ReleaseDate),
        NullIfBlank(movie.PosterPath),
        NullIfBlank(movie.Overview),
        ToRating(movie.VoteAverage),
        movie.Genres?.ToArray() ?? Array.Empty<string>(),
        movie.RuntimeMinutes);

    public static LibraryMovie ToLibraryMovie(TmdbMovie movie, Guid id, DateTimeOffset dateAdded) => new()
    {
        Id = id,
        Source = "tmdb",
        TmdbId = movie.Id,
        Title = movie.Title,
        OriginalTitle = NullIfBlank(movie.OriginalTitle),
        NormalizedTitle = TitleNormalizer.Normalize(movie.Title),
        ReleaseYear = ParseReleaseYear(movie.ReleaseDate),
        PosterPath = NullIfBlank(movie.PosterPath),
        Overview = NullIfBlank(movie.Overview),
        Genres = movie.Genres is { Count: > 0 } genres ? genres.ToArray() : null,
        RuntimeMinutes = movie.RuntimeMinutes,
        TmdbRating = ToRating(movie.VoteAverage),
        Status = "want_to_watch",
        DateAdded = dateAdded
    };

    internal static short? ParseReleaseYear(string? releaseDate) =>
        DateOnly.TryParseExact(releaseDate, ReleaseDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? (short)date.Year
            : null;

    internal static decimal? ToRating(double? voteAverage) =>
        voteAverage is >= 0.0 and <= 10.0
            ? Math.Round((decimal)voteAverage.Value, 1, MidpointRounding.AwayFromZero)
            : null;

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}
