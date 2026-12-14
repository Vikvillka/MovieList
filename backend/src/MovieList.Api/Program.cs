using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;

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

        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseStatusCodePages();

        app.Run();
    }
}
