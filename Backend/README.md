# CrystalSpace Backend

N-tier ASP.NET Core 10 backend for Crystal Workspace. It merges every capability of the
legacy Go backend (`Legacy/CrystalSpace/Backend`) and the legacy Node/Express HRMS
(`Legacy/server`) into one API: identity and RBAC, multi-tenant SaaS control plane,
employees and organizational structure, attendance, leave, payroll, assets, expenses,
recruitment, projects/tasks, customers, announcements, notifications, support and reports.

Target runtime: **.NET 10** · **PostgreSQL** · **EF Core 10** · **JWT** · **FluentValidation** ·
**OpenAPI + Scalar** · **Serilog**

## Project structure

```
CrystalSpace/
│
├── CrystalSpace.sln
│   # Solution file containing all backend projects.
│
├── src/
│   │
│   ├── CrystalSpace.API/
│   │   # PRESENTATION LAYER
│   │   # Responsible for HTTP communication and exposing REST APIs.
│   │   # Must not contain business logic or direct database operations.
│   │
│   │   ├── Controllers/
│   │   │   # API endpoints.
│   │   │   # Handle HTTP requests, invoke application services,
│   │   │   # and return appropriate HTTP responses.
│   │   │
│   │   ├── Middleware/
│   │   │   # Custom HTTP request/response pipeline components.
│   │   │   # Examples: Global exception handling, request logging.
│   │   │
│   │   ├── Filters/
│   │   │   # ASP.NET Core action, authorization, or exception filters.
│   │   │   # Use for cross-cutting MVC endpoint behavior.
│   │   │
│   │   ├── Extensions/
│   │   │   # Extension methods for configuring the API application.
│   │   │   # Examples: Service registration and middleware pipeline setup.
│   │   │
│   │   ├── Configurations/
│   │   │   # API-specific configuration and options binding.
│   │   │   # Examples: JWT settings, Swagger and CORS configuration.
│   │   │
│   │   ├── Program.cs
│   │   │   # Application entry point.
│   │   │   # Register dependencies and configure the HTTP pipeline.
│   │   │
│   │   └── appsettings.json
│   │       # Non-secret application configuration.
│   │       # Never commit passwords, API keys, or production secrets.
│   │
│   │
│   ├── CrystalSpace.Application/
│   │   # APPLICATION / BUSINESS WORKFLOW LAYER
│   │   # Coordinates use cases and application workflows.
│   │   # Depends on Domain, not Infrastructure implementations.
│   │
│   │   ├── Interfaces/
│   │   │   # Contracts required by application workflows.
│   │   │   # IUnitOfWork, ICurrentUser, ITokenService, repository contracts,
│   │   │   # service contracts.
│   │   │
│   │   ├── Services/
│   │   │   # Application services that coordinate business workflows.
│   │   │   # UnitOfService (Unit of Service aggregate).
│   │   │
│   │   ├── DTOs/
│   │   │   # Request and response data transfer objects, grouped by module.
│   │   │   # Never expose database entities directly to API clients.
│   │   │
│   │   ├── Validators/
│   │   │   # FluentValidation validators for requests.
│   │   │
│   │   ├── Mappings/
│   │   │   # Entity -> DTO mapping extensions, one file per module.
│   │   │
│   │   ├── Features/
│   │   │   # Use cases organized by business module.
│   │   │   # Examples: Auth, Employees, Projects, Recruitment.
│   │   │
│   │   └── DependencyInjection.cs
│   │       # Registers application-layer services and validators.
│   │
│   │
│   ├── CrystalSpace.Domain/
│   │   # DOMAIN LAYER
│   │   # Contains the core business model and business invariants.
│   │   # Must remain independent of frameworks and other projects.
│   │
│   │   ├── Entities/
│   │   │   # Core business objects with identity and lifecycle.
│   │   │
│   │   ├── Enums/
│   │   │   # Fixed domain classifications and states.
│   │   │
│   │   ├── ValueObjects/
│   │   │   # Immutable objects defined by their values, not identity.
│   │   │
│   │   ├── Exceptions/
│   │   │   # Domain-specific exceptions for violated business rules.
│   │   │
│   │   └── Common/
│   │       # Shared domain building blocks: BaseEntity, TenantEntity,
│   │       # ITenantScoped.
│   │
│   │
│   └── CrystalSpace.Infrastructure/
│       # INFRASTRUCTURE / DATA ACCESS LAYER
│       # Implements external dependencies and persistence.
│       # Implements interfaces defined by Application or Domain.
│
│       ├── Persistence/
│       │   ├── ApplicationDbContext.cs
│       │   ├── Configurations/
│       │   └── Migrations/
│       │
│       ├── Repositories/
│       │   # Concrete repository implementations (generic + per module).
│       │
│       ├── Identity/
│       │   # JWT issuing, password hashing, current-user resolution.
│       │
│       ├── Services/
│       │   # Infrastructure service contracts (email, datetime).
│       │
│       ├── ExternalServices/
│       │   # Third-party integrations.
│       │
│       └── DependencyInjection.cs
│
│
└── tests/
    │
    ├── CrystalSpace.UnitTests/
    │   # Tests individual business rules and application logic.
    │
    └── CrystalSpace.IntegrationTests/
        # Tests API endpoints, authentication and persistence.
```

## Architecture rules

- **API** depends on **Infrastructure** (composition root) and **Application**. Controllers
  never touch `DbContext`; they call application services through `IUnitOfService`.
- **Application** depends on **Domain** only. It defines repositories, `IUnitOfWork`,
  `IUnitOfService` and all use cases.
- **Infrastructure** implements persistence and security and is the only project that
  references EF Core providers.
- **Domain** has no framework dependencies.
- **Unit of Work** (`IUnitOfWork`): one transaction boundary aggregating every module
  repository; services call `SaveChangesAsync` once per use case.
- **Unit of Service** (`IUnitOfService`): a single injected aggregate exposing every
  application service.
- One public type per file. Interfaces are prefixed with `I`. File-scoped namespaces.
- Every request is validated (FluentValidation) and every response uses the
  `ApiResponse<T>` envelope. Entities are never returned from controllers.

## Configuration

`src/CrystalSpace.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=crystal_workspace;Username=postgres;Password=***"
  },
  "Jwt": {
    "Secret": "crystal-space-development-jwt-secret-key-32-chars",
    "Issuer": "crystal-space",
    "Audience": "crystal-space-api",
    "AccessTokenMinutes": 60,
    "RefreshTokenDays": 7
  },
  "Cors": { "AllowedOrigins": ["http://localhost:5173"] }
}
```

Override in development with `appsettings.Development.json` or environment variables
(`ConnectionStrings__DefaultConnection`, `Jwt__Secret`). Never commit production secrets.

## Run

```bash
dotnet restore Backend/CrystalSpace.sln
dotnet ef database update --project Backend/src/CrystalSpace.Infrastructure --startup-project Backend/src/CrystalSpace.API
dotnet run --project Backend/src/CrystalSpace.API
```

- API: `http://localhost:5080`
- OpenAPI document: `http://localhost:5080/openapi/v1.json`
- Scalar UI: `http://localhost:5080/scalar/v1`
- Health: `http://localhost:5080/health`

## API conventions

- All endpoints are versioned: `/api/v1/...`
- Public (anonymous) endpoints: `/api/public/...`
- Authentication: `Authorization: Bearer <accessToken>` from `POST /api/v1/auth/login`.
- Responses: `{ "success": true, "data": ..., "message": null, "errors": null }`
- Paged endpoints accept `page`, `pageSize`, `search`, `sortBy`, `descending`.
- Errors map to `400 / 401 / 403 / 404 / 409 / 422 / 500` with the same envelope.

See `postman/CrystalSpace.postman_collection.json` for a ready-to-run collection covering
every module. The full endpoint catalogue is served live at `/scalar/v1` (Scalar UI) and
`/openapi/v1.json` (OpenAPI document).

## Demo workspace and Postman smoke test

The API applies migrations and seeds a demo workspace on first start:

| Account | Email | Password | Role |
| --- | --- | --- | --- |
| Tenant admin | `admin@acme.test` | `Admin@123` | TenantAdmin |
| HR | `hr@acme.test` | `Admin@123` | HR |
| Manager | `manager@acme.test` | `Admin@123` | Manager |
| Employee | `employee@acme.test` | `Admin@123` | Employee |
| Platform admin | `platform@crystalspace.test` | `Admin@123` | PlatformAdmin |

Demo tenant slug: `acme`. Seeded data covers 6 employees, departments, designations, an
organisational unit, attendance, leave balances, salary structures, assets, expenses,
a recruitment pipeline, projects/tasks/time logs, customers, announcements, a support
ticket and an onboarding request.

Run the collection headlessly (Newman) or import it into Postman:

```bash
npx newman run postman/CrystalSpace.postman_collection.json
```

`Auth / Login` stores the access token in the `token` collection variable, so every other
request authenticates automatically.
