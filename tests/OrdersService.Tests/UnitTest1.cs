using Microsoft.AspNetCore.Mvc;
using OrdersService.Controllers;
using OrdersService.Models;
using OrdersService.Services;

namespace OrdersService.Tests;

public class InMemoryOrderStoreTests
{
    [Fact]
    public async Task CreateAsync_AssignsIdAndCreatedAt()
    {
        var store = new InMemoryOrderStore();
        var order = new Order { Customer = "Alice", Total = 150.00m };

        var created = await store.CreateAsync(order);

        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("Alice", created.Customer);
        Assert.True(created.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenOrderDoesNotExist()
    {
        var store = new InMemoryOrderStore();

        var fetched = await store.GetByIdAsync(Guid.NewGuid());

        Assert.Null(fetched);
    }

    [Fact]
    public async Task UpdateAsync_NonexistentOrder_ReturnsNull()
    {
        var store = new InMemoryOrderStore();

        var updated = await store.UpdateAsync(Guid.NewGuid(), new Order { Customer = "Bob", Total = 99.99m });

        Assert.Null(updated);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenOrderDoesNotExist()
    {
        var store = new InMemoryOrderStore();

        var deleted = await store.DeleteAsync(Guid.NewGuid());

        Assert.False(deleted);
    }
}
