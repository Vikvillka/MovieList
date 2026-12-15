using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;

namespace MovieList.Api.Modules.Library;

public sealed record LibraryStatistics(int Total, int WantToWatch, int Watched, decimal? AveragePersonalRating);

public sealed class LibraryStatisticsQuery(AppDbContext db)
{
    public async Task<LibraryStatistics> GetAsync(CancellationToken cancellationToken)
    {
        var total = await db.LibraryMovies.CountAsync(cancellationToken);
        var wantToWatch = await db.LibraryMovies.CountAsync(m => m.Status == LibraryMovieRules.WantToWatch, cancellationToken);
        var watched = await db.LibraryMovies.CountAsync(m => m.Status == LibraryMovieRules.Watched, cancellationToken);

        // Average over rated watched movies only; null when there are none.
        var average = await db.LibraryMovies
            .Where(m => m.Status == LibraryMovieRules.Watched && m.PersonalRating != null)
            .AverageAsync(m => (double?)m.PersonalRating, cancellationToken);

        return new LibraryStatistics(
            total,
            wantToWatch,
            watched,
            average is null ? null : Math.Round((decimal)average.Value, 1, MidpointRounding.AwayFromZero));
    }
}
