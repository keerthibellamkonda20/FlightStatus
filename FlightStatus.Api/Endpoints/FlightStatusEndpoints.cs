using FlightStatus.Api.Services;

namespace FlightStatus.Api.Endpoints;

public static class FlightStatusEndpoints
{
    public static IEndpointRouteBuilder MapFlightStatusEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/flights/status", async (
            string? flightNumber,
            string? date,
            IFlightStatusResolver resolver,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(flightNumber))
            {
                return Results.BadRequest(new { error = "flightNumber is required." });
            }

            if (string.IsNullOrWhiteSpace(date))
            {
                return Results.BadRequest(new { error = "date is required in yyyy-MM-dd format." });
            }

            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", out var flightDate))
            {
                return Results.BadRequest(new { error = "date must be a valid yyyy-MM-dd value." });
            }

            var result = await resolver.GetStatusAsync(flightNumber, flightDate, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("GetFlightStatus");

        return app;
    }
}
