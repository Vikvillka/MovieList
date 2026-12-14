using System.Text.RegularExpressions;

namespace MovieList.Api.Modules.Library;

public static partial class TitleNormalizer
{
    public static string Normalize(string title) =>
        WhitespaceRegex().Replace(title.Trim(), " ").ToLowerInvariant();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();
}
