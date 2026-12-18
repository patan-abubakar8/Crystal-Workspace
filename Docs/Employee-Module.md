# CRYSTALSPACE – EMPLOYEE MANAGEMENT MODULE
## Master Agent Implementation Prompt

### 1. ROLE & OBJECTIVE

Act as a Senior Full-Stack Software Architect, Product Engineer, UI/UX Designer, and Technical Lead.

Your task is to design and implement a comprehensive, production-ready **Employee Management Module** for CrystalSpace.

CrystalSpace is a productive workspace platform that connects people, time, tasks, projects, customers, jobs, assets, and organizational operations in one unified ecosystem.

The Employee Module must act as the central workforce identity and employee lifecycle management system.

**Core Product Philosophy:**

An employee is not just a database record. An employee is a central entity connected to multiple business modules.

One employee identity should be consistently referenced across:
- Departments
- Designations
- Teams
- Projects
- Tasks
- Attendance
- Leaves
- Time Tracking
- Meetings
- Documents
- Assets
- Payroll
- Notifications
- Activity History

Avoid duplicate employee records and duplicated business logic.

---

### 2. FIRST: ANALYZE THE EXISTING PROJECT

Before writing code:

1. Inspect the complete existing frontend architecture.
2. Inspect the existing backend architecture.
3. Understand authentication and authorization.
4. Identify the existing RBAC implementation.
5. Understand existing database entities and relationships.
6. Identify reusable components, layouts, hooks, services, and utilities.
7. Understand existing design conventions and design system.
8. Identify existing modules that need Employee integration.
9. Review existing API patterns and error-handling mechanisms.

**Critical instructions:**
- Do not rebuild the application from scratch.
- Do not replace existing working functionality.
- Do not introduce duplicate entities or services.
- Do not create another authentication system.
- Reuse existing infrastructure wherever possible.
- Follow the existing coding standards.
- Preserve existing routes and functionality.
- Do not make assumptions about existing implementations without inspecting them.

Create or update:
- `design.md` – UI/UX and design system specifications.
- `features.md` – Complete functional requirements.
- `progress.log` – Development progress and decisions.
- `AIContext.md` – Architecture, conventions, dependencies, and implementation context.

---

### 3. TECHNOLOGY STACK

Follow the existing project stack. Where applicable, use:

**Frontend**
- React
- TypeScript
- Vite
- Tailwind CSS
- Existing external UI component library
- TanStack Query
- React Hook Form
- Zod
- React Router
- Sonner for notifications

**Backend**
- ASP.NET Core Web API (.NET 10)
- N-tier architecture
- Entity Framework Core
- PostgreSQL
- DTO-based API communication
- FluentValidation or existing validation infrastructure
- Dependency Injection
- Repository and Service patterns, consistent with the existing architecture

Do not introduce unnecessary dependencies.

---

# 4. EMPLOYEE MODULE – COMPLETE FUNCTIONAL REQUIREMENTS

## A. Employee Dashboard

Create a dedicated Employee Management dashboard.

Display KPI cards:

- Total Employees
- Active Employees
- Employees on Leave
- New Employees This Month
- Pending Onboarding
- Employees on Probation
- Employees Serving Notice Period
- Exited Employees

Additional dashboard sections:

- Department-wise employee distribution.
- Employment type distribution.
- Recent employee additions.
- Upcoming birthdays.
- Upcoming work anniversaries.
- Pending employee documents.
- Recent employee activities.
- Employees requiring HR attention.

Dashboard data must come from actual backend APIs.

Do not use hardcoded production data.

## B. Employee Directory

Create a centralized employee directory.

Features:

- View all employees.
- Add employee.
- Edit employee.
- View employee details.
- Archive employee.
- Activate / Deactivate employee.
- Employee search.
- Advanced filtering.
- Sorting.
- Pagination.
- Grid view and list view.
- Employee profile quick preview.
- Bulk employee actions.
- CSV/Excel import.
- Export employee records.

Search and filters:

- Employee Name
- Employee ID
- Email
- Department
- Designation
- Employment Type
- Employment Status
- Joining Date
- Reporting Manager
- Work Location

Employee statuses:

- Draft
- Invited
- Onboarding
- Active
- On Leave
- Suspended
- Notice Period
- Exited

Do not treat archived records as deleted records.

## C. Employee Creation & Profile Management

Employee creation must use a structured, multi-section form.

Support:
- Save as Draft.
- Save and Continue.
- Form validation.
- Duplicate detection.
- Auto-generated Employee ID.
- Profile completion tracking.
- Edit existing information.

### Section 1: Personal Information

- First Name
- Middle Name
- Last Name
- Profile Photo
- Date of Birth
- Gender
- Personal Email
- Official Email
- Phone Number
- Alternate Phone
- Current Address
- Permanent Address
- Emergency Contact
- Emergency Contact Relationship

### Section 2: Employment Information

- Employee ID
- Department
- Designation
- Job Title
- Employment Type
- Employment Status
- Joining Date
- Probation Period
- Confirmation Date
- Work Location
- Reporting Manager
- Team Assignment
- System Role Assignment
- Work Mode (Office / Remote / Hybrid)

### Section 3: Compensation Information

- Annual CTC
- Basic Salary
- HRA
- Allowances
- Deductions
- PF Information
- Hourly Rate
- Salary Structure
- Salary Revision History
- Effective Date

Compensation information must have restricted permissions.

Do not expose salary information to unauthorized users.

### Section 4: Leave Configuration

- Leave Policy Assignment
- Annual Leave Allocation
- Sick Leave Allocation
- Casual Leave Allocation
- Leave Balance
- Carry Forward Configuration

Leave transactions and approvals must remain within the Leave module.

Employee Management should provide the necessary employee linkage and configuration.

### Section 5: Employee Documents

Support:

- Resume
- Offer Letter
- Appointment Letter
- Identity Documents
- Address Proof
- Educational Certificates
- Experience Certificates
- Signed Agreements
- Other Documents

Features:

- Upload documents.
- Download documents.
- Preview supported documents.
- Document categorization.
- Document expiry tracking.
- Verification status.
- Uploaded By.
- Uploaded Date.

Apply appropriate access controls to sensitive documents.

### Section 6: Asset Assignment

Support employee-related asset information:

- Laptop
- Desktop
- Mobile
- Accessories
- Asset Serial Number
- Assigned Date
- Return Date
- Asset Condition
- Asset Assignment History

Asset inventory and asset lifecycle operations must remain in the Assets module.

---

# 5. UNIFIED EMPLOYEE PROFILE

This is a critical part of the implementation.

When a user opens an employee record, display a complete employee workspace.

Use a clean profile header with:

- Profile Photo
- Full Name
- Employee ID
- Designation
- Department
- Employment Status
- Reporting Manager
- Joining Date

Provide the following tabs:

### 1. Overview
- Employee summary.
- Employment information.
- Attendance summary.
- Leave balance.
- Active projects.
- Pending tasks.
- Recent activities.
- Profile completion.

### 2. Personal Information
- Personal details.
- Contact information.
- Address.
- Emergency contact.

### 3. Employment
- Employment details.
- Department.
- Designation.
- Reporting manager.
- Employment history.
- Work configuration.

### 4. Attendance
- Attendance history.
- Present days.
- Absent days.
- Late arrivals.
- Working hours.

### 5. Leaves
- Leave balance.
- Leave history.
- Approved leaves.
- Pending requests.

### 6. Projects
- Assigned projects.
- Project roles.
- Project participation.
- Project status.

### 7. Tasks
- Assigned tasks.
- Completed tasks.
- Pending tasks.
- Overdue tasks.

### 8. Time Tracking
- Logged working hours.
- Timesheet history.
- Productivity-related work records.

### 9. Documents
- Employee documents.
- Document categories.
- Verification status.

### 10. Assets
- Assigned assets.
- Asset details.
- Assignment history.

### 11. Compensation
- Salary structure.
- Compensation history.
- Salary revisions.

### 12. Activity
- Employee profile changes.
- Department changes.
- Designation changes.
- Document uploads.
- Asset assignments.
- Status changes.
- Other important activities.

Each tab must load its information through the appropriate module APIs.

Use lazy loading where appropriate.

Do not fetch all historical information unnecessarily when opening the profile.

---

# 6. EMPLOYEE ONBOARDING

Implement a structured onboarding workflow.

Features:

1. Create employee profile.
2. Send employee invitation.
3. Account activation.
4. Assign department.
5. Assign designation.
6. Assign reporting manager.
7. Assign system role.
8. Configure work schedule.
9. Configure attendance policy.
10. Configure leave policy.
11. Upload onboarding documents.
12. Assign company assets.
13. Onboarding checklist.
14. Track onboarding progress.
15. Mark onboarding completed.

Provide onboarding progress indicators and pending-action tracking.

Support configurable onboarding checklist items.

---

# 7. EMPLOYEE OFFBOARDING

Implement a structured employee exit workflow.

Features:

1. Initiate resignation.
2. Record resignation date.
3. Record last working day.
4. Record exit reason.
5. Notice period tracking.
6. Manager approval.
7. HR approval.
8. Asset return checklist.
9. Document handover.
10. Close or transfer pending tasks.
11. Revoke application access.
12. Final settlement information.
13. Exit interview notes.
14. Mark employee as Exited.

Preserve employee historical records after exit.

Do not physically delete an employee when processing offboarding.

Ensure access revocation is handled securely and consistently with the authentication module.

---

# 8. EMPLOYEE SELF-SERVICE (ESS)

Employees should have access to their own employee workspace.

Features:

- View personal profile.
- Update permitted personal information.
- View employment details.
- View permitted compensation information.
- Download available documents.
- Upload requested documents.
- View attendance.
- Apply for leave.
- Track leave requests.
- View leave balance.
- View assigned projects.
- View assigned tasks.
- Track working hours.
- View company announcements.
- Update emergency contact.
- Request profile corrections.
- View assigned assets.

Employees must never access another employee's private information without explicit authorization.

---

# 9. ORGANIZATION & REPORTING

Provide employee organizational management.

Features:

- Department assignment.
- Designation assignment.
- Team assignment.
- Reporting manager assignment.
- Employee hierarchy.
- Direct reports.
- Department-wise employee listing.
- Manager-wise employee listing.
- Employee transfer.
- Department transfer history.
- Designation change history.
- Reporting structure history.

Support organizational changes without losing historical records.

Department and Designation master data should integrate with their respective existing modules.

---

# 10. EMPLOYEE WORK CONFIGURATION

Employee records must connect to the productive workspace.

Support:

- Project assignments.
- Team assignments.
- Task assignments.
- Working hours configuration.
- Weekly working days.
- Holiday configuration.
- Attendance policy assignment.
- Work location.
- Remote / Hybrid work configuration.
- Time tracking requirements.

Project, Task, Attendance, and Time Tracking operations must remain owned by their respective modules.

Employee Management provides the central employee identity and relevant relationships.

---

# 11. EMPLOYEE ACTIVITY & AUDIT HISTORY

Maintain an audit trail for important employee operations.

Track:

- Employee creation.
- Profile modifications.
- Department changes.
- Designation changes.
- Manager changes.
- Salary revisions.
- Document uploads.
- Asset assignments.
- Employment status changes.
- Onboarding progress.
- Offboarding progress.

Each audit entry should capture:

- Action Type
- Entity
- Entity ID
- Performed By
- Timestamp
- Previous Value, where appropriate
- New Value, where appropriate

Protect sensitive information from being unnecessarily exposed in audit logs.

---

# 12. RBAC – ROLE-BASED ACCESS CONTROL

Integrate with the existing dynamic RBAC system.

Do not hardcode permissions based on role names.

Example roles:

- System Admin
- HR Manager
- HR Executive
- Department Manager
- Team Lead
- Employee

Support configurable permissions:

- Create
- Read
- Update
- Delete
- Archive
- Export
- Approve
- Assign
- Manage

Support data access scopes:

- Organization
- Department
- Team
- Own Records

Example permission expectations:

| Operation | Admin | HR | Manager | Employee |
|---|---|---|---|---|
| View employees | Yes | Yes | Scoped | Own |
| Create employee | Yes | Yes | No | No |
| Edit employee | Yes | Yes | Scoped | Own limited |
| Archive employee | Yes | Configurable | No | No |
| View salary | Yes | Yes | Restricted | Own |
| Manage documents | Yes | Yes | Scoped | Own |
| Assign projects | Yes | Configurable | Scoped | No |
| View attendance | Yes | Yes | Scoped | Own |
| Manage onboarding | Yes | Yes | No | No |
| Manage offboarding | Yes | Yes | No | No |

Implement permission checks at both frontend and backend levels.

Backend authorization is mandatory. Hiding a frontend button is not sufficient security.

---

# 13. MODULE INTEGRATION STRATEGY

Employee Management must integrate with other CrystalSpace modules.

| Module | Integration |
|---|---|
| Departments | Department assignment |
| Designations | Designation assignment |
| Attendance | Attendance records |
| Leaves | Leave balances and history |
| Payroll | Compensation and payroll identity |
| Projects | Project membership |
| Tasks | Task assignments |
| Time Tracking | Work-hour records |
| Assets | Asset assignments |
| Documents | Employee documents |
| Meetings | Meeting participation |
| Notifications | Employee notifications |

### Integration Principles

1. Maintain one canonical Employee ID.
2. Avoid duplicate employee records.
3. Use foreign-key relationships wherever appropriate.
4. Avoid circular dependencies between modules.
5. Keep module-specific business logic inside its owning module.
6. Use shared application services or integration contracts where appropriate.
7. Maintain consistent employee references across APIs.
8. Handle employee transfers and exits without corrupting historical data.

---

# 14. DATABASE & BACKEND DESIGN

Follow the existing .NET 10 N-tier architecture.

Expected logical separation:

**Domain Layer**
- Employee
- EmployeePersonalInformation
- EmployeeEmployment
- EmployeeCompensation
- EmployeeDocument
- EmployeeHistory
- EmployeeOnboarding
- EmployeeOffboarding
- EmployeeWorkConfiguration

**Application Layer**
- DTOs
- Commands and Queries
- Validators
- Interfaces
- Business Services
- Authorization Policies
- Mapping Configurations

**Infrastructure Layer**
- EF Core Configurations
- Repository Implementations
- Database Access
- File Storage
- External Service Integrations

**API / Presentation Layer**
- Controllers
- Request / Response Contracts
- Authentication and Authorization
- Exception Handling
- API Documentation

### Database Standards

- Use UUID identifiers if consistent with the existing project.
- Use appropriate foreign keys.
- Configure indexes for frequently searched fields.
- Add unique constraints for employee identifiers and official emails where applicable.
- Use UTC for persisted timestamps.
- Use transactions for multi-step operations.
- Use soft deletion or archival where appropriate.
- Maintain CreatedAt, UpdatedAt, CreatedBy and UpdatedBy.
- Protect sensitive compensation and personal information.
- Use appropriate concurrency handling.
- Preserve historical records.

Avoid creating unnecessary tables just to represent every UI field.

Design entities around actual business relationships.

---

# 15. FRONTEND ARCHITECTURE

Follow the existing module-based frontend architecture.

Keep Employee Management independent but integrated with shared application infrastructure.

Suggested logical structure:

employee/
- api/
  - employee.api.ts
  - employee.schema.ts
  - employee.types.ts
- components/
  - EmployeeTable.tsx
  - EmployeeCard.tsx
  - EmployeeFilters.tsx
  - EmployeeForm.tsx
  - EmployeeProfileHeader.tsx
  - EmployeeStatusBadge.tsx
- hooks/
  - useEmployees.ts
  - useEmployee.ts
  - useEmployeePermissions.ts
- pages/
  - EmployeeDashboard.tsx
  - EmployeeDirectory.tsx
  - CreateEmployee.tsx
  - EmployeeProfile.tsx
  - EmployeeOnboarding.tsx
  - EmployeeOffboarding.tsx
  - OrganizationStructure.tsx
- routes/
  - employee.routes.tsx
- utils/
  - employee.helpers.tsx
- index.ts

This is a suggested structure. Adapt it to existing project conventions.

### Frontend Data Flow

Follow a consistent data flow:

UI → Form State → Validation → API Layer → Backend → Response → Query Cache → UI

Requirements:

- Use TanStack Query for server state.
- Use Zod for validation where appropriate.
- Avoid direct API calls inside UI components.
- Centralize API request handling.
- Use reusable hooks.
- Handle loading states.
- Handle error states.
- Handle empty states.
- Handle permission states.
- Invalidate relevant queries after mutations.
- Prevent unnecessary re-rendering.
- Avoid duplicated business logic in components.

---

# 16. UI/UX DESIGN REQUIREMENTS

CrystalSpace should feel like a premium, modern productivity SaaS platform.

Design direction:

- Clean white interface.
- Minimal visual clutter.
- Professional typography.
- Consistent spacing.
- Subtle borders.
- Neutral backgrounds.
- Restrained accent colors.
- Clear information hierarchy.
- Consistent iconography.
- Responsive layouts.

### Employee Directory UI

Prioritize:

- Search and filter accessibility.
- Employee identification.
- Status visibility.
- Quick actions.
- Readable information density.

### Employee Profile UI

Prioritize:

- Strong profile header.
- Logical tab navigation.
- Clear information grouping.
- Compact summary cards.
- Readable activity timeline.
- Consistent action placement.

### Forms

- Group related fields.
- Use appropriate input types.
- Provide inline validation.
- Clearly identify required fields.
- Support draft saving.
- Avoid unnecessarily long single-page forms.

### Interaction Standards

- Confirmation dialogs for destructive actions.
- Toast notifications for operation feedback.
- Skeleton loaders.
- Meaningful empty states.
- Error recovery guidance.
- Accessible keyboard navigation.
- Responsive desktop and mobile behavior.

Do not redesign unrelated application modules.

Reuse existing design tokens and components.

---

# 17. API DESIGN REQUIREMENTS

Follow RESTful API conventions.

Provide appropriate endpoints for:

- Employee listing.
- Employee creation.
- Employee details.
- Employee updates.
- Employee archival.
- Employee status changes.
- Employee search and filtering.
- Employee dashboard.
- Employee documents.
- Employee onboarding.
- Employee offboarding.
- Employee history.
- Employee profile updates.
- Employee organizational relationships.

Additional requirements:

- Request and response DTOs.
- Pagination.
- Sorting.
- Filtering.
- Consistent HTTP status codes.
- Standardized API response format.
- Centralized exception handling.
- Validation error responses.
- Authorization checks.
- Swagger documentation.

Do not expose database entities directly through API responses.

---

# 18. SECURITY & DATA PROTECTION

Implement:

- Authentication through existing authentication infrastructure.
- Policy-based authorization.
- Employee-level data access restrictions.
- Secure document storage.
- File type and file size validation.
- Sensitive field protection.
- Server-side validation.
- Audit logging.
- Safe handling of employee status changes.
- Secure account activation.
- Access revocation during offboarding.

Never store plain-text passwords.

Never trust employee IDs or permissions supplied by the frontend without backend verification.

---

# 19. TESTING REQUIREMENTS

Implement appropriate tests.

### Backend
- Employee creation tests.
- Employee update tests.
- Duplicate employee validation.
- Employee archival tests.
- Authorization tests.
- Data scope tests.
- Onboarding workflow tests.
- Offboarding workflow tests.
- Employee relationship tests.

### Frontend
- Employee directory rendering.
- Search and filtering.
- Employee creation validation.
- Profile navigation.
- Permission-based UI.
- Loading and error states.
- Form submission.

### Integration
- Employee and department relationship.
- Employee and project relationship.
- Employee and task relationship.
- Employee and attendance relationship.
- Employee and leave relationship.
- Employee and asset relationship.

Verify that existing modules continue working after integration.

---

# 20. DEVELOPMENT PHASES

Implement incrementally.

### PHASE 1 – FOUNDATION

- Project analysis.
- Employee database design.
- Employee CRUD.
- Employee directory.
- Employee creation form.
- Unified employee profile.
- Personal information.
- Employment information.
- Department and designation integration.
- RBAC integration.
- Dashboard KPIs.

### PHASE 2 – HR OPERATIONS

- Employee documents.
- Compensation information.
- Leave configuration.
- Onboarding.
- Offboarding.
- Employee activity history.
- Organizational structure.
- Asset integration.

### PHASE 3 – WORKSPACE INTEGRATION

- Attendance integration.
- Leave integration.
- Project integration.
- Task integration.
- Time tracking integration.
- Employee self-service.
- Notifications.
- Reporting and analytics.

Do not implement all phases in one uncontrolled code-generation operation.

Complete and validate each phase before moving forward.

---

# 21. AGENT EXECUTION RULES

Follow these rules throughout development.

1. Analyze before implementing.
2. Prepare an implementation plan.
3. Understand existing dependencies before introducing new ones.
4. Follow the existing architecture.
5. Keep the code modular and maintainable.
6. Do not duplicate existing functionality.
7. Do not break existing application features.
8. Never use hardcoded mock data as production implementation.
9. Do not leave non-functional buttons or placeholder actions.
10. Implement proper loading, error, and empty states.
11. Maintain consistent naming conventions.
12. Validate both frontend and backend.
13. Test all important business workflows.
14. Update `features.md` as features are completed.
15. Update `progress.log` after meaningful development milestones.
16. Document important architectural decisions in `AIContext.md`.
17. Update `design.md` whenever the module's design system decisions change.
18. Do not silently skip requirements.
19. Do not claim a feature is complete unless it is implemented and verified.
20. Report any blocked or incomplete functionality honestly.

### Before implementing

Present:
- Existing architecture findings.
- Reusable components and services.
- Database design proposal.
- API design proposal.
- Frontend implementation plan.
- Integration requirements.
- Potential risks and dependencies.

### After each phase

Report:
- Features implemented.
- Files created or modified.
- Database changes.
- API endpoints implemented.
- UI screens completed.
- Tests executed.
- Existing functionality verified.
- Remaining issues.
- Next implementation steps.

---

# FINAL PRODUCT EXPECTATION

The final Employee Management Module should provide a unified workforce management experience.

An administrator should be able to manage the complete employee lifecycle.

An HR manager should be able to manage employee information, onboarding, offboarding, documents, and employment records.

A department manager should be able to manage their authorized employees and understand their workforce.

An employee should be able to access their own information, documents, assignments, and work-related activities.

Most importantly:

**CrystalSpace must maintain one unified employee identity across the entire platform.**

Employee Management owns employee identity and lifecycle information.

Other modules consume and extend that employee identity without duplicating employee data or business responsibilities.

Build this as a scalable, secure, maintainable, production-ready SaaS module — not a basic employee CRUD application.

**Quality over speed. Architecture over shortcuts. Consistency over duplication.**
