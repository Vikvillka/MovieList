using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MovieList.Api.Modules.Library;
using MovieList.UnitTests.Infrastructure;

namespace MovieList.UnitTests.Library;

public class AddManualMovieTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 10, 30, 0, TimeSpan.Zero);

    private static ManualMovieInput Input(string? title = "Dune", int? releaseYear = 2021) =>
        new(title, null, releaseYear, null, null, null, null);

    [Fact]
    public async Task ServiceStoresManualMovieWithWantToWatchStatusAndNoTmdbId()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        var added = await service.AddManualAsync(Input(" Dune "), CancellationToken.None);

        Assert.Equal("manual", added.Source);
        Assert.Null(added.TmdbId);
        Assert.Equal("want_to_watch", added.Status);
        Assert.Equal("Dune", added.Title);
        Assert.Equal("dune", added.NormalizedTitle);
        Assert.Equal((short)2021, added.ReleaseYear);
        Assert.Equal(Now, added.DateAdded);
        Assert.Equal(1, await db.LibraryMovies.CountAsync());
    }

    [Fact]
    public async Task ServiceAcceptsManualMovieWhenOptionalFieldsAreOmitted()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        var added = await service.AddManualAsync(Input(), CancellationToken.None);

        Assert.Null(added.OriginalTitle);
        Assert.Null(added.Overview);
        Assert.Null(added.RuntimeMinutes);
        Assert.Null(added.PersonalNote);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ServiceRejectsMissingOrBlankTitleAndStoresNothing(string? title)
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<LibraryValidationException>(() => service.AddManualAsync(Input(title), CancellationToken.None));
        Assert.Empty(db.LibraryMovies);
    }

    [Fact]
    public async Task ServiceRejectsMissingReleaseYear()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<LibraryValidationException>(() => service.AddManualAsync(Input(releaseYear: null), CancellationToken.None));
        Assert.Empty(db.LibraryMovies);
    }

    [Fact]
    public async Task ServiceRejectsReleaseYearOutsideAllowedRange()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<LibraryValidationException>(() => service.AddManualAsync(Input(releaseYear: 1879), CancellationToken.None));
        await Assert.ThrowsAsync<LibraryValidationException>(() => service.AddManualAsync(Input(releaseYear: 2101), CancellationToken.None));
        Assert.Empty(db.LibraryMovies);
    }

    [Fact]
    public async Task ServiceRejectsNonPositiveRuntime()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));
        var input = new ManualMovieInput("Dune", null, 2021, null, null, 0, null);

        await Assert.ThrowsAsync<LibraryValidationException>(() => service.AddManualAsync(input, CancellationToken.None));
        Assert.Empty(db.LibraryMovies);
    }

    [Fact]
    public async Task EndpointReturns201WithManualSourceAndWantToWatchStatus()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddManualMovieAsync(Input(), service, CancellationToken.None);

        var created = Assert.IsType<Created<LibraryMovieDto>>(result.Result);
        Assert.Equal("manual", created.Value!.Source);
        Assert.Null(created.Value.TmdbId);
        Assert.Equal("want_to_watch", created.Value.Status);
        Assert.Equal($"/api/library/{created.Value.Id}", created.Location);
    }

    [Fact]
    public async Task EndpointReturns400ForMissingTitle()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddManualMovieAsync(Input(title: null), service, CancellationToken.None);

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(400, problem.StatusCode);
        Assert.Empty(db.LibraryMovies);
    }

    [Fact]
    public async Task EndpointReturns400ForMissingReleaseYear()
    {
        using var db = InMemoryAppDbContextFactory.Create();
        var service = new LibraryService(db, new FakeTmdbClient(), new FixedTimeProvider(Now));

        var result = await LibraryEndpoints.AddManualMovieAsync(Input(releaseYear: null), service, CancellationToken.None);

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(400, problem.StatusCode);
    }
}
