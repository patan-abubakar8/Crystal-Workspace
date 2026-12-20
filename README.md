# Crystal Workspace

Crystal Workspace is a multi-tenant workforce and project management application. It combines an
ASP.NET Core API with a React web client and PostgreSQL persistence.

## Features

- Employee directory, profiles, onboarding/offboarding, documents and compensation.
- Department and team management.
- Attendance and leave management.
- Project planning, tasks, team membership, time logs, milestones and client collaboration.
- Role-based permissions and tenant-scoped configuration.
- Administration **Setup Data** for managing Leave Types and Project Types. Project types can be
  created, renamed and activated/deactivated; project forms offer active types for selection.

## Technology

- Backend: .NET 10, ASP.NET Core, EF Core and PostgreSQL.
- Frontend: React, TypeScript, Vite and Tailwind CSS.
- API documentation: OpenAPI and Scalar.

## Repository layout

```text
Backend/
  src/
    CrystalSpace.API/             HTTP API and controllers
    CrystalSpace.Application/      Use cases, services and DTOs
    CrystalSpace.Domain/           Domain entities and rules
    CrystalSpace.Infrastructure/   EF Core, migrations and repositories
  tests/                           Unit and integration tests
Frontend/
  web/crystal/                     React web application
Docs/                              Project documentation and standards
DBScripts/                         Database scripts
```

## Local development

### Requirements

- .NET 10 SDK
- Node.js and npm
- PostgreSQL

Configure the backend connection string and JWT settings using local configuration or environment
variables. The API requires a JWT secret of at least 32 characters. Do not commit credentials.

From the repository root, restore and run the API:

```powershell
dotnet restore Backend/CrystalSpace.sln
dotnet run --project Backend/src/CrystalSpace.API
```

The API applies EF Core migrations at startup. By default, its local endpoints are:

- API: `http://localhost:5080`
- OpenAPI: `http://localhost:5080/openapi/v1.json`
- Scalar: `http://localhost:5080/scalar/v1`
- Health: `http://localhost:5080/health`

In another terminal, install frontend dependencies and start Vite:

```powershell
cd Frontend/web/crystal
npm install
npm run dev
```

The frontend is served at `http://localhost:5173`. Configure its API URL for the local backend if
your environment does not use the default API address.

### Checks

From `Frontend/web/crystal`:

```powershell
npm run lint
npm run build
```

From the repository root:

```powershell
dotnet build Backend/CrystalSpace.sln
dotnet test Backend/CrystalSpace.sln
```

## API conventions

- Versioned endpoints use `/api/v1/...`.
- Authenticated requests use `Authorization: Bearer <access-token>`.
- Project Type options are tenant-scoped and served through `/api/v1/projects/types`.
- See [Project Type API examples](Backend/src/CrystalSpace.API/ProjectTypes.http) for list, create
  and update requests.

## Documentation

- [Backend setup and API details](Backend/README.md)
- [Project UI and coding standards](Docs/Standard.md)
- [Project features](Docs/features.md)
