using FlightStatus.Api.Models;
using FlightStatus.Api.Providers;

namespace FlightStatus.Api.Services;

public sealed class FlightStatusResolver(
    IEnumerable<IFlightStatusProvider> providers,
    IFlightStatusNormalizer normalizer,
    ILogger<FlightStatusResolver> logger) : IFlightStatusResolver
{
    public async Task<FlightStatusResult> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var normalizedFlightNumber = flightNumber.Trim().ToUpperInvariant();
        var results = new List<ProviderFlightStatus>();

        foreach (var provider in providers)
        {
            try
            {
                var result = await provider.GetStatusAsync(normalizedFlightNumber, date, cancellationToken);
                if (result is not null)
                {
                    results.Add(result);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Provider {ProviderName} failed for {FlightNumber} on {Date}.", provider.Name, normalizedFlightNumber, date);
            }
        }

        var selected = results
            .OrderByDescending(result => result.LastUpdatedUtc)
            .FirstOrDefault();

        if (selected is null)
        {
            return new FlightStatusResult(
                normalizedFlightNumber,
                date,
                UnifiedFlightStatus.Unknown,
                "None",
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                "No provider returned a usable status for this flight and date.");
        }

        var status = normalizer.Normalize(selected);

        return new FlightStatusResult(
            selected.FlightNumber,
            selected.Date,
            status,
            selected.ProviderName,
            selected.ScheduledDepartureUtc,
            selected.ActualDepartureUtc,
            selected.ScheduledArrivalUtc,
            selected.ActualArrivalUtc,
            selected.Terminal,
            selected.Gate,
            selected.DelayReason,
            selected.LastUpdatedUtc,
            $"Selected {selected.ProviderName} because it had the latest provider update.");
    }
}
