using ProductCatalog.Application.Abstractions;
using ProductCatalog.Application.Common;
using ProductCatalog.Domain.Products;

namespace ProductCatalog.Application.Products;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken ct);
    Task<ProductDto> GetAsync(Guid id, CancellationToken ct);
    Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct);
    Task<ProductDto> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}

internal sealed class ProductService(IProductRepository repository, IUnitOfWork uow) : IProductService
{
    public async Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken ct) =>
        (await repository.ListAsync(ct)).Select(ProductDto.From).ToList();

    public async Task<ProductDto> GetAsync(Guid id, CancellationToken ct) =>
        ProductDto.From(await GetOrThrowAsync(id, ct));

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct)
    {
        var product = Product.Create(request.Name, request.Price, request.Stock);
        await repository.AddAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return ProductDto.From(product);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct)
    {
        var product = await GetOrThrowAsync(id, ct);
        product.Update(request.Name, request.Price, request.Stock);
        await uow.SaveChangesAsync(ct);
        return ProductDto.From(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var product = await GetOrThrowAsync(id, ct);
        repository.Remove(product);
        await uow.SaveChangesAsync(ct);
    }

    private async Task<Product> GetOrThrowAsync(Guid id, CancellationToken ct) =>
        await repository.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Product), id);
}
