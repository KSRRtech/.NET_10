using CatalogService.Models;
using CatalogService.Services;

namespace CatalogService.Tests;

public class ProductStoreTests
{
    [Fact]
    public async Task CreateAndGetById_ReturnsStoredProduct()
    {
        var store = new InMemoryProductStore();

        var created = await store.CreateAsync(new Product { Name = "Laptop", Price = 999.99m, Stock = 5 });

        var fetched = await store.GetByIdAsync(created.Id);

        Assert.NotNull(fetched);
        Assert.Equal("Laptop", fetched!.Name);
        Assert.Equal(999.99m, fetched.Price);
    }

    [Fact]
    public async Task Update_ExistingProduct_ChangesValues()
    {
        var store = new InMemoryProductStore();
        var created = await store.CreateAsync(new Product { Name = "Phone", Price = 499.99m, Stock = 8 });

        var updated = await store.UpdateAsync(created.Id, new Product { Name = "Phone Pro", Price = 699.99m, Stock = 3 });

        Assert.NotNull(updated);
        Assert.Equal("Phone Pro", updated!.Name);
        Assert.Equal(699.99m, updated.Price);
        Assert.Equal(3, updated.Stock);
    }

    [Fact]
    public async Task Delete_RemovesProduct()
    {
        var store = new InMemoryProductStore();
        var created = await store.CreateAsync(new Product { Name = "Tablet", Price = 299.99m, Stock = 4 });

        var deleted = await store.DeleteAsync(created.Id);
        var fetched = await store.GetByIdAsync(created.Id);

        Assert.True(deleted);
        Assert.Null(fetched);
    }

    [Fact]
    public async Task GetAll_ReturnsProductsSortedByName()
    {
        var store = new InMemoryProductStore();
        await store.CreateAsync(new Product { Name = "Zebra", Price = 10m, Stock = 1 });
        await store.CreateAsync(new Product { Name = "Apple", Price = 5m, Stock = 2 });

        var all = await store.GetAllAsync();

        Assert.Equal(new[] { "Apple", "Zebra" }, all.Select(p => p.Name));
    }

    [Fact]
    public async Task Update_NonexistentProduct_ReturnsNull()
    {
        var store = new InMemoryProductStore();

        var result = await store.UpdateAsync(Guid.NewGuid(), new Product { Name = "Ghost", Price = 0m, Stock = 0 });

        Assert.Null(result);
    }
}
