namespace MovieList.Api.Modules.Library;

public static class LibraryQuery
{
    public const string AllStatuses = "all";
    public const int MaxSearchLength = 200;

    private static readonly HashSet<string> Statuses = [AllStatuses, LibraryMovieRules.WantToWatch, LibraryMovieRules.Watched];
    private static readonly HashSet<string> Sorts = ["title_asc", "title_desc", "year_desc", "year_asc", "rating_desc", "added_desc"];

    public static void Validate(string status, string? q, string sort)
    {
        if (!Statuses.Contains(status))
        {
            throw new LibraryValidationException("Status must be all, want_to_watch, or watched.");
        }

        if (q is not null && q.Length > MaxSearchLength)
        {
            throw new LibraryValidationException($"Search must be {MaxSearchLength} characters or fewer.");
        }

        if (!Sorts.Contains(sort))
        {
            throw new LibraryValidationException("Unknown sort option.");
        }
    }

    /// <summary>Case-insensitive partial match on title and original title, plus an optional status filter.</summary>
    public static IQueryable<LibraryMovie> Filter(IQueryable<LibraryMovie> movies, string status, string? q)
    {
        if (status != AllStatuses)
        {
            movies = movies.Where(m => m.Status == status);
        }

        var term = q is null ? string.Empty : TitleNormalizer.Normalize(q);
        if (term.Length > 0)
        {
            movies = movies.Where(m =>
                m.NormalizedTitle.Contains(term)
                || (m.OriginalTitle != null && m.OriginalTitle.ToLower().Contains(term)));
        }

        return movies;
    }

    /// <summary>
    /// Orders by the sort key from data-model.md. Missing years and ratings go last
    /// by ordering on IsNull first, which works with both PostgreSQL and the InMemory provider.
    /// </summary>
    public static IOrderedQueryable<LibraryMovie> Sort(IQueryable<LibraryMovie> movies, string sort, bool anyRated) => sort switch
    {
        "title_asc" => movies.OrderBy(m => m.Title).ThenByDescending(m => m.DateAdded),
        "title_desc" => movies.OrderByDescending(m => m.Title).ThenByDescending(m => m.DateAdded),
        "year_desc" => movies.OrderBy(m => m.ReleaseYear == null).ThenByDescending(m => m.ReleaseYear).ThenByDescending(m => m.DateAdded),
        "year_asc" => movies.OrderBy(m => m.ReleaseYear == null).ThenBy(m => m.ReleaseYear).ThenByDescending(m => m.DateAdded),
        "rating_desc" when !anyRated => movies.OrderBy(m => m.Title),
        "rating_desc" => movies.OrderBy(m => m.PersonalRating == null).ThenByDescending(m => m.PersonalRating).ThenByDescending(m => m.DateAdded),
        _ => movies.OrderByDescending(m => m.DateAdded),
    };
}
