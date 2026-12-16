namespace ClinicaVivaBem.Tests.Infrastructure;

/// <summary>A clock frozen at <paramref name="now"/>, with UTC as the local time zone.</summary>
public sealed class FixedTimeProvider(DateTime now) : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(now, DateTimeKind.Utc));
}
