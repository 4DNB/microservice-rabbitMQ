# .NET Sales Microservices Architecture

The application is divided into three independently buildable services:

- `services/user-service`: customer and administrative users
- `services/products-service`: product catalog and inventory reservations
- `services/order-service`: order state and idempotent order creation

Each service uses `src/ServiceName.Api`, `src/ServiceName.Application`, `src/ServiceName.Domain`, and
`src/ServiceName.Infrastructure`. Services use separate logical PostgreSQL databases and
do not access another service's database directly.

Order creation synchronously reserves inventory through the Products Service.
The inventory key is shared configuration, not application-domain state.
