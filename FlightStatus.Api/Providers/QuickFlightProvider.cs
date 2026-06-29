using FlightStatus.Api.Models;

namespace FlightStatus.Api.Providers;

public sealed class QuickFlightProvider : IFlightStatusProvider
{
    public string Name => "QuickFlight";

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
                "OK",
                Utc(date, 8, 0),
                null,
                Utc(date, 10, 15),
                null,
                null,
                null,
                null,
                Utc(date, 6, 0)),
            "SR202" => new ProviderFlightStatus(
                Name,
                "SR202",
                date,
                "ONTIME",
                Utc(date, 13, 10),
                null,
                Utc(date, 15, 0),
                null,
                null,
                null,
                null,
                Utc(date, 10, 0)),
            "SR404" => new ProviderFlightStatus(
                Name,
                "SR404",
                date,
                "REROUTED",
                Utc(date, 16, 40),
                null,
                Utc(date, 18, 55),
                null,
                null,
                null,
                null,
                Utc(date, 14, 5)),
            "SR500" => new ProviderFlightStatus(
                Name,
                "SR500",
                date,
                "OK",
                Utc(date, 7, 25),
                null,
                Utc(date, 9, 10),
                null,
                null,
                null,
                null,
                Utc(date, 6, 45)),
            _ => null
        };

        return Task.FromResult(result);
    }

    private static DateTimeOffset Utc(DateOnly date, int hour, int minute) =>
        new(date.ToDateTime(new TimeOnly(hour, minute), DateTimeKind.Utc));
}
