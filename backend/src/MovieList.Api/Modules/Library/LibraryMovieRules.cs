using System.Text.Json;

namespace MovieList.Api.Modules.Library;

public static class LibraryMovieRules
{
    public const string WantToWatch = "want_to_watch";
    public const string Watched = "watched";

    private const int MinRating = 1;
    private const int MaxRating = 10;

    /// <summary>
    /// Applies a status and rating change. Omitted rating is <see cref="JsonValueKind.Undefined"/>;
    /// JSON null clears the rating. All checks run before the entity is modified.
    /// </summary>
    public static void ApplyUpdate(LibraryMovie movie, string? status, JsonElement personalRating)
    {
        var resultingStatus = status ?? movie.Status;
        if (resultingStatus is not (WantToWatch or Watched))
        {
            throw new LibraryValidationException("Status must be want_to_watch or watched.");
        }

        var ratingProvided = personalRating.ValueKind != JsonValueKind.Undefined;
        var rating = ratingProvided ? ParseRating(personalRating) : null;
        if (rating is not null && resultingStatus == WantToWatch)
        {
            throw new LibraryValidationException("Ratings require the Watched status.");
        }

        movie.Status = resultingStatus;
        if (ratingProvided)
        {
            movie.PersonalRating = rating;
        }
        else if (resultingStatus == WantToWatch)
        {
            movie.PersonalRating = null;
        }
    }

    private static short? ParseRating(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out var value)
            || value is < MinRating or > MaxRating)
        {
            throw new LibraryValidationException($"Rating must be a whole number from {MinRating} to {MaxRating}.");
        }

        return (short)value;
    }
}
