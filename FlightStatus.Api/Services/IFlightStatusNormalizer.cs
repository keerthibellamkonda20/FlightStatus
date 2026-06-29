using FlightStatus.Api.Models;

namespace FlightStatus.Api.Services;

public interface IFlightStatusNormalizer
{
    UnifiedFlightStatus Normalize(ProviderFlightStatus providerStatus);
}
