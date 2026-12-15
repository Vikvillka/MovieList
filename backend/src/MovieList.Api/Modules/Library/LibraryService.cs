using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Tmdb;

namespace MovieList.Api.Modules.Library;

public sealed class LibraryService(AppDbContext db, ITmdbClient tmdb, TimeProvider clock)
{
    /// <summary>Lists library movies from the local database only; never calls TMDB.</summary>
    public async Task<List<LibraryMovie>> ListAsync(string status, string? q, string sort, CancellationToken cancellationToken)
    {
        LibraryQuery.Validate(status, q, sort);

        var filtered = LibraryQuery.Filter(db.LibraryMovies, status, q);
        var anyRated = await filtered.AnyAsync(m => m.PersonalRating != null, cancellationToken);

        return await LibraryQuery.Sort(filtered, sort, anyRated).ToListAsync(cancellationToken);
    }

    /// <summary>Applies a status and rating update. Returns null when the id is unknown.</summary>
    public async Task<LibraryMovie?> UpdateAsync(Guid id, string? status, JsonElement personalRating, CancellationToken cancellationToken)
    {
        var movie = await db.LibraryMovies.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (movie is null)
        {
            return null;
        }

        LibraryMovieRules.ApplyUpdate(movie, status, personalRating);
        await db.SaveChangesAsync(cancellationToken);

        return movie;
    }

    /// <summary>Adds a TMDB movie as want_to_watch. Returns null when TMDB does not know the id.</summary>
    public async Task<LibraryMovie?> AddFromTmdbAsync(int tmdbId, CancellationToken cancellationToken)
    {
        if (await db.LibraryMovies.AnyAsync(m => m.TmdbId == tmdbId, cancellationToken))
        {
            throw new LibraryConflictException("This movie is already in your library.");
        }

        var movie = await tmdb.GetMovieAsync(tmdbId, cancellationToken);
        if (movie is null)
        {
            return null;
        }

        var libraryMovie = TmdbMovieMapper.ToLibraryMovie(movie, Guid.NewGuid(), clock.GetUtcNow());
        await EnsureTitleYearAvailableAsync(libraryMovie.NormalizedTitle, libraryMovie.ReleaseYear, cancellationToken);
        await SaveNewAsync(libraryMovie, cancellationToken);

        return libraryMovie;
    }

    /// <summary>Adds a user-entered movie as want_to_watch. Invalid input throws <see cref="LibraryValidationException"/>.</summary>
    public async Task<LibraryMovie> AddManualAsync(ManualMovieInput input, CancellationToken cancellationToken)
    {
        input.Validate();

        var title = input.Title!.Trim();
        var movie = new LibraryMovie
        {
            Id = Guid.NewGuid(),
            Source = "manual",
            Title = title,
            OriginalTitle = input.OriginalTitle?.Trim(),
            NormalizedTitle = TitleNormalizer.Normalize(title),
            ReleaseYear = (short)input.ReleaseYear!.Value,
            Overview = input.Overview,
            Genres = input.Genres,
            RuntimeMinutes = input.RuntimeMinutes,
            Status = LibraryMovieRules.WantToWatch,
            PersonalNote = input.PersonalNote,
            DateAdded = clock.GetUtcNow(),
        };

        await EnsureTitleYearAvailableAsync(movie.NormalizedTitle, movie.ReleaseYear, cancellationToken);
        await SaveNewAsync(movie, cancellationToken);

        return movie;
    }

    /// <summary>Rejects a title and year already held by any source. A null year never conflicts, matching the unique index.</summary>
    private async Task EnsureTitleYearAvailableAsync(string normalizedTitle, short? releaseYear, CancellationToken cancellationToken)
    {
        if (releaseYear is null)
        {
            return;
        }

        if (await db.LibraryMovies.AnyAsync(m => m.NormalizedTitle == normalizedTitle && m.ReleaseYear == releaseYear, cancellationToken))
        {
            throw new LibraryConflictException("A movie with the same title and release year is already in your library.");
        }
    }

    /// <summary>Inserts a new movie. A unique-index violation from a concurrent insert maps to a conflict.</summary>
    private async Task SaveNewAsync(LibraryMovie movie, CancellationToken cancellationToken)
    {
        db.LibraryMovies.Add(movie);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new LibraryConflictException("This movie is already in your library.");
        }
    }
}
