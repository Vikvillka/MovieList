using System.Text.Json;

namespace MovieList.Api.Modules.Library;

public sealed record AddTmdbMovieRequest(int TmdbId);

/// <summary>Partial update. A default (undefined) JsonElement means the field was omitted; JSON null clears it.</summary>
public sealed record UpdateLibraryMovieRequest(
    string? Status,
    JsonElement PersonalRating,
    JsonElement PersonalNote = default,
    JsonElement Title = default,
    JsonElement OriginalTitle = default,
    JsonElement ReleaseYear = default,
    JsonElement Overview = default,
    JsonElement Genres = default,
    JsonElement RuntimeMinutes = default);

/// <summary>Library movie returned by the API (contract `LibraryMovie`).</summary>
public sealed record LibraryMovieDto(
    Guid Id,
    string Source,
    int? TmdbId,
    string Title,
    string? OriginalTitle,
    short? ReleaseYear,
    string? PosterPath,
    string? Overview,
    string[]? Genres,
    int? RuntimeMinutes,
    decimal? TmdbRating,
    string Status,
    short? PersonalRating,
    string? PersonalNote,
    DateTimeOffset DateAdded)
{
    public static LibraryMovieDto From(LibraryMovie movie) => new(
        movie.Id,
        movie.Source,
        movie.TmdbId,
        movie.Title,
        movie.OriginalTitle,
        movie.ReleaseYear,
        movie.PosterPath,
        movie.Overview,
        movie.Genres,
        movie.RuntimeMinutes,
        movie.TmdbRating,
        movie.Status,
        movie.PersonalRating,
        movie.PersonalNote,
        movie.DateAdded);
}
