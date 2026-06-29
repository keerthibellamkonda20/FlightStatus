using FlightStatus.Api.Models;
using FlightStatus.Api.Providers;
using FlightStatus.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace FlightStatus.Tests;

public sealed class FlightStatusResolverTests
{
    private readonly DateOnly _date = new(2026, 6, 29);

    [Fact]
    public async Task GetStatusAsync_ChoosesProviderWithLatestLastUpdatedUtc()
    {
        var older = new StubProvider("AeroTrack", Status("AeroTrack", "DELAYED", Utc(9, 0), gate: "A03"));
        var newer = new StubProvider("QuickFlight", Status("QuickFlight", "OK", Utc(10, 0)));
        var resolver = Resolver(older, newer);

        var result = await resolver.GetStatusAsync("sr202", _date, CancellationToken.None);

        Assert.Equal("SR202", result.FlightNumber);
        Assert.Equal("QuickFlight", result.Provider);
        Assert.Equal(UnifiedFlightStatus.OnTime, result.Status);
        Assert.Null(result.Gate);
    }

    [Fact]
    public async Task GetStatusAsync_ReturnsOnlySuccessfulProvider_WhenAnotherProviderFails()
    {
        var failing = new FailingProvider("AeroTrack");
        var successful = new StubProvider("QuickFlight", Status("QuickFlight", "OK", Utc(6, 45)));
        var resolver = Resolver(failing, successful);

        var result = await resolver.GetStatusAsync("SR500", _date, CancellationToken.None);

        Assert.Equal("QuickFlight", result.Provider);
        Assert.Equal(UnifiedFlightStatus.OnTime, result.Status);
    }

    [Fact]
    public async Task GetStatusAsync_ReturnsUnknown_WhenNoProviderHasResult()
    {
        var resolver = Resolver(
            new StubProvider("AeroTrack", null),
            new StubProvider("QuickFlight", null));

        var result = await resolver.GetStatusAsync("SR000", _date, CancellationToken.None);

        Assert.Equal(UnifiedFlightStatus.Unknown, result.Status);
        Assert.Equal("None", result.Provider);
        Assert.Contains("No provider", result.Message);
    }

    private FlightStatusResolver Resolver(params IFlightStatusProvider[] providers) =>
        new(providers, new FlightStatusNormalizer(), NullLogger<FlightStatusResolver>.Instance);

    private ProviderFlightStatus Status(
        string provider,
        string rawStatus,
        DateTimeOffset lastUpdatedUtc,
        string? gate = null) =>
        new(
            provider,
            "SR202",
            _date,
            rawStatus,
            Utc(13, 10),
            null,
            Utc(15, 0),
            null,
            gate is null ? null : "1",
            gate,
            gate is null ? null : "Late inbound aircraft",
            lastUpdatedUtc);

    private DateTimeOffset Utc(int hour, int minute) =>
        new(_date.ToDateTime(new TimeOnly(hour, minute), DateTimeKind.Utc));

    private sealed class StubProvider(string name, ProviderFlightStatus? result) : IFlightStatusProvider
    {
        public string Name => name;

        public Task<ProviderFlightStatus?> GetStatusAsync(
            string flightNumber,
            DateOnly date,
            CancellationToken cancellationToken) =>
            Task.FromResult(result);
    }

    private sealed class FailingProvider(string name) : IFlightStatusProvider
    {
        public string Name => name;

        public Task<ProviderFlightStatus?> GetStatusAsync(
            string flightNumber,
            DateOnly date,
            CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Simulated failure.");
    }
}
