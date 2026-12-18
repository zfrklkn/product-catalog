using ProductCatalog.Domain.Products;

namespace ProductCatalog.Application.Products;

public sealed record ProductDto(
    Guid Id, string Name, decimal Price, int Stock, DateTime CreatedAtUtc, DateTime? UpdatedAtUtc)
{
    public static ProductDto From(Product p) =>
        new(p.Id, p.Name, p.Price, p.Stock, p.CreatedAtUtc, p.UpdatedAtUtc);
}

public sealed record CreateProductRequest(string Name, decimal Price, int Stock);
public sealed record UpdateProductRequest(string Name, decimal Price, int Stock);
