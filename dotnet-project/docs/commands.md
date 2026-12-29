# Commands

Run the commands below from `dotnet-project` unless another working directory is specified.

## Build and test

```powershell
dotnet build .\dotnet_sales_application.sln
dotnet test .\dotnet_sales_application.sln
```

## Local configuration

Set the required environment variables in each terminal that starts a service:

```powershell
$env:INVENTORY_SERVICE_API_KEY = "replace-with-a-random-secret"
$env:DB_URL = "Host=localhost;Port=5432;Database=sales_user_db;Username=<user>;Password=<password>"
$env:PRODUCT_DB_URL = "Host=localhost;Port=5432;Database=sales_product_db;Username=<user>;Password=<password>"
$env:ORDER_DB_URL = "Host=localhost;Port=5432;Database=sales_order_db;Username=<user>;Password=<password>"
$env:PRODUCTS_SERVICE_URL = "http://localhost:8082"
```

Create the databases once in PostgreSQL:

```sql
CREATE DATABASE sales_user_db;
CREATE DATABASE sales_product_db;
CREATE DATABASE sales_order_db;
```

## Database migrations

Install the matching EF Core CLI tool if needed:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.7
```

Apply migrations:

```powershell
dotnet ef database update --project services\user-service\src\UserService.Infrastructure\UserService.Infrastructure.csproj --startup-project services\user-service\src\UserService.Infrastructure\UserService.Infrastructure.csproj --context UserDbContext
dotnet ef database update --project services\products-service\src\ProductsService.Infrastructure\ProductsService.Infrastructure.csproj --startup-project services\products-service\src\ProductsService.Infrastructure\ProductsService.Infrastructure.csproj --context ProductDbContext
dotnet ef database update --project services\order-service\src\OrderService.Infrastructure\OrderService.Infrastructure.csproj --startup-project services\order-service\src\OrderService.Infrastructure\OrderService.Infrastructure.csproj --context OrderDbContext
```

Add a migration:

```powershell
dotnet ef migrations add <MigrationName> --project <InfrastructureProject> --startup-project <InfrastructureProject> --context <DbContext> --output-dir Persistence\Migrations
```

## Run the services

Run each service in a separate terminal:

```powershell
dotnet run --project services\user-service\src\UserService.Api\UserService.Api.csproj
dotnet run --project services\products-service\src\ProductsService.Api\ProductsService.Api.csproj
dotnet run --project services\order-service\src\OrderService.Api\OrderService.Api.csproj
```

## Run with Docker Compose

```powershell
docker compose up --build
```

Stop and remove the containers:

```powershell
docker compose down
```

Remove the containers and PostgreSQL volume:

```powershell
docker compose down --volumes
```

## Run the frontend

```powershell
cd ..\frontend
npm install
npm run dev
```
