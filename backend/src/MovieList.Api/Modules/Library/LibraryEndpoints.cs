using Microsoft.AspNetCore.Http.HttpResults;
using MovieList.Api.Modules.Tmdb;

namespace MovieList.Api.Modules.Library;

public static class LibraryEndpoints
{
    public static IEndpointRouteBuilder MapLibraryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/library").WithTags("Library");
        group.MapGet("", ListLibraryMoviesAsync);
        group.MapGet("/stats", GetStatisticsAsync);
        group.MapPost("", AddTmdbMovieAsync);
        group.MapPost("/manual", AddManualMovieAsync);
        group.MapPatch("/{id:guid}", UpdateLibraryMovieAsync);
        group.MapGet("/{id:guid}", GetLibraryMovieAsync);
        group.MapDelete("/{id:guid}", RemoveLibraryMovieAsync);
        return app;
    }

    public static async Task<Results<Ok<List<LibraryMovieDto>>, ProblemHttpResult>> ListLibraryMoviesAsync(
        LibraryService library,
        CancellationToken cancellationToken,
        string status = "all",
        string? q = null,
        string sort = "added_desc")
    {
        try
        {
            var movies = await library.ListAsync(status, q, sort, cancellationToken);
            return TypedResults.Ok(movies.Select(LibraryMovieDto.From).ToList());
        }
        catch (LibraryValidationException exception)
        {
            return TypedResults.Problem(title: "Invalid library query", detail: exception.Message, statusCode: 400);
        }
    }

    public static async Task<Ok<LibraryStatistics>> GetStatisticsAsync(
        LibraryStatisticsQuery query,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await query.GetAsync(cancellationToken));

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
        catch (LibraryConflictException exception)
        {
            return TypedResults.Problem(title: "Movie already in library", detail: exception.Message, statusCode: 409);
        }
        catch (TmdbUnavailableException)
        {
            return TypedResults.Problem(title: "TMDB unavailable", detail: "TMDB cannot be reached right now. Try again later.", statusCode: 503);
        }
    }

    public static async Task<Results<Created<LibraryMovieDto>, ProblemHttpResult>> AddManualMovieAsync(
        ManualMovieInput input,
        LibraryService library,
        CancellationToken cancellationToken)
    {
        try
        {
            var movie = await library.AddManualAsync(input, cancellationToken);
            var dto = LibraryMovieDto.From(movie);
            return TypedResults.Created($"/api/library/{dto.Id}", dto);
        }
        catch (LibraryConflictException exception)
        {
            return TypedResults.Problem(title: "Movie already in library", detail: exception.Message, statusCode: 409);
        }
        catch (LibraryValidationException exception)
        {
            return TypedResults.Problem(title: "Invalid manual movie", detail: exception.Message, statusCode: 400);
        }
    }

    public static async Task<Results<Ok<LibraryMovieDto>, ProblemHttpResult>> UpdateLibraryMovieAsync(
        Guid id,
        UpdateLibraryMovieRequest request,
        LibraryService library,
        CancellationToken cancellationToken)
    {
        try
        {
            var movie = await library.UpdateAsync(id, request, cancellationToken);
            if (movie is null)
            {
                return TypedResults.Problem(title: "Movie not found", detail: $"No library movie with id {id}.", statusCode: 404);
            }

            return TypedResults.Ok(LibraryMovieDto.From(movie));
        }
        catch (LibraryConflictException exception)
        {
            return TypedResults.Problem(title: "Movie already in library", detail: exception.Message, statusCode: 409);
        }
        catch (LibraryValidationException exception)
        {
            return TypedResults.Problem(title: "Invalid library update", detail: exception.Message, statusCode: 400);
        }
    }

    public static async Task<Results<Ok<LibraryMovieDto>, ProblemHttpResult>> GetLibraryMovieAsync(
        Guid id,
        LibraryService library,
        CancellationToken cancellationToken)
    {
        var movie = await library.GetAsync(id, cancellationToken);
        return movie is null
            ? TypedResults.Problem(title: "Movie not found", detail: $"No library movie with id {id}.", statusCode: 404)
            : TypedResults.Ok(LibraryMovieDto.From(movie));
    }

    public static async Task<Results<NoContent, ProblemHttpResult>> RemoveLibraryMovieAsync(
        Guid id,
        LibraryService library,
        CancellationToken cancellationToken)
    {
        return await library.RemoveAsync(id, cancellationToken)
            ? TypedResults.NoContent()
            : TypedResults.Problem(title: "Movie not found", detail: $"No library movie with id {id}.", statusCode: 404);
    }
}
