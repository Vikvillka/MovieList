namespace MovieList.Api.Modules.Tmdb;

public interface ITmdbClient
{
    /// <summary>Returns one page of title search results.</summary>
    Task<TmdbSearchPage> SearchAsync(string query, int page, CancellationToken cancellationToken);

    /// <summary>Returns movie details, or null when TMDB does not know the id.</summary>
    Task<TmdbMovie?> GetMovieAsync(int tmdbId, CancellationToken cancellationToken);

    /// <summary>Returns the first page of a fixed collection.</summary>
    Task<TmdbSearchPage> GetCollectionAsync(TmdbCollection collection, CancellationToken cancellationToken);
}
