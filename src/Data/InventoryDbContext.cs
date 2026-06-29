using Microsoft.EntityFrameworkCore;
using InventoryService.Domain;

namespace InventoryService.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

    public DbSet<InventoryItem> Items => Set<InventoryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InventoryItem>(e =>
        {
            e.HasKey(i => i.Sku);
            e.Property(i => i.Sku).HasMaxLength(64);
            e.Property(i => i.Name).HasMaxLength(128);
        });

        // Seed the catalogue the demo UI and E2E test expect.
        modelBuilder.Entity<InventoryItem>().HasData(
            new InventoryItem { Sku = "SKU-001", Name = "Red Widget", Stock = 10 },
            new InventoryItem { Sku = "SKU-002", Name = "Blue Widget", Stock = 5 }
        );
    }
}
