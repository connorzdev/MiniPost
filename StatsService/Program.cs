using System.Runtime.InteropServices.JavaScript;
using JasperFx;
using JasperFx.Events.Projections;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.Extensions;
using StatsService.DTOs;
using StatsService.Models;
using StatsService.Projection;
using Weasel.Core;
using Wolverine.Marten;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.AddServiceDefaults();
await builder.UseWolverineWithRabbitMqAsync(opts =>
{
    opts.ApplicationAssembly = typeof(Program).Assembly;
});

builder
    .Services.AddMarten(opts =>
    {
        opts.Connection(builder.Configuration.GetConnectionString("statDb")!);
        opts.AutoCreateSchemaObjects = AutoCreate.All;
        opts.Projections.Add<DailyPostActivatedProjection>(ProjectionLifecycle.Async);
        opts.UseSystemTextJsonForSerialization(enumStorage: EnumStorage.AsString);
    })
    .UseLightweightSessions()
    .IntegrateWithWolverine(cfg =>
    {
        cfg.UseWolverineManagedEventSubscriptionDistribution = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();

app.MapGet(
    "/stats/post/{id:guid}",
    async (Guid id, IDocumentSession session) =>
    {
        try
        {
            var currentState = await session.Events.AggregateStreamAsync<PostStat>(id);
            return Results.Ok(currentState?.Status);
        }
        catch (Exception e)
        {
            return Results.Problem($"Cannot find post {id} status", e.Message);
        }
    }
);

app.MapGet(
    "/stats/post/daily",
    async ([FromBody] DailyPostLivedRequest req, IDocumentSession session) =>
    {
        var (date, category) = req;

        if (!DateOnly.TryParse(date, out var searchDate))
        {
            return Results.BadRequest("Invalid date value");
        }

        if (!Enum.TryParse<PostCategory>(category, ignoreCase: true, out var parsedCategory))
        {
            return Results.BadRequest($"Invalid category: {category}");
        }

        var id = $"{searchDate:dd/MM/yyyy}|{parsedCategory}";
        var stats = await session.LoadAsync<DailyPostActivated>(id);

        return stats is null ? Results.NotFound() : Results.Ok(stats);
    }
);

app.Run();
