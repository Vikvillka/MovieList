using Microsoft.EntityFrameworkCore;
using MovieList.Api.Modules.Library;

namespace MovieList.Api.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<LibraryMovie> LibraryMovies => Set<LibraryMovie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new LibraryMovieConfiguration());
    }
}
