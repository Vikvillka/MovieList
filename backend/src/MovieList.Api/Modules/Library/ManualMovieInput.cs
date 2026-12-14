namespace MovieList.Api.Modules.Library;

/// <summary>User-entered movie (contract `ManualMovieInput`). A null field means it was omitted.</summary>
public sealed record ManualMovieInput(
    string? Title,
    string? OriginalTitle,
    int? ReleaseYear,
    string? Overview,
    string[]? Genres,
    int? RuntimeMinutes,
    string? PersonalNote)
{
    public const int MaxTitleLength = 300;
    public const int MinReleaseYear = 1880;
    public const int MaxReleaseYear = 2100;

    /// <summary>Throws <see cref="LibraryValidationException"/> when a required field is missing or out of range.</summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Title) || Title.Trim().Length > MaxTitleLength)
        {
            throw new LibraryValidationException($"Title is required and must be {MaxTitleLength} characters or fewer.");
        }

        if (OriginalTitle?.Length > MaxTitleLength)
        {
            throw new LibraryValidationException($"Original title must be {MaxTitleLength} characters or fewer.");
        }

        if (ReleaseYear is null or < MinReleaseYear or > MaxReleaseYear)
        {
            throw new LibraryValidationException($"Release year is required and must be from {MinReleaseYear} to {MaxReleaseYear}.");
        }

        if (RuntimeMinutes is < 1)
        {
            throw new LibraryValidationException("Runtime must be a positive number of minutes.");
        }
    }
}
