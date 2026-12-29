using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Api;
using OrderService.Domain;
using OrderService.Infrastructure;

namespace OrderService.Tests;

public sealed class ServiceTests
{
    [Fact]
    public void Domain_NewOrderStartsPending()
    {
        var order = new Order();

        Assert.Equal(OrderStatus.PENDING, order.Status);
        Assert.Empty(order.Items);
    }

    [Fact]
    public void Api_RequestValidationRejectsEmptyItems()
    {
        var request = new CreateOrderApiRequest(1, "Alice", "alice@example.com", []);
        var results = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(request, new ValidationContext(request), results, true);

        Assert.False(valid);
    }

    [Fact]
    public void Infrastructure_RequiresDatabaseConfiguration()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        Assert.Throws<InvalidOperationException>(
            () => services.AddOrderInfrastructure(configuration));
    }

    [Fact]
    public void Infrastructure_RequiresInventoryServiceKey()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ORDER_DB_URL"] = "Host=localhost;Database=unused",
            })
            .Build();

        Assert.Throws<InvalidOperationException>(
            () => services.AddOrderInfrastructure(configuration));
    }
}
