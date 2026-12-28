namespace OrderFlow.Tests;

// Eine Uhr, die immer dieselbe Zeit zeigt.
class FesteUhr(DateTimeOffset zeitpunkt) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => zeitpunkt;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
