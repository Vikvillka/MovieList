using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MovieList.Api.Modules.Tmdb;

namespace MovieList.UnitTests.Tmdb;

public class TmdbClientRequestTests
{
    [Fact]
    public async Task SearchRequestHasNoAdultFilter()
    {
        var handler = new RecordingHandler();
        var client = CreateClient(handler);

        await client.SearchAsync("matrix", 1, CancellationToken.None);

        var uri = handler.LastRequest!.RequestUri!.AbsoluteUri;
        Assert.DoesNotContain("adult", uri, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("https://api.themoviedb.org/3/search/movie?query=matrix&page=1", uri);
    }

    [Fact]
    public async Task DetailsRequestHasNoAdultFilter()
    {
        var handler = new RecordingHandler();
        var client = CreateClient(handler);

        await client.GetMovieAsync(603, CancellationToken.None);

        Assert.DoesNotContain("adult", handler.LastRequest!.RequestUri!.AbsoluteUri, StringComparison.OrdinalIgnoreCase);
    }

    private static TmdbClient CreateClient(HttpMessageHandler handler)
    {
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://api.themoviedb.org/3/") };
        var options = Options.Create(new TmdbOptions { ReadAccessToken = "test-token" });
        return new TmdbClient(http, options, NullLogger<TmdbClient>.Instance);
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":1,"title":"A","page":1,"total_pages":1,"results":[]}""", Encoding.UTF8, "application/json"),
            });
        }
    }
}
