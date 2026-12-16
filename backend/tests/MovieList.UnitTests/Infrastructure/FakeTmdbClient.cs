using MovieList.Api.Modules.Tmdb;

namespace MovieList.UnitTests.Infrastructure;

/// <summary>
/// Hand-written TMDB client double that records calls and can simulate an outage.
/// </summary>
internal sealed class FakeTmdbClient : ITmdbClient
{
    public int CallCount { get; private set; }

    public bool IsUnavailable { get; set; }

    public TmdbSearchPage SearchPage { get; set; } = new(1, 1, []);

    public TmdbMovie? Movie { get; set; }

    public TmdbSearchPage CollectionPage { get; set; } = new(1, 1, []);

    public TmdbCollection? LastCollection { get; private set; }

    public Task<TmdbSearchPage> GetCollectionAsync(TmdbCollection collection, CancellationToken cancellationToken)
    {
        CallCount++;
        LastCollection = collection;
        if (IsUnavailable)
        {
            throw new TmdbUnavailableException("TMDB is unavailable.");
        }

        return Task.FromResult(CollectionPage);
    }

    public Task<TmdbSearchPage> SearchAsync(string query, int page, CancellationToken cancellationToken)
    {
        CallCount++;
        if (IsUnavailable)
        {
            throw new TmdbUnavailableException("TMDB is unavailable.");
        }

        return Task.FromResult(SearchPage);
    }

    public Task<TmdbMovie?> GetMovieAsync(int tmdbId, CancellationToken cancellationToken)
    {
        CallCount++;
        if (IsUnavailable)
        {
            throw new TmdbUnavailableException("TMDB is unavailable.");
        }

        return Task.FromResult(Movie);
    }
}
