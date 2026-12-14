using System.Net;
using System.Text;

namespace MovieList.UnitTests.Infrastructure;

/// <summary>
/// Fake TMDB HTTP handler that returns a fixed response and counts calls,
/// so tests can assert that no outbound request was made.
/// </summary>
internal sealed class FakeTmdbHandler(
    HttpStatusCode statusCode = HttpStatusCode.OK,
    string content = "{}") : HttpMessageHandler
{
    public int CallCount { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        CallCount++;

        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(content, Encoding.UTF8, "application/json")
        };

        return Task.FromResult(response);
    }
}
