# CRYSTALSPACE – TEAM MANAGEMENT MODULE
## Master Agent Implementation Prompt

# 1. ROLE & OBJECTIVE

Act as a Senior Full-Stack Software Architect, Product Engineer, UI/UX Designer, and Technical Lead.

Design and implement a comprehensive, production-ready **Team Management Module** for CrystalSpace.

CrystalSpace is a productive workspace platform that connects employees, departments, teams, projects, tasks, customers, jobs, time, and assets.

The Team Module is responsible for organizing employees into smaller operational working groups within departments.

A team represents a group of employees working together toward specific operational responsibilities, projects, and organizational objectives.

### Core Product Philosophy

A team is not just a list of employees.

A team has:
- Its own identity.
- A unique team code.
- A parent department.
- A team leader.
- Team members.
- Responsibilities.
- Assigned projects.
- Work assignments.
- Operational activities.
- Team-level reporting.
- Historical membership records.

**Teams should connect organizational structure with actual day-to-day work execution.**

---

# 2. FIRST: ANALYZE THE EXISTING PROJECT

Before implementation:

1. Inspect the existing frontend architecture.
2. Inspect the backend architecture.
3. Analyze the completed Employee Module.
4. Analyze the completed Department Module.
5. Understand employee-department relationships.
6. Identify existing Team-related entities.
7. Understand the existing RBAC implementation.
8. Identify reusable components and services.
9. Understand API conventions.
10. Review existing design system and routing.

### Critical Instructions

- Do not rebuild existing modules.
- Do not create duplicate Employee entities.
- Do not duplicate Department entities.
- Reuse existing Employee and Department relationships.
- Preserve existing functionality.
- Do not create another authentication system.
- Follow existing architecture and coding conventions.
- Do not introduce unnecessary dependencies.
- Do not assume a feature is missing before inspecting the codebase.

Update:
- features.md
- design.md
- progress.log
- AIContext.md

---

# 3. TEAM MANAGEMENT DASHBOARD

Create a dedicated Team Management dashboard.

### KPI Cards

- Total Teams
- Active Teams
- Inactive Teams
- Total Team Members
- Teams Without Leaders
- Newly Created Teams
- Teams with Active Projects
- Teams Requiring Attention

### Dashboard Sections

- Department-wise team distribution.
- Team member distribution.
- Team leader overview.
- Recently created teams.
- Recently updated teams.
- Teams without assigned leaders.
- Teams without members.
- Teams with active projects.
- Team membership changes.
- Recent team activities.

All dashboard information must come from actual backend APIs.

Do not use hardcoded production data.

---

# 4. TEAM DIRECTORY

Create a centralized Team Directory.

### Features

- View all teams.
- Create team.
- Edit team.
- View team details.
- Activate team.
- Deactivate team.
- Archive team.
- Search teams.
- Advanced filtering.
- Sorting.
- Pagination.
- Grid view.
- List view.
- Team quick preview.
- Bulk status changes where permitted.
- Export team information.

### Search & Filters

- Team Name.
- Team Code.
- Department.
- Team Leader.
- Number of Members.
- Team Status.
- Creation Date.
- Active Projects.

### Team Status

- Draft
- Active
- Inactive
- Archived

Do not physically delete teams containing historical relationships.

---

# 5. TEAM CREATION & CONFIGURATION

Create a structured team creation form.

Support:
- Save as Draft.
- Create Team.
- Edit Team.
- Form validation.
- Duplicate detection.
- Auto-generated Team Code.
- Team activation.
- Team archival.

### Section A: Basic Information

- Team Name.
- Team Code.
- Team Description.
- Team Icon.
- Team Category.
- Team Status.
- Created Date.

### Section B: Organizational Information

- Department.
- Parent Organizational Unit, if supported.
- Team Location.
- Work Mode.
- Operating Schedule.
- Team Responsibilities.

A team must belong to a valid department.

Do not introduce unnecessary nested team hierarchy unless the existing business requirements support it.

### Section C: Leadership

- Team Leader.
- Assistant Team Leader (optional).
- Effective Date.
- Leadership Notes.

Team leaders must reference existing Employee records.

### Section D: Team Members

- Add existing employees.
- Remove team members.
- Assign membership roles.
- Set membership effective dates.
- Set membership end dates.
- Assign primary team membership.
- View member assignment history.

Never create employee records while adding team members.

---

# 6. UNIFIED TEAM PROFILE

When a user opens a team, display a complete Team Workspace.

### Team Header

Display:

- Team Icon.
- Team Name.
- Team Code.
- Department.
- Team Leader.
- Team Status.
- Total Members.
- Active Projects.

Provide actions:

- Edit Team.
- Add Members.
- Assign Team Leader.
- Transfer Team.
- Change Status.
- Archive Team.

### Team Profile Tabs

## 1. Overview

- Team information.
- Department information.
- Team leader.
- Member count.
- Active projects.
- Pending tasks.
- Recent activities.
- Team responsibilities.

## 2. Members

Display:

- Employee Photo.
- Employee Name.
- Employee ID.
- Designation.
- Membership Role.
- Reporting Manager.
- Membership Status.
- Joined Team Date.

Features:

- Add members.
- Remove members.
- Change membership roles.
- Change team leader.
- Search and filter members.
- View employee profiles.
- Export team members.

## 3. Projects

Display projects associated with the team.

- Project Name.
- Project Manager.
- Project Status.
- Assigned Members.
- Start Date.
- End Date.
- Progress.

Project lifecycle must remain inside the Projects Module.

## 4. Tasks

Display team-related tasks.

- Task Name.
- Assigned Employee.
- Priority.
- Status.
- Due Date.
- Overdue Status.

Task creation and management must remain within the Tasks Module.

## 5. Time Tracking

Display:

- Team working hours.
- Logged hours.
- Timesheet summaries.
- Member-wise time records.
- Work-hour distribution.

Time tracking operations must remain within the Time Tracking Module.

## 6. Meetings

Display:

- Upcoming team meetings.
- Previous meetings.
- Participants.
- Meeting schedules.
- Meeting summaries.

Meeting lifecycle must remain within the Meetings Module.

## 7. Activity

Track:

- Team creation.
- Team updates.
- Member additions.
- Member removals.
- Team leader changes.
- Department transfers.
- Project assignments.
- Team status changes.

---

# 7. TEAM MEMBERSHIP MANAGEMENT

This is a critical functionality.

Implement proper team membership management.

### Membership Features

- Add existing employee to team.
- Remove employee from team.
- Change employee's team.
- Assign team membership role.
- Set membership start date.
- Set membership end date.
- Maintain membership history.
- View active members.
- View former members.
- View pending membership changes.

### Membership Roles

Examples:

- Team Leader.
- Assistant Team Leader.
- Senior Member.
- Member.
- Coordinator.

These should be configurable rather than hardcoded wherever appropriate.

### Membership Rules

1. An employee must exist before being assigned to a team.
2. A team must belong to a valid department.
3. Team membership must maintain historical records.
4. A team leader must be an eligible active employee.
5. Removing a member must not delete the employee.
6. Membership changes must be audited.
7. An employee transfer must preserve the canonical Employee ID.
8. Do not silently remove employees from unrelated projects.
9. Validate department and team consistency.
10. Prevent invalid duplicate active memberships.

### Multiple Team Membership

Design the membership model to support multiple team affiliations if business requirements allow it.

Support a configurable primary team assignment.

Do not assume that an employee can only participate in one team unless the existing organization policy explicitly requires it.

---

# 8. TEAM LEADERSHIP MANAGEMENT

Provide team leadership management.

Features:

- Assign team leader.
- Change team leader.
- Assign assistant team leader.
- View leadership history.
- View team reporting structure.
- Leadership effective dates.
- Leadership transition records.

Rules:

- A team leader must reference an existing active employee.
- Leadership changes must be audited.
- A team leader should normally belong to the team they lead.
- Validate department membership.
- Prevent invalid reporting relationships.
- Preserve historical leadership records.

---

# 9. TEAM TRANSFER & REORGANIZATION

Support organizational changes.

### Team Transfer Workflow

1. Select existing team.
2. Select destination department.
3. Display current team members.
4. Review member assignments.
5. Review active projects.
6. Validate destination department.
7. Review team leader eligibility.
8. Enter transfer reason.
9. Set effective date.
10. Confirm transfer.
11. Record transfer history.

### Transfer Rules

- Preserve Team ID.
- Preserve Employee IDs.
- Preserve historical membership records.
- Maintain project and task history.
- Revalidate team leadership.
- Update department relationships.
- Audit all important changes.

Do not silently transfer employees or modify project ownership.

Where member reassignment is necessary, require an explicit workflow.

---

# 10. TEAM WORKSPACE INTEGRATION

Connect teams to other CrystalSpace modules.

| Module | Integration |
|---|---|
| Employees | Team membership |
| Departments | Parent department |
| Projects | Team project assignments |
| Tasks | Team task assignments |
| Attendance | Team member attendance summaries |
| Leaves | Team availability |
| Time Tracking | Team working hours |
| Meetings | Team meetings |
| Documents | Team-related documents |
| Assets | Team asset assignments |
| Notifications | Team notifications |

### Integration Principles

1. Use canonical Employee IDs.
2. Use existing Department IDs.
3. Do not duplicate employee information.
4. Do not duplicate department information.
5. Keep module-specific business logic in its owning module.
6. Use appropriate integration contracts.
7. Preserve historical relationships.
8. Avoid circular dependencies.

---

# 11. TEAM SELF-SERVICE & LEADER ACCESS

Team leaders should have a dedicated team workspace.

### Team Leader Capabilities

- View team information.
- View team members.
- View assigned projects.
- View team tasks.
- View team activity.
- View authorized attendance summaries.
- View team availability.
- View working-hour summaries.
- Manage permitted membership operations.
- Request member transfers.
- View authorized reports.

### Team Member Capabilities

- View their team.
- View team members.
- View team information.
- View assigned projects.
- View assigned tasks.
- View team announcements.
- View upcoming meetings.
- Access permitted team documents.

Employees must not automatically receive administrative access because they belong to a team.

---

# 12. TEAM ANALYTICS & REPORTING

Provide team-level operational insights.

### Workforce Analytics

- Total team members.
- Active members.
- New team members.
- Former members.
- Department distribution.
- Team membership changes.

### Project Analytics

- Active projects.
- Completed projects.
- Project participation.
- Project status distribution.

### Task Analytics

- Total assigned tasks.
- Completed tasks.
- Pending tasks.
- Overdue tasks.
- Priority distribution.

### Time Analytics

- Total logged hours.
- Member-wise logged hours.
- Team working-hour summaries.
- Timesheet completion.

### Availability Analytics

- Members on leave.
- Available members.
- Scheduled absences.

Avoid presenting task completion counts as a definitive measure of employee productivity.

All analytics must use reliable source data from the owning modules.

---

# 13. TEAM ACTIVITY & AUDIT HISTORY

Track important events:

- Team creation.
- Team modification.
- Team archival.
- Member addition.
- Member removal.
- Membership role changes.
- Team leader assignment.
- Team leader changes.
- Department transfer.
- Project assignment.
- Team status changes.

Each record should include:

- Action Type.
- Team ID.
- Related Entity ID.
- Performed By.
- Timestamp.
- Previous Value.
- New Value.
- Reason, where applicable.

Sensitive information must not be unnecessarily exposed in audit logs.

---

# 14. RBAC – DYNAMIC ROLE-BASED ACCESS CONTROL

Integrate with existing CrystalSpace RBAC.

Do not hardcode role names as authorization rules.

Example roles:

- System Admin.
- Organization Admin.
- HR Manager.
- Department Head.
- Department Manager.
- Team Leader.
- Team Member.

### Permissions

- Create Team.
- View Team.
- Update Team.
- Archive Team.
- Assign Team Leader.
- Manage Members.
- Add Members.
- Remove Members.
- Transfer Team.
- View Team Analytics.
- Export Team Data.
- Manage Team Settings.

### Data Scopes

- Organization.
- Department.
- Team.
- Own Records.

Example expectations:

| Operation | Admin | HR | Dept Head | Team Lead | Member |
|---|---|---|---|---|---|
| View all teams | Yes | Yes | Scoped | Scoped | Restricted |
| Create team | Yes | Configurable | Scoped | No | No |
| Edit team | Yes | Configurable | Scoped | Restricted | No |
| Manage members | Yes | Configurable | Scoped | Scoped | No |
| Assign team leader | Yes | Configurable | Scoped | No | No |
| View team reports | Yes | Yes | Scoped | Scoped | Restricted |
| Archive team | Yes | Configurable | No | No | No |

Actual authorization must depend on configured permissions and scopes.

Backend authorization is mandatory.

---

# 15. DATABASE & BACKEND DESIGN

Follow existing ASP.NET Core .NET 10 N-tier architecture.

### Suggested Domain Entities

- Team.
- TeamMembership.
- TeamLeadershipHistory.
- TeamHistory.
- TeamConfiguration.

Use existing entities and services wherever available.

### Team Entity

Suggested properties:

- Id.
- TeamCode.
- Name.
- Description.
- DepartmentId.
- TeamLeaderEmployeeId.
- Location.
- WorkMode.
- Status.
- CreatedAt.
- UpdatedAt.
- CreatedBy.
- UpdatedBy.
- IsArchived.

### TeamMembership Entity

Suggested properties:

- Id.
- TeamId.
- EmployeeId.
- MembershipRole.
- IsPrimaryTeam.
- MembershipStatus.
- JoinedAt.
- EndedAt.
- CreatedAt.
- UpdatedAt.

### Relationships

- Department → Teams: One-to-many.
- Team → Memberships: One-to-many.
- Employee → Memberships: One-to-many.
- Team → Team Leader: Employee reference.
- Team → History: One-to-many.
- Team → Projects: Existing project relationships.

### Architecture Separation

**Domain Layer**
- Team entities.
- Membership entities.
- Business rules.
- Domain validations.

**Application Layer**
- DTOs.
- Commands and Queries.
- Validators.
- Interfaces.
- Services.
- Mapping.
- Authorization policies.

**Infrastructure Layer**
- EF Core configurations.
- Repositories.
- Database access.
- Persistence.

**API Layer**
- Controllers.
- Request/Response DTOs.
- Authorization.
- Exception handling.
- Swagger documentation.

### Database Standards

- Use UUIDs if consistent with the existing architecture.
- Use foreign keys.
- Add appropriate indexes.
- Enforce unique Team Codes.
- Prevent invalid active memberships.
- Use UTC timestamps.
- Maintain historical membership.
- Use transactions for complex transfers.
- Apply concurrency handling.
- Preserve historical records.

Do not expose database entities directly through APIs.

---

# 16. FRONTEND ARCHITECTURE

Follow the existing React + TypeScript module-based architecture.

Suggested structure:

team/
- api/
  - team.api.ts
  - team.schema.ts
  - team.types.ts
- components/
  - TeamTable.tsx
  - TeamCard.tsx
  - TeamFilters.tsx
  - TeamForm.tsx
  - TeamHeader.tsx
  - TeamStatusBadge.tsx
  - TeamMemberList.tsx
  - TeamLeaderCard.tsx
  - TeamStats.tsx
  - TeamProjectList.tsx
- hooks/
  - useTeams.ts
  - useTeam.ts
  - useTeamMembers.ts
  - useTeamPermissions.ts
- pages/
  - TeamDashboard.tsx
  - TeamDirectory.tsx
  - CreateTeam.tsx
  - TeamProfile.tsx
  - TeamMembers.tsx
  - TeamAnalytics.tsx
- routes/
  - team.routes.tsx
- utils/
  - team.helpers.ts
- index.ts

Adapt to existing conventions.

### Frontend Data Flow

UI → Form State → Validation → API Layer → Backend → Response → Query Cache → UI

Requirements:

- TanStack Query for server state.
- Zod for validation.
- Centralized API handling.
- Reusable hooks.
- Query invalidation after mutations.
- Proper loading states.
- Proper error states.
- Proper empty states.
- Permission-aware rendering.
- Avoid duplicated business logic.

---

# 17. UI/UX DESIGN REQUIREMENTS

Maintain CrystalSpace's existing premium SaaS design system.

### Design Direction

- Clean white interface.
- Minimal visual clutter.
- Professional typography.
- Subtle borders.
- Neutral backgrounds.
- Restrained accent colors.
- Consistent spacing.
- Clear information hierarchy.
- Consistent iconography.
- Responsive layouts.

### Team Directory

Prioritize:

- Team identity.
- Department.
- Team leader.
- Member count.
- Active projects.
- Status.
- Quick actions.

### Team Profile

Prioritize:

- Team header.
- Leadership.
- Member overview.
- Projects.
- Tasks.
- Activity timeline.

### Team Member Management

- Search employees.
- Select existing employees.
- Show employee information.
- Display existing team affiliations.
- Warn about primary team changes.
- Confirm membership changes.

Do not create duplicate employee records.

### Interaction Standards

- Confirmation dialogs.
- Toast notifications.
- Skeleton loading.
- Empty states.
- Error recovery.
- Accessible navigation.
- Responsive behavior.

Do not redesign unrelated modules.

---

# 18. API DESIGN REQUIREMENTS

Follow RESTful API conventions.

Provide endpoints for:

- Team listing.
- Team creation.
- Team details.
- Team updates.
- Team archival.
- Team status changes.
- Team search.
- Team filtering.
- Team dashboard.
- Team member listing.
- Add team member.
- Remove team member.
- Update membership.
- Assign team leader.
- Change team leader.
- Team transfer.
- Team history.
- Team analytics.
- Team project listing.
- Team task listing.

Support:

- Pagination.
- Sorting.
- Filtering.
- Request DTOs.
- Response DTOs.
- Standard HTTP status codes.
- Centralized error handling.
- Validation.
- Backend authorization.
- Swagger documentation.

Do not expose database entities.

---

# 19. IMPORTANT BUSINESS RULES

1. Every team must belong to a valid department.
2. Team Code must be unique within its organization.
3. A team leader must reference an eligible active employee.
4. Team membership must reference existing employees.
5. Do not create employees from the Team Module.
6. Team membership history must be preserved.
7. A team cannot be silently deleted if historical records exist.
8. Membership changes must be audited.
9. Team transfers must preserve Team ID.
10. Employee transfers must preserve Employee ID.
11. Team archival must consider active memberships.
12. Project and task history must remain intact.
13. Team-level data access must be enforced.
14. Primary team assignments must follow organization policy.
15. Multiple team memberships must not create duplicate employee identities.
16. Leadership changes must preserve historical information.

---

# 20. TESTING REQUIREMENTS

### Backend Tests

- Team creation.
- Duplicate Team Code validation.
- Department relationship validation.
- Team leader assignment.
- Membership creation.
- Duplicate active membership prevention.
- Membership removal.
- Multiple team memberships.
- Primary team assignment.
- Team archival.
- Team transfer.
- Authorization.
- Data scoping.
- Historical record preservation.

### Frontend Tests

- Team directory.
- Search and filtering.
- Team creation validation.
- Team profile navigation.
- Member assignment.
- Team leader assignment.
- Membership changes.
- Permission-based UI.
- Loading and error states.

### Integration Tests

- Team and Department.
- Team and Employee.
- Team and Project.
- Team and Task.
- Team and Time Tracking.
- Team membership changes.
- Employee department transfers.

Verify that existing Employee and Department modules continue functioning.

---

# 21. DEVELOPMENT PHASES

## PHASE 1 – TEAM FOUNDATION

- Existing architecture analysis.
- Team database design.
- Team CRUD.
- Team directory.
- Team creation form.
- Team profile.
- Department integration.
- Employee integration.
- Team leader assignment.
- RBAC integration.
- Dashboard KPIs.

## PHASE 2 – MEMBERSHIP MANAGEMENT

- Team member listing.
- Add members.
- Remove members.
- Membership roles.
- Multiple team membership support.
- Primary team configuration.
- Membership history.
- Team leader history.
- Team transfer workflow.

## PHASE 3 – WORKSPACE INTEGRATION

- Project integration.
- Task integration.
- Attendance integration.
- Leave availability.
- Time tracking.
- Meetings.
- Team analytics.
- Team activity.
- Notifications.
- Reporting.

Do not implement all phases in one uncontrolled code-generation operation.

Complete and validate each phase before proceeding.

---

# 22. AGENT EXECUTION RULES

1. Analyze before coding.
2. Prepare an implementation plan.
3. Inspect existing Employee and Department modules.
4. Reuse existing entities and services.
5. Follow existing architecture.
6. Do not duplicate functionality.
7. Do not break existing features.
8. Do not use hardcoded production data.
9. Do not leave non-functional buttons.
10. Implement proper loading, error, and empty states.
11. Maintain naming conventions.
12. Validate frontend and backend.
13. Test important workflows.
14. Update features.md.
15. Update progress.log.
16. Update AIContext.md.
17. Update design.md when necessary.
18. Document architectural decisions.
19. Do not silently skip requirements.
20. Never claim completion without verification.

### Before Implementation

Present:

- Existing architecture findings.
- Employee and Department integration findings.
- Existing entities and services to reuse.
- Database design proposal.
- API design proposal.
- Frontend implementation plan.
- Membership model.
- RBAC strategy.
- Risks and dependencies.

### After Each Phase

Report:

- Features implemented.
- Files created or modified.
- Database changes.
- APIs implemented.
- UI screens completed.
- Tests executed.
- Existing modules verified.
- Remaining issues.
- Next implementation steps.

---

# FINAL PRODUCT EXPECTATION

The final Team Management Module must provide a complete operational team management experience.

An administrator should be able to create and organize teams.

A department head should be able to establish and manage teams within their department.

A team leader should be able to understand their team's members, projects, tasks, and activities.

An employee should be able to see their team associations and work-related information.

Most importantly:

**Teams must connect organizational structure with day-to-day execution across CrystalSpace.**

Departments establish organizational ownership.

Teams establish operational working groups.

Employees remain the central identity across all modules.

Build this as a scalable, secure, maintainable, production-ready SaaS module — not a basic team CRUD application.

**Quality over speed. Architecture over shortcuts. Consistency over duplication.**
