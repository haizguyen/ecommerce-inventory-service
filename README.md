# Ecommerce Inventory Service

This is the Inventory Service for the ecommerce demo walking skeleton. It is a .NET 8 service that consumes `OrderPlaced` events from Azure Service Bus and decrements inventory items.

## Prerequisites

- .NET 8 SDK
- SQL Server (or LocalDB)
- Azure Service Bus (emulator or cloud instance)

## Building

To build the service:

```bash
dotnet build InventoryService.slnx
```

## Running Tests

To run unit and contract tests:

```bash
dotnet test InventoryService.slnx
```

## Running Locally

To run the service locally:

```bash
dotnet run --project src/InventoryService.csproj
```
