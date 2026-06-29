using System.Text.Json;
using Azure.Messaging.ServiceBus;
using InventoryService.Contracts;
using InventoryService.Data;
using InventoryService.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Messaging;

/// <summary>
/// Subscribes to the "orders" topic ("inventory" subscription) and decrements
/// stock for each OrderPlaced message. This is the consuming half of the
/// UI -> API -> Service Bus -> service -> DB flow exercised by the E2E test.
/// </summary>
public class OrderPlacedConsumer : BackgroundService
{
    public const string TopicName = "orders";
    public const string SubscriptionName = "inventory";

    private readonly ServiceBusClient _client;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrderPlacedConsumer> _logger;
    private ServiceBusProcessor? _processor;

    public OrderPlacedConsumer(
        ServiceBusClient client,
        IServiceScopeFactory scopeFactory,
        ILogger<OrderPlacedConsumer> logger)
    {
        _client = client;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor = _client.CreateProcessor(TopicName, SubscriptionName, new ServiceBusProcessorOptions
        {
            AutoCompleteMessages = false,
            MaxConcurrentCalls = 1
        });

        _processor.ProcessMessageAsync += OnMessageAsync;
        _processor.ProcessErrorAsync += OnErrorAsync;

        await _processor.StartProcessingAsync(stoppingToken);
    }

    private async Task OnMessageAsync(ProcessMessageEventArgs args)
    {
        var @event = JsonSerializer.Deserialize<OrderPlaced>(args.Message.Body.ToString());
        if (@event is null || string.IsNullOrWhiteSpace(@event.Sku))
        {
            await args.DeadLetterMessageAsync(args.Message, "InvalidPayload");
            return;
        }

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();

        var item = await db.Items.FirstOrDefaultAsync(i => i.Sku == @event.Sku);
        if (item is not null)
        {
            item.Stock = InventoryUpdater.Decrement(item.Stock, @event.Quantity);
            await db.SaveChangesAsync();
            _logger.LogInformation("Decremented {Sku} by {Qty} -> {Stock}", item.Sku, @event.Quantity, item.Stock);
        }

        await args.CompleteMessageAsync(args.Message);
    }

    private Task OnErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Service Bus processing error in {Source}", args.ErrorSource);
        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor is not null)
        {
            await _processor.StopProcessingAsync(cancellationToken);
            await _processor.DisposeAsync();
        }
        await base.StopAsync(cancellationToken);
    }
}
