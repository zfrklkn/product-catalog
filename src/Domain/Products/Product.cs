using ProductCatalog.Domain.Common;

namespace ProductCatalog.Domain.Products;

public sealed class Product
{
    private Product() { } // EF Core

    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public static Product Create(string name, decimal price, int stock)
    {
        Validate(name, price, stock);
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Price = price,
            Stock = stock,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(string name, decimal price, int stock)
    {
        Validate(name, price, stock);
        Name = name.Trim();
        Price = price;
        Stock = stock;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static void Validate(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name is required.");
        if (name.Trim().Length > 200) throw new DomainException("Name cannot exceed 200 characters.");
        if (price < 0) throw new DomainException("Price cannot be negative.");
        if (stock < 0) throw new DomainException("Stock cannot be negative.");
    }
}
