using Microsoft.EntityFrameworkCore;
using MovieList.Api.Infrastructure;

namespace MovieList.UnitTests.Infrastructure;

/// <summary>Context whose saves fail with a non-duplicate database error.</summary>
internal sealed class FailingDbContext(DbContextOptions<AppDbContext> options) : AppDbContext(options)
{
    public static FailingDbContext Create(Action<AppDbContext>? seed = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new FailingDbContext(options);
        if (seed is not null)
        {
            seed(context);
            context.FailOnSave = false;
            context.SaveChanges();
        }

        context.FailOnSave = true;
        return context;
    }

    private bool FailOnSave { get; set; }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        FailOnSave
            ? throw new DbUpdateException("Storage is unavailable.", new InvalidOperationException("disk error"))
            : base.SaveChangesAsync(cancellationToken);
}
