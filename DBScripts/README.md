# Database Scripts

SQL for the Crystal Workspace PostgreSQL database, generated from the EF Core migrations in
`Backend/src/CrystalSpace.Infrastructure/Persistence/Migrations`.

All scripts are **idempotent**: every statement is guarded, so a script can be re-run on a database
that is already at (or past) that migration. Each migration records itself in
`__EFMigrationsHistory`, which is what makes re-runs safe.

## Files

| File | Contents | Use when |
|---|---|---|
| `00_Full_Schema_Idempotent.sql` | Complete schema: every migration from an empty database to the latest. | **Preferred for provisioning.** New database, staging restore, CI, or bringing an existing database fully up to date in one step. |
| `01_20261126192827_InitialCreate.sql` | Baseline schema: tenants, users, roles, permissions, departments, employees, attendance, leave, projects, tasks, time logs, assets, payroll, notifications. | You need the baseline only, or you apply migrations one release at a time. |
| `02_20261207171035_EmployeeModulePhase1.sql` | Delta for the Employee module: employee lifecycle columns, archive columns, `EmployeeHistory`, `EmployeeDocuments`, and the new indexes. | Upgrading a database that is already at `InitialCreate`. Never run on an empty database. |
| `03_20261207181559_EmployeeModulePhase2.sql` | Delta for Phase 2: document storage columns (`StorageKey`, `ContentType`, `SizeBytes`, `ChecksumSha256`) plus `EmployeeChecklists` and `EmployeeChecklistTasks` with their indexes and foreign keys. | Upgrading a database that is at `EmployeeModulePhase1`. Never run on an empty database. |
| `04_20261207184517_DepartmentModulePhase1.sql` | Delta for the Department module: department profile columns (`Category`, `Status`, leadership references, location, cost center, contact details, effective date, archive fields) plus `DepartmentHistory` and `DepartmentTransfers` with their indexes and foreign keys. | Upgrading a database that is at `EmployeeModulePhase2`. Never run on an empty database. |
| `05_20261207190803_DepartmentStatusBackfill.sql` | Data fix: derives `Departments.Status` from the legacy `IsActive` flag for departments created before the status column existed. | Upgrading a database that already has department rows without a status. Safe to re-run. |
| `06_20261207193250_TeamModulePhase1.sql` | Delta for teams inside departments: `OrganizationalUnits` gains `DepartmentId`, `AssistantHeadEmployeeId`, `Status`, `Category`, `Location`, `WorkMode` and archive columns, plus indexes and the department foreign key. Also backfills status and attaches existing teams to their leader's department. | Upgrading a database that is at `DepartmentStatusBackfill`. Never run on an empty database. |

Run in numeric order when applying step by step:

```bash
psql -h localhost -p 5432 -U postgres -d crystal_workspace -f DBScripts/01_20261126192827_InitialCreate.sql
psql -h localhost -p 5432 -U postgres -d crystal_workspace -f DBScripts/02_20261207171035_EmployeeModulePhase1.sql
psql -h localhost -p 5432 -U postgres -d crystal_workspace -f DBScripts/03_20261207181559_EmployeeModulePhase2.sql
psql -h localhost -p 5432 -U postgres -d crystal_workspace -f DBScripts/04_20261207184517_DepartmentModulePhase1.sql
psql -h localhost -p 5432 -U postgres -d crystal_workspace -f DBScripts/05_20261207190803_DepartmentStatusBackfill.sql
psql -h localhost -p 5432 -U postgres -d crystal_workspace -f DBScripts/06_20261207193250_TeamModulePhase1.sql
```

Applying `01`, `02` and `03` in order produces exactly the same schema as `00`.

Uploaded documents live on disk, not in PostgreSQL: the API writes them under
`Storage:RootPath` (default `App_Data/employee-documents`, relative to the API content root) and
records the object key in `EmployeeDocuments.StorageKey`. Back up that directory together with the
database.

## Seed data is not in these scripts

These files contain structure only. Reference and demo data (tenants, roles, permission catalog,
demo users, sample departments and employees) is inserted by the application at startup through
`DatabaseSeeder`, which is idempotent and also syncs newly catalogued permissions onto existing
roles. Start the API once after applying a script so roles and permissions exist:

```bash
cd Backend
dotnet run --project src/CrystalSpace.API/CrystalSpace.API.csproj
```

Seeded sign-in for the demo tenant: `admin@acme.test` / `Admin@123` (see `DEMO_USERS.md`).

## Regenerating

Run from the `Backend` folder. In EF Core 10 the migration names are **positional arguments**
(`<FROM> <TO>`), not `--from` / `--to` flags.

```bash
# full script (empty database → latest)
dotnet ef migrations script --idempotent \
  --project src/CrystalSpace.Infrastructure --startup-project src/CrystalSpace.API \
  -o ../DBScripts/00_Full_Schema_Idempotent.sql

# one migration's delta
dotnet ef migrations script --idempotent \
  --project src/CrystalSpace.Infrastructure --startup-project src/CrystalSpace.API \
  20261126192827_InitialCreate 20261207171035_EmployeeModulePhase1 \
  -o ../DBScripts/02_20261207171035_EmployeeModulePhase1.sql

# latest delta
dotnet ef migrations script --idempotent \
  --project src/CrystalSpace.Infrastructure --startup-project src/CrystalSpace.API \
  20261207171035_EmployeeModulePhase1 20261207181559_EmployeeModulePhase2 \
  -o ../DBScripts/03_20261207181559_EmployeeModulePhase2.sql
```

After adding a migration, regenerate `00_...` and add a numbered `04_...`, `05_...` file for the new
delta. Keep the numeric prefix and the migration id in the file name so execution order is obvious.

## Notes

- Stop the running API before `dotnet ef` commands that build, otherwise `bin` DLLs are locked
  (`MSB3021`). Add `--no-build` when the projects are already compiled.
- Test and development databases are separate (`crystal_workspace_tests`, `crystal_workspace`).
  The integration suite drops and recreates the test database, so never point it at development data.
- The scripts assume the default `public` schema and a UTF-8 database.
