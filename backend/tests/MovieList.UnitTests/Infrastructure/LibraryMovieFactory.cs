using MovieList.Api.Modules.Library;

namespace MovieList.UnitTests.Infrastructure;

/// <summary>Builds library movie entities for tests without TMDB data.</summary>
internal static class LibraryMovieFactory
{
    public static LibraryMovie Create(
        string title,
        string status = LibraryMovieRules.WantToWatch,
        string? originalTitle = null,
        short? releaseYear = null,
        short? rating = null,
        DateTimeOffset? dateAdded = null)
    {
        return new LibraryMovie
        {
            Id = Guid.NewGuid(),
            Source = "tmdb",
            Title = title,
            OriginalTitle = originalTitle,
            NormalizedTitle = TitleNormalizer.Normalize(title),
            Status = status,
            ReleaseYear = releaseYear,
            PersonalRating = rating,
            DateAdded = dateAdded ?? DateTimeOffset.UtcNow,
        };
    }
}
