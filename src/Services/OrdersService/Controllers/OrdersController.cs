using Microsoft.AspNetCore.Mvc;
using OrdersService.Models;
using OrdersService.Services;

namespace OrdersService.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly InMemoryOrderStore _store;
    public OrdersController(InMemoryOrderStore store) => _store = store;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _store.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var o = await _store.GetByIdAsync(id);
        return o is null ? NotFound() : Ok(o);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Order order)
    {
        var created = await _store.CreateAsync(order);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Order updated)
    {
        var result = await _store.UpdateAsync(id, updated);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _store.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
