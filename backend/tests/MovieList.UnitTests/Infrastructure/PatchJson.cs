using System.Text.Json;

namespace MovieList.UnitTests.Infrastructure;

/// <summary>Builds PATCH field values; <see cref="NotProvided"/> models an omitted field.</summary>
internal static class PatchJson
{
    public static readonly JsonElement NotProvided = default;

    public static JsonElement Of(string json) => JsonDocument.Parse(json).RootElement.Clone();
}
