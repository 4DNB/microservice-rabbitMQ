param(
    [ValidateSet("User", "Products", "Orders", "All")]
    [string]$Service = "All"
)

$ErrorActionPreference = "Stop"

function Update-ServiceDatabase {
    param(
        [string]$Name,
        [string]$Path,
        [string]$Context
    )

    Write-Host "Applying $Name migrations..."
    dotnet ef database update --project $Path --startup-project $Path --context $Context
}

if ($Service -in @("User", "All")) {
    Update-ServiceDatabase "User" "services\user-service\src\UserService.Infrastructure\UserService.Infrastructure.csproj" "UserDbContext"
}
if ($Service -in @("Products", "All")) {
    Update-ServiceDatabase "Products" "services\products-service\src\ProductsService.Infrastructure\ProductsService.Infrastructure.csproj" "ProductDbContext"
}
if ($Service -in @("Orders", "All")) {
    Update-ServiceDatabase "Orders" "services\order-service\src\OrderService.Infrastructure\OrderService.Infrastructure.csproj" "OrderDbContext"
}
