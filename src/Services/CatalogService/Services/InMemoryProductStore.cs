using CatalogService.Models;

namespace CatalogService.Services;

public class InMemoryProductStore
{
    private readonly Dictionary<Guid, Product> _products = new();

    public Task<IReadOnlyList<Product>> GetAllAsync() => Task.FromResult<IReadOnlyList<Product>>(_products.Values.OrderBy(p => p.Name).ToList());

    public Task<Product?> GetByIdAsync(Guid id) => Task.FromResult(_products.TryGetValue(id, out var product) ? product : null);

    public Task<Product> CreateAsync(Product product)
    {
        product.Id = product.Id == Guid.Empty ? Guid.NewGuid() : product.Id;
        _products[product.Id] = product;
        return Task.FromResult(product);
    }

    public Task<Product?> UpdateAsync(Guid id, Product updatedProduct)
    {
        if (!_products.ContainsKey(id))
        {
            return Task.FromResult<Product?>(null);
        }

        updatedProduct.Id = id;
        _products[id] = updatedProduct;
        return Task.FromResult<Product?>(updatedProduct);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        return Task.FromResult(_products.Remove(id));
    }
}
