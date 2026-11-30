# .NET Sales Microservices

ASP.NET Core 9 implementation of the sales application. It provides the same three-service API surface as the Java implementation:

- `backend/UserService`: users on port 8081
- `backend/ProductsService`: products and inventory on port 8082
- `backend/OrderService`: orders on port 8083

Each service has its API project at the service-folder root, with `Application`, `Domain`, and `Infrastructure` projects in subfolders. Application depends on Domain; Infrastructure implements Application's persistence and integration interfaces. API contracts own HTTP validation and map to framework-free application commands, while Infrastructure maps persistence records to and from domain entities. The API host is the composition root.

## SOLID principles in OrderService

- **Single responsibility:** `OrderApplicationService` coordinates order creation; a focused helper generates request fingerprints, while the API and infrastructure adapters handle HTTP and persistence concerns.
- **Open/closed:** persistence and inventory integration can be replaced through their application interfaces without modifying the order workflow.
- **Liskov substitution:** any implementation honoring those interfaces can be used in place of the registered implementation.
- **Interface segregation:** the application depends on focused repository and inventory contracts rather than one broad service interface.
- **Dependency inversion:** the order workflow depends on application-layer abstractions; infrastructure supplies the database and HTTP implementations.

## Prerequisites

- .NET 9 SDK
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

## Run the backend

Run each service in a separate terminal from this directory:

```powershell
dotnet run --project backend/UserService
dotnet run --project backend/ProductsService
dotnet run --project backend/OrderService
```

The services listen only on localhost:

- User service: `http://localhost:8081/api/v1/users`
- Products service: `http://localhost:8082/api/v1/products`
- Internal inventory reservation: `http://localhost:8082/internal/v1/inventory/reservations`
- Orders service: `http://localhost:8083/api/v1/orders`

EF Core migrations apply automatically at startup. The initial migrations can
adopt databases created by the previous `EnsureCreated` startup when their
schema matches the previous service model. Back up and review custom or drifted
schemas before launching; migrations do not reconcile unrelated schema changes.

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
