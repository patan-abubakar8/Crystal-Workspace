# AIContext — Employee Module

Working notes for anyone (human or AI) extending the workforce module. Read this before touching
`EmployeesController`, `EmployeeService` or `modules/employees`.

## Stack and layout
- Backend: .NET 10, N-tier — `Domain` → `Application` → `Infrastructure` → `API`. PostgreSQL via EF Core.
- Frontend: React 19 + Vite + TypeScript + Tailwind + TanStack Query + TanStack Router + zod.
- Solution root: `Backend/`; SPA root: `Frontend/web/crystal/`.

## Final design system
- Read `Docs/FinalDesign-System.md` before changing CRM UI.
- It is the authoritative visual and interaction specification for the authenticated application.
- Reuse the centralized theme tokens, Lucide sidebar, shared AppHeader, design-system primitives, and
  permission-aware navigation.
- Dashboard is the first page implemented to this system. Apply the same shell and component rules
  one module at a time; do not introduce page-specific visual systems.

## Core decision: one employee record
There is exactly one `Employee` aggregate. Personal and employment data live on it; there are no
parallel profile tables. Other modules (attendance, leave, projects, tasks, time, assets, payroll)
join on `Employee.Id`. Do not create `EmployeeProfile` or similar.

## Backend map
| Concern | File |
|---|---|
| Aggregate | `src/CrystalSpace.Domain/Entities/Employee.cs` |
| Lifecycle values | `src/CrystalSpace.Domain/Enums/EmployeeStatus.cs` |
| Audit trail | `src/CrystalSpace.Domain/Entities/EmployeeHistory.cs` |
| Documents | `src/CrystalSpace.Domain/Entities/EmployeeDocument.cs` |
| Contracts | `src/CrystalSpace.Application/DTOs/EmployeeDtos.cs` |
| Service | `src/CrystalSpace.Application/Services/EmployeeService.cs` |
| Validation | `src/CrystalSpace.Application/Validators/EmployeeValidators.cs` |
| Endpoints | `src/CrystalSpace.API/Controllers/EmployeesController.cs` |
| EF config | `src/CrystalSpace.Infrastructure/Persistence/Configurations/ApplicationDbContextConfigurations.cs` |
| Permissions | `src/CrystalSpace.Application/Common/Permissions.cs` |
| Role sync | `src/CrystalSpace.Infrastructure/Persistence/DatabaseSeeder.cs` |
| Tests | `tests/CrystalSpace.IntegrationTests/EmployeeModuleTests.cs` |

## Endpoint surface (`/api/v1/employees`)
Directory and lookup: `GET /`, `/dashboard`, `/next-code`, `/check-duplicate`, `/me`, `/export`,
`GET /{id}`. Commands: `POST /`, `/import`, `/bulk`, `PUT /{id}`, `PATCH /{id}/status`,
`POST /{id}/archive`, `POST /{id}/restore`, `DELETE /{id}`. Profile data: `GET /{id}/workspace`,
`/{id}/attendance`, `/{id}/leaves`, `/{id}/projects`, `/{id}/tasks`, `/{id}/time-logs`,
`/{id}/assets`, `/{id}/compensation`, `/{id}/history`, `/{id}/documents`; `POST /{id}/documents`,
`POST /documents/{documentId}/verify`, `DELETE /documents/{documentId}`,
`PUT /{id}/emergency-contact`. Drafts: `GET /drafts`, `GET /drafts/{id}`, `POST /drafts`,
`PUT /drafts/{id}`, `POST /drafts/{id}/submit`, `POST /drafts/{id}/review`, `DELETE /drafts/{id}`.

## Access rules (must stay server-side)
- Every action is a `[RequirePermission]` endpoint; never rely on UI gating.
- Sensitive scope: platform admin, `employees.create`/`employees.update` holder, self, direct
  manager, or department manager (`Department.ManagerEmployeeId`). Use the existing scoped helpers
  in `EmployeeService` (`CanViewSensitiveAsync` and friends) instead of re-deriving rules.
- Directory responses use `EmployeeDirectoryItemDto` which deliberately omits date of birth,
  address and banking data. Full `EmployeeDto` is only returned by detail endpoints.
- Salary is returned only when `payroll.view` is held or the caller is the employee, and only with
  sensitive scope. Tab payloads expose `canView` so the UI can render a restriction state.
- Archived ≠ deleted. Archive keeps every row and is reversible; delete only sets `IsDeleted`.

## Frontend map
| Concern | Path |
|---|---|
| Types | `src/modules/employees/api/employee.types.ts` |
| Client | `src/modules/employees/api/employee.api.ts` |
| Schemas | `src/modules/employees/api/employee.schema.ts` |
| Hooks | `src/modules/employees/hooks/useEmployees.ts` |
| Helpers/mappers | `src/modules/employees/utils/employee.helpers.tsx` |
| Components | `src/modules/employees/components/*` |
| Pages | `src/modules/employees/pages/*` |
| Routes | `src/routes/_app/employees/{index,dashboard,new,$employeeId}.tsx` |

Query keys live in `src/core/api/queryClient.ts` under `queryKeys.employees`; mutations invalidate
`queryKeys.employees.all`. Permission checks come from `usePermissions()` with the action union
`'view' | 'create' | 'update' | 'delete' | 'export' | 'archive'`.

## Conventions and gotchas
- API JSON is camelCase; enums serialize as strings (`JsonStringEnumConverter`). Send status and
  action values as strings.
- Statuses: `Draft, Invited, Onboarding, Active, Probation, OnLeave, Suspended, NoticePeriod,
  Resigned, Terminated, Exited`. Bulk actions: `Activate | Deactivate | Archive | Restore`.
- Dates from the API are ISO strings; use `dateInputValue` / `toUtcIso` when binding to `<input type="date">`.
- Employee codes follow `EMP-###`, generated from the current maximum. Never hard-code a starting
  number; add a new employee through the service.
- A running `dotnet run` locks `bin` DLLs (`MSB3021`). Stop the listener on port 5080 before building.
- The SPA dev server proxies `/api/v1` to `127.0.0.1:5080`. `tsc --noEmit` reports pre-existing
  errors because the project has no `@/*` path mapping for the compiler; `npm run build` is the gate.
- Integration tests drop and recreate `crystal_workspace_tests` on every run. Never point them at
  the development database.

## Phase 2 decisions (documents, compensation, checklists)
- **Files stay out of Postgres.** `IFileStorage` stores bytes under a server-generated
  `{tenant:N}/employees/{employeeId:N}/{guid}{ext}` key; `EmployeeDocument.StorageKey` points at it and
  `ContentType` / `SizeBytes` / `ChecksumSha256` describe it. `LocalFileStorage` rejects keys that escape
  the configured root and resolves relative paths against the API content root.
  `Storage:RootPath` defaults to `App_Data/employee-documents` (git-ignored); back it up with the DB.
- **No public document URLs.** `FileUrl` for stored files is the API download route, and the frontend
  fetches it with the bearer token (`apiClient.getBlob`) before saving. `GET
  /employees/documents/{id}/download` re-applies `employees.view` plus the sensitive-data scope.
- **Upload rules live in `EmployeeDocumentPolicy`** (10 MB, `.pdf/.png/.jpg/.jpeg/.doc/.docx`) so the API,
  service and tests cannot drift. `IFileScanHook` runs before persisting; the registered
  `PassThroughFileScanHook` is the seam for a real scanner.
- **Compensation is Payroll-owned.** Revisions remain `SalaryStructure` rows; `PayrollService` owns
  create/update/delete and `NormalizeTimelineAsync` derives `EffectiveTo`/`IsActive` from the ordered
  timeline after every change. Never set `IsActive` by hand. Employee-facing write routes live under
  `/api/v1/employees/{id}/compensation*` but delegate to `IPayrollService` and require `payroll.manage`.
- **Audit entries never carry salary amounts.** `EmployeeHistory` is readable with the sensitive-data
  scope only, so compensation entries record the effective date and the action.
- **Checklists copy a template on start.** `ChecklistTemplates` holds the default 10-item onboarding and
  offboarding sets; the items are cloned into `EmployeeChecklistTasks` so template edits never rewrite a
  running process. Progress is computed from required items; the checklist completes itself when they
  are all `Completed` or `Skipped`.
- **One sensitive-data rule.** `EmployeeAccessGuard` is the single implementation; `EmployeeService`
  keeps thin private wrappers so existing call sites are unchanged. New employee-owned features must
  resolve the guard instead of re-implementing the check.

## Commands
```bash
# backend build / test
cd Backend
dotnet build src/CrystalSpace.API/CrystalSpace.API.csproj --nologo -v q
dotnet test tests/CrystalSpace.IntegrationTests/CrystalSpace.IntegrationTests.csproj

# migrations
dotnet ef migrations add <Name> --project src/CrystalSpace.Infrastructure \
  --startup-project src/CrystalSpace.API --output-dir Persistence/Migrations
dotnet ef migrations script --idempotent --project src/CrystalSpace.Infrastructure \
  --startup-project src/CrystalSpace.API -o ../DBScripts/00_Full_Schema_Idempotent.sql
# EF 10 takes migration names positionally: <FROM> <TO>
dotnet ef migrations script --idempotent --project src/CrystalSpace.Infrastructure \
  --startup-project src/CrystalSpace.API 20261126192827_InitialCreate 20261207171035_EmployeeModulePhase1 \
  -o ../DBScripts/02_20261207171035_EmployeeModulePhase1.sql

# frontend
cd Frontend/web/crystal && npm run build
```

## Database scripts
- `DBScripts/00_Full_Schema_Idempotent.sql` — complete schema (preferred for provisioning).
- `DBScripts/01_*_InitialCreate.sql` … `05_*_DepartmentStatusBackfill.sql` — per-migration deltas,
  applied in order. See `DBScripts/README.md`.
- `04_*_DepartmentModulePhase1.sql` adds the department columns, `DepartmentHistory` and
  `DepartmentTransfers`; `05_*` backfills the new `Status` column from the legacy `IsActive` flag.
- Structure only; roles, permissions, tenant and demo users are inserted by `DatabaseSeeder` on API
  startup.

## Environment
- API: `http://127.0.0.1:5080`. Seeded admin: `admin@acme.test` / `Admin@123`.
- DB: PostgreSQL 5432, database `crystal_workspace` (dev), `crystal_workspace_tests` (tests).
- Connection string lives in `Backend/src/CrystalSpace.API/appsettings.Development.json`.

---

## Department module

The department module owns the structure every other module reports into. There is exactly one
`Department` entity; employees point at it through `Employee.DepartmentId` and the module never
duplicates employee data.

### Backend map
| Concern | File |
|---|---|
| Aggregate | `src/CrystalSpace.Domain/Entities/Department.cs` |
| Status values | `src/CrystalSpace.Domain/Enums/DepartmentStatus.cs` |
| Audit trail | `src/CrystalSpace.Domain/Entities/DepartmentHistory.cs` |
| Transfer history | `src/CrystalSpace.Domain/Entities/DepartmentHistory.cs` (`DepartmentTransfer`) |
| Contracts | `src/CrystalSpace.Application/DTOs/DepartmentDtos.cs` |
| Service | `src/CrystalSpace.Application/Services/DepartmentService.cs` |
| Validation | `src/CrystalSpace.Application/Validators/DepartmentRequestValidators.cs` |
| Endpoints | `src/CrystalSpace.API/Controllers/DepartmentsController.cs` |
| Legacy endpoints | `src/CrystalSpace.API/Controllers/OrganizationController.cs` (delegates to the service) |
| Tests | `tests/CrystalSpace.IntegrationTests/DepartmentModuleTests.cs` |
| Frontend | `src/modules/departments/{api,hooks,components,pages,utils}` |

### Rules that must not regress
- One implementation: `OrganizationService` department methods delegate to `IDepartmentService`.
  Never add department logic back into `OrganizationService`.
- `Status` is the source of truth (`Draft`/`Active`/`Inactive`/`Archived`); `IsActive` is kept in
  sync for older queries and is not a separate lifecycle.
- Archiving requires no child departments and no employees; deletion additionally requires no
  transfer history. Both throw business-rule errors instead of silently cascading.
- Employees move through `POST /departments/{id}/employees`, which writes `DepartmentTransfer`
  rows and an `EmployeeHistory` entry but keeps one `Employee` record.
- Scoping is server-side: `departments.manage` or platform admin sees everything, everyone else
  sees the departments they head/assist plus their own department subtree. Never rely on the SPA to
  hide departments.
- Department codes are unique per tenant (including archived); names are unique among non-archived.

### Notes
- `Department.Status` is stored as text; raw SQL against it must compare strings, not integers
  (`05_*_DepartmentStatusBackfill.sql` is the reference).
- The department query context (`LoadContextAsync`) loads departments, headcounts, employee names and
  levels once per request; reuse it instead of issuing per-row queries.

---

## Teams inside departments

Departments are flat in the product: no sub-departments, no hierarchy tree. The structure inside a
department is its teams. Teams reuse the existing `OrganizationalUnit` entity (type `Team`) rather
than a new table, and membership reuses `EmployeeAssignment`.

### Backend map
| Concern | File |
|---|---|
| Entity | `src/CrystalSpace.Domain/Entities/OrganizationalUnit.cs`, `EmployeeAssignment.cs` |
| Status values | `src/CrystalSpace.Domain/Enums/TeamStatus.cs` |
| Contracts | `src/CrystalSpace.Application/DTOs/TeamDtos.cs` |
| Service | `src/CrystalSpace.Application/Services/TeamService.cs` (`ITeamService`) |
| Endpoints | `src/CrystalSpace.API/Controllers/TeamsController.cs` |
| Tests | `tests/CrystalSpace.IntegrationTests/TeamModuleTests.cs` |
| Frontend | `src/modules/departments/{api/team.schema.ts,components/Team*.tsx}` plus the Teams tab |

### Rules that must not regress
- A team must belong to a non-archived department the caller can see; department scoping is applied
  by the service, never by the SPA.
- Team codes are unique per tenant across all organisational units; blank codes become `TEAM-###`.
- Leaders/assistant leaders must be active employees; leader changes are audited.
- Members must belong to the team's department. Membership is one `EmployeeAssignment` per employee
  per team with `Role`, `IsPrimary` and `StartDate`; removal sets `EndDate` and never deletes.
- A team cannot be archived while it has active members.
- `Employee.TeamId` mirrors the employee's primary membership; keep it in step when memberships
  change, but treat assignments as the source of truth.
- Team events are written to `DepartmentHistory` (`Entity = "Team"`) so they appear in the
  department activity feed, and membership changes write `EmployeeHistory` rows.
- Permissions: `departments.view` for reads, `departments.manage` for writes, `departments.archive`
  for archive/restore. Do not add a separate `teams` module key without migrating roles.
