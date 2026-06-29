namespace InventoryService.Contracts;

/// <summary>
/// Consumer-side view of the OrderPlaced message from the "orders" topic.
/// Owned independently of order-service (services don't share code) and kept
/// in sync via the Pact contract test under tests/Contract.
/// </summary>
public record OrderPlaced
{
    public string Version { get; init; } = "v1";
    public Guid OrderId { get; init; }
    public string Sku { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public DateTimeOffset PlacedAt { get; init; }
}
