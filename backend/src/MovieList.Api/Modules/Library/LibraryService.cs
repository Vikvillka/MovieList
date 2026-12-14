using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Tmdb;

namespace MovieList.Api.Modules.Library;

public sealed class LibraryService(AppDbContext db, ITmdbClient tmdb, TimeProvider clock)
{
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
}
