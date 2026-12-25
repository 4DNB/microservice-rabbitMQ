using Microsoft.EntityFrameworkCore;
using OrderService.Api.DependencyInjection;
using OrderService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.ListenAnyIP(8083));
builder.Services.AddOrderApiServices(builder.Configuration);

var app = builder.Build();
app.UseCors();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<OrderDbContext>().Database.MigrateAsync();
}

app.Run();
