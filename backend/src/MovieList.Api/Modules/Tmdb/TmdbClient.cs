using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace MovieList.Api.Modules.Tmdb;

public sealed class TmdbClient(
    HttpClient httpClient,
    IOptions<TmdbOptions> options,
    ILogger<TmdbClient> logger) : ITmdbClient
{
    public async Task<TmdbSearchPage> SearchAsync(string query, int page, CancellationToken cancellationToken)
    {
        var path = $"search/movie?query={Uri.EscapeDataString(query)}&page={page}";
        var body = await GetJsonAsync<TmdbSearchResponse>(path, cancellationToken)
            ?? throw new TmdbUnavailableException("TMDB returned an empty search response.");

        var results = (body.Results ?? new List<TmdbMovieResponse>()).Select(ToMovie).ToList();
        return new TmdbSearchPage(body.Page, body.TotalPages, results);
    }

    public async Task<TmdbSearchPage> GetCollectionAsync(TmdbCollection collection, CancellationToken cancellationToken)
    {
        var body = await GetJsonAsync<TmdbSearchResponse>(collection.Path, cancellationToken)
            ?? throw new TmdbUnavailableException("TMDB returned an empty collection response.");

        var results = (body.Results ?? new List<TmdbMovieResponse>()).Select(ToMovie).ToList();
        return new TmdbSearchPage(body.Page, body.TotalPages, results);
    }

    public async Task<TmdbMovie?> GetMovieAsync(int tmdbId, CancellationToken cancellationToken)
    {
        var body = await GetJsonAsync<TmdbMovieResponse>($"movie/{tmdbId}", cancellationToken);
        return body is null ? null : ToMovie(body);
    }

    private async Task<T?> GetJsonAsync<T>(string path, CancellationToken cancellationToken) where T : class
    {
        var token = options.Value.ReadAccessToken;
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException("Tmdb:ReadAccessToken is not configured.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("TMDB request {Path} failed with status {StatusCode}", path, (int)response.StatusCode);
                throw new TmdbUnavailableException($"TMDB responded with status {(int)response.StatusCode}.");
            }

            return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(ex, "TMDB request {Path} timed out", path);
            throw new TmdbUnavailableException("TMDB request timed out.", ex);
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex, "TMDB request {Path} could not reach the server", path);
            throw new TmdbUnavailableException("TMDB could not be reached.", ex);
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "TMDB request {Path} returned an unreadable body", path);
            throw new TmdbUnavailableException("TMDB returned an unreadable response.", ex);
        }
    }

    private static TmdbMovie ToMovie(TmdbMovieResponse response) => new(
        response.Id,
        response.Title ?? string.Empty,
        response.OriginalTitle,
        response.ReleaseDate,
        response.PosterPath,
        response.Overview,
        response.VoteAverage,
        response.Genres?.Select(genre => genre.Name).ToList(),
        response.Runtime);
}
