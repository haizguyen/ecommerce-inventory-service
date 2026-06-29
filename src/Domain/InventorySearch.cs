namespace InventoryService.Domain;

/// <summary>
/// Pure matcher used by the search endpoint. An empty / whitespace query
/// matches nothing so the UI starts blank instead of dumping the catalogue.
/// </summary>
public static class InventorySearch
{
    public static bool Matches(InventoryItem item, string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return false;
        var q = query.Trim();
        return item.Sku.Contains(q, System.StringComparison.OrdinalIgnoreCase)
            || item.Name.Contains(q, System.StringComparison.OrdinalIgnoreCase);
    }
}
