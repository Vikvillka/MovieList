namespace MovieList.Api.Modules.Tmdb;

/// <summary>Search result item returned by the API (contract `TmdbSearchResult`).</summary>
public sealed record TmdbSearchResultDto(
    int TmdbId,
    string Title,
    string? OriginalTitle,
    short? ReleaseYear,
    string? PosterPath,
    string? Overview,
    decimal? TmdbRating,
    bool InLibrary = false);

/// <summary>Movie details returned by the API (contract `TmdbMovie`).</summary>
public sealed record TmdbMovieDto(
    int TmdbId,
    string Title,
    string? OriginalTitle,
    short? ReleaseYear,
    string? PosterPath,
    string? Overview,
    decimal? TmdbRating,
    string[] Genres,
    int? RuntimeMinutes);

public sealed record TmdbSearchPageDto(int Page, int TotalPages, IReadOnlyList<TmdbSearchResultDto> Results);

public sealed record TmdbCollectionDto(string Key, IReadOnlyList<TmdbSearchResultDto> Results);
