namespace MovieList.UnitTests.Infrastructure;

/// <summary>Clock that always returns the same instant.</summary>
public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
