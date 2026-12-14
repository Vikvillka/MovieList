using System.Text.Json;
using Microsoft.EntityFrameworkCore;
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
        var movie = await tmdb.GetMovieAsync(tmdbId, cancellationToken);
        if (movie is null)
        {
            return null;
        }

        var libraryMovie = TmdbMovieMapper.ToLibraryMovie(movie, Guid.NewGuid(), clock.GetUtcNow());
        db.LibraryMovies.Add(libraryMovie);
        await db.SaveChangesAsync(cancellationToken);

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

        db.LibraryMovies.Add(movie);
        await db.SaveChangesAsync(cancellationToken);

        return movie;
    }
}
