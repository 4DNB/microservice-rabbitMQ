using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductsService.Domain;
using ProductsService.Infrastructure;
using ProductsService.Api;
using ProductsService.Api.Extensions;

namespace ProductsService.Tests;

public sealed class ServiceTests
{
    [Fact]
    public void Domain_CreateTrimsName()
    {
        var product = Product.Create("  Widget  ", null, 12m, 2, null);

        Assert.Equal("Widget", product.Name);
    }

    [Fact]
    public void Domain_CreateRejectsNegativePrice()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Product.Create("Widget", null, -1m, 0, null));
    }

    [Fact]
    public void Infrastructure_RequiresDatabaseConfiguration()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        Assert.Throws<InvalidOperationException>(
            () => services.AddProductsInfrastructure(configuration));
    }

    [Fact]
    public void Api_RequiresInventoryServiceKey()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PRODUCT_DB_URL"] = "Host=localhost;Database=unused",
            })
            .Build();

        Assert.Throws<InvalidOperationException>(
            () => services.AddProductsApiServices(configuration));
    }
}
