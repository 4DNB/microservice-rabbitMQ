# .NET Sales Microservices

ASP.NET Core implementation of the sales application, using the repository's configured .NET 9 and .NET 10 projects. It provides the same three-service API surface as the Java implementation:

- `services/user-service`: users on port 8081
- `services/products-service`: products and inventory on port 8082
- `services/order-service`: orders on port 8083

Each service keeps its independently buildable projects under `src/ServiceName.Api`,
`src/ServiceName.Application`, `src/ServiceName.Domain`, and `src/ServiceName.Infrastructure`. Persistence adapters
and migrations live under `src/ServiceName.Infrastructure/Persistence`; service-specific
integrations live under `src/ServiceName.Infrastructure/Integrations`. Application depends
on Domain; Infrastructure implements Application's persistence and integration
interfaces. The API host composes the layers at startup.

## SOLID principles in OrderService

- **Single responsibility:** `OrderApplicationService` coordinates order creation; a focused helper generates request fingerprints, while the API and infrastructure adapters handle HTTP and persistence concerns.
- **Open/closed:** persistence and inventory integration can be replaced through their application interfaces without modifying the order workflow.
- **Liskov substitution:** any implementation honoring those interfaces can be used in place of the registered implementation.
- **Interface segregation:** the application depends on focused repository and inventory contracts rather than one broad service interface.
- **Dependency inversion:** the order workflow depends on application-layer abstractions; infrastructure supplies the database and HTTP implementations.

## Prerequisites

- .NET 10 SDK 10.0.400 or later in the same feature band
- PostgreSQL
- Node.js and npm for the shared frontend

## Database setup

Create the databases once:

```sql
CREATE DATABASE sales_user_db;
CREATE DATABASE sales_product_db;
CREATE DATABASE sales_order_db;
```

## Configuration

Set these variables in the terminal used to start the services. Use credentials
for the local PostgreSQL role rather than committing them to the repository:

```powershell
$env:INVENTORY_SERVICE_API_KEY = "replace-with-a-random-secret"
$env:DB_URL = "Host=localhost;Port=5432;Database=sales_user_db;Username=<user>;Password=<password>"
$env:PRODUCT_DB_URL = "Host=localhost;Port=5432;Database=sales_product_db;Username=<user>;Password=<password>"
$env:ORDER_DB_URL = "Host=localhost;Port=5432;Database=sales_order_db;Username=<user>;Password=<password>"
```

Supported configuration variables:

| Variable | Service | Default |
|---|---|---|
| `DB_URL` | User | Required PostgreSQL connection string |
| `PRODUCT_DB_URL` | Products | Required PostgreSQL connection string |
| `ORDER_DB_URL` | Orders | Required PostgreSQL connection string |
| `INVENTORY_SERVICE_API_KEY` | Products and Orders | Required shared secret |
| `PRODUCTS_SERVICE_URL` | Orders | `http://localhost:8082` |

Products and Orders validate the inventory API key at startup. Orders limits
each Products inventory request to 10 seconds. All three services expose
`/health/live` and `/health/ready`; readiness checks the service's own database.

### Docker Compose

Copy `.env.example` to `.env`, replace every placeholder, and run Compose from
this directory:

```powershell
Copy-Item .env.example .env
docker compose up --build
```

Docker Compose reads `.env` automatically. `.env` is ignored by Git; commit only
`.env.example` with non-secret placeholders.

## Database migrations

Migrations are not applied automatically when a service starts. Set the
service's database connection variable from the configuration table above,
then run the matching command from this directory before starting the service:

```powershell
dotnet ef database update --project services\user-service\src\UserService.Infrastructure\UserService.Infrastructure.csproj --startup-project services\user-service\src\UserService.Infrastructure\UserService.Infrastructure.csproj --context UserDbContext
dotnet ef database update --project services\products-service\src\ProductsService.Infrastructure\ProductsService.Infrastructure.csproj --startup-project services\products-service\src\ProductsService.Infrastructure\ProductsService.Infrastructure.csproj --context ProductDbContext
dotnet ef database update --project services\order-service\src\OrderService.Infrastructure\OrderService.Infrastructure.csproj --startup-project services\order-service\src\OrderService.Infrastructure\OrderService.Infrastructure.csproj --context OrderDbContext
```

The EF Core CLI version should match the project's EF Core 9 dependencies. If
`dotnet ef` is not installed, install the matching tool with
`dotnet tool install --global dotnet-ef --version 9.0.7`.

The infrastructure project is both the migration and EF startup project;
its design-time factory reads the service's connection environment variable.
To add a migration, set that variable and run `dotnet ef migrations add
<MigrationName>` with the same `--project`, `--startup-project`, and
`--context` values as the corresponding update command, plus
`--output-dir Persistence\Migrations`. Review generated migrations before
applying them. The design-time factories fail clearly when the required
variable is missing.

## Run the backend

Run each service in a separate terminal from this directory:

```powershell
dotnet run --project services\user-service\src\UserService.Api\UserService.Api.csproj
dotnet run --project services\products-service\src\ProductsService.Api\ProductsService.Api.csproj
dotnet run --project services\order-service\src\OrderService.Api\OrderService.Api.csproj
```

The services listen only on localhost:

- User service: `http://localhost:8081/api/v1/users`
- Products service: `http://localhost:8082/api/v1/products`
- Internal inventory reservation: `http://localhost:8082/internal/v1/inventory/reservations`
- Orders service: `http://localhost:8083/api/v1/orders`

The initial migrations can adopt databases created by the previous
`EnsureCreated` startup when their schema matches the previous service model.
Back up and review custom or drifted schemas before applying migrations;
migrations do not reconcile unrelated schema changes.

The [User](services/user-service/README.md), [Products](services/products-service/README.md),
and [Orders](services/order-service/README.md) READMEs document owned data, service
dependencies, and local commands.

## Run the frontend

The .NET services and Vite frontend share the ports 8081-8083 and 5173:

```powershell
cd ..\frontend
npm install
npm run dev
```

Open the URL printed by Vite.

## Build

Build the complete solution:

```powershell
dotnet build .\dotnet_sales_application.sln
```

Run the focused application tests:

```powershell
dotnet test .\dotnet_sales_application.sln
```

## API behavior

- Product stock is reserved synchronously during order confirmation.
- A rejected inventory reservation marks the order as rejected.
- A temporarily unavailable Products service leaves the order pending.
- `POST /api/v1/orders` requires an `Idempotency-Key` header containing a GUID.
- Reusing an idempotency key with a different request is rejected.
- Inventory reservation IDs are stored by Products, so retrying the same
  reservation returns its original result without reserving stock again.
