using OrdersService.Models;

namespace OrdersService.Services;

public class InMemoryOrderStore
{
    private readonly Dictionary<Guid, Order> _orders = new();

    public Task<IReadOnlyList<Order>> GetAllAsync() => Task.FromResult<IReadOnlyList<Order>>(_orders.Values.OrderBy(o => o.CreatedAt).ToList());
    public Task<Order?> GetByIdAsync(Guid id) => Task.FromResult(_orders.TryGetValue(id, out var o) ? o : null);
    public Task<Order> CreateAsync(Order order)
    {
        order.Id = order.Id == Guid.Empty ? Guid.NewGuid() : order.Id;
        order.CreatedAt = DateTime.UtcNow;
        _orders[order.Id] = order;
        return Task.FromResult(order);
    }
    public Task<Order?> UpdateAsync(Guid id, Order updated)
    {
        if (!_orders.ContainsKey(id)) return Task.FromResult<Order?>(null);
        updated.Id = id;
        _orders[id] = updated;
        return Task.FromResult<Order?>(updated);
    }
    public Task<bool> DeleteAsync(Guid id) => Task.FromResult(_orders.Remove(id));
}
