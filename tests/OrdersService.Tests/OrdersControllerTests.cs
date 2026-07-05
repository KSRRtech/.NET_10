using Microsoft.AspNetCore.Mvc;
using OrdersService.Controllers;
using OrdersService.Models;
using OrdersService.Services;

namespace OrdersService.Tests;

public class OrdersControllerTests
{
    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WithNewOrder()
    {
        var store = new InMemoryOrderStore();
        var controller = new OrdersController(store);
        var order = new Order { Customer = "Carol", Total = 200m };

        var result = await controller.Create(order);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var returned = Assert.IsType<Order>(created.Value!);
        Assert.Equal(order.Customer, returned.Customer);
        Assert.Equal(order.Total, returned.Total);
    }

    [Fact]
    public async Task Get_ReturnsNotFound_WhenOrderMissing()
    {
        var controller = new OrdersController(new InMemoryOrderStore());

        var result = await controller.Get(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsOk_WhenOrderExists()
    {
        var store = new InMemoryOrderStore();
        var created = await store.CreateAsync(new Order { Customer = "Dave", Total = 80m });
        var controller = new OrdersController(store);

        var updatedOrder = new Order { Customer = "Dave Updated", Total = 90m };
        var result = await controller.Update(created.Id, updatedOrder);

        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Order>(ok.Value!);
        Assert.Equal(created.Id, returned.Id);
        Assert.Equal("Dave Updated", returned.Customer);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenOrderDeleted()
    {
        var store = new InMemoryOrderStore();
        var created = await store.CreateAsync(new Order { Customer = "Eve", Total = 45m });
        var controller = new OrdersController(store);

        var result = await controller.Delete(created.Id);

        Assert.IsType<NoContentResult>(result);
    }
}
