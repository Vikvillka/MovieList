using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MovieList.Api.Infrastructure;
using MovieList.Api.Modules.Library;
using MovieList.Api.Modules.Tmdb;

namespace MovieList.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Logging.AddJsonConsole();
        builder.Services.AddProblemDetails();
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("MovieList")));

        builder.Services.AddScoped<LibraryService>();
        builder.Services.AddScoped<LibraryStatisticsQuery>();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddOptions<TmdbOptions>().BindConfiguration(TmdbOptions.SectionName);
        builder.Services.AddHttpClient<ITmdbClient, TmdbClient>((services, client) =>
        {
            var tmdbOptions = services.GetRequiredService<IOptions<TmdbOptions>>().Value;
            client.BaseAddress = new Uri(tmdbOptions.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(tmdbOptions.TimeoutSeconds);
        });

        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseStatusCodePages();

        app.MapTmdbEndpoints();
        app.MapLibraryEndpoints();

        app.Run();
    }
}
