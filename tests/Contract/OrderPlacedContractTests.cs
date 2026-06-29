using System;
using System.IO;
using InventoryService.Contracts;
using InventoryService.Domain;
using PactNet;
using Xunit;

namespace InventoryService.Contract.Tests;

/// <summary>
/// Consumer-driven message contract: inventory-service is the consumer of the
/// "OrderPlaced" message produced by order-service. This test verifies the
/// consumer can deserialize and handle the agreed message shape, and writes a
/// pact file to /pacts for the provider (order-service) to verify in CI.
///
/// Renaming/removing a field in the producer without updating this contract is
/// exactly the kind of break the contract layer is meant to catch.
/// </summary>
[Trait("Category", "Contract")]
public class OrderPlacedContractTests
{
    private static string PactDir()
    {
        // Walk up from the test output dir to the repo root (marker: the compose
        // file), then drop the pact in <repo>/pacts. Falls back to cwd/pacts.
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "docker-compose.e2e.yml")))
            dir = dir.Parent;
        var root = dir?.FullName ?? Directory.GetCurrentDirectory();
        return Path.Combine(root, "pacts");
    }

    [Fact]
    public void Consumes_OrderPlaced_V1()
    {
        var pact = Pact.V4("inventory-service", "order-service", new PactConfig
        {
            PactDir = PactDir()
        }).WithMessageInteractions();

        pact
            .ExpectsToReceive("an OrderPlaced v1 event")
            .WithJsonContent(new
            {
                version = "v1",
                orderId = Guid.NewGuid(),
                sku = "SKU-001",
                quantity = 2,
                placedAt = DateTimeOffset.UtcNow
            })
            .Verify<OrderPlaced>(message =>
            {
                // The consumer must be able to act on the message: a valid
                // OrderPlaced maps to a stock decrement with no exceptions.
                Assert.False(string.IsNullOrWhiteSpace(message.Sku));
                Assert.True(message.Quantity > 0);

                var newStock = InventoryUpdater.Decrement(10, message.Quantity);
                Assert.Equal(8, newStock);
            });
    }
}
