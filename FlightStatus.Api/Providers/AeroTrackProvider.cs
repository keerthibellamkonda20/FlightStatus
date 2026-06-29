using FlightStatus.Api.Models;

namespace FlightStatus.Api.Providers;

public sealed class AeroTrackProvider : IFlightStatusProvider
{
    public string Name => "AeroTrack";

    public Task<ProviderFlightStatus?> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = flightNumber.ToUpperInvariant() switch
        {
            "SR101" => new ProviderFlightStatus(
                Name,
                "SR101",
                date,
                "ON_TIME",
                Utc(date, 8, 0),
                Utc(date, 8, 5),
                Utc(date, 10, 15),
                Utc(date, 10, 12),
                "2",
                "B14",
                null,
                Utc(date, 6, 30)),
            "SR202" => new ProviderFlightStatus(
                Name,
                "SR202",
                date,
                "DELAYED",
                Utc(date, 13, 10),
                Utc(date, 13, 55),
                Utc(date, 15, 0),
                Utc(date, 15, 45),
                "1",
                "A03",
                "Late inbound aircraft",
                Utc(date, 9, 0)),
            "SR303" => new ProviderFlightStatus(
                Name,
                "SR303",
                date,
                "CANCELLED",
                Utc(date, 19, 20),
                null,
                Utc(date, 21, 5),
                null,
                "3",
                "C22",
                "Operational disruption",
                Utc(date, 12, 15)),
            "SR500" => throw new InvalidOperationException("AeroTrack stub simulates provider outage for SR500."),
            _ => null
        };

        return Task.FromResult(result);
    }

    private static DateTimeOffset Utc(DateOnly date, int hour, int minute) =>
        new(date.ToDateTime(new TimeOnly(hour, minute), DateTimeKind.Utc));
}
