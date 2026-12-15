using System.Text.Json;

namespace MovieList.Api.Modules.Library;

/// <summary>
/// Validated edit of the note and the user-entered fields. Parsing changes nothing,
/// so a rejected request leaves the movie untouched.
/// </summary>
public sealed class LibraryMovieEdit
{
    private LibraryMovieEdit(LibraryMovie movie)
    {
        Title = movie.Title;
        OriginalTitle = movie.OriginalTitle;
        ReleaseYear = movie.ReleaseYear;
        Overview = movie.Overview;
        Genres = movie.Genres;
        RuntimeMinutes = movie.RuntimeMinutes;
        PersonalNote = movie.PersonalNote;
    }

    public string Title { get; private set; }
    public string? OriginalTitle { get; private set; }
    public short? ReleaseYear { get; private set; }
    public string? Overview { get; private set; }
    public string[]? Genres { get; private set; }
    public int? RuntimeMinutes { get; private set; }
    public string? PersonalNote { get; private set; }

    public string NormalizedTitle => TitleNormalizer.Normalize(Title);

    public bool ChangesTitleOrYear(LibraryMovie movie) =>
        NormalizedTitle != movie.NormalizedTitle || ReleaseYear != movie.ReleaseYear;

    public static LibraryMovieEdit Parse(LibraryMovie movie, UpdateLibraryMovieRequest request)
    {
        var edit = new LibraryMovieEdit(movie);

        if (IsProvided(request.PersonalNote))
        {
            edit.PersonalNote = ParseNullableText(request.PersonalNote, "Personal note");
        }

        var sourceFields = new[]
        {
            request.Title, request.OriginalTitle, request.ReleaseYear,
            request.Overview, request.Genres, request.RuntimeMinutes,
        };
        if (!sourceFields.Any(IsProvided))
        {
            return edit;
        }

        if (movie.Source != "manual")
        {
            throw new LibraryValidationException("Only manually added movies can have these fields edited.");
        }

        if (IsProvided(request.Title))
        {
            edit.Title = ParseTitle(request.Title);
        }

        if (IsProvided(request.OriginalTitle))
        {
            var original = ParseNullableText(request.OriginalTitle, "Original title")?.Trim();
            if (original?.Length > ManualMovieInput.MaxTitleLength)
            {
                throw new LibraryValidationException($"Original title must be {ManualMovieInput.MaxTitleLength} characters or fewer.");
            }

            edit.OriginalTitle = string.IsNullOrEmpty(original) ? null : original;
        }

        if (IsProvided(request.ReleaseYear))
        {
            edit.ReleaseYear = ParseReleaseYear(request.ReleaseYear);
        }

        if (IsProvided(request.Overview))
        {
            edit.Overview = ParseNullableText(request.Overview, "Overview");
        }

        if (IsProvided(request.Genres))
        {
            edit.Genres = ParseGenres(request.Genres);
        }

        if (IsProvided(request.RuntimeMinutes))
        {
            edit.RuntimeMinutes = ParseRuntime(request.RuntimeMinutes);
        }

        return edit;
    }

    public void Apply(LibraryMovie movie)
    {
        movie.Title = Title;
        movie.NormalizedTitle = NormalizedTitle;
        movie.OriginalTitle = OriginalTitle;
        movie.ReleaseYear = ReleaseYear;
        movie.Overview = Overview;
        movie.Genres = Genres;
        movie.RuntimeMinutes = RuntimeMinutes;
        movie.PersonalNote = PersonalNote;
    }

    private static bool IsProvided(JsonElement element) => element.ValueKind != JsonValueKind.Undefined;

    private static string? ParseNullableText(JsonElement element, string name)
    {
        if (element.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (element.ValueKind != JsonValueKind.String)
        {
            throw new LibraryValidationException($"{name} must be text.");
        }

        return element.GetString();
    }

    private static string ParseTitle(JsonElement element)
    {
        var title = element.ValueKind == JsonValueKind.String ? element.GetString()?.Trim() : null;
        if (string.IsNullOrEmpty(title) || title.Length > ManualMovieInput.MaxTitleLength)
        {
            throw new LibraryValidationException($"Title is required and must be {ManualMovieInput.MaxTitleLength} characters or fewer.");
        }

        return title;
    }

    private static short ParseReleaseYear(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out var year)
            || year is < ManualMovieInput.MinReleaseYear or > ManualMovieInput.MaxReleaseYear)
        {
            throw new LibraryValidationException(
                $"Release year is required and must be from {ManualMovieInput.MinReleaseYear} to {ManualMovieInput.MaxReleaseYear}.");
        }

        return (short)year;
    }

    private static int? ParseRuntime(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt32(out var minutes) || minutes < 1)
        {
            throw new LibraryValidationException("Runtime must be a positive number of minutes.");
        }

        return minutes;
    }

    private static string[]? ParseGenres(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (element.ValueKind != JsonValueKind.Array
            || element.EnumerateArray().Any(item => item.ValueKind != JsonValueKind.String))
        {
            throw new LibraryValidationException("Genres must be a list of text values.");
        }

        return element.EnumerateArray().Select(item => item.GetString()!).ToArray();
    }
}
