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

    [Theory]
    [InlineData("top_rated", "https://api.themoviedb.org/3/movie/top_rated?page=1")]
    [InlineData("new_releases", "https://api.themoviedb.org/3/movie/now_playing?page=1")]
    [InlineData("thriller", "https://api.themoviedb.org/3/discover/movie?with_genres=53&sort_by=popularity.desc&vote_count.gte=100&page=1")]
    [InlineData("horror", "https://api.themoviedb.org/3/discover/movie?with_genres=27&sort_by=popularity.desc&vote_count.gte=100&page=1")]
    [InlineData("drama", "https://api.themoviedb.org/3/discover/movie?with_genres=18&sort_by=popularity.desc&vote_count.gte=100&page=1")]
    [InlineData("comedy", "https://api.themoviedb.org/3/discover/movie?with_genres=35&sort_by=popularity.desc&vote_count.gte=100&page=1")]
    [InlineData("sci_fi", "https://api.themoviedb.org/3/discover/movie?with_genres=878&sort_by=popularity.desc&vote_count.gte=100&page=1")]
    [InlineData("action", "https://api.themoviedb.org/3/discover/movie?with_genres=28&sort_by=popularity.desc&vote_count.gte=100&page=1")]
    [InlineData("animation", "https://api.themoviedb.org/3/discover/movie?with_genres=16&sort_by=popularity.desc&vote_count.gte=100&page=1")]
    public async Task CollectionRequestUsesTheExpectedPathWithoutAdultFilter(string key, string expectedUri)
    {
        var handler = new RecordingHandler();
        var client = CreateClient(handler);
        Assert.True(TmdbCollections.TryGet(key, out var collection));

        await client.GetCollectionAsync(collection, CancellationToken.None);

        var uri = handler.LastRequest!.RequestUri!.AbsoluteUri;
        Assert.Equal(expectedUri, uri);
        Assert.DoesNotContain("adult", uri, StringComparison.OrdinalIgnoreCase);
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
