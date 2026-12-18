using ProductCatalog.Domain.Products;

namespace ProductCatalog.Application.Abstractions;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct);
    Task AddAsync(Product product, CancellationToken ct);
    void Remove(Product product);
}
