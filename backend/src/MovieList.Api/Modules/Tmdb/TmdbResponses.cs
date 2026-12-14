using System.Text.Json.Serialization;

namespace MovieList.Api.Modules.Tmdb;

internal sealed record TmdbSearchResponse(
    [property: JsonPropertyName("page")] int Page,
    [property: JsonPropertyName("total_pages")] int TotalPages,
    [property: JsonPropertyName("results")] List<TmdbMovieResponse>? Results);

internal sealed record TmdbMovieResponse(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("original_title")] string? OriginalTitle,
    [property: JsonPropertyName("release_date")] string? ReleaseDate,
    [property: JsonPropertyName("poster_path")] string? PosterPath,
    [property: JsonPropertyName("overview")] string? Overview,
    [property: JsonPropertyName("vote_average")] double? VoteAverage,
    [property: JsonPropertyName("runtime")] int? Runtime,
    [property: JsonPropertyName("genres")] List<TmdbGenreResponse>? Genres);

internal sealed record TmdbGenreResponse([property: JsonPropertyName("name")] string Name);
