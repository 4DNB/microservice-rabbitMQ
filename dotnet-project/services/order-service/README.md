# Order Service

Owns order records, idempotency, and order lifecycle state in `sales_order_db`.
It calls the Products Service's internal inventory reservation API; it never
accesses the Products database directly.

## Configuration and local run

Set `ORDER_DB_URL` and `INVENTORY_SERVICE_API_KEY`. `PRODUCTS_SERVICE_URL`
defaults to `http://localhost:8082`. Inventory calls have a 10-second timeout.
From the `dotnet-project` directory, apply its migration and start the API:

```powershell
dotnet ef database update --project services\order-service\src\OrderService.Infrastructure\OrderService.Infrastructure.csproj --startup-project services\order-service\src\OrderService.Infrastructure\OrderService.Infrastructure.csproj --context OrderDbContext
dotnet run --project services\order-service\src\OrderService.Api\OrderService.Api.csproj
```

The Orders API listens on `http://localhost:8083`. Creating an order requires
an `Idempotency-Key` header containing a GUID. Liveness and database readiness
checks are available at `/health/live` and `/health/ready`.

The API project under `src/OrderService.Api` owns HTTP contracts and error mapping,
Application coordinates the order workflow, Domain owns order state rules,
and Infrastructure implements persistence under `src/OrderService.Infrastructure/Persistence`
and the Products HTTP client under `src/OrderService.Infrastructure/Integrations`. See the
[shared .NET guide](../../README.md) for common configuration and migration
safety notes.
