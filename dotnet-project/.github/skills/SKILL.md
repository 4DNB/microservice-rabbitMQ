---
name: microservices-backend
description: Build and maintain a backend monorepo with independently deployable services, explicit API/application/domain/infrastructure boundaries, .NET implementation conventions, documented contracts, automated tests, and deployment configuration.
---

# Microservices Backend Development

## Goal

Build and maintain this project's backend using its existing microservices structure.

Keep services independently buildable, testable, and deployable.
Prefer simple, working implementations over unnecessary infrastructure.

For .NET services, separate HTTP handling, application workflows,
domain rules, and infrastructure implementations.

## When to Use

Use these instructions when:
- Creating or modifying a backend service.
- Adding API endpoints or business workflows.
- Changing database schemas.
- Defining service-to-service communication.
- Adding tests, deployment configuration, or observability.

## Before Making Changes

1. Read the root README and relevant service documentation.
2. Inspect existing code, dependency files, contracts, and tests.
3. Follow established language, framework, and naming conventions.
4. Identify the service that owns the requested functionality.
5. Explain significant architectural changes before implementing them.

For a new project, confirm:
- Backend language and framework.
- For .NET, the target framework and existing SDK configuration.
- Database choice.
- Authentication approach.
- Required business features.

Do not introduce a message broker, Kubernetes, Terraform, or a new
framework without a demonstrated requirement.

Do not introduce a message broker or CQRS infrastructure by default.
When CQRS is required, prefer explicit command and query handlers with
small interfaces over a mediator library unless routing, pipelines, or
cross-cutting handler behavior justify MediatR or another bus.

Do not introduce generic repositories or a separate project for every
feature unless justified by the existing architecture or requirements.

## Project Structure

```text
my-project/
├── services/
│   ├── user-service/
│   │   ├── src/
│   │   │   ├── api/
│   │   │   ├── application/
│   │   │   ├── domain/
│   │   │   └── infrastructure/
│   │   ├── tests/
│   │   ├── Dockerfile
│   │   ├── .env.example
│   │   └── README.md
│   └── order-service/
│       └── [same service structure]
├── gateway/
├── contracts/
├── infrastructure/
│   ├── kubernetes/
│   └── terraform/
├── observability/
├── tests/
│   └── e2e/
├── scripts/
├── docs/
├── .github/
│   └── workflows/
├── compose.yaml
├── .gitignore
└── README.md
```

Each service must also have the dependency manifest and build
configuration required by its language and tooling.

Only populate optional directories when their tooling is actually used.

Distinguish the two infrastructure locations:
- `services/<service>/src/infrastructure/`: service implementation code.
- Root `infrastructure/`: deployment and infrastructure provisioning.

Keep migrations inside the owning service. For EF Core, prefer
`src/infrastructure/Persistence/Migrations/`, unless the repository
already uses another location, such as service-level `migrations/`.

Do not maintain duplicate migration directories for the same database.

### Example .NET Service Layout

For a new multi-project .NET service, use the following as a starting point:

```text
service-name/
├── src/
│   │
│   ├── ServiceName.Api/
│   │   ├── Controllers/
│   │   ├── Contracts/
│   │   │   ├── Requests/
│   │   │   └── Responses/
│   │   ├── Middleware/
│   │   ├── Filters/
│   │   ├── Extensions/
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── ServiceName.Api.csproj
│   │
│   ├── ServiceName.Application/
│   │   ├── Features/
│   │   │   └── FeatureName/
│   │   │       ├── Commands/
│   │   │       ├── Queries/
│   │   │       ├── DTOs/
│   │   │       └── Validators/
│   │   ├── Abstractions/
│   │   │   ├── Persistence/
│   │   │   ├── Services/
│   │   │   └── Messaging/
│   │   ├── Behaviors/
│   │   ├── Exceptions/
│   │   ├── Mappings/
│   │   ├── DependencyInjection.cs
│   │   └── ServiceName.Application.csproj
│   │
│   ├── ServiceName.Domain/
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   ├── Aggregates/
│   │   ├── Enums/
│   │   ├── Events/
│   │   ├── Exceptions/
│   │   ├── Specifications/
│   │   └── ServiceName.Domain.csproj
│   │
│   └── ServiceName.Infrastructure/
│       ├── Persistence/
│       │   ├── Context/
│       │   ├── Configurations/
│       │   ├── Repositories/
│       │   ├── Migrations/
│       │   └── UnitOfWork/
│       ├── ExternalServices/
│       ├── Messaging/
│       ├── Caching/
│       ├── FileStorage/
│       ├── Identity/
│       ├── DependencyInjection.cs
│       └── ServiceName.Infrastructure.csproj
│
├── tests/
│   ├── ServiceName.Domain.Tests/
│   ├── ServiceName.Application.Tests/
│   ├── ServiceName.Infrastructure.Tests/
│   └── ServiceName.Api.Tests/
│
├── docs/
│   ├── architecture/
│   └── api/
│
├── deployment/
│   ├── docker/
│   ├── kubernetes/
│   └── configurations/
│
├── Dockerfile
├── docker-compose.yml
├── .dockerignore
├── .env.example
├── .gitignore
└── README.md
```

This layout is illustrative, not a requirement to generate empty files.

Create folders, projects, adapters, commands, results, and custom error
types only when they serve the feature.

Use the repository's existing solution format and naming conventions.
Do not restructure an existing service solely to match this example.
The repository's current .NET services use project-named directories:
`src/{ServiceName}.Api`, `src/{ServiceName}.Application`,
`src/{ServiceName}.Domain`, and `src/{ServiceName}.Infrastructure`.
Preserve that structure when modifying them.

## Service Architecture

### src/{ServiceName}.Api/ — HTTP Boundary

Contains:
- Routes, controllers, or minimal API endpoints.
- Request and response DTOs.
- Transport-level input validation.
- Authentication integration and endpoint authorization policies.
- HTTP error mapping.
- Service startup and dependency composition.

Example files:
- `Controllers/UsersController.cs`: handles user HTTP endpoints.
- `Contracts/CreateUserRequest.cs`: incoming JSON structure and validation.
- `Contracts/CreateUserResponse.cs`: public response structure.
- `ErrorHandling/ApiExceptionHandler.cs`: maps known failures to HTTP errors.
- `Program.cs`: configures the host, middleware, routes, and dependencies.

Controllers and endpoints should:
1. Receive and validate the request.
2. Map transport DTOs to application inputs.
3. Call an application use case.
4. Map its result to the documented HTTP response.

Do not place database queries or business workflows in controllers.
Do not inject a DbContext into controllers to bypass the application layer.
Do not return domain entities directly as public API contracts.

Follow the service's established controller or minimal API style.
Do not maintain both implementations for the same operation.

Keep transport DTOs here, but keep authoritative API specifications
in root `contracts/`. Synchronize them through generation or validation
where practical.

### src/{ServiceName}.Application/ — Use Cases and Workflow Coordination

When CQRS is used, keep write and read responsibilities explicit. Command
handlers mutate state and return command results; query handlers read state
and return read models or application DTOs. Keep command and query types
near their feature and handlers focused on one use case. Place command
handlers in the feature's `Commands/` folder and query handlers in `Queries/`;
do not create a separate `Handlers/` folder. Do not put query logic into
command handlers or command mutation into query handlers.

For projects that do not need MediatR, a small `ICommandHandler<TCommand,TResult>`
and `IQueryHandler<TQuery,TResult>` abstraction is sufficient; register
closed-generic handler implementations explicitly. Controllers should depend
on the specific handler contracts they execute rather than a broad application
service. MediatR or a bus is optional and should be introduced only when its
dispatch and pipeline capabilities solve a demonstrated need.

Contains:
- Use cases and CQRS command/query handlers.
- Application inputs and results, when useful.
- Business workflow coordination.
- Transaction boundaries.
- Interfaces for persistence and external services.
- Resource-level authorization checks where appropriate.

Examples:
- CreateUser.
- GetUser.
- PlaceOrder.
- CancelOrder.

Example files:
- `Users/CreateUser/CreateUserCommand.cs`: use-case input.
- `Users/CreateUser/CreateUserHandler.cs`: coordinates user creation.
- `Users/CreateUser/CreateUserResult.cs`: use-case output.
- `Abstractions/IUserRepository.cs`: persistence operations the use case needs.
- `Abstractions/IEmailSender.cs`: email capability the use case needs.

Application code decides which operations happen and in what order.

For example, a create-user use case may:
1. Check the caller's permission.
2. Check whether the requested email is already registered.
3. Construct a valid domain user.
4. Persist the user.
5. Return the new identifier.

Keep entity-level business invariants in the domain rather than
reimplementing them inside each handler.

Application code must not depend on:
- Controllers or HTTP request/response types.
- `HttpContext` or `IActionResult`.
- Concrete database implementations or EF Core DbContext types.
- Concrete SMTP, HTTP client, or message broker adapters.

Define narrow interfaces around capabilities the application needs.
Do not create interfaces for every class by default.

A handler can be a plain C# class. A mediator library is not required.

### src/{ServiceName}.Domain/ — Business Concepts and Invariants

Contains:
- Business entities.
- Value objects.
- Domain rules and invariants.
- Domain-specific errors.
- Domain services or events when genuinely needed.

Example files:
- `Entities/User.cs`: user identity, state, and behavior.
- `ValueObjects/EmailAddress.cs`: email-related value rules.
- `Exceptions/DomainException.cs`: explicit business-rule failure,
  if exceptions are the chosen error approach.

Domain rules must remain valid regardless of whether an operation
originates from HTTP, a background job, or a message consumer.

Examples:
- A user must have a nonblank name.
- An order cannot be submitted without items.
- A canceled order cannot be shipped.

Prefer constructors, factories, and behavior methods that maintain
valid state. Avoid public setters that allow callers to bypass
important invariants.

Keep domain code independent of:
- HTTP frameworks and status codes.
- Databases and ORM mapping configuration.
- Message brokers.
- Dependency injection containers.
- Deployment tools.

Do not require domain code to import infrastructure implementations.

Use value objects when they meaningfully encapsulate rules or behavior.
Do not wrap every primitive merely to satisfy a pattern.

### src/{ServiceName}.Infrastructure/ — Technical Implementations

Contains:
- Repository implementations.
- Database contexts and connections.
- ORM entity configurations.
- Database migrations.
- External API clients.
- Email, file storage, and cache adapters.
- Message broker adapters, if used.
- Implementations of application interfaces.

Example files:
- `Persistence/UserDbContext.cs`: EF Core database context.
- `Persistence/Configurations/UserConfiguration.cs`: table, column,
  relationship, and index mappings.
- `Persistence/Repositories/UserRepository.cs`: implements
  `IUserRepository`.
- `Persistence/Migrations/`: schema changes for the service database.
- `Email/SmtpEmailSender.cs`: implements `IEmailSender`.
- `DependencyInjection.cs`: registers infrastructure implementations.

Keep persistence mappings here rather than placing database-specific
configuration inside domain entities.

Do not put business workflows into repositories or external adapters.

Database constraints should reinforce relevant business guarantees.
For example, an application-level email uniqueness check alone does
not prevent concurrent inserts; enforce uniqueness in the database
when the requirement calls for it.

Translate expected provider-specific failures into the service's
chosen application error representation. Do not expose database
exception details to API consumers.

### Dependency Direction

For separate .NET projects, use these project references:

```text
UserService.Domain
    → no other service-layer project

UserService.Application
    → UserService.Domain

UserService.Infrastructure
    → UserService.Application
    → UserService.Domain

UserService.Api
    → UserService.Application
    → UserService.Infrastructure
```

The API's infrastructure reference is for startup composition.
It is not permission for controllers to call repositories directly.

Conceptually:

```text
api → application → domain
infrastructure → application/domain interfaces
```

The startup module may import all layers to assemble the application.

Keep:
- ASP.NET Core concerns in API.
- EF Core and database provider concerns in infrastructure.
- Business concepts in domain.
- Use-case orchestration in application.

For new services, prefer separate projects when compile-time boundary
enforcement is useful. If an existing service uses one project with
layer folders, preserve that structure unless a split is justified.

### Dependency Injection and Startup

Use `Program.cs` as the composition root for ASP.NET Core services.

Register application handlers and infrastructure implementations there,
or delegate registrations to layer-specific extension methods.

Example registration responsibilities:

```text
CreateUserHandler       → application use case
IUserRepository         → UserRepository
IEmailSender            → SmtpEmailSender, if required
UserDbContext           → configured database provider
```

Use lifetimes compatible with dependencies. Do not capture a scoped
DbContext or repository inside a singleton.

Keep connection strings and credentials out of domain and application
code. Supply configuration through the host.

Use asynchronous I/O and propagate cancellation tokens through
application and infrastructure calls where supported.

### Validation and Error Handling

Separate validation responsibilities:

- API validation checks request shape, required fields, and transport
  constraints, providing useful client feedback.
- Application validation checks use-case preconditions, permissions,
  and conditions requiring dependencies.
- Domain validation protects business invariants for every entry point.
- Database constraints protect persisted integrity, including
  concurrency-sensitive guarantees.

It is acceptable for API and domain validation to overlap:
they protect different boundaries.

Do not rely only on API validation to maintain valid domain state.

Use the service's established exception or result-based error approach.
Map expected failures to documented HTTP responses at the API boundary.

Do not treat every exception as a client error.
Unexpected failures should produce safe server errors without exposing
stack traces, SQL, credentials, or internal implementation details.

### Persistence and Transactions

Make persistence semantics explicit:
- Does a repository method only stage a change?
- Does it also save immediately?
- Who owns the commit?

For a simple single-write use case, saving inside a repository method
can be sufficient if its contract makes that behavior clear.

For workflows involving multiple related writes, coordinate a single
transaction and commit through an application-facing abstraction.
Do not let each repository independently commit part of an operation
that must be atomic.

The application defines the transaction boundary; infrastructure
implements the database-specific mechanics.

Do not add a generic repository or unit-of-work abstraction unless
it solves a concrete need.

### Example: Create User

For an illustrative `POST /users` endpoint:

```http
POST /users
Content-Type: application/json

{
  "name": "Alice"
}
```

Assign responsibilities as follows:

| File | Responsibility |
|---|---|
| `api/Contracts/CreateUserRequest.cs` | Describe and validate incoming JSON |
| `api/Controllers/UsersController.cs` | Map the request, invoke the use case, return HTTP |
| `application/Users/CreateUser/CreateUserHandler.cs` | Construct a user and coordinate persistence |
| `application/Abstractions/IUserRepository.cs` | Declare required persistence operations |
| `domain/Entities/User.cs` | Enforce the nonblank-name rule |
| `infrastructure/Persistence/Repositories/UserRepository.cs` | Implement persistence |
| `infrastructure/Persistence/UserDbContext.cs` | Track and save database changes |
| `api/Contracts/CreateUserResponse.cs` | Describe the public response |

Runtime flow:

```text
HTTP request
    ↓
API: validate and map CreateUserRequest
    ↓
Application: execute CreateUserHandler
    ↓
Domain: create a valid User
    ↓
Application: call IUserRepository
    ↓
Infrastructure: UserRepository → UserDbContext → database
    ↓
Application: return user identifier
    ↓
API: return 201 Created with CreateUserResponse
```

The application invokes infrastructure at runtime through an interface;
it does not reference the infrastructure project.

If returning a Location header, point it to a real resource endpoint.
Do not generate a route to an unimplemented GET operation.

Example tests:
- Domain: creating a user with a blank name fails.
- Application: valid creation persists the user and returns its identifier.
- Infrastructure: a persisted user can be read from the test database.
- API: invalid input returns the documented validation response.
- API: valid input returns the documented success response.

## Service Boundaries

- Each service owns its business capabilities and stored data.
- Never query or modify another service's database directly.
- Never import another service's internal application or domain code.
- Communicate through documented APIs or events.
- Do not create cross-service database foreign keys.
- Avoid shared business-model packages that couple deployments.

For local development, services may share a database server, but use
separate logical databases or schemas and appropriately scoped access.

Example ownership:
- user-service: user profiles and user-related rules.
- order-service: orders, order items, and order lifecycle rules.

An order may store a user identifier without sharing the user table.

## API and Event Contracts

Store authoritative API definitions and event schemas in `contracts/`.

For each exposed operation, define:
- Inputs and validation constraints.
- Successful responses.
- Error responses.
- Authentication requirements.

For events, define:
- Event name and version.
- Required payload fields.
- Unique event identifier.
- Timestamp where relevant.

Keep implementation and contracts synchronized.
Avoid duplicate, independently maintained specifications.

Prefer backward-compatible changes. Document breaking changes and
their migration plan.

Contract files do not automatically validate requests:
explicitly integrate validation or contract tests where required.

Do not expose internal domain entities as integration event schemas.
Map internal models to explicit public contracts.

## Gateway

Use `gateway/` only if the architecture needs a gateway.

Appropriate responsibilities:
- Routing.
- Shared authentication checks.
- Rate limiting.
- Request identifiers.
- Cross-origin configuration.
- Upstream timeouts.

Do not place service-owned business logic or database access here.
Services must still enforce authorization for their resources.

## Database Changes

- Keep schema migrations inside the owning service.
- Use parameterized queries or safe ORM APIs.
- Use transactions for related changes within one service.
- Do not assume transactions span multiple services.
- Review destructive migrations before execution.
- Prefer migration steps compatible with rolling deployments.
- Document recovery or rollback considerations.

For EF Core:
- Keep migrations and the model snapshot together.
- Review generated migrations before applying them.
- Document the migration project and startup project.
- Make migration execution an explicit deployment decision rather than
  silently adding production startup migrations.

Never execute destructive changes against a shared or production
environment without explicit approval.

## Communication and Reliability

- Set explicit timeouts for external calls.
- Retry only appropriate transient failures.
- Bound retries and use backoff.
- Do not retry state-changing requests unless they are safe to repeat
  or protected by idempotency.
- Handle unavailable dependencies with clear errors.
- Avoid long chains of synchronous service calls.

If events are used:
- Assume duplicate deliveries are possible.
- Make consumers idempotent.
- Define handling for repeatedly failing messages.
- Address consistency between database writes and event publication;
  consider an outbox when both must reliably occur.

Do not assume a database transaction makes external calls, emails,
or event publication atomic with the database write.

## Security and Configuration

- Never commit credentials, tokens, or production secrets.
- Keep placeholder configuration in `.env.example`.
- Keep committed `appsettings` files free of secrets.
- Validate required configuration at startup.
- Validate incoming data at service boundaries.
- Apply least-privilege database and infrastructure access.
- Do not log passwords, tokens, or unnecessary personal data.
- Use established authentication libraries rather than custom
  cryptographic implementations.
- Enforce ownership and permission checks before accessing resources.

## Observability

Use `observability/` for monitoring configuration, dashboards,
and collection settings—not committed runtime logs.

Services should:
- Produce structured logs.
- Include request or correlation identifiers.
- Record useful error and latency metrics.
- Propagate tracing context when tracing is configured.
- Expose suitable health and readiness endpoints.

Keep liveness checks focused on whether the process can operate.
Use readiness checks to determine whether it can accept traffic.

Do not add a monitoring platform unless it is needed and configured.

## Testing

Inside each service's `tests/`, include:
- Unit tests for domain rules and application use cases.
- Integration tests for persistence and external adapters.
- API tests for validation, authentication, and authorization.
- Contract compatibility checks where applicable.

For .NET services:
- Test domain behavior without an HTTP host or database.
- Test application workflows using fakes or mocks of their interfaces.
- Test infrastructure against a representative database when relational
  behavior, constraints, transactions, or provider-specific queries matter.
- Do not treat an in-memory provider as proof that production database
  behavior is correct.
- Test the HTTP pipeline, dependency registration, and error mappings.
- Follow the existing test framework and hosting approach.

Use root `tests/e2e/` for critical workflows spanning services.

Test success paths and relevant failures:
- Invalid input.
- Missing resources.
- Unauthorized access.
- Dependency failures.
- Duplicate requests or events, where applicable.
- Concurrency conflicts where relevant.

Tests must not depend on production credentials or production data.

## Local Development and Deployment

### Docker and Compose

- Give each service its own Dockerfile.
- Support independent builds.
- Run containers as a non-root user where practical.
- Keep development dependencies out of production images.
- Use `compose.yaml` for the local services and dependencies needed.
- Document startup, shutdown, migrations, and test commands.

For .NET services, use a build/publish stage and an appropriate runtime
stage. Match the configured target framework and deployment model.

### Kubernetes and Terraform

- Populate `infrastructure/kubernetes/` only when Kubernetes is used.
- Populate `infrastructure/terraform/` only when provisioning is needed.
- Keep environment-specific settings separate from application code.
- Never commit Terraform state or secrets.
- Do not apply infrastructure changes without explicit approval.

## CI/CD

Use `.github/workflows/` if GitHub Actions is the selected CI system.

Checks should cover:
- Formatting and linting.
- Type checking, where supported.
- Unit and integration tests.
- Contract validation.
- Service builds.
- Appropriate dependency and image security checks.

For .NET, use the repository's configured SDK and relevant restore,
build, test, and publish commands.

Account for contract changes that may affect multiple services.
Keep deployment approval separate from ordinary code validation.

## Documentation

Each service README should explain:
- Its responsibilities.
- Configuration variables.
- Local execution and testing.
- Database migrations.
- Exposed APIs and published or consumed events.
- Dependencies on other services.
- Significant layer-specific implementation decisions.

Use `docs/` for architecture diagrams, significant design decisions,
and operational guidance.

## Implementation Workflow

For each task:

1. Identify the owning service and affected contracts.
2. Describe the proposed changes briefly.
3. Identify which layers need changes; do not add files to every layer
   automatically.
4. Implement domain rules and application behavior.
5. Add infrastructure adapters and API handlers as needed.
6. Wire dependencies in the composition root.
7. Add migrations and configuration changes.
8. Add or update tests.
9. Update documentation and contracts.
10. Run relevant checks.
11. Summarize changes, verification results, and remaining limitations.

Avoid unrelated refactoring.

## Definition of Done

A change is complete when:
- Requested behavior is implemented.
- Layer and service boundaries are respected.
- Domain invariants hold independently of HTTP validation.
- Persistence and transaction behavior are explicit.
- Dependencies are registered with appropriate lifetimes.
- Contracts match the implementation.
- Relevant tests pass.
- Configuration and migrations are documented.
- No secrets are committed.
- The affected service remains independently buildable and deployable.

Never claim that tests, deployments, or infrastructure changes
succeeded unless they were actually executed and verified.
If a check could not be run, state that explicitly.