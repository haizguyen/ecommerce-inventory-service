using Azure.Messaging.ServiceBus;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using InventoryService.Data;
using InventoryService.Domain;
using InventoryService.Messaging;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry;
using OpenTelemetry.Trace;

// Continue traces that arrive on Service Bus messages from order-service.
AppContext.SetSwitch("Azure.Experimental.EnableActivitySource", true);

var builder = WebApplication.CreateBuilder(args);

// --- Observability: OpenTelemetry -> Azure Application Insights -------------
var otel = builder.Services.AddOpenTelemetry()
    .WithTracing(t => t.AddSource("Azure.Messaging.ServiceBus"));

var aiConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"]
    ?? Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING");
if (!string.IsNullOrWhiteSpace(aiConnectionString))
{
    otel.UseAzureMonitor(o => o.ConnectionString = aiConnectionString);
}

builder.Services.AddDbContext<InventoryDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Db")));

builder.Services.AddSingleton(_ =>
    new ServiceBusClient(builder.Configuration.GetConnectionString("ServiceBus")));
builder.Services.AddHostedService<OrderPlacedConsumer>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "E2E")
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    db.Database.EnsureCreated();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/inventory/{sku}", async (string sku, InventoryDbContext db) =>
{
    var item = await db.Items.FindAsync(sku);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

app.MapGet("/inventory", async (InventoryDbContext db) =>
    Results.Ok(await db.Items.OrderBy(i => i.Sku).ToListAsync()));

app.MapGet("/inventory/search", async (string? q, InventoryDbContext db) =>
{
    var items = await db.Items.OrderBy(i => i.Sku).ToListAsync();
    return Results.Ok(items.Where(i => InventorySearch.Matches(i, q)));
});

app.Run();

public partial class Program { }
