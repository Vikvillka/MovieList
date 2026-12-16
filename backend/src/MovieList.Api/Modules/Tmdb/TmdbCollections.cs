namespace MovieList.Api.Modules.Tmdb;

/// <summary>A fixed TMDB-backed movie list identified by a stable key.</summary>
public sealed record TmdbCollection(string Key, string Path);

public static class TmdbCollections
{
    private const string GenreSuffix = "&sort_by=popularity.desc&vote_count.gte=100&page=1";

    private static readonly Dictionary<string, TmdbCollection> ByKey = new TmdbCollection[]
    {
        new("top_rated", "movie/top_rated?page=1"),
        new("new_releases", "movie/now_playing?page=1"),
        Genre("thriller", 53),
        Genre("horror", 27),
        Genre("drama", 18),
        Genre("comedy", 35),
        Genre("sci_fi", 878),
        Genre("action", 28),
        Genre("animation", 16),
    }.ToDictionary(collection => collection.Key);

    public static bool TryGet(string key, out TmdbCollection collection) =>
        ByKey.TryGetValue(key, out collection!);

    private static TmdbCollection Genre(string key, int genreId) =>
        new(key, $"discover/movie?with_genres={genreId}{GenreSuffix}");
}
