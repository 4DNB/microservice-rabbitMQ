using Microsoft.EntityFrameworkCore;
using ProductsService.Api.DependencyInjection;
using ProductsService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.ListenAnyIP(8082));
builder.Services.AddProductsApiServices(builder.Configuration);

var app = builder.Build();
app.UseCors();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<ProductDbContext>().Database.MigrateAsync();
}

app.Run();
