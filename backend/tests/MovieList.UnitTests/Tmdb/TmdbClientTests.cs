using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MovieList.Api.Modules.Tmdb;

namespace MovieList.UnitTests.Tmdb;

public class TmdbClientTests
{
    private const string SearchJson =
        """
        {"page":2,"total_pages":5,"results":[{"id":603,"title":"The Matrix","original_title":"The Matrix","release_date":"1999-03-30","poster_path":"/p.jpg","overview":"A hacker.","vote_average":8.2}]}
        """;

    private const string DetailsJson =
        """
        {"id":603,"title":"The Matrix","original_title":"The Matrix","release_date":"1999-03-30","poster_path":"/p.jpg","overview":"A hacker.","vote_average":8.2,"runtime":136,"genres":[{"id":28,"name":"Action"},{"id":878,"name":"Science Fiction"}]}
        """;

    [Fact]
    public async Task SearchSendsBearerTokenAndPagingAndMapsResults()
    {
        var handler = new StubHandler(_ => Json(SearchJson));
        var client = CreateClient(handler, "secret-token");

        var page = await client.SearchAsync("the matrix", 2, CancellationToken.None);

        var request = handler.LastRequest!;
        Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
        Assert.Equal("secret-token", request.Headers.Authorization.Parameter);
        Assert.Equal("https://api.themoviedb.org/3/search/movie?query=the%20matrix&page=2", request.RequestUri!.AbsoluteUri);
        Assert.Equal(2, page.Page);
        Assert.Equal(5, page.TotalPages);
        Assert.Equal("The Matrix", page.Results[0].Title);
    }

    [Fact]
    public async Task GetMovieMapsGenresAndRuntime()
    {
        var client = CreateClient(new StubHandler(_ => Json(DetailsJson)));

        var movie = await client.GetMovieAsync(603, CancellationToken.None);

        Assert.NotNull(movie);
        Assert.Equal(136, movie.RuntimeMinutes);
        Assert.Equal(new[] { "Action", "Science Fiction" }, movie.Genres);
    }

    [Fact]
    public async Task GetMovieReturnsNullWhenTmdbReturns404()
    {
        var client = CreateClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound)));

        var movie = await client.GetMovieAsync(999999, CancellationToken.None);

        Assert.Null(movie);
    }

    [Fact]
    public async Task ServerErrorThrowsUnavailable()
    {
        var client = CreateClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError)));

        await Assert.ThrowsAsync<TmdbUnavailableException>(() =>
            client.SearchAsync("matrix", 1, CancellationToken.None));
    }

    [Fact]
    public async Task TimeoutThrowsUnavailable()
    {
        var client = CreateClient(new StubHandler(_ => throw new TaskCanceledException("timeout")));

        await Assert.ThrowsAsync<TmdbUnavailableException>(() =>
            client.GetMovieAsync(603, CancellationToken.None));
    }

    private static TmdbClient CreateClient(HttpMessageHandler handler, string token = "test-token")
    {
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://api.themoviedb.org/3/") };
        var options = Options.Create(new TmdbOptions { ReadAccessToken = token });
        return new TmdbClient(http, options, NullLogger<TmdbClient>.Instance);
    }

    private static HttpResponseMessage Json(string body) =>
        new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            LastRequest = request;
            return Task.FromResult(respond(request));
        }
    }
}
