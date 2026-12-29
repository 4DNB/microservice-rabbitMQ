# Products Service

Owns the product catalog, stock, and idempotent inventory reservations in
`sales_product_db`. It exposes the public product API and the internal
reservation endpoint used by Orders.

## Configuration and local run

Set `PRODUCT_DB_URL` and `INVENTORY_SERVICE_API_KEY`. From the
`dotnet-project` directory, apply its migration and start the API:

```powershell
dotnet ef database update --project services\products-service\src\ProductsService.Infrastructure\ProductsService.Infrastructure.csproj --startup-project services\products-service\src\ProductsService.Infrastructure\ProductsService.Infrastructure.csproj --context ProductDbContext
dotnet run --project services\products-service\src\ProductsService.Api\ProductsService.Api.csproj
```

The product API listens on `http://localhost:8082`. The internal
`POST /internal/v1/inventory/reservations` endpoint requires the
`X-Inventory-Service-Key` header. Liveness and database readiness checks are
available at `/health/live` and `/health/ready`.

The API project under `src/ProductsService.Api` owns HTTP handling, Application coordinates
catalog and reservation workflows, Domain owns product rules, and
Infrastructure implements PostgreSQL persistence under
`src/ProductsService.Infrastructure/Persistence`. See the [shared .NET guide](../../README.md)
for common configuration and migration safety notes.
