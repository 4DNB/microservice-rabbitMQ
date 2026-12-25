using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserService.Application;
using UserService.Infrastructure;

namespace UserService.Api.DependencyInjection;

public static class UserServiceCollectionExtensions
{
    public static IServiceCollection AddUserApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers();
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()));
        services.AddScoped<IUserApplicationService, UserApplicationService>();
        services.AddUserInfrastructure(configuration);

        return services;
    }
}
