using System.Text.Json;

namespace MovieList.Api.Modules.Library;

public sealed record AddTmdbMovieRequest(int TmdbId);

/// <summary>Partial update. A default (undefined) <see cref="PersonalRating"/> means the field was omitted.</summary>
public sealed record UpdateLibraryMovieRequest(string? Status, JsonElement PersonalRating);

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
