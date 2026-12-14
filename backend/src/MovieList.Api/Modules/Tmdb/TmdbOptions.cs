namespace MovieList.Api.Modules.Tmdb;

public sealed class TmdbOptions
{
    public const string SectionName = "Tmdb";

    public string BaseUrl { get; set; } = "https://api.themoviedb.org/3";

    public int TimeoutSeconds { get; set; } = 10;

    /// <summary>TMDB read access token. Set via user secrets or environment variables only.</summary>
    public string ReadAccessToken { get; set; } = string.Empty;
}
