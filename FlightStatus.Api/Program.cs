using FlightStatus.Api.Endpoints;
using FlightStatus.Api.Providers;
using FlightStatus.Api.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddSingleton<IFlightStatusProvider, AeroTrackProvider>();
builder.Services.AddSingleton<IFlightStatusProvider, QuickFlightProvider>();
builder.Services.AddSingleton<IFlightStatusNormalizer, FlightStatusNormalizer>();
builder.Services.AddSingleton<IFlightStatusResolver, FlightStatusResolver>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.UseCors();

app.MapGet("/", () => Results.Ok(new { service = "Flight Status API", status = "Running" }));
app.MapFlightStatusEndpoints();

app.Run();

public partial class Program;
