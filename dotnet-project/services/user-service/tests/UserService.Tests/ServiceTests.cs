using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserService.Api;
using UserService.Domain;
using UserService.Infrastructure;

namespace UserService.Tests;

public sealed class ServiceTests
{
    [Fact]
    public void Domain_DefaultsToCustomerAndActive()
    {
        var user = new User();

        Assert.Equal(UserRole.CUSTOMER, user.Role);
        Assert.Equal(UserStatus.ACTIVE, user.Status);
    }

    [Fact]
    public void Api_RequestValidationRejectsInvalidEmail()
    {
        var request = new CreateUserApiRequest("Alice", "invalid", null);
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
            () => services.AddUserInfrastructure(configuration));
    }
}
