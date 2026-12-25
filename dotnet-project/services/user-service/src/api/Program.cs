using Microsoft.EntityFrameworkCore;
using UserService.Api.DependencyInjection;
using UserService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.ListenAnyIP(8081));
builder.Services.AddUserApiServices(builder.Configuration);

var app = builder.Build();
app.UseCors();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<UserDbContext>().Database.MigrateAsync();
}

app.Run();
