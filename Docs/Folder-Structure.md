# Project Folder Structure

## Backend Folder Structure

```text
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
│   │   │   # Examples: IEmployeeRepository, IEmailService,
│   │   │   # ICurrentUserService, IUnitOfWork.
│   │   │
│   │   ├── Services/
│   │   │   # Application services that coordinate business workflows.
│   │   │   # Examples: EmployeeService, ProjectService,
│   │   │   # TaskService.
│   │   │
│   │   ├── DTOs/
│   │   │   # Request and response data transfer objects.
│   │   │   # Examples: CreateEmployeeDto, EmployeeResponseDto.
│   │   │   # Never expose database entities directly to API clients.
│   │   │
│   │   ├── Validators/
│   │   │   # Input and application-level request validation.
│   │   │   # Examples: CreateEmployeeValidator.
│   │   │   # Use FluentValidation where appropriate.
│   │   │
│   │   ├── Mappings/
│   │   │   # Mapping between DTOs and domain entities.
│   │   │   # Keep transformations and mapping configurations here.
│   │   │
│   │   ├── Features/
│   │   │   # Organize use cases by business feature or module.
│   │   │   # Examples: Employees, Projects, Tasks, Customers.
│   │   │   # Each feature can contain its own requests,
│   │   │   # handlers, validators and response models.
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
│   │   │   # Examples: Employee, Project, Task, Customer, Department.
│   │   │
│   │   ├── Enums/
│   │   │   # Fixed domain classifications and states.
│   │   │   # Examples: EmployeeStatus, ProjectStatus, TaskPriority.
│   │   │
│   │   ├── ValueObjects/
│   │   │   # Immutable objects defined by their values, not identity.
│   │   │   # Examples: Address, Money, EmailAddress.
│   │   │
│   │   ├── Exceptions/
│   │   │   # Domain-specific exceptions for violated business rules.
│   │   │   # Examples: InvalidProjectStateException.
│   │   │
│   │   └── Common/
│   │       # Shared domain building blocks.
│   │       # Examples: BaseEntity, AuditableEntity,
│   │       # DomainEvent and common domain abstractions.
│   │
│   │
│   └── CrystalSpace.Infrastructure/
│       # INFRASTRUCTURE / DATA ACCESS LAYER
│       # Implements external dependencies and persistence.
│       # Implements interfaces defined by Application or Domain.
│
│       ├── Persistence/
│       │   # Database connectivity and EF Core persistence.
│       │
│       │   ├── ApplicationDbContext.cs
│       │   │   # EF Core database context.
│       │   │   # Defines DbSets and database model configuration.
│       │   │
│       │   ├── Configurations/
│       │   │   # EF Core entity configurations using IEntityTypeConfiguration.
│       │   │   # Define relationships, indexes, constraints and mappings.
│       │   │
│       │   └── Migrations/
│       │       # EF Core database schema migration history.
│       │
│       ├── Repositories/
│       │   # Concrete implementations of repository interfaces.
│       │   # Examples: EmployeeRepository, ProjectRepository.
│       │   # Contains database queries and persistence operations.
│       │
│       ├── Identity/
│       │   # Authentication and identity infrastructure.
│       │   # ASP.NET Core Identity, user stores, JWT generation,
│       │   # password hashing and identity-related implementations.
│       │
│       ├── Services/
│       │   # Implementations of infrastructure-related service contracts.
│       │   # Examples: EmailService, FileStorageService,
│       │   # CurrentUserService.
│       │
│       ├── ExternalServices/
│       │   # Integrations with third-party systems and external APIs.
│       │   # Examples: Payment gateways, cloud storage,
│       │   # SMS providers and external API clients.
│       │
│       └── DependencyInjection.cs
│           # Registers Infrastructure implementations.
│           # Configures DbContext, repositories and external services.
│
│
└── tests/
    │
    ├── CrystalSpace.UnitTests/
    │   # Tests individual business rules and application logic.
    │   # Mock external dependencies where appropriate.
    │
    └── CrystalSpace.IntegrationTests/
        # Tests interactions between application components.
        # Examples: API endpoints, database operations,
        # authentication and repository integration.
```

## Frontend (Web) Folder Structure

```text
CrystalSpace.Client/
│
├── public/
│   ├── images/
│   ├── icons/
│   └── assets/
│
├── src/
│   │
│   ├── app/
│   │   # Application bootstrap and global configuration.
│   │
│   │   ├── App.tsx
│   │   │   # Root application component.
│   │   │
│   │   ├── main.tsx
│   │   │   # React entry point. Mounts the application.
│   │   │
│   │   ├── providers/
│   │   │   # Global providers wrapping the application.
│   │   │   # Examples: QueryClientProvider, AuthProvider,
│   │   │   # ThemeProvider, TooltipProvider.
│   │   │
│   │   ├── router/
│   │   │   # Central route configuration.
│   │   │   # Route definitions, layouts, lazy loading,
│   │   │   # protected routes and authorization guards.
│   │   │
│   │   └── config/
│   │       # Application-level configuration.
│   │       # Examples: environment variables, app settings.
│   │
│   │
│   ├── layouts/
│   │   # Shared application layouts.
│   │
│   │   ├── MainLayout/
│   │   │   # Authenticated workspace layout.
│   │   │   # Sidebar, top navigation, header and content outlet.
│   │   │
│   │   ├── AuthLayout/
│   │   │   # Login, registration and password recovery layout.
│   │   │
│   │   └── components/
│   │       # Layout-specific components.
│   │       # Examples: Sidebar, Topbar, Breadcrumbs.
│   │
│   │
│   ├── modules/
│   │   # BUSINESS FEATURE MODULES.
│   │   # Each module owns its UI, API, hooks, schemas and types.
│   │
│   │   ├── auth/
│   │   │   ├── api/
│   │   │   ├── components/
│   │   │   ├── hooks/
│   │   │   ├── pages/
│   │   │   ├── schemas/
│   │   │   ├── types/
│   │   │   └── index.ts
│   │   │
│   │   ├── dashboard/
│   │   │   ├── api/
│   │   │   ├── components/
│   │   │   ├── hooks/
│   │   │   ├── pages/
│   │   │   ├── types/
│   │   │   └── index.ts
│   │   │
│   │   ├── employees/
│   │   │   ├── api/
│   │   │   ├── components/
│   │   │   ├── hooks/
│   │   │   ├── pages/
│   │   │   ├── schemas/
│   │   │   ├── types/
│   │   │   └── index.ts
│   │   │
│   │   ├── departments/
│   │   ├── projects/
│   │   ├── tasks/
│   │   ├── customers/
│   │   ├── jobs/
│   │   ├── assets/
│   │   ├── time-tracking/
│   │   ├── attendance/
│   │   ├── leaves/
│   │   ├── meetings/
│   │   ├── documents/
│   │   ├── notifications/
│   │   ├── reports/
│   │   └── settings/
│   │
│   │
│   ├── shared/
│   │   # Reusable components and utilities used across modules.
│   │   # Must not contain business-specific functionality.
│   │
│   │   ├── components/
│   │   │   ├── ui/
│   │   │   │   # External UI library wrappers and design primitives.
│   │   │   │   # Button, Input, Dialog, Select, Tooltip, etc.
│   │   │   │
│   │   │   ├── data-display/
│   │   │   │   # Reusable data presentation components.
│   │   │   │   # DataTable, StatusBadge, AvatarGroup, EmptyState.
│   │   │   │
│   │   │   └── feedback/
│   │   │       # Loading, Error, Empty and Confirmation components.
│   │   │
│   │   ├── hooks/
│   │   │   # Generic reusable React hooks.
│   │   │   # Examples: useDebounce, useMediaQuery.
│   │   │
│   │   ├── lib/
│   │   │   # Configured third-party libraries.
│   │   │   # Examples: Axios client, query client, date utilities.
│   │   │
│   │   ├── utils/
│   │   │   # Pure reusable utility functions.
│   │   │   # Examples: date formatting, currency formatting.
│   │   │
│   │   ├── constants/
│   │   │   # Global application constants.
│   │   │
│   │   └── types/
│   │       # Truly global TypeScript types.
│   │
│   │
│   ├── assets/
│   │   # Static assets imported by application code.
│   │   ├── images/
│   │   ├── icons/
│   │   └── fonts/
│   │
│   ├── styles/
│   │   # Global styles, theme variables and design tokens.
│   │   ├── globals.css
│   │   ├── variables.css
│   │   └── theme.css
│   │
│   └── vite-env.d.ts
│
├── tests/
│   # Frontend tests and test utilities.
│
├── .env.example
├── .gitignore
├── eslint.config.js
├── tsconfig.json
├── vite.config.ts
├── package.json
└── README.md
```
