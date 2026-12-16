using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;

namespace MovieList.Api.Modules.Tmdb;

public static class TmdbEndpoints
{
    private const int MaxQueryLength = 200;

    public static IEndpointRouteBuilder MapTmdbEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tmdb").WithTags("TMDB");
        group.MapGet("/search", SearchAsync);
        group.MapGet("/movies/{tmdbId:int}", GetDetailsAsync);
        group.MapGet("/collections/{key}", GetCollectionAsync);
        return app;
    }

    private const int CollectionSize = 20;

    public static async Task<Results<Ok<TmdbCollectionDto>, ProblemHttpResult>> GetCollectionAsync(
        string key,
        ITmdbClient tmdb,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        if (!TmdbCollections.TryGet(key, out var collection))
        {
            return Problem(404, "Collection not found", $"No collection with key '{key}'.");
        }

        try
        {
            var page = await tmdb.GetCollectionAsync(collection, cancellationToken);
            var movies = page.Results.Take(CollectionSize).ToList();
            var ids = movies.Select(m => m.Id).ToList();
            var inLibraryIds = (await db.LibraryMovies
                .Where(m => m.TmdbId != null && ids.Contains(m.TmdbId.Value))
                .Select(m => m.TmdbId!.Value)
                .ToListAsync(cancellationToken)).ToHashSet();
            var results = movies
                .Select(m => TmdbMovieMapper.ToSearchResult(m, inLibraryIds.Contains(m.Id)))
                .ToList();
            return TypedResults.Ok(new TmdbCollectionDto(collection.Key, results));
        }
        catch (TmdbUnavailableException)
        {
            return Problem(503, "TMDB unavailable", "TMDB cannot be reached right now. Try again later.");
        }
    }

    public static async Task<Results<Ok<TmdbSearchPageDto>, ProblemHttpResult>> SearchAsync(
        string? query,
        int? page,
        ITmdbClient tmdb,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var trimmedQuery = query?.Trim() ?? string.Empty;
        if (trimmedQuery.Length is 0 or > MaxQueryLength)
        {
            return Problem(400, "Invalid search query", $"Query must be 1 to {MaxQueryLength} characters.");
        }

        var pageNumber = page ?? 1;
        if (pageNumber < 1)
        {
            return Problem(400, "Invalid page", "Page must be 1 or greater.");
        }

        try
        {
            var result = await tmdb.SearchAsync(trimmedQuery, pageNumber, cancellationToken);
            var ids = result.Results.Select(m => m.Id).ToList();
            var inLibraryIds = (await db.LibraryMovies
                .Where(m => m.TmdbId != null && ids.Contains(m.TmdbId.Value))
                .Select(m => m.TmdbId!.Value)
                .ToListAsync(cancellationToken)).ToHashSet();
            var results = result.Results
                .Select(m => TmdbMovieMapper.ToSearchResult(m, inLibraryIds.Contains(m.Id)))
                .ToList();
            return TypedResults.Ok(new TmdbSearchPageDto(result.Page, result.TotalPages, results));
        }
        catch (TmdbUnavailableException)
        {
            return Problem(503, "TMDB unavailable", "TMDB cannot be reached right now. Try again later.");
        }
    }

    public static async Task<Results<Ok<TmdbMovieDto>, ProblemHttpResult>> GetDetailsAsync(
        int tmdbId,
        ITmdbClient tmdb,
        CancellationToken cancellationToken)
    {
        if (tmdbId < 1)
        {
            return Problem(400, "Invalid TMDB id", "TMDB id must be 1 or greater.");
        }

        try
        {
            var movie = await tmdb.GetMovieAsync(tmdbId, cancellationToken);
            if (movie is null)
            {
                return Problem(404, "Movie not found", $"No TMDB movie with id {tmdbId}.");
            }

            return TypedResults.Ok(TmdbMovieMapper.ToDetails(movie));
        }
        catch (TmdbUnavailableException)
        {
            return Problem(503, "TMDB unavailable", "TMDB cannot be reached right now. Try again later.");
        }
    }

    private static ProblemHttpResult Problem(int statusCode, string title, string detail) =>
        TypedResults.Problem(title: title, detail: detail, statusCode: statusCode);
}
