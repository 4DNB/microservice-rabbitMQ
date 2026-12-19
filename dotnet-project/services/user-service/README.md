# User Service

Owns customer and administrative user data in `sales_user_db`. Its API handles
user CRUD; it has no runtime dependency on the Products or Orders services.

## Configuration and local run

Set `DB_URL` to this service's PostgreSQL connection string. From the
`dotnet-project` directory, apply its migration and start the API:

```powershell
dotnet ef database update --project src\infrastructure\UserService.Infrastructure.csproj --startup-project src\infrastructure\UserService.Infrastructure.csproj --context UserDbContext
dotnet run --project src\api\UserService.Api.csproj
```

The API listens on `http://localhost:8081`. Liveness and database readiness
checks are available at `/health/live` and `/health/ready`.

The API project under `src/api` owns HTTP controllers and validation.
Application and Domain are separate projects under `src`; Infrastructure
implements PostgreSQL persistence under `src/infrastructure/Persistence`.
See the [shared .NET guide](../../README.md) for common configuration and
migration safety notes.
