using ProductCatalog.Domain.Common;
using ProductCatalog.Domain.Products;
using Xunit;

namespace Domain.UnitTests;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var p = Product.Create("  Keyboard ", 49.90m, 10);

        Assert.NotEqual(Guid.Empty, p.Id);
        Assert.Equal("Keyboard", p.Name);
        Assert.Equal(49.90m, p.Price);
        Assert.Equal(10, p.Stock);
        Assert.Null(p.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("", 1, 1)]
    [InlineData("   ", 1, 1)]
    [InlineData("x", -1, 1)]
    [InlineData("x", 1, -1)]
    public void Create_WithInvalidData_Throws(string name, decimal price, int stock) =>
        Assert.Throws<DomainException>(() => Product.Create(name, price, stock));

    [Fact]
    public void Update_ChangesValuesAndSetsTimestamp()
    {
        var p = Product.Create("A", 1, 1);
        p.Update("B", 2, 3);

        Assert.Equal("B", p.Name);
        Assert.Equal(2, p.Price);
        Assert.Equal(3, p.Stock);
        Assert.NotNull(p.UpdatedAtUtc);
    }
}
