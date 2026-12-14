namespace MovieList.Api.Modules.Library;

public class LibraryMovie
{
    public Guid Id { get; set; }
    public string Source { get; set; } = string.Empty;
    public int? TmdbId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? OriginalTitle { get; set; }
    public string NormalizedTitle { get; set; } = string.Empty;
    public short? ReleaseYear { get; set; }
    public string? PosterPath { get; set; }
    public string? Overview { get; set; }
    public string[]? Genres { get; set; }
    public int? RuntimeMinutes { get; set; }
    public decimal? TmdbRating { get; set; }
    public string Status { get; set; } = "want_to_watch";
    public short? PersonalRating { get; set; }
    public string? PersonalNote { get; set; }
    public DateTimeOffset DateAdded { get; set; }
}
