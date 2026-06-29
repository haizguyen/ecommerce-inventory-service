namespace InventoryService.Domain;

/// <summary>
/// Pure, I/O-free stock arithmetic. Unit tested with no infra.
/// Stock never goes below zero (a real system would reject/backorder instead;
/// clamping keeps the demo simple and deterministic).
/// </summary>
public static class InventoryUpdater
{
    public static int Decrement(int currentStock, int quantity)
    {
        if (quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity cannot be negative");

        var next = currentStock - quantity;
        return next < 0 ? 0 : next;
    }
}
