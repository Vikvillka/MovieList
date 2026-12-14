using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Modules.Tmdb;

namespace MovieList.Api.Modules.Library;

public static class LibraryEndpoints
{
    public static IEndpointRouteBuilder MapLibraryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/library").WithTags("Library");
        group.MapPost("", AddTmdbMovieAsync);
        return app;
    }

    public static async Task<Results<Created<LibraryMovieDto>, ProblemHttpResult>> AddTmdbMovieAsync(
        AddTmdbMovieRequest request,
        LibraryService library,
        CancellationToken cancellationToken)
    {
        if (request.TmdbId < 1)
        {
            return TypedResults.Problem(title: "Invalid TMDB id", detail: "TMDB id must be 1 or greater.", statusCode: 400);
        }

        try
        {
            var movie = await library.AddFromTmdbAsync(request.TmdbId, cancellationToken);
            if (movie is null)
            {
                return TypedResults.Problem(title: "Movie not found", detail: $"No TMDB movie with id {request.TmdbId}.", statusCode: 404);
            }

            var dto = LibraryMovieDto.From(movie);
            return TypedResults.Created($"/api/library/{dto.Id}", dto);
        }
        catch (TmdbUnavailableException)
        {
            return TypedResults.Problem(title: "TMDB unavailable", detail: "TMDB cannot be reached right now. Try again later.", statusCode: 503);
        }
    }
}
