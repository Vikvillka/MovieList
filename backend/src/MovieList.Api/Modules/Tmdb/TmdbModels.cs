namespace MovieList.Api.Modules.Tmdb;

/// <summary>Movie data as returned by TMDB, before mapping to API or library shapes.</summary>
public sealed record TmdbMovie(
    int Id,
    string Title,
    string? OriginalTitle = null,
    string? ReleaseDate = null,
    string? PosterPath = null,
    string? Overview = null,
    double? VoteAverage = null,
    IReadOnlyList<string>? Genres = null,
    int? RuntimeMinutes = null);

public sealed record TmdbSearchPage(int Page, int TotalPages, IReadOnlyList<TmdbMovie> Results);

/// <summary>Raised when TMDB is unreachable, times out, or returns an error status.</summary>
public sealed class TmdbUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
