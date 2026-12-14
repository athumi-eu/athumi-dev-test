namespace Be.Vlaanderen.Athumi.Recruitment.Tests.Common;

/// <summary>
/// A clock that always returns the same time.
/// </summary>
public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}
