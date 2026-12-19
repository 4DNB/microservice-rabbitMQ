using ProductsService.Domain;
using Xunit;

namespace ProductsService.Application.Tests;

public sealed class ProductDomainTests
{
    [Fact]
    public void Create_TrimsNameAndInitializesValidProduct()
    {
        var product = Product.Create("  Widget  ", "Description", 12.50m, 4, null);

        Assert.Equal("Widget", product.Name);
        Assert.Equal(0, product.Id);
        Assert.Equal(12.50m, product.Price);
        Assert.Equal(4, product.Stock);
        Assert.Equal(product.CreatedAt, product.UpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_RejectsBlankName(string name)
    {
        Assert.Throws<ArgumentException>(
            () => Product.Create(name, null, 0m, 0, null));
    }

    [Fact]
    public void Create_RejectsPriceOutsidePersistableRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Product.Create("Widget", null, -0.01m, 0, null));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Product.Create("Widget", null, 10000000000m, 0, null));
    }

    [Fact]
    public void Create_RejectsNegativeStock()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Product.Create("Widget", null, 0m, -1, null));
    }

    [Fact]
    public void UpdateDetails_RejectsInvalidValuesWithoutChangingProduct()
    {
        var product = Product.Create("Widget", "Original", 12.50m, 4, null);
        var originalUpdatedAt = product.UpdatedAt;

        Assert.Throws<ArgumentOutOfRangeException>(
            () => product.UpdateDetails("Updated", null, 15m, -1, null));

        Assert.Equal("Widget", product.Name);
        Assert.Equal("Original", product.Description);
        Assert.Equal(12.50m, product.Price);
        Assert.Equal(4, product.Stock);
        Assert.Equal(originalUpdatedAt, product.UpdatedAt);
    }
}
