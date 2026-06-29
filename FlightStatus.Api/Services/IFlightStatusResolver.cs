using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

public interface IFlightStatusResolver
{
    Task<FlightStatusResult> GetStatusAsync(
        string flightNumber,
        DateOnly date,
        CancellationToken cancellationToken);
}
