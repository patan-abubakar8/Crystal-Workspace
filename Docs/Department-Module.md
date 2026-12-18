# CRYSTALSPACE – DEPARTMENT MANAGEMENT MODULE
## Master Agent Implementation Prompt

# 1. ROLE & OBJECTIVE

Act as a Senior Full-Stack Software Architect, Product Engineer, UI/UX Designer, and Technical Lead.

Your task is to design and implement a comprehensive, production-ready **Department Management Module** for CrystalSpace.

CrystalSpace is a productive workspace platform that connects employees, departments, teams, projects, tasks, customers, jobs, time, and assets in one unified ecosystem.

The Department Module is responsible for managing the organization's internal structure, department hierarchy, workforce distribution, department leadership, and organizational relationships.

### Core Product Philosophy

A department is not just a category assigned to an employee.

It represents an organizational unit with:
- Its own identity.
- Department leadership.
- Parent-child relationships.
- Assigned employees.
- Teams.
- Projects.
- Operational responsibilities.
- Department-level reporting.
- Historical organizational changes.

**Organizational hierarchy should be structured, scalable, and connected to the Employee Module.**

---

# 2. FIRST: ANALYZE THE EXISTING PROJECT

Before implementation:

1. Inspect the existing frontend architecture.
2. Inspect the existing backend architecture.
3. Analyze the completed Employee Module.
4. Understand the existing Employee entity and relationships.
5. Identify existing Department-related entities and database tables.
6. Understand authentication and dynamic RBAC.
7. Identify existing reusable components and design tokens.
8. Understand existing API conventions.
9. Identify how employees are assigned to departments.
10. Check whether Team or Organizational Structure functionality already exists.

### Critical Instructions

- Do not rebuild existing functionality.
- Do not duplicate employee information.
- Do not create another Employee entity.
- Do not create duplicate department relationships.
- Preserve existing Employee Module functionality.
- Reuse existing services, hooks, layouts, and components.
- Follow existing naming and coding conventions.
- Do not introduce unnecessary dependencies.
- Maintain backward compatibility wherever possible.

Update:
- `features.md`
- `design.md`
- `progress.log`
- `AIContext.md`

---

# 3. DEPARTMENT MODULE – FUNCTIONAL REQUIREMENTS

## A. Department Dashboard

Create a dedicated Department Management dashboard.

### KPI Cards

- Total Departments
- Active Departments
- Inactive Departments
- Total Employees
- Total Teams
- Departments Without Managers
- Newly Created Departments
- Departments Requiring Attention

### Dashboard Sections

- Department distribution.
- Employee distribution by department.
- Department hierarchy overview.
- Department-wise workforce statistics.
- Department manager overview.
- Recently created departments.
- Recently updated departments.
- Departments without assigned managers.
- Departments with no active employees.
- Recent organizational changes.

All dashboard information must come from actual backend APIs.

Do not use hardcoded production data.

## B. Department Directory

Create a centralized Department Directory.

### Features

- View all departments.
- Create department.
- Edit department.
- View department details.
- Activate department.
- Deactivate department.
- Archive department.
- Search departments.
- Filter departments.
- Sort departments.
- Pagination.
- Grid and List views.
- Department quick preview.
- Bulk status changes where permitted.
- Export department information.

### Search & Filters

- Department Name
- Department Code
- Department Head
- Parent Department
- Department Status
- Creation Date
- Number of Employees
- Work Location

### Department Status

- Draft
- Active
- Inactive
- Archived

Do not physically delete departments containing employee or historical relationships.

---

# 4. DEPARTMENT CREATION & CONFIGURATION

Department creation must use a structured form.

Support:
- Save as Draft.
- Create Department.
- Edit Department.
- Form validation.
- Duplicate detection.
- Auto-generated Department Code (configurable).
- Department activation.
- Department archival.

### Section 1: Basic Information

- Department Name
- Department Code
- Department Description
- Department Logo / Icon
- Department Category
- Department Status
- Creation Date

### Section 2: Organizational Structure

- Parent Department
- Department Level
- Department Head
- Reporting Department
- Department Hierarchy Position

Support root departments and nested departments.

Prevent:
- Assigning a department as its own parent.
- Circular department relationships.
- Invalid hierarchy relationships.

### Section 3: Leadership & Ownership

- Department Head
- Assistant Department Head (optional)
- Department Administrator (optional)
- Reporting Manager
- Effective Date

Department leadership must reference existing Employee records.

Do not store duplicate employee information.

### Section 4: Operational Information

- Department Location
- Office Location
- Cost Center Code
- Department Email
- Department Contact Number
- Operating Status
- Department Working Schedule (optional)

### Section 5: Planning & Budget

Where supported by the business requirements:

- Department Budget
- Budget Allocation
- Budget Period
- Budget Owner
- Budget Notes
- Budget History

Treat financial budget management as a controlled capability.

Do not introduce a full accounting or financial management system inside this module.

---

# 5. DEPARTMENT DETAILS – UNIFIED DEPARTMENT WORKSPACE

This is one of the most important screens.

When a user opens a department, display a complete Department Workspace.

### Department Header

Display:

- Department Name
- Department Code
- Department Description
- Department Head
- Parent Department
- Department Status
- Total Employees
- Total Teams

Provide contextual actions:

- Edit Department
- Add Employee
- Create Subdepartment
- Assign Department Head
- Change Status
- Archive Department

### Department Profile Tabs

## 1. Overview

- Department information.
- Department head.
- Employee count.
- Team count.
- Parent department.
- Child departments.
- Active projects.
- Pending tasks.
- Recent activities.
- Department status.

## 2. Employees

- Department employee directory.
- Employee name.
- Employee ID.
- Designation.
- Reporting manager.
- Employment status.
- Joining date.
- Team assignment.

Actions:

- View employee profile.
- Assign employee.
- Transfer employee.
- Remove department assignment.
- Filter employees.
- Export employee list.

Employee information must come from the Employee Module.

## 3. Teams

Display all teams belonging to the department.

Features:

- Create team.
- Edit team.
- View team details.
- Assign team lead.
- Assign team members.
- Activate/deactivate team.
- View team employee count.
- Team history.

If a separate Team Module already exists, integrate with it rather than duplicating team functionality.

## 4. Subdepartments

Display child departments.

Features:

- View child departments.
- Create subdepartment.
- Edit hierarchy.
- View department relationships.
- Navigate to parent department.
- Navigate to child department.

## 5. Projects

Display projects associated with the department.

- Project Name.
- Project Manager.
- Project Status.
- Assigned Employees.
- Start Date.
- End Date.
- Project Progress.

Project creation and project lifecycle must remain within the Projects Module.

## 6. Tasks

Display department-related tasks.

- Task Name.
- Assigned Employee.
- Priority.
- Status.
- Due Date.
- Overdue Tasks.

Task management must remain within the Tasks Module.

## 7. Budget

Where enabled:

- Allocated Budget.
- Used Budget.
- Remaining Budget.
- Budget Utilization.
- Budget History.

Only authorized users should access financial information.

## 8. Activity History

Track:

- Department creation.
- Department updates.
- Department head changes.
- Parent department changes.
- Employee additions.
- Employee transfers.
- Team changes.
- Department status changes.
- Budget updates.
- Archival activities.

Each activity should capture who performed the action and when.

---

# 6. ORGANIZATIONAL HIERARCHY MANAGEMENT

Implement a visual organizational hierarchy.

Example:

Organization
├── Engineering
│   ├── Frontend Development
│   ├── Backend Development
│   └── QA & Testing
│
├── Human Resources
│   ├── Recruitment
│   └── Employee Relations
│
├── Sales & Marketing
│   ├── Sales
│   └── Marketing
│
└── Finance
    ├── Accounting
    └── Payroll

This is an illustrative structure, not hardcoded application data.

### Hierarchy Features

- Tree-based department visualization.
- Expand and collapse departments.
- View department levels.
- View parent department.
- View child departments.
- View department head.
- View employee count.
- Navigate between hierarchy levels.
- Create subdepartments.
- Change parent department.
- Move departments within the hierarchy.
- Validate hierarchy changes.
- Maintain hierarchy history.

### Hierarchy Rules

1. A department may have one parent department.
2. A root department has no parent.
3. A department may have multiple child departments.
4. A department cannot be its own parent.
5. Circular relationships are prohibited.
6. Department hierarchy changes must be audited.
7. Existing employee relationships must remain valid during hierarchy changes.

Use a scalable data model that supports unlimited reasonable hierarchy depth.

---

# 7. TEAM MANAGEMENT & DEPARTMENT RELATIONSHIP

Departments can contain multiple teams.

Example:

Engineering Department:
- Frontend Team
- Backend Team
- QA Team
- DevOps Team

### Team Information

- Team Name
- Team Code
- Team Description
- Department
- Team Lead
- Team Members
- Team Status
- Created Date

### Team Features

- Create team.
- Update team.
- Assign team lead.
- Add team members.
- Remove team members.
- Transfer team between departments.
- View team details.
- View team history.
- Activate/deactivate team.

### Important Architecture Decision

Keep Department and Team as distinct organizational concepts.

A Team belongs to a Department.

Do not duplicate team information in Employee records.

Maintain proper employee-team relationships through the existing architecture.

If the project already contains a Team Module, reuse its entities and services.

---

# 8. EMPLOYEE INTEGRATION

Department Management must integrate deeply with the completed Employee Module.

### Employee Assignment

- Assign existing employee to department.
- Change employee's department.
- Assign employee to a team.
- Change employee's team.
- Assign reporting manager.
- View department employees.
- View team employees.

### Employee Transfer Workflow

Implement a structured transfer workflow.

Features:

1. Select employee.
2. Select current department.
3. Select destination department.
4. Select destination team, if applicable.
5. Select new reporting manager.
6. Effective date.
7. Transfer reason.
8. Approval workflow, where required.
9. Confirm transfer.
10. Maintain transfer history.

### Important Rules

- Do not create a new employee record during transfer.
- Preserve the original Employee ID.
- Preserve employee historical records.
- Update the canonical department relationship.
- Maintain historical department assignments.
- Handle team reassignment consistently.
- Ensure employee access scopes are recalculated where necessary.

Support a configurable policy for primary department assignment.

The default design should allow one primary department per employee at a given time. Support additional organizational affiliations only when explicitly required.

---

# 9. DEPARTMENT LEADERSHIP

Department leadership must be connected to Employee records.

### Features

- Assign department head.
- Change department head.
- Assign assistant head.
- Assign department administrator.
- View leadership history.
- View department reporting structure.
- Validate leadership assignments.

### Rules

- Only eligible existing employees can be assigned.
- Department head must be an active employee.
- Leadership changes must be recorded.
- Department head changes must not modify employee identity.
- Prevent invalid self-referencing reporting relationships where applicable.

Allow authorized administrators to configure leadership requirements.

---

# 10. DEPARTMENT SELF-SERVICE & MANAGER ACCESS

Department heads and authorized managers should have department-level visibility.

### Department Head Capabilities

- View department information.
- View department employees.
- View department teams.
- View department projects.
- View department tasks.
- View workforce statistics.
- View department activity.
- View authorized reports.
- Request employee transfers.
- Manage permitted team assignments.

### Department Manager Capabilities

- View assigned department.
- View authorized employees.
- View team information.
- View project participation.
- View operational statistics.
- Perform permitted employee/team operations.

Department managers must not automatically receive organization-wide administrative access.

---

# 11. DEPARTMENT REPORTING & ANALYTICS

Provide useful organizational insights.

### Workforce Analytics

- Employee count per department.
- Active vs inactive employees.
- Employment type distribution.
- Department-wise employee growth.
- Department-wise new joiners.
- Department-wise exits.
- Team distribution.
- Department manager distribution.

### Operational Analytics

- Active projects per department.
- Pending tasks per department.
- Overdue tasks per department.
- Project participation.
- Department workload overview.

### Financial Analytics

Where budget functionality is enabled:

- Budget allocation.
- Budget utilization.
- Remaining budget.
- Budget comparison over time.

Provide date filters and department filters.

Do not implement misleading productivity scores based only on task counts.

---

# 12. DEPARTMENT ACTIVITY & AUDIT LOGGING

Maintain historical records for important changes.

Track:

- Department creation.
- Department modification.
- Department archival.
- Department activation.
- Department deactivation.
- Department head assignment.
- Parent department modification.
- Employee assignment.
- Employee transfer.
- Team creation.
- Team reassignment.
- Budget modifications.
- Hierarchy modifications.

Each audit record should include:

- Action Type.
- Department ID.
- Entity ID.
- Performed By.
- Timestamp.
- Previous Value.
- New Value.
- Reason, where applicable.

Protect sensitive budget and employee information from unnecessary exposure.

---

# 13. RBAC – DYNAMIC ROLE-BASED ACCESS CONTROL

Integrate with existing CrystalSpace RBAC.

Do not hardcode permissions based on role names.

Example roles:

- System Admin
- Organization Admin
- HR Manager
- HR Executive
- Department Head
- Department Manager
- Team Lead
- Employee

### Permissions

- Create Department.
- View Department.
- Update Department.
- Archive Department.
- Manage Hierarchy.
- Assign Department Head.
- Manage Teams.
- Assign Employees.
- Transfer Employees.
- View Department Reports.
- Export Department Data.
- Manage Budget.

### Data Scopes

- Organization.
- Department.
- Team.
- Own Records.

Example permission expectations:

| Operation | Admin | HR | Department Head | Team Lead | Employee |
|---|---|---|---|---|---|
| View all departments | Yes | Yes | Scoped | Scoped | Restricted |
| Create department | Yes | Configurable | No | No | No |
| Edit department | Yes | Configurable | Scoped | No | No |
| Manage hierarchy | Yes | Configurable | No | No | No |
| Assign employees | Yes | Yes | Scoped | Configurable | No |
| Manage teams | Yes | Configurable | Scoped | Scoped | No |
| View reports | Yes | Yes | Scoped | Scoped | Restricted |
| Manage budget | Yes | Configurable | Restricted | No | No |

Actual access must be determined by configured permissions and data scopes.

### Security Requirements

- Enforce authorization on backend APIs.
- Enforce department-level data scoping.
- Validate employee-to-department relationships.
- Do not trust frontend permission checks.
- Prevent unauthorized hierarchy modifications.
- Protect department budget information.

---

# 14. DATABASE & BACKEND ARCHITECTURE

Follow the existing ASP.NET Core .NET 10 N-tier architecture.

### Suggested Domain Entities

- Department
- DepartmentLeadership
- DepartmentHistory
- DepartmentEmployeeAssignment
- DepartmentBudget (if required)
- Team (only if not already implemented)
- TeamMembership (only if not already implemented)

These are logical suggestions, not mandatory table names.

### Department Entity

Suggested fields:

- Id
- DepartmentCode
- Name
- Description
- ParentDepartmentId
- DepartmentHeadEmployeeId
- Location
- CostCenterCode
- DepartmentEmail
- ContactNumber
- Status
- CreatedAt
- UpdatedAt
- CreatedBy
- UpdatedBy
- IsArchived

### Relationship Design

- Department → Parent Department: Self-referencing relationship.
- Department → Child Departments: One-to-many.
- Department → Employees: One-to-many through primary assignment.
- Department → Teams: One-to-many.
- Department → Projects: Through appropriate project relationships.
- Department → History: One-to-many.
- Department → Leadership History: One-to-many.

Use the existing Employee ID as a foreign key.

### Architecture Separation

**Domain Layer**
- Department entities.
- Department relationships.
- Domain validations.
- Business rules.

**Application Layer**
- DTOs.
- Commands and Queries.
- Validators.
- Interfaces.
- Services.
- Mapping configurations.
- Authorization policies.

**Infrastructure Layer**
- EF Core configurations.
- Repository implementations.
- Database access.
- Persistence.

**API / Presentation Layer**
- Controllers.
- Request/Response DTOs.
- Authorization.
- Exception handling.
- Swagger documentation.

### Database Standards

- Use UUIDs if consistent with existing architecture.
- Configure foreign keys.
- Add indexes to searchable fields.
- Add unique constraints for Department Code.
- Use UTC timestamps.
- Support transactions.
- Prevent invalid hierarchy relationships.
- Preserve historical relationships.
- Use soft deletion or archival where appropriate.
- Apply concurrency handling where necessary.

Do not expose database entities directly through API responses.

---

# 15. FRONTEND ARCHITECTURE

Follow existing module-based React + TypeScript architecture.

Suggested structure:

department/
- api/
  - department.api.ts
  - department.schema.ts
  - department.types.ts
- components/
  - DepartmentTable.tsx
  - DepartmentCard.tsx
  - DepartmentFilters.tsx
  - DepartmentForm.tsx
  - DepartmentHeader.tsx
  - DepartmentStatusBadge.tsx
  - DepartmentHierarchyTree.tsx
  - DepartmentEmployeeList.tsx
  - DepartmentTeamList.tsx
  - DepartmentStats.tsx
- hooks/
  - useDepartments.ts
  - useDepartment.ts
  - useDepartmentPermissions.ts
  - useDepartmentHierarchy.ts
- pages/
  - DepartmentDashboard.tsx
  - DepartmentDirectory.tsx
  - CreateDepartment.tsx
  - DepartmentProfile.tsx
  - DepartmentHierarchy.tsx
  - DepartmentAnalytics.tsx
- routes/
  - department.routes.tsx
- utils/
  - department.helpers.ts
- index.ts

Adapt this structure to existing project conventions.

### Data Flow

UI → Form State → Validation → API Layer → Backend → Response → Query Cache → UI

Requirements:

- TanStack Query for server state.
- Zod for validation.
- Centralized API requests.
- Reusable hooks.
- Query invalidation after mutations.
- Proper loading states.
- Proper error states.
- Proper empty states.
- Permission-aware rendering.
- Avoid unnecessary re-renders.
- Avoid duplicated business logic.

---

# 16. UI/UX DESIGN REQUIREMENTS

Maintain CrystalSpace's existing premium SaaS design language.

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

### Department Directory

Prioritize:

- Department identity.
- Department head visibility.
- Employee count.
- Hierarchy information.
- Status visibility.
- Quick actions.

### Department Profile

Prioritize:

- Department header.
- Leadership information.
- Employee statistics.
- Team information.
- Subdepartment navigation.
- Activity timeline.

### Hierarchy Visualization

Create a clean, interactive organizational tree.

- Clear parent-child connections.
- Expand/collapse controls.
- Department name.
- Department head.
- Employee count.
- Navigation to department details.
- Responsive behavior.

Avoid unnecessary decorative complexity.

### Forms

- Logical field grouping.
- Proper input validation.
- Clear required fields.
- Department selection.
- Parent department selection.
- Employee search for leadership assignment.
- Save as Draft.
- Confirmation for important changes.

### Interaction Standards

- Confirmation dialogs.
- Toast notifications.
- Skeleton loading.
- Empty states.
- Error recovery.
- Accessible keyboard navigation.
- Responsive behavior.

Do not redesign unrelated modules.

---

# 17. API DESIGN REQUIREMENTS

Follow RESTful API conventions.

Provide suitable endpoints for:

- Department listing.
- Department creation.
- Department details.
- Department updates.
- Department archival.
- Department status changes.
- Department search.
- Department filtering.
- Department dashboard.
- Department hierarchy.
- Child department listing.
- Department employee listing.
- Department leadership assignment.
- Department team listing.
- Employee department transfer.
- Department activity history.
- Department analytics.
- Department budget, if enabled.

Support:

- Pagination.
- Sorting.
- Filtering.
- Request DTOs.
- Response DTOs.
- Consistent HTTP status codes.
- Standardized API response structure.
- Centralized exception handling.
- Validation.
- Backend authorization.
- Swagger documentation.

Do not expose internal database entities.

---

# 18. IMPORTANT BUSINESS RULES

Implement and validate the following:

1. Department Code must be unique within the organization.
2. Department Name should follow an appropriate uniqueness policy.
3. A department cannot be its own parent.
4. Circular hierarchy is prohibited.
5. A department head must reference an eligible active employee.
6. An employee transfer must preserve employee identity.
7. Department archival must not destroy employee history.
8. Departments with active employees must not be silently deleted.
9. Parent department archival must consider child departments.
10. Department leadership changes must be audited.
11. Hierarchy changes must preserve historical records.
12. A team must belong to a valid department.
13. Employee assignments must remain consistent.
14. Department-level permissions must be enforced on the backend.
15. Budget access must be restricted.
16. Historical project and task records must not be corrupted by department changes.

For operations that could invalidate relationships, require an appropriate transfer, reassignment, or archival workflow.

---

# 19. TESTING REQUIREMENTS

### Backend Tests

- Department creation.
- Duplicate Department Code validation.
- Department update.
- Department archival.
- Parent-child relationship validation.
- Circular hierarchy prevention.
- Leadership assignment validation.
- Employee assignment.
- Employee transfer.
- Department-level authorization.
- Department data scoping.
- Historical record preservation.

### Frontend Tests

- Department directory rendering.
- Search and filtering.
- Department form validation.
- Department profile navigation.
- Hierarchy visualization.
- Employee assignment.
- Department status changes.
- Permission-based UI.
- Loading and error states.

### Integration Tests

- Department and Employee relationship.
- Department and Team relationship.
- Department and Project relationship.
- Department and Task relationship.
- Department leadership and reporting relationships.
- Department hierarchy changes.
- Employee transfers.

Verify that the completed Employee Module continues working correctly.

---

# 20. DEVELOPMENT PHASES

Implement incrementally.

## PHASE 1 – ORGANIZATIONAL FOUNDATION

- Existing project analysis.
- Database design.
- Department CRUD.
- Department directory.
- Department creation form.
- Department details.
- Department dashboard.
- Employee Module integration.
- Department leadership.
- RBAC integration.

## PHASE 2 – ORGANIZATIONAL STRUCTURE

- Parent-child department hierarchy.
- Visual hierarchy tree.
- Subdepartment management.
- Department employee listing.
- Employee assignment.
- Employee transfer workflow.
- Department history.
- Department reporting structure.

## PHASE 3 – TEAM & WORKSPACE INTEGRATION

- Team management integration.
- Team assignment.
- Project integration.
- Task integration.
- Department analytics.
- Department activity.
- Budget management, if required.
- Department-level reporting.

Do not generate the entire module in one uncontrolled implementation operation.

Complete and validate each phase before moving forward.

---

# 21. AGENT EXECUTION RULES

Follow these rules throughout implementation.

1. Analyze before coding.
2. Prepare an implementation plan.
3. Inspect the completed Employee Module.
4. Reuse existing Employee entities and APIs.
5. Follow existing architectural conventions.
6. Do not duplicate business logic.
7. Do not break existing functionality.
8. Do not use hardcoded production data.
9. Do not leave non-functional buttons.
10. Implement loading, error, and empty states.
11. Follow consistent naming conventions.
12. Validate both frontend and backend.
13. Test important business workflows.
14. Update features.md.
15. Update progress.log.
16. Update AIContext.md.
17. Update design.md when design decisions change.
18. Document architectural decisions.
19. Do not silently skip requirements.
20. Never claim completion without verification.

### Before Implementation

Present:

- Existing architecture findings.
- Employee Module integration findings.
- Existing entity and API reuse.
- Database design proposal.
- API design proposal.
- Frontend implementation plan.
- Hierarchy implementation strategy.
- RBAC strategy.
- Potential risks and dependencies.

### After Each Phase

Report:

- Features implemented.
- Files created or modified.
- Database changes.
- APIs implemented.
- UI screens completed.
- Tests executed.
- Existing Employee Module functionality verified.
- Remaining issues.
- Next implementation steps.

---

# FINAL PRODUCT EXPECTATION

The final Department Management Module must provide a complete organizational structure management experience.

An administrator should be able to establish the organization's department hierarchy.

An HR manager should be able to manage departments, assign employees, and process employee transfers.

A department head should be able to understand their department's workforce, teams, projects, and operational activities.

An employee should be associated with the correct department and organizational structure throughout their employment lifecycle.

Most importantly:

**Departments must establish the organizational structure of CrystalSpace, while Employees remain the central identity across all modules.**

One organization. Structured departments. Connected teams. Unified employees.

Build this as a scalable, secure, maintainable, production-ready SaaS module — not a basic department CRUD application.

**Quality over speed. Architecture over shortcuts. Consistency over duplication.**
