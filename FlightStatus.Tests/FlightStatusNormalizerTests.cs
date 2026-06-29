using FlightStatus.Api.Models;
using FlightStatus.Api.Services;

namespace FlightStatus.Tests;

public sealed class FlightStatusNormalizerTests
{
    private readonly FlightStatusNormalizer _normalizer = new();

    [Theory]
    [InlineData("ON_TIME", UnifiedFlightStatus.OnTime)]
    [InlineData("OK", UnifiedFlightStatus.OnTime)]
    [InlineData("DELAYED", UnifiedFlightStatus.Delayed)]
    [InlineData("CNCL", UnifiedFlightStatus.Cancelled)]
    [InlineData("REROUTED", UnifiedFlightStatus.Diverted)]
    [InlineData("NOT_A_REAL_STATUS", UnifiedFlightStatus.Unknown)]
    public void Normalize_MapsProviderVocabularyToUnifiedStatus(string rawStatus, UnifiedFlightStatus expected)
    {
        var providerStatus = Status(rawStatus);

        var actual = _normalizer.Normalize(providerStatus);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Normalize_TreatsOnTimeFlightAsDelayed_WhenActualTimeIsMoreThanFifteenMinutesLate()
    {
        var date = new DateOnly(2026, 6, 29);
        var providerStatus = Status(
            "ON_TIME",
            scheduledDepartureUtc: Utc(date, 8, 0),
            actualDepartureUtc: Utc(date, 8, 16));

        var actual = _normalizer.Normalize(providerStatus);

        Assert.Equal(UnifiedFlightStatus.Delayed, actual);
    }

    private static ProviderFlightStatus Status(
        string rawStatus,
        DateTimeOffset? scheduledDepartureUtc = null,
        DateTimeOffset? actualDepartureUtc = null)
    {
        var date = new DateOnly(2026, 6, 29);

        return new ProviderFlightStatus(
            "TestProvider",
            "SR999",
            date,
            rawStatus,
            scheduledDepartureUtc,
            actualDepartureUtc,
            null,
            null,
            null,
            null,
            null,
            Utc(date, 7, 0));
    }

    private static DateTimeOffset Utc(DateOnly date, int hour, int minute) =>
        new(date.ToDateTime(new TimeOnly(hour, minute), DateTimeKind.Utc));
}
