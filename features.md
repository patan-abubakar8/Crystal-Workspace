# Crystal Workspace — Employee Module Features

Source of truth for scope: [`Docs/Employee-Module.md`](Docs/Employee-Module.md).
Delivery is phased; only Phase 1 is implemented and verified. Phase 2 and Phase 3 items below are
tracked, not built.

## Phase 1 — Foundation (delivered)

### Workforce dashboard (`/employees/dashboard`)
- Eight KPIs: total, active, on leave, new this month, pending onboarding, probation, serving notice, exited.
- Department and employment-type distribution with percentages.
- Recent joiners, upcoming birthdays (30 days) and work anniversaries (45 days).
- "Needs attention" list: missing reporting manager, probation ending, missing documents, pending onboarding.
- Workspace-wide recent employee activity feed.

### Employee directory (`/employees`)
- Server-side search across name, employee ID, email, phone and job title.
- Filters: department, designation, status, employment type, work location, archived-only.
- Sort by name, employee ID, joining date, department, status or recently added, ascending/descending.
- Card and list layouts, page-size selector, pagination.
- Summary strip: matching employees, active, onboarding, archived.
- Row actions: quick preview, open profile, activate/deactivate, archive.
- Multi-select bulk actions: activate, deactivate, archive, restore.
- CSV export (permission `employees.export`) and CSV import with per-row error reporting
  (`employees.import`).
- Saved drafts banner with resume and discard.
- Every action is permission-gated; no dead buttons.

### Employee creation (`/employees/new`)
- Two-step wizard: personal information, then employment information, with validation per step.
- Auto employee ID with a "next ID" hint; employee-code override.
- Duplicate detection by work email before saving.
- Emergency contact captured during creation and persisted after the record exists.
- Optional workspace login creation with a temporary password (single-use, never stored in drafts).
- Save-as-draft at any step; drafts are private, resumable via `?draft=<id>` and deleted on submit.
- Profile-completion meter and completion guidance.

### Unified employee profile (`/employees/:employeeId`)
- Header with identity, status, department, designation, manager, joining date, contact, work
  mode and profile completion.
- Tabs: Overview, Personal, Employment, Attendance, Leaves, Projects, Tasks, Time tracking,
  Documents, Assets, Compensation, Activity.
- Overview: live metrics from attendance/leave/project/task/asset/document data plus recent activity.
- Personal: private identity and address fields, emergency contact management.
- Employment: role, reporting line, probation, notice, work configuration and employment history.
- Documents: categorised records with expiry tracking, verification toggle and add-document dialog.
- Compensation: gated by `payroll.view` (or self) — hidden entirely otherwise.
- Activity: immutable audit trail of every profile, employment, document and status change.
- Edit dialog, status-change dialog and archive dialog, all permission-gated.

### Lifecycle and data rules
- Statuses: Draft, Invited, Onboarding, Active, Probation, OnLeave, Suspended, NoticePeriod,
  Resigned, Terminated, Exited. Legacy status values stay readable.
- Status changes are written to `EmployeeHistory` with previous/new value, actor and timestamp.
- Exiting or terminating an employee disables their workspace login.
- Archive records `ArchivedAt`, `ArchivedByUserId` and a reason; the record, documents and history
  are preserved. Restore returns the record to the active directory.
- Delete remains a soft delete and is separate from archive.

### RBAC and privacy
| Permission | Grants |
|---|---|
| `employees.view` | Directory, read-only profile, related-module tabs |
| `employees.create` | Creation wizard, next code, duplicate check, login provisioning |
| `employees.update` | Profile edit, status change, emergency contact, document verification |
| `employees.delete` | Soft delete |
| `employees.export` | CSV export |
| `employees.import` | CSV import |
| `employees.archive` | Archive and restore |
| `payroll.view` | Salary structure, revisions and net/gross figures |

Sensitive data (date of birth, personal contact details, address, bank details, salary) is returned
only to platform admins, holders of `employees.create`/`employees.update`, the employee themselves,
their direct manager, or their department manager. Everyone else receives directory-level data with
`canViewSensitive = false`, and salary is withheld unless `payroll.view` is present or the record is
the caller's own.

## Phase 2 — Documents, compensation, onboarding, offboarding (delivered)

### Binary document upload (`POST /employees/{id}/documents/upload`)
- Multipart upload: PDF, PNG, JPG/JPEG, DOC and DOCX up to 10 MB. Title, category, expiry and notes
  are captured with the file.
- Files are stored through `IFileStorage` under a server-generated tenant/employee key; the API never
  exposes a public file URL. Downloads stream through
  `GET /employees/documents/{id}/download`, which re-applies `employees.view` and the sensitive-data
  scope, and returns the original filename and content type.
- `IFileScanHook` runs before the file is persisted. The default implementation passes every payload;
  a deployment can register a real scanner without touching the module.
- Deleting a document removes the stored blob as well as the metadata, and records the change in the
  activity trail. External links keep working through the Phase 1 metadata endpoint.
- Documents tab: upload-or-link switch, file picker with size feedback, download button for stored
  files, verification toggle and delete.

### Compensation CRUD with effective-dated revisions
- `POST/PUT/DELETE /employees/{id}/compensation[/{revisionId}]`, gated by `payroll.manage`; reads stay
  gated by `payroll.view` (or the employee's own record).
- Every save re-derives the revision timeline: each revision closes the day before the next begins and
  only the open-ended revision is active, so payroll calculation always sees one structure per date.
- A duplicate effective date is rejected with `409`; a revision used by an approved or paid payroll
  run cannot be deleted.
- Gross and net are computed server-side from components; history entries record the effective date
  but never the amounts.
- Compensation tab: new/edit revision dialog with live gross and net, revision list with active and
  previous windows, edit and delete actions for payroll managers.

### Onboarding and offboarding checklists
- `GET/POST /employees/{id}/checklists`, `PATCH /employees/checklists/{id}/tasks/{taskId}`,
  `POST /employees/checklists/{id}/tasks`, `DELETE` for items and for the whole checklist.
- Starting a checklist copies the standard template (10 onboarding or 10 offboarding items, each with
  a category, accountable owner, due date and required flag) onto the record. Later template changes
  never rewrite a running process. A second open checklist of the same kind is rejected with `409`.
- Items are completed, reopened or waived with a sign-off name and timestamp; progress is computed
  from required items, and the checklist closes automatically when every required item is done.
- Ad-hoc items can be added per run and removed again; every action is recorded in the employee
  activity trail.
- Onboarding tab: start onboarding/offboarding, progress bar, per-item owner and due date, one-click
  completion, item removal and inline add.

### Still outstanding from the Phase 2 scope
- Document expiry reminders and per-employment-type completeness checklists.
- Approval workflow on salary revisions (revisions take effect immediately for payroll managers).
- Buddy assignment, leave-policy assignment UI and asset-return verification linked to the Assets
  module (the offboarding template carries the items, but they are not yet wired to asset records).

## Department Module — Phase 1 (delivered)

### Directory and dashboard
- `GET /departments` pages the structure with search, status, category, parent, manager, location,
  `withoutManager`, `includeArchived` and `archivedOnly` filters plus sort by name, code, headcount,
  status, level, created or updated. Every row carries headcount, child count, depth and the head's
  name, so the list needs one request.
- `GET /departments/dashboard` returns real aggregates: totals by status, headcount, departments
  without a head, empty departments, unassigned employees, new this month, headcount and category
  distributions, recently created/updated departments and the activity feed.
- `GET /departments/{id}` returns the profile with leadership, children, active headcount and
  archival state; `GET /departments/{id}/children`, `/employees` (paged), `/activity` and
  `/transfers` back the profile tabs.
- Departments are presented flat: the interface no longer offers sub-departments or a hierarchy
tree, because the working structure inside a department is its teams. The hierarchy endpoint stays
  available for compatibility with older data.

### Lifecycle rules
- Status is `Draft`, `Active`, `Inactive` or `Archived`. `IsActive` stays in sync for older queries.
- Codes are unique per tenant (archived included) and auto-assigned as `DEP-###` when blank; names
  are unique across non-archived departments. Duplicates return `409`.
- A department cannot be its own parent or create a cycle, and a parent must exist in the tenant.
- Leadership references existing employees and rejects employees who are not active (validation
  errors, `422`).
- Archiving is blocked while child departments or any employee remain, so people always leave
  through the transfer flow; archived departments keep their history and can be restored.
- Deleting is only possible for a department with no employees, children or transfer history —
  otherwise the API returns a business-rule error and points at archiving.
- Every create, update, status change, leadership change, archive, restore, delete and transfer is
  written to `DepartmentHistory` with the changed fields, previous/new values and the actor.

### Transfers
- `POST /departments/{id}/employees` moves employees into a department as a single audited action:
  it records `DepartmentTransfer` rows (from, to, reason, effective date, actor) and updates
  `Employee.DepartmentId` without copying employee data. Employees already in the target are counted
  as unchanged, and invalid ids are reported as skipped.
- The employee activity trail receives `DepartmentTransferred` entries, so the movement shows up on
  the employee profile as well as the department's transfer history.
- `GET /departments/transfers?departmentId=` lists the movements, optionally scoped to a department.

### Data scoping and RBAC
- Callers with `departments.manage` (or a platform admin) see and manage every department. Everyone
  else is limited to the departments they head or assist plus their own department and its subtree —
  enforced in the service for lists, detail, hierarchy, children, employees and transfers.
- `departments.view`, `departments.manage`, `departments.archive` and `departments.export` gate the
  endpoints; an employee without management rights gets `403` on other departments.
- The legacy `/organization/departments` endpoints delegate to the same service, so selectors and
  the employee form keep working with one implementation.

### Screens
- `/departments` — directory table with filters, sorting, pagination, archive/restore actions and
  CSV export (only when the role allows it).
- `/departments/dashboard` — KPI tiles, largest departments, needs-attention list, category badges,
  recently created departments and the activity feed.
- `/departments/:departmentId` — profile with overview (details, leadership), employees (search,
  selection and transfer), teams (create, edit, leader, members, archive), activity and transfer
  history tabs.
- Create/edit dialog covers name, code, status, category, parent, four leadership roles, location,
  office, cost center, contact details and effective date; the headcount-changing actions are gated
  by permissions, so no button is decorative.

### Still outstanding from the Department scope
- Teams, projects, tasks, analytics, budget and the department activity feed aggregation (Phase 3).
- Bulk transfer from the directory (transfers currently start from a department profile) and CSV
  import of departments.
- Seat/budget questions that need finance data are not modelled yet.

## Team Management inside departments (delivered)

A department's operational structure is its teams. Teams are organisational units that always
belong to one department; employees stay the single identity and their memberships live in
`EmployeeAssignment` rows so roles and dates are kept.

### API
- `GET /teams` pages teams across the caller's departments with search, department, status, leader,
  `withoutLeader`, `includeArchived`/`archivedOnly` filters and sorting.
- `POST /teams`, `PUT /teams/{id}`, `PATCH /teams/{id}/status`, `PATCH /teams/{id}/leadership`,
  `POST /teams/{id}/archive`, `POST /teams/{id}/restore`.
- `GET /teams/{id}` returns the team with its department, leaders and full membership list;
  `GET /teams/{id}/members?includeFormer=true` returns active and former members.
- `POST /teams/{id}/members` adds existing employees with a role, primary flag and start date;
  `DELETE /teams/{id}/members/{employeeId}` ends the membership without deleting anything.

### Rules
- Every team belongs to a valid, non-archived department the caller can see, and codes are unique
  per tenant (`TEAM-###` when blank).
- Leaders and assistant leaders must be existing active employees; leadership changes are audited.
- Members must belong to the team's department; adding someone already on the team is reported as
  skipped rather than duplicated, and the first active primary membership drives `Employee.TeamId`.
- Removing a member closes the membership window; the employee record, history and projects are
  untouched.
- Archiving is blocked while active members remain. Archived teams keep membership history and can
  be restored.
- Team create/update/status/archive/membership events are written to the department activity trail
  and membership changes to the employee activity trail.
- Reads use `departments.view`; writes use `departments.manage`; archive/restore use
  `departments.archive`. Department scoping applies to every team endpoint.

### Screens
- Department profile → **Teams** tab: team cards with status, leader, member count, and actions for
  members, edit, archive/restore, plus an inline create dialog.
- Team dialog covers name, code, status, leaders, category, location, work mode and description.
- Members dialog lists active and former members, supports search, role selection and the primary
  team flag, and removes members with history kept.
- The department directory and header show team counts instead of sub-department counts.

### Still outstanding from the Team scope
- Team directory, team dashboard, team profile page and team transfer between departments.
- Project, task, time, attendance and meeting tabs for a team (Phase 3 of the team module).
- Team membership roles are a fixed list in the form, not yet configurable per tenant.

## Project Module — Core implementation delivered

The Project Module has a delivered backend and frontend foundation:

- Mandatory customer association on project create/update.
- Project budgets, task allocations, members, board, time logs and budget adjustments.
- Project summary metrics for budget, submitted, approved and remaining hours.
- Milestones, published project updates, requirements/change requests, feedback and linked documents.
- Internal and client time-review endpoints with client review blocked until internal approval.
- EF migration `20261217165605_ProjectModuleComplete` and idempotent schema scripts.
- Integration coverage for customer rules, milestone/collaboration workflows and approval sequencing.

Known remaining work:

- Separate customer portal authentication and portal-user invitation flows.
- Immutable approval history and material-edit invalidation records.
- Internal employee cost-rate integration and full reports.
- Complete end-to-end client UI and server-side field-level customer isolation for every portal action.
- Full browser automation for all project and client workflows.

## Phase 3 — Cross-module and self-service (planned)

- Attendance, leave, project, task and time-tab write actions owned by their modules.
- Employee self-service: own profile edits with HR approval, document downloads, payslip view.
- Notifications (birthdays, probation, document expiry, anniversaries) through the notification hub.
- Workforce analytics: headcount trends, attrition, span of control, cost by department.
- Org chart generated from reporting lines.
