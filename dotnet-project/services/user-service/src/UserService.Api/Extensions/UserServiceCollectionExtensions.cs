using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserService.Application;
using UserService.Api.Health;
using UserService.Infrastructure;

namespace UserService.Api.Extensions;

public static class UserServiceCollectionExtensions
{
    public static IServiceCollection AddUserApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers();
        services.AddHealthChecks()
            .AddCheck<UserDbHealthCheck>("database");
        services.AddCors(options => options.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()));
        services.AddScoped<CreateUserValidator>();
        services.AddScoped<IQueryHandler<GetAllUsersQuery, IReadOnlyList<UserDto>>, GetAllUsersQueryHandler>();
        services.AddScoped<IQueryHandler<GetUserByIdQuery, UserDto?>, GetUserByIdQueryHandler>();
        services.AddScoped<ICommandHandler<CreateUserCommand, UserDto?>, CreateUserCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateUserCommandForId, UserUpdateResult>, UpdateUserCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteUserCommand, bool>, DeleteUserCommandHandler>();
        services.AddUserInfrastructure(configuration);

        return services;
    }
}
