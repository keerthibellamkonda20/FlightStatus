using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

public sealed class FlightStatusNormalizer : IFlightStatusNormalizer
{
    private static readonly Dictionary<string, UnifiedFlightStatus> StatusMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ON_TIME"] = UnifiedFlightStatus.OnTime,
        ["ARRIVED"] = UnifiedFlightStatus.OnTime,
        ["SCHEDULED"] = UnifiedFlightStatus.OnTime,
        ["OK"] = UnifiedFlightStatus.OnTime,
        ["ONTIME"] = UnifiedFlightStatus.OnTime,
        ["DELAYED"] = UnifiedFlightStatus.Delayed,
        ["LATE"] = UnifiedFlightStatus.Delayed,
        ["RUNNING_LATE"] = UnifiedFlightStatus.Delayed,
        ["CANCELLED"] = UnifiedFlightStatus.Cancelled,
        ["CANCELED"] = UnifiedFlightStatus.Cancelled,
        ["CNCL"] = UnifiedFlightStatus.Cancelled,
        ["DIVERTED"] = UnifiedFlightStatus.Diverted,
        ["REROUTED"] = UnifiedFlightStatus.Diverted
    };

    public UnifiedFlightStatus Normalize(ProviderFlightStatus providerStatus)
    {
        if (string.IsNullOrWhiteSpace(providerStatus.RawStatus))
        {
            return UnifiedFlightStatus.Unknown;
        }

        if (!StatusMap.TryGetValue(providerStatus.RawStatus.Trim(), out var mappedStatus))
        {
            return UnifiedFlightStatus.Unknown;
        }

        if (mappedStatus == UnifiedFlightStatus.OnTime && IsDelayedByTime(providerStatus))
        {
            return UnifiedFlightStatus.Delayed;
        }

        return mappedStatus;
    }

    private static bool IsDelayedByTime(ProviderFlightStatus providerStatus)
    {
        return IsMoreThanFifteenMinutesLate(providerStatus.ScheduledDepartureUtc, providerStatus.ActualDepartureUtc)
            || IsMoreThanFifteenMinutesLate(providerStatus.ScheduledArrivalUtc, providerStatus.ActualArrivalUtc);
    }

    private static bool IsMoreThanFifteenMinutesLate(DateTimeOffset? scheduled, DateTimeOffset? actual)
    {
        if (scheduled is null || actual is null)
        {
            return false;
        }

        return actual.Value - scheduled.Value > TimeSpan.FromMinutes(15);
    }
}
